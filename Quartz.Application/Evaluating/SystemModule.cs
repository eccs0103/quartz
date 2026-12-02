using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;
using static System.Math;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

internal static class SystemModule
{
	public static void Declare(ModuleBuilder module)
	{
		module.DeclareClass("Console", [], Types.Any, static (type, _) =>
		{
			type.DeclareStatic("read", [], Types.String, static (arguments, scope, range) =>
			{
				string? input = Console.ReadLine();
				ArgumentNullException.ThrowIfNull(input);
				return new Value<string>(Types.String, input);
			});
			type.DeclareStatic("read", [new("message", Types.String)], Types.String, static (arguments, scope, range) =>
			{
				Value<string> message = arguments[0].As<string>();
				Console.Write(message.Content);
				string? input = Console.ReadLine();
				ArgumentNullException.ThrowIfNull(input);
				return new Value<string>(Types.String, input);
			});
			type.DeclareStatic("write", [], Types.Null, static (arguments, scope, range) =>
			{
				Console.WriteLine();
				return Value.Null;
			});
			type.DeclareStatic("write", [new("value", Types.Any)], Types.Null, static (arguments, scope, range) =>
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
			type.DeclareStatic("round", [new("value", Types.Number), new("digits", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double value = arguments[0].As<double>().Content;
				int digits = (int) arguments[1].As<double>().Content;
				if (digits < 0 || digits > 15) throw new OutOfRangeIssue($"Digits {digits}", 0, 16, range);
				return new Value<double>(Types.Number, Round(value, digits, MidpointRounding.AwayFromZero));
			});
			DeclareFunction(type, "truncate", Truncate);
			DeclareFunction(type, "sqrt", Sqrt);
			DeclareFunction(type, "cbrt", Cbrt);
			type.DeclareStatic("pow", [new("base", Types.Number), new("exponent", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Pow(arguments[0].As<double>().Content, arguments[1].As<double>().Content));
			});
			DeclareFunction(type, "exp", Exp);
			DeclareFunction(type, "log", Log);
			type.DeclareStatic("log", [new("value", Types.Number), new("base", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Log(arguments[0].As<double>().Content, arguments[1].As<double>().Content));
			});
			DeclareFunction(type, "log2", Log2);
			DeclareFunction(type, "log10", Log10);
			DeclareFunction(type, "sin", Sin);
			DeclareFunction(type, "cos", Cos);
			DeclareFunction(type, "tan", Tan);
			DeclareFunction(type, "asin", Asin);
			DeclareFunction(type, "acos", Acos);
			DeclareFunction(type, "atan", Atan);
			type.DeclareStatic("atan2", [new("y", Types.Number), new("x", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Atan2(arguments[0].As<double>().Content, arguments[1].As<double>().Content));
			});
			DeclareFunction(type, "sinh", Sinh);
			DeclareFunction(type, "cosh", Cosh);
			DeclareFunction(type, "tanh", Tanh);
			DeclareFunction(type, "to_degrees", static (value) => value * 180 / PI);
			DeclareFunction(type, "to_radians", static (value) => value * PI / 180);
			type.DeclareStatic("min", [new("values", $"{Types.Sequence}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, RequireNumbers(arguments[0], range).Min());
			});
			type.DeclareStatic("min", [new("values", $"{Types.Array}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, RequireNumbers(arguments[0], range).Min());
			});
			type.DeclareStatic("min", [new("first", Types.Number), new("second", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Min(arguments[0].As<double>().Content, arguments[1].As<double>().Content));
			});
			type.DeclareStatic("min", [new("first", Types.Character), new("second", Types.Character)], Types.Character, static (arguments, scope, range) =>
			{
				return new Value<char>(Types.Character, (char) Min(arguments[0].As<char>().Content, arguments[1].As<char>().Content));
			});
			type.DeclareStatic("max", [new("values", $"{Types.Sequence}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, RequireNumbers(arguments[0], range).Max());
			});
			type.DeclareStatic("max", [new("values", $"{Types.Array}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, RequireNumbers(arguments[0], range).Max());
			});
			type.DeclareStatic("max", [new("first", Types.Number), new("second", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Max(arguments[0].As<double>().Content, arguments[1].As<double>().Content));
			});
			type.DeclareStatic("max", [new("first", Types.Character), new("second", Types.Character)], Types.Character, static (arguments, scope, range) =>
			{
				return new Value<char>(Types.Character, (char) Max(arguments[0].As<char>().Content, arguments[1].As<char>().Content));
			});
			type.DeclareStatic("clamp", [new("value", Types.Number), new("min", Types.Number), new("max", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double value = arguments[0].As<double>().Content;
				double min = arguments[1].As<double>().Content;
				double max = arguments[2].As<double>().Content;
				return new Value<double>(Types.Number, Min(Max(value, min), max));
			});
			type.DeclareStatic("clamp", [new("value", Types.Character), new("min", Types.Character), new("max", Types.Character)], Types.Character, static (arguments, scope, range) =>
			{
				char value = arguments[0].As<char>().Content;
				char min = arguments[1].As<char>().Content;
				char max = arguments[2].As<char>().Content;
				return new Value<char>(Types.Character, (char) Min(Max(value, min), max));
			});
			type.DeclareStatic("sum", [new("values", $"{Types.Sequence}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, ReadNumbers(arguments[0]).Sum());
			});
			type.DeclareStatic("sum", [new("values", $"{Types.Array}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, ReadNumbers(arguments[0]).Sum());
			});
			type.DeclareStatic("mean", [new("values", $"{Types.Sequence}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, RequireNumbers(arguments[0], range).Average());
			});
			type.DeclareStatic("mean", [new("values", $"{Types.Array}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, RequireNumbers(arguments[0], range).Average());
			});
		});
		module.DeclareClass("Random", [], Types.Any, static (type, _) =>
		{
			type.DeclareStatic("boolean", [], Types.Boolean, static (arguments, scope, range) =>
			{
				return Value.Boolean(Random.Shared.NextDouble() < 0.5);
			});
			type.DeclareStatic("boolean", [new("factor", Types.Number)], Types.Boolean, static (arguments, scope, range) =>
			{
				double factor = arguments[0].As<double>().Content;
				if (!(factor >= 0 && factor <= 1)) throw new InvalidArgumentIssue("factor", "must be between 0 and 1", range);
				return Value.Boolean(Random.Shared.NextDouble() < factor);
			});
			type.DeclareStatic("number", [], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Random.Shared.NextDouble());
			});
			type.DeclareStatic("number", [new("max", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double max = arguments[0].As<double>().Content;
				return new Value<double>(Types.Number, CreateNumber(0, max));
			});
			type.DeclareStatic("number", [new("min", Types.Number), new("max", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double min = arguments[0].As<double>().Content;
				double max = arguments[1].As<double>().Content;
				return new Value<double>(Types.Number, CreateNumber(min, max));
			});
			type.DeclareStatic("integer", [], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Floor(CreateNumber(-9007199254740991, 9007199254740992)));
			});
			type.DeclareStatic("integer", [new("max", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double max = arguments[0].As<double>().Content;
				return new Value<double>(Types.Number, Floor(CreateNumber(0, max + 1)));
			});
			type.DeclareStatic("integer", [new("min", Types.Number), new("max", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double min = arguments[0].As<double>().Content;
				double max = arguments[1].As<double>().Content;
				return new Value<double>(Types.Number, Floor(CreateNumber(min, max + 1)));
			});
			type.DeclareStatic("character", [new("min", Types.Character), new("max", Types.Character)], Types.Character, static (arguments, scope, range) =>
			{
				char min = arguments[0].As<char>().Content;
				char max = arguments[1].As<char>().Content;
				return Value.Character(Floor(CreateNumber(min, max + 1)), range);
			});
			type.DeclareStatic("range", [new("min", Types.Number), new("max", Types.Number)], $"{Types.Array}<{Types.Number}>", static (arguments, scope, range) =>
			{
				double min = arguments[0].As<double>().Content;
				double max = arguments[1].As<double>().Content;
				Value[] elements = [.. GlobalModule.Count(min, max, 1, range).Select(number => new Value<double>(Types.Number, number))];
				Random.Shared.Shuffle(elements);
				return new Value<Value[]>($"{Types.Array}<{Types.Number}>", elements);
			});
			type.DeclareStatic("item", [new("text", Types.String)], Types.Character, static (arguments, scope, range) =>
			{
				Value[] elements = RequireElements(arguments[0], range);
				return elements[Random.Shared.Next(elements.Length)];
			});
			foreach (string element in (string[]) [Types.Boolean, Types.Number, Types.Character, Types.String])
			{
				type.DeclareStatic("item", [new("values", $"{Types.Array}<{element}>")], element, static (arguments, scope, range) =>
				{
					Value[] elements = RequireElements(arguments[0], range);
					return elements[Random.Shared.Next(elements.Length)];
				});
			}
			foreach (string element in (string[]) [Types.Boolean, Types.Number, Types.Character, Types.String])
			{
				type.DeclareStatic("shuffle", [new("values", $"{Types.Array}<{element}>")], Types.Null, static (arguments, scope, range) =>
				{
					Random.Shared.Shuffle(arguments[0].As<Value[]>().Content);
					return Value.Null;
				});
			}
		});
	}

	private static void DeclareFunction(ClassBuilder type, string name, Func<double, double> function)
	{
		type.DeclareStatic(name, [new("value", Types.Number)], Types.Number, (arguments, scope, range) =>
		{
			return new Value<double>(Types.Number, function.Invoke(arguments[0].As<double>().Content));
		});
	}

	private static double Sign(double value)
	{
		if (double.IsNaN(value)) return double.NaN;
		return Math.Sign(value);
	}

	private static double[] ReadNumbers(Value collection)
	{
		if (collection.Content is Value[] elements) return [.. elements.Select(element => element.As<double>().Content)];
		IEnumerator<Value> enumerator = collection.As<IEnumerator<Value>>().Content;
		List<double> numbers = [];
		while (enumerator.MoveNext()) numbers.Add(enumerator.Current.As<double>().Content);
		return [.. numbers];
	}

	private static double[] RequireNumbers(Value collection, Range<Position> range)
	{
		double[] numbers = ReadNumbers(collection);
		if (numbers.Length == 0) throw new OutOfRangeIssue(0, 0, range);
		return numbers;
	}

	private static Value[] RequireElements(Value array, Range<Position> range)
	{
		Value[] elements = array.Elements();
		if (elements.Length == 0) throw new OutOfRangeIssue(0, 0, range);
		return elements;
	}

	private static double CreateNumber(double min, double max)
	{
		return Random.Shared.NextDouble() * (max - min) + min;
	}
}
