using System.Globalization;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;
using static System.Math;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

public partial class Runtime
{
	private static void DeclareSystem(ModuleBuilder module)
	{
		module.DeclareClass("Console", [], Types.Any, static (type, _) =>
		{
			type.DeclareStatic("read", [Types.String], Types.String, static (arguments, scope, range) =>
			{
				Value<string> message = arguments[0].As<string>();
				Console.Write(message.Content);
				string? input = Console.ReadLine();
				ArgumentNullException.ThrowIfNull(input);
				return new Value<string>(Types.String, input);
			});
			type.DeclareStatic("write", [Types.Any], Types.Null, static (arguments, scope, range) =>
			{
				Value value = arguments[0];
				Value text = value.RunOperation("to_string", [], scope, range).As<string>();
				Console.WriteLine(text.Content);
				return Value.Null;
			});
		});
		module.DeclareClass("Math", [], Types.Any, static (type, _) =>
		{
			type.DeclareStatic("pi", [], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, PI);
			});
			type.DeclareStatic("e", [], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, E);
			});
			type.DeclareStatic("tau", [], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Tau);
			});
			DeclareFunction(type, "abs", Abs);
			DeclareFunction(type, "sign", Sign);
			DeclareFunction(type, "floor", Floor);
			DeclareFunction(type, "ceiling", Ceiling);
			DeclareFunction(type, "round", static (value) => Round(value, MidpointRounding.AwayFromZero));
			DeclareFunction(type, "truncate", Truncate);
			DeclareFunction(type, "sqrt", Sqrt);
			DeclareFunction(type, "cbrt", Cbrt);
			DeclareFunction(type, "exp", Exp);
			DeclareFunction(type, "log", Log);
			DeclareFunction(type, "log2", Log2);
			DeclareFunction(type, "log10", Log10);
			DeclareFunction(type, "sin", Sin);
			DeclareFunction(type, "cos", Cos);
			DeclareFunction(type, "tan", Tan);
			DeclareFunction(type, "asin", Asin);
			DeclareFunction(type, "acos", Acos);
			DeclareFunction(type, "atan", Atan);
			DeclareFunction(type, "sinh", Sinh);
			DeclareFunction(type, "cosh", Cosh);
			DeclareFunction(type, "tanh", Tanh);
			DeclareFunction(type, "to_degrees", static (value) => value * 180 / PI);
			DeclareFunction(type, "to_radians", static (value) => value * PI / 180);
			type.DeclareStatic("round", [Types.Number, Types.Number], Types.Number, static (arguments, scope, range) =>
			{
				double value = arguments[0].As<double>().Content;
				int digits = (int) arguments[1].As<double>().Content;
				if (digits < 0 || digits > 15) throw new OutOfRangeIssue($"Digits {digits}", 0, 16, range);
				return new Value<double>(Types.Number, Round(value, digits, MidpointRounding.AwayFromZero));
			});
			type.DeclareStatic("log", [Types.Number, Types.Number], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Log(arguments[0].As<double>().Content, arguments[1].As<double>().Content));
			});
			type.DeclareStatic("pow", [Types.Number, Types.Number], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Pow(arguments[0].As<double>().Content, arguments[1].As<double>().Content));
			});
			type.DeclareStatic("atan2", [Types.Number, Types.Number], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Atan2(arguments[0].As<double>().Content, arguments[1].As<double>().Content));
			});
			type.DeclareStatic("min", [Types.Number, Types.Number], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Min(arguments[0].As<double>().Content, arguments[1].As<double>().Content));
			});
			type.DeclareStatic("max", [Types.Number, Types.Number], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Max(arguments[0].As<double>().Content, arguments[1].As<double>().Content));
			});
			type.DeclareStatic("clamp", [Types.Number, Types.Number, Types.Number], Types.Number, static (arguments, scope, range) =>
			{
				double value = arguments[0].As<double>().Content;
				double min = arguments[1].As<double>().Content;
				double max = arguments[2].As<double>().Content;
				return new Value<double>(Types.Number, Min(Max(value, min), max));
			});
			type.DeclareStatic("min", [$"{Types.Array}<{Types.Number}>"], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, ReadNumbers(arguments[0], range).Min());
			});
			type.DeclareStatic("max", [$"{Types.Array}<{Types.Number}>"], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, ReadNumbers(arguments[0], range).Max());
			});
			type.DeclareStatic("mean", [$"{Types.Array}<{Types.Number}>"], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, ReadNumbers(arguments[0], range).Average());
			});
			type.DeclareStatic("sum", [$"{Types.Array}<{Types.Number}>"], Types.Number, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].As<Value[]>().Content;
				return new Value<double>(Types.Number, elements.Sum(element => element.As<double>().Content));
			});
		});
		module.DeclareClass("Random", [], Types.Any, static (type, _) =>
		{
			type.DeclareStatic("boolean", [], Types.Boolean, static (arguments, scope, range) =>
			{
				return CreateBoolean(Random.Shared.NextDouble() < 0.5);
			});
			type.DeclareStatic("boolean", [Types.Number], Types.Boolean, static (arguments, scope, range) =>
			{
				double factor = arguments[0].As<double>().Content;
				if (!(factor >= 0 && factor <= 1)) throw new OutOfRangeIssue($"Factor {factor.ToString(CultureInfo.InvariantCulture)}", 0, 1, range);
				return CreateBoolean(Random.Shared.NextDouble() < factor);
			});
			type.DeclareStatic("number", [], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Random.Shared.NextDouble());
			});
			type.DeclareStatic("number", [Types.Number], Types.Number, static (arguments, scope, range) =>
			{
				double max = arguments[0].As<double>().Content;
				return new Value<double>(Types.Number, CreateNumber(0, max));
			});
			type.DeclareStatic("number", [Types.Number, Types.Number], Types.Number, static (arguments, scope, range) =>
			{
				double min = arguments[0].As<double>().Content;
				double max = arguments[1].As<double>().Content;
				return new Value<double>(Types.Number, CreateNumber(min, max));
			});
			type.DeclareStatic("integer", [Types.Number], Types.Number, static (arguments, scope, range) =>
			{
				double max = arguments[0].As<double>().Content;
				return new Value<double>(Types.Number, Floor(CreateNumber(0, max + 1)));
			});
			type.DeclareStatic("integer", [Types.Number, Types.Number], Types.Number, static (arguments, scope, range) =>
			{
				double min = arguments[0].As<double>().Content;
				double max = arguments[1].As<double>().Content;
				return new Value<double>(Types.Number, Floor(CreateNumber(min, max + 1)));
			});
		});
	}

	private static void DeclareFunction(ClassBuilder type, string name, Func<double, double> function)
	{
		type.DeclareStatic(name, [Types.Number], Types.Number, (arguments, scope, range) =>
		{
			return new Value<double>(Types.Number, function.Invoke(arguments[0].As<double>().Content));
		});
	}

	private static double Sign(double value)
	{
		if (double.IsNaN(value)) return double.NaN;
		return Math.Sign(value);
	}

	private static IEnumerable<double> ReadNumbers(Value array, Range<Position> range)
	{
		Value[] elements = array.As<Value[]>().Content;
		if (elements.Length == 0) throw new OutOfRangeIssue(0, 0, range);
		return elements.Select(element => element.As<double>().Content);
	}

	private static double CreateNumber(double min, double max)
	{
		return Random.Shared.NextDouble() * (max - min) + min;
	}
}
