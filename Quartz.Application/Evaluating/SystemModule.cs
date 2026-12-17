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
		module.DeclareClass(Types.Console, [], Types.Any, static (type, _) =>
		{
			type.Seal();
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
		module.DeclareClass(Types.Random, [], Types.Any, static (type, _) =>
		{
			type.Seal();
			type.DeclareOperation("boolean", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.As<Random>().Content.NextDouble() < 0.5);
			});
			type.DeclareOperation("boolean", [new("factor", Types.Number)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				double factor = arguments[0].As<double>().Content;
				if (!(factor >= 0 && factor <= 1)) throw new InvalidArgumentIssue("factor", "must be between 0 and 1", range);
				return Value.Boolean(@this.As<Random>().Content.NextDouble() < factor);
			});
			type.DeclareOperation("number", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, @this.As<Random>().Content.NextDouble());
			});
			type.DeclareOperation("number", [new("maximum", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double maximum = arguments[0].As<double>().Content;
				if (!(maximum >= 0)) throw new InvalidArgumentIssue("maximum", "must not be less than 0", range);
				return new Value<double>(Types.Number, @this.As<Random>().Content.NextDouble() * maximum);
			});
			type.DeclareOperation("number", [new("minimum", Types.Number), new("maximum", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double minimum = arguments[0].As<double>().Content;
				double maximum = arguments[1].As<double>().Content;
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return new Value<double>(Types.Number, @this.As<Random>().Content.NextDouble() * (maximum - minimum) + minimum);
			});
			type.DeclareOperation("integer", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, Floor(@this.As<Random>().Content.NextDouble() * (9007199254740992 - -9007199254740991) + -9007199254740991));
			});
			type.DeclareOperation("integer", [new("maximum", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double maximum = arguments[0].As<double>().Content;
				if (!double.IsInteger(maximum)) throw new InvalidArgumentIssue("maximum", "must be a whole number", range);
				if (!(maximum >= 0)) throw new InvalidArgumentIssue("maximum", "must not be less than 0", range);
				return new Value<double>(Types.Number, Floor(@this.As<Random>().Content.NextDouble() * (maximum + 1)));
			});
			type.DeclareOperation("integer", [new("minimum", Types.Number), new("maximum", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double minimum = arguments[0].As<double>().Content;
				double maximum = arguments[1].As<double>().Content;
				if (!double.IsInteger(minimum)) throw new InvalidArgumentIssue("minimum", "must be a whole number", range);
				if (!double.IsInteger(maximum)) throw new InvalidArgumentIssue("maximum", "must be a whole number", range);
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return new Value<double>(Types.Number, Floor(@this.As<Random>().Content.NextDouble() * (maximum + 1 - minimum) + minimum));
			});
			type.DeclareOperation("character", [new("minimum", Types.Character), new("maximum", Types.Character)], Types.Character, static (@this, arguments, scope, range) =>
			{
				char minimum = arguments[0].As<char>().Content;
				char maximum = arguments[1].As<char>().Content;
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return Value.Character(Floor(@this.As<Random>().Content.NextDouble() * (maximum + 1 - minimum) + minimum), range);
			});
			type.DeclareOperation("range", [new("minimum", Types.Number), new("maximum", Types.Number)], $"{Types.Sequence}<{Types.Number}>", static (@this, arguments, scope, range) =>
			{
				double minimum = arguments[0].As<double>().Content;
				double maximum = arguments[1].As<double>().Content;
				Value[] elements = [.. Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count).TakeWhile(number => number < maximum).Select(number => new Value<double>(Types.Number, number))];
				@this.As<Random>().Content.Shuffle(elements);
				return new Value<Sequence>($"{Types.Sequence}<{Types.Number}>", new Sequence(elements));
			});
			type.DeclareOperation("item", [new("values", $"{Types.ImmutableArray}<{Types.Boolean}>")], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].RunOperation("length", [], scope, range).As<double>().Content;
				if (length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				Value index = new Value<double>(Types.Number, @this.As<Random>().Content.Next(length));
				return arguments[0].RunOperation(Operators.Indexer, [index], scope, range);
			});
			type.DeclareOperation("item", [new("values", $"{Types.ImmutableArray}<{Types.Number}>")], Types.Number, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].RunOperation("length", [], scope, range).As<double>().Content;
				if (length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				Value index = new Value<double>(Types.Number, @this.As<Random>().Content.Next(length));
				return arguments[0].RunOperation(Operators.Indexer, [index], scope, range);
			});
			type.DeclareOperation("item", [new("values", $"{Types.ImmutableArray}<{Types.Character}>")], Types.Character, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].RunOperation("length", [], scope, range).As<double>().Content;
				if (length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				Value index = new Value<double>(Types.Number, @this.As<Random>().Content.Next(length));
				return arguments[0].RunOperation(Operators.Indexer, [index], scope, range);
			});
			type.DeclareOperation("item", [new("values", $"{Types.ImmutableArray}<{Types.String}>")], Types.String, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].RunOperation("length", [], scope, range).As<double>().Content;
				if (length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				Value index = new Value<double>(Types.Number, @this.As<Random>().Content.Next(length));
				return arguments[0].RunOperation(Operators.Indexer, [index], scope, range);
			});
			type.DeclareOperation("shuffle", [new("values", $"{Types.Array}<{Types.Boolean}>")], Types.Null, static (@this, arguments, scope, range) =>
			{
				@this.As<Random>().Content.Shuffle(arguments[0].As<Value[]>().Content);
				return Value.Null;
			});
			type.DeclareOperation("shuffle", [new("values", $"{Types.Array}<{Types.Number}>")], Types.Null, static (@this, arguments, scope, range) =>
			{
				@this.As<Random>().Content.Shuffle(arguments[0].As<Value[]>().Content);
				return Value.Null;
			});
			type.DeclareOperation("shuffle", [new("values", $"{Types.Array}<{Types.Character}>")], Types.Null, static (@this, arguments, scope, range) =>
			{
				@this.As<Random>().Content.Shuffle(arguments[0].As<Value[]>().Content);
				return Value.Null;
			});
			type.DeclareOperation("shuffle", [new("values", $"{Types.Array}<{Types.String}>")], Types.Null, static (@this, arguments, scope, range) =>
			{
				@this.As<Random>().Content.Shuffle(arguments[0].As<Value[]>().Content);
				return Value.Null;
			});
			type.DeclareStatic("shared", [], Types.Random, static (arguments, scope, range) =>
			{
				return new Value<Random>(Types.Random, Random.Shared);
			});
		});
	}
}
