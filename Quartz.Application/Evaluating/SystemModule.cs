using Quartz.Domain;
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
		module.DeclareClass(Types.Console, [], [new("value", new Tag(Types.Console))], Tags.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareStatic("read", [], Tags.String, static (arguments, scope, range) =>
			{
				string? input = Console.ReadLine();
				if (input == null) throw new EndOfInputIssue(range);
				return Value.String(input);
			});
			type.DeclareStatic("read", [new("message", Tags.String)], Tags.String, static (arguments, scope, range) =>
			{
				Value<string> message = arguments[0].As<string>();
				Console.Write(message.Content);
				string? input = Console.ReadLine();
				if (input == null) throw new EndOfInputIssue(range);
				return Value.String(input);
			});
			type.DeclareStatic("write", [], Tags.Null, static (arguments, scope, range) =>
			{
				Console.WriteLine();
				return Value.Null;
			});
			type.DeclareStatic("write", [new("value", Tags.Any)], Tags.Null, static (arguments, scope, range) =>
			{
				Value value = arguments[0];
				Value text = value.RunOperation("to_string", [], scope, range).As<string>();
				Console.WriteLine(text.Content);
				return Value.Null;
			});
		});
		module.DeclareClass(Types.Random, [], [new("value", Tags.Random)], Tags.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareOperation("boolean", [], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<Random>().NextDouble() < 0.5);
			});
			type.DeclareOperation("boolean", [new("factor", Tags.Number)], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				double factor = arguments[0].Unbox<double>();
				if (!(factor >= 0 && factor <= 1)) throw new InvalidArgumentIssue("factor", "must be between 0 and 1", range);
				return Value.Boolean(@this.Unbox<Random>().NextDouble() < factor);
			});
			type.DeclareOperation("number", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(@this.Unbox<Random>().NextDouble());
			});
			type.DeclareOperation("number", [new("maximum", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				double maximum = arguments[0].Unbox<double>();
				if (!(maximum >= 0)) throw new InvalidArgumentIssue("maximum", "must not be less than 0", range);
				return Value.Number(@this.Unbox<Random>().NextDouble() * maximum);
			});
			type.DeclareOperation("number", [new("minimum", Tags.Number), new("maximum", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return Value.Number(@this.Unbox<Random>().NextDouble() * (maximum - minimum) + minimum);
			});
			type.DeclareOperation("integer", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				double limit = 9007199254740991;
				return Value.Number(Floor(@this.Unbox<Random>().NextDouble() * (limit + 1 + limit) - limit));
			});
			type.DeclareOperation("integer", [new("maximum", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				double maximum = arguments[0].Unbox<double>();
				if (!double.IsInteger(maximum)) throw new InvalidArgumentIssue("maximum", "must be a whole number", range);
				if (!(maximum >= 0)) throw new InvalidArgumentIssue("maximum", "must not be less than 0", range);
				return Value.Number(Floor(@this.Unbox<Random>().NextDouble() * (maximum + 1)));
			});
			type.DeclareOperation("integer", [new("minimum", Tags.Number), new("maximum", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				if (!double.IsInteger(minimum)) throw new InvalidArgumentIssue("minimum", "must be a whole number", range);
				if (!double.IsInteger(maximum)) throw new InvalidArgumentIssue("maximum", "must be a whole number", range);
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return Value.Number(Floor(@this.Unbox<Random>().NextDouble() * (maximum + 1 - minimum) + minimum));
			});
			type.DeclareOperation("character", [new("minimum", Tags.Character), new("maximum", Tags.Character)], Tags.Character, static (@this, arguments, scope, range) =>
			{
				char minimum = arguments[0].Unbox<char>();
				char maximum = arguments[1].Unbox<char>();
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return Value.Character(Floor(@this.Unbox<Random>().NextDouble() * (maximum + 1 - minimum) + minimum), range);
			});
			type.DeclareOperation("range", [new("minimum", Tags.Number), new("maximum", Tags.Number)], new Tag(Types.Sequence, [Tags.Number]), static (@this, arguments, scope, range) =>
			{
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				Value[] elements = [.. Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count).TakeWhile(number => number < maximum).Select(number => Value.Number(number))];
				@this.Unbox<Random>().Shuffle(elements);
				return Value.Sequence(new Tag(Types.Number), new Sequence(elements));
			});
			type.DeclareOperation("item", [new("values", new Tag(Types.Array, [Tags.Boolean]))], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].RunOperation("length", [], scope, range).Unbox<double>();
				if (length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				Value index = Value.Number(@this.Unbox<Random>().Next(length));
				return arguments[0].RunOperation(Operators.Indexer, [index], scope, range);
			});
			type.DeclareOperation("item", [new("values", new Tag(Types.Array, [Tags.Number]))], Tags.Number, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].RunOperation("length", [], scope, range).Unbox<double>();
				if (length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				Value index = Value.Number(@this.Unbox<Random>().Next(length));
				return arguments[0].RunOperation(Operators.Indexer, [index], scope, range);
			});
			type.DeclareOperation("item", [new("values", new Tag(Types.Array, [Tags.Character]))], Tags.Character, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].RunOperation("length", [], scope, range).Unbox<double>();
				if (length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				Value index = Value.Number(@this.Unbox<Random>().Next(length));
				return arguments[0].RunOperation(Operators.Indexer, [index], scope, range);
			});
			type.DeclareOperation("item", [new("values", new Tag(Types.Array, [Tags.String]))], Tags.String, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].RunOperation("length", [], scope, range).Unbox<double>();
				if (length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				Value index = Value.Number(@this.Unbox<Random>().Next(length));
				return arguments[0].RunOperation(Operators.Indexer, [index], scope, range);
			});
			type.DeclareOperation("shuffle", [new("values", new Tag(Types.MutableArray, [Tags.Boolean]))], Tags.Null, static (@this, arguments, scope, range) =>
			{
				@this.Unbox<Random>().Shuffle(arguments[0].Unbox<Value[]>());
				return Value.Null;
			});
			type.DeclareOperation("shuffle", [new("values", new Tag(Types.MutableArray, [Tags.Number]))], Tags.Null, static (@this, arguments, scope, range) =>
			{
				@this.Unbox<Random>().Shuffle(arguments[0].Unbox<Value[]>());
				return Value.Null;
			});
			type.DeclareOperation("shuffle", [new("values", new Tag(Types.MutableArray, [Tags.Character]))], Tags.Null, static (@this, arguments, scope, range) =>
			{
				@this.Unbox<Random>().Shuffle(arguments[0].Unbox<Value[]>());
				return Value.Null;
			});
			type.DeclareOperation("shuffle", [new("values", new Tag(Types.MutableArray, [Tags.String]))], Tags.Null, static (@this, arguments, scope, range) =>
			{
				@this.Unbox<Random>().Shuffle(arguments[0].Unbox<Value[]>());
				return Value.Null;
			});
			type.DeclareStatic("shared", [], Tags.Random, static (arguments, scope, range) =>
			{
				return Value.Random(Random.Shared);
			});
		});
	}
}
