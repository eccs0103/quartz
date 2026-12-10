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
				if (input == null) throw new EndOfInputIssue(range);
				return new Value<string>(Types.String, input);
			});
			type.DeclareStatic("read", [new("message", Types.String)], Types.String, static (arguments, scope, range) =>
			{
				Value<string> message = arguments[0].As<string>();
				Console.Write(message.Content);
				string? input = Console.ReadLine();
				if (input == null) throw new EndOfInputIssue(range);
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
			type.DeclareStatic("absolute", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Abs(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("sign", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double value = arguments[0].As<double>().Content;
				if (double.IsNaN(value)) return new Value<double>(Types.Number, double.NaN);
				return new Value<double>(Types.Number, Sign(value));
			});
			type.DeclareStatic("floor", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Floor(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("ceiling", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Ceiling(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("round", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double value = arguments[0].As<double>().Content;
				return new Value<double>(Types.Number, Round(value, MidpointRounding.AwayFromZero));
			});
			type.DeclareStatic("round", [new("value", Types.Number), new("digits", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double value = arguments[0].As<double>().Content;
				double digits = arguments[1].As<double>().Content;
				if (!double.IsInteger(digits) || digits < 0 || digits > 15) throw new OutOfRangeIssue($"Digits {Value.Format(digits, "R")}", 0, 16, range);
				return new Value<double>(Types.Number, Round(value, (int) digits, MidpointRounding.AwayFromZero));
			});
			type.DeclareStatic("truncate", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Truncate(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("snap", [new("value", Types.Number), new("step", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double value = arguments[0].As<double>().Content;
				double step = arguments[1].As<double>().Content;
				return new Value<double>(Types.Number, Round(value / step, MidpointRounding.AwayFromZero) * step);
			});
			type.DeclareStatic("square_root", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Sqrt(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("cube_root", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Cbrt(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("power", [new("base", Types.Number), new("exponent", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Pow(arguments[0].As<double>().Content, arguments[1].As<double>().Content));
			});
			type.DeclareStatic("exponential", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Exp(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("logarithm", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Log(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("logarithm", [new("value", Types.Number), new("base", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Log(arguments[0].As<double>().Content, arguments[1].As<double>().Content));
			});
			type.DeclareStatic("sine", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Sin(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("cosine", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Cos(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("tangent", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Tan(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("arcsine", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Asin(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("arccosine", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Acos(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("arctangent", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Atan(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("arctangent", [new("vertical", Types.Number), new("horizontal", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Atan2(arguments[0].As<double>().Content, arguments[1].As<double>().Content));
			});
			type.DeclareStatic("hyperbolic_sine", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Sinh(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("hyperbolic_cosine", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Cosh(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("hyperbolic_tangent", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Tanh(arguments[0].As<double>().Content));
			});
			type.DeclareStatic("to_degrees", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double value = arguments[0].As<double>().Content;
				return new Value<double>(Types.Number, value * 180 / PI);
			});
			type.DeclareStatic("to_radians", [new("value", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double value = arguments[0].As<double>().Content;
				return new Value<double>(Types.Number, value * PI / 180);
			});
			type.DeclareStatic("minimum", [new("values", $"{Types.Sequence}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].As<Sequence>().Content.ReadRest();
				if (elements.Length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				return new Value<double>(Types.Number, elements.Min(element => element.As<double>().Content));
			});
			type.DeclareStatic("minimum", [new("values", $"{Types.Array}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				if (elements.Length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				return new Value<double>(Types.Number, elements.Min(element => element.As<double>().Content));
			});
			type.DeclareStatic("minimum", [new("first", Types.Number), new("second", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Min(arguments[0].As<double>().Content, arguments[1].As<double>().Content));
			});
			type.DeclareStatic("minimum", [new("first", Types.Character), new("second", Types.Character)], Types.Character, static (arguments, scope, range) =>
			{
				return new Value<char>(Types.Character, (char) Min(arguments[0].As<char>().Content, arguments[1].As<char>().Content));
			});
			type.DeclareStatic("maximum", [new("values", $"{Types.Sequence}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].As<Sequence>().Content.ReadRest();
				if (elements.Length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				return new Value<double>(Types.Number, elements.Max(element => element.As<double>().Content));
			});
			type.DeclareStatic("maximum", [new("values", $"{Types.Array}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				if (elements.Length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				return new Value<double>(Types.Number, elements.Max(element => element.As<double>().Content));
			});
			type.DeclareStatic("maximum", [new("first", Types.Number), new("second", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Max(arguments[0].As<double>().Content, arguments[1].As<double>().Content));
			});
			type.DeclareStatic("maximum", [new("first", Types.Character), new("second", Types.Character)], Types.Character, static (arguments, scope, range) =>
			{
				return new Value<char>(Types.Character, (char) Max(arguments[0].As<char>().Content, arguments[1].As<char>().Content));
			});
			type.DeclareStatic("clamp", [new("value", Types.Number), new("minimum", Types.Number), new("maximum", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double value = arguments[0].As<double>().Content;
				double minimum = arguments[1].As<double>().Content;
				double maximum = arguments[2].As<double>().Content;
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return new Value<double>(Types.Number, Min(Max(value, minimum), maximum));
			});
			type.DeclareStatic("clamp", [new("value", Types.Character), new("minimum", Types.Character), new("maximum", Types.Character)], Types.Character, static (arguments, scope, range) =>
			{
				char value = arguments[0].As<char>().Content;
				char minimum = arguments[1].As<char>().Content;
				char maximum = arguments[2].As<char>().Content;
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return new Value<char>(Types.Character, (char) Min(Max(value, minimum), maximum));
			});
			type.DeclareStatic("wrap", [new("value", Types.Number), new("length", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double value = arguments[0].As<double>().Content;
				double length = arguments[1].As<double>().Content;
				return new Value<double>(Types.Number, (value % length + length) % length);
			});
			type.DeclareStatic("wrap", [new("value", Types.Number), new("start", Types.Number), new("length", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double value = arguments[0].As<double>().Content;
				double start = arguments[1].As<double>().Content;
				double length = arguments[2].As<double>().Content;
				return new Value<double>(Types.Number, ((value - start) % length + length) % length + start);
			});
			type.DeclareStatic("interpolate", [new("start", Types.Number), new("end", Types.Number), new("amount", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double start = arguments[0].As<double>().Content;
				double end = arguments[1].As<double>().Content;
				double amount = arguments[2].As<double>().Content;
				return new Value<double>(Types.Number, double.Lerp(start, end, amount));
			});
			type.DeclareStatic("ratio", [new("value", Types.Number), new("minimum", Types.Number), new("maximum", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double value = arguments[0].As<double>().Content;
				double minimum = arguments[1].As<double>().Content;
				double maximum = arguments[2].As<double>().Content;
				return new Value<double>(Types.Number, (value - minimum) / (maximum - minimum));
			});
			type.DeclareStatic("rescale", [new("value", Types.Number), new("from_minimum", Types.Number), new("from_maximum", Types.Number), new("to_minimum", Types.Number), new("to_maximum", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double value = arguments[0].As<double>().Content;
				double minimum = arguments[1].As<double>().Content;
				double maximum = arguments[2].As<double>().Content;
				double ratio = (value - minimum) / (maximum - minimum);
				return new Value<double>(Types.Number, double.Lerp(arguments[3].As<double>().Content, arguments[4].As<double>().Content, ratio));
			});
			type.DeclareStatic("sum", [new("values", $"{Types.Sequence}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].As<Sequence>().Content.ReadRest();
				return new Value<double>(Types.Number, elements.Sum(element => element.As<double>().Content));
			});
			type.DeclareStatic("sum", [new("values", $"{Types.Array}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				return new Value<double>(Types.Number, elements.Sum(element => element.As<double>().Content));
			});
			type.DeclareStatic("mean", [new("values", $"{Types.Sequence}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].As<Sequence>().Content.ReadRest();
				if (elements.Length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				return new Value<double>(Types.Number, elements.Average(element => element.As<double>().Content));
			});
			type.DeclareStatic("mean", [new("values", $"{Types.Array}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				if (elements.Length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				return new Value<double>(Types.Number, elements.Average(element => element.As<double>().Content));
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
			type.DeclareStatic("number", [new("maximum", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double maximum = arguments[0].As<double>().Content;
				if (!(maximum >= 0)) throw new InvalidArgumentIssue("maximum", "must not be less than 0", range);
				return new Value<double>(Types.Number, Random.Shared.NextDouble() * maximum);
			});
			type.DeclareStatic("number", [new("minimum", Types.Number), new("maximum", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double minimum = arguments[0].As<double>().Content;
				double maximum = arguments[1].As<double>().Content;
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return new Value<double>(Types.Number, Random.Shared.NextDouble() * (maximum - minimum) + minimum);
			});
			type.DeclareStatic("integer", [], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Floor(Random.Shared.NextDouble() * (9007199254740992 - -9007199254740991) + -9007199254740991));
			});
			type.DeclareStatic("integer", [new("maximum", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double maximum = arguments[0].As<double>().Content;
				if (!double.IsInteger(maximum)) throw new InvalidArgumentIssue("maximum", "must be a whole number", range);
				if (!(maximum >= 0)) throw new InvalidArgumentIssue("maximum", "must not be less than 0", range);
				return new Value<double>(Types.Number, Floor(Random.Shared.NextDouble() * (maximum + 1)));
			});
			type.DeclareStatic("integer", [new("minimum", Types.Number), new("maximum", Types.Number)], Types.Number, static (arguments, scope, range) =>
			{
				double minimum = arguments[0].As<double>().Content;
				double maximum = arguments[1].As<double>().Content;
				if (!double.IsInteger(minimum)) throw new InvalidArgumentIssue("minimum", "must be a whole number", range);
				if (!double.IsInteger(maximum)) throw new InvalidArgumentIssue("maximum", "must be a whole number", range);
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return new Value<double>(Types.Number, Floor(Random.Shared.NextDouble() * (maximum + 1 - minimum) + minimum));
			});
			type.DeclareStatic("character", [new("minimum", Types.Character), new("maximum", Types.Character)], Types.Character, static (arguments, scope, range) =>
			{
				char minimum = arguments[0].As<char>().Content;
				char maximum = arguments[1].As<char>().Content;
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return Value.Character(Floor(Random.Shared.NextDouble() * (maximum + 1 - minimum) + minimum), range);
			});
			type.DeclareStatic("range", [new("minimum", Types.Number), new("maximum", Types.Number)], $"{Types.Sequence}<{Types.Number}>", static (arguments, scope, range) =>
			{
				double minimum = arguments[0].As<double>().Content;
				double maximum = arguments[1].As<double>().Content;
				Value[] elements = [.. Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count).TakeWhile(number => number < maximum).Select(number => new Value<double>(Types.Number, number))];
				Random.Shared.Shuffle(elements);
				return new Value<Sequence>($"{Types.Sequence}<{Types.Number}>", new Sequence(elements));
			});
			type.DeclareStatic("item", [new("text", Types.String)], Types.Character, static (arguments, scope, range) =>
			{
				string text = arguments[0].As<string>().Content;
				if (text.Length == 0) throw new InvalidArgumentIssue("text", "must not be empty", range);
				return new Value<char>(Types.Character, text[Random.Shared.Next(text.Length)]);
			});
			type.DeclareStatic("item", [new("values", $"{Types.Array}<{Types.Boolean}>")], Types.Boolean, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				if (elements.Length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				return elements[Random.Shared.Next(elements.Length)];
			});
			type.DeclareStatic("item", [new("values", $"{Types.Array}<{Types.Number}>")], Types.Number, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				if (elements.Length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				return elements[Random.Shared.Next(elements.Length)];
			});
			type.DeclareStatic("item", [new("values", $"{Types.Array}<{Types.Character}>")], Types.Character, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				if (elements.Length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				return elements[Random.Shared.Next(elements.Length)];
			});
			type.DeclareStatic("item", [new("values", $"{Types.Array}<{Types.String}>")], Types.String, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				if (elements.Length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				return elements[Random.Shared.Next(elements.Length)];
			});
			type.DeclareStatic("shuffle", [new("values", $"{Types.Array}<{Types.Boolean}>")], Types.Null, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				Random.Shared.Shuffle(elements);
				for (int index = 0; index < elements.Length; index++) arguments[0].RunOperation(Operators.Indexer, [new Value<double>(Types.Number, index), elements[index]], scope, range);
				return Value.Null;
			});
			type.DeclareStatic("shuffle", [new("values", $"{Types.Array}<{Types.Number}>")], Types.Null, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				Random.Shared.Shuffle(elements);
				for (int index = 0; index < elements.Length; index++) arguments[0].RunOperation(Operators.Indexer, [new Value<double>(Types.Number, index), elements[index]], scope, range);
				return Value.Null;
			});
			type.DeclareStatic("shuffle", [new("values", $"{Types.Array}<{Types.Character}>")], Types.Null, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				Random.Shared.Shuffle(elements);
				for (int index = 0; index < elements.Length; index++) arguments[0].RunOperation(Operators.Indexer, [new Value<double>(Types.Number, index), elements[index]], scope, range);
				return Value.Null;
			});
			type.DeclareStatic("shuffle", [new("values", $"{Types.Array}<{Types.String}>")], Types.Null, static (arguments, scope, range) =>
			{
				Value[] elements = arguments[0].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				Random.Shared.Shuffle(elements);
				for (int index = 0; index < elements.Length; index++) arguments[0].RunOperation(Operators.Indexer, [new Value<double>(Types.Number, index), elements[index]], scope, range);
				return Value.Null;
			});
		});
	}
}
