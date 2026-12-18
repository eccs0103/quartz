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
		module.DeclareClass(Types.Console, [], Types.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareStatic("read", [], Types.String, static (arguments, scope, range) =>
			{
				string? input = Console.ReadLine();
				if (input == null) throw new EndOfInputIssue(range);
				return Value.String(input);
			});
			type.DeclareStatic("read", [new("message", Types.String)], Types.String, static (arguments, scope, range) =>
			{
				Value<string> message = arguments[0].As<string>();
				Console.Write(message.Content);
				string? input = Console.ReadLine();
				if (input == null) throw new EndOfInputIssue(range);
				return Value.String(input);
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
		module.DeclareClass(Types.Random, [], Types.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareOperation("boolean", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<Random>().NextDouble() < 0.5);
			});
			type.DeclareOperation("boolean", [new("factor", Types.Number)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				double factor = arguments[0].Unbox<double>();
				if (!(factor >= 0 && factor <= 1)) throw new InvalidArgumentIssue("factor", "must be between 0 and 1", range);
				return Value.Boolean(@this.Unbox<Random>().NextDouble() < factor);
			});
			type.DeclareOperation("number", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(@this.Unbox<Random>().NextDouble());
			});
			type.DeclareOperation("number", [new("maximum", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double maximum = arguments[0].Unbox<double>();
				if (!(maximum >= 0)) throw new InvalidArgumentIssue("maximum", "must not be less than 0", range);
				return Value.Number(@this.Unbox<Random>().NextDouble() * maximum);
			});
			type.DeclareOperation("number", [new("minimum", Types.Number), new("maximum", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return Value.Number(@this.Unbox<Random>().NextDouble() * (maximum - minimum) + minimum);
			});
			type.DeclareOperation("integer", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Floor(@this.Unbox<Random>().NextDouble() * (9007199254740992 - -9007199254740991) + -9007199254740991));
			});
			type.DeclareOperation("integer", [new("maximum", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double maximum = arguments[0].Unbox<double>();
				if (!double.IsInteger(maximum)) throw new InvalidArgumentIssue("maximum", "must be a whole number", range);
				if (!(maximum >= 0)) throw new InvalidArgumentIssue("maximum", "must not be less than 0", range);
				return Value.Number(Floor(@this.Unbox<Random>().NextDouble() * (maximum + 1)));
			});
			type.DeclareOperation("integer", [new("minimum", Types.Number), new("maximum", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				if (!double.IsInteger(minimum)) throw new InvalidArgumentIssue("minimum", "must be a whole number", range);
				if (!double.IsInteger(maximum)) throw new InvalidArgumentIssue("maximum", "must be a whole number", range);
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return Value.Number(Floor(@this.Unbox<Random>().NextDouble() * (maximum + 1 - minimum) + minimum));
			});
			type.DeclareOperation("character", [new("minimum", Types.Character), new("maximum", Types.Character)], Types.Character, static (@this, arguments, scope, range) =>
			{
				char minimum = arguments[0].Unbox<char>();
				char maximum = arguments[1].Unbox<char>();
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return Value.Character(Floor(@this.Unbox<Random>().NextDouble() * (maximum + 1 - minimum) + minimum), range);
			});
			type.DeclareOperation("range", [new("minimum", Types.Number), new("maximum", Types.Number)], Mangler.Generics(Types.Sequence, [Types.Number]), static (@this, arguments, scope, range) =>
			{
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				Value[] elements = [.. Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count).TakeWhile(number => number < maximum).Select(number => Value.Number(number))];
				@this.Unbox<Random>().Shuffle(elements);
				return Value.Sequence(Types.Number, new Sequence(elements));
			});
			type.DeclareOperation("item", [new("values", Mangler.Generics(Types.ImmutableArray, [Types.Boolean]))], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].RunOperation("length", [], scope, range).Unbox<double>();
				if (length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				Value index = Value.Number(@this.Unbox<Random>().Next(length));
				return arguments[0].RunOperation(Operators.Indexer, [index], scope, range);
			});
			type.DeclareOperation("item", [new("values", Mangler.Generics(Types.ImmutableArray, [Types.Number]))], Types.Number, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].RunOperation("length", [], scope, range).Unbox<double>();
				if (length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				Value index = Value.Number(@this.Unbox<Random>().Next(length));
				return arguments[0].RunOperation(Operators.Indexer, [index], scope, range);
			});
			type.DeclareOperation("item", [new("values", Mangler.Generics(Types.ImmutableArray, [Types.Character]))], Types.Character, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].RunOperation("length", [], scope, range).Unbox<double>();
				if (length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				Value index = Value.Number(@this.Unbox<Random>().Next(length));
				return arguments[0].RunOperation(Operators.Indexer, [index], scope, range);
			});
			type.DeclareOperation("item", [new("values", Mangler.Generics(Types.ImmutableArray, [Types.String]))], Types.String, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].RunOperation("length", [], scope, range).Unbox<double>();
				if (length == 0) throw new InvalidArgumentIssue("values", "must not be empty", range);
				Value index = Value.Number(@this.Unbox<Random>().Next(length));
				return arguments[0].RunOperation(Operators.Indexer, [index], scope, range);
			});
			type.DeclareOperation("shuffle", [new("values", Mangler.Generics(Types.Array, [Types.Boolean]))], Types.Null, static (@this, arguments, scope, range) =>
			{
				@this.Unbox<Random>().Shuffle(arguments[0].Unbox<Value[]>());
				return Value.Null;
			});
			type.DeclareOperation("shuffle", [new("values", Mangler.Generics(Types.Array, [Types.Number]))], Types.Null, static (@this, arguments, scope, range) =>
			{
				@this.Unbox<Random>().Shuffle(arguments[0].Unbox<Value[]>());
				return Value.Null;
			});
			type.DeclareOperation("shuffle", [new("values", Mangler.Generics(Types.Array, [Types.Character]))], Types.Null, static (@this, arguments, scope, range) =>
			{
				@this.Unbox<Random>().Shuffle(arguments[0].Unbox<Value[]>());
				return Value.Null;
			});
			type.DeclareOperation("shuffle", [new("values", Mangler.Generics(Types.Array, [Types.String]))], Types.Null, static (@this, arguments, scope, range) =>
			{
				@this.Unbox<Random>().Shuffle(arguments[0].Unbox<Value[]>());
				return Value.Null;
			});
			type.DeclareStatic("shared", [], Types.Random, static (arguments, scope, range) =>
			{
				return Value.Random(Random.Shared);
			});
		});
	}
}
