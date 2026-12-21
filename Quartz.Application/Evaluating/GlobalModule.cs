using System.Globalization;
using System.Text;
using Quartz.Domain;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;
using static System.Math;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

internal static class GlobalModule
{
	public static void Declare(ModuleBuilder module)
	{
		module.DeclareClass(Types.Any, [], [], null, typeof(Value), static (type, _) =>
		{
			type.DeclareOperation(Notation.Operator(Operators.Equal), [new("other", Tags.Any)], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				Value other = arguments[0];
				Value isEqual = @this.RunOperation("is_equal", [other], scope, range);
				return isEqual;
			});
			type.DeclareOperation("is_equal", [new("other", Tags.Any)], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				Value other = arguments[0];
				object left = @this.Content;
				object right = other.Content;
				bool result = left.Equals(right);
				return Value.Boolean(result);
			});
			type.DeclareOperation("to_string", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				return Value.String($"[instance {@this.Tag}]");
			});
		});
		module.DeclareClass(Types.Null, [], [new("value", Tags.Null)], Tags.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareOperation("to_string", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(Keywords.Null);
			});
		});
		module.DeclareClass(Types.Nullable, ["C"], [new("value", new Tag(Types.Nullable, [new Tag("C")]))], Tags.Any, typeof(Value), static (type, generics) =>
		{
			type.DeclareOperation("to_string", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("to_string", [], scope, range);
			});
			type.DeclareOperation("get_value", [], generics[0].Tag, static (@this, arguments, scope, range) =>
			{
				return @this.Unwrap();
			});
		});
		module.DeclareClass(Types.Boolean, [], [new("value", Tags.Boolean)], Tags.Any, typeof(bool), static (type, _) =>
		{
			type.DeclareNative<bool, bool>(Notation.Operator(Operators.Not), [], Tags.Boolean, static @this => !@this);
			type.DeclareNative<bool, bool, bool>(Notation.Operator(Keywords.And), [new("other", Tags.Boolean)], Tags.Boolean, static (@this, other) => @this && other);
			type.DeclareNative<bool, bool, bool>(Notation.Operator(Keywords.Or), [new("other", Tags.Boolean)], Tags.Boolean, static (@this, other) => @this || other);
			type.DeclareOperation("to_string", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				if (@this.Unbox<bool>()) return Value.String(Keywords.True);
				return Value.String(Keywords.False);
			});
		});
		module.DeclareClass(Types.Number, [], [new("value", Tags.Number)], Tags.Any, typeof(double), static (type, _) =>
		{
			type.DeclareNative<double, double>(Notation.Operator(Operators.Plus), [], Tags.Number, static @this => +@this);
			type.DeclareNative<double, double, double>(Notation.Operator(Operators.Plus), [new("other", Tags.Number)], Tags.Number, static (@this, other) => @this + other);
			type.DeclareNative<double, double>(Notation.Operator(Operators.Minus), [], Tags.Number, static @this => -@this);
			type.DeclareNative<double, double, double>(Notation.Operator(Operators.Minus), [new("other", Tags.Number)], Tags.Number, static (@this, other) => @this - other);
			type.DeclareNative<double, double, double>(Notation.Operator(Operators.Multiply), [new("other", Tags.Number)], Tags.Number, static (@this, other) => @this * other);
			type.DeclareNative<double, double, double>(Notation.Operator(Operators.Divide), [new("other", Tags.Number)], Tags.Number, static (@this, other) => @this / other);
			type.DeclareNative<double, double, double>(Notation.Operator(Operators.Modulo), [new("other", Tags.Number)], Tags.Number, static (@this, other) => @this % other);
			type.DeclareNative<double, double, bool>(Notation.Operator(Operators.Less), [new("other", Tags.Number)], Tags.Boolean, static (@this, other) => @this < other);
			type.DeclareNative<double, double, bool>(Notation.Operator(Operators.Greater), [new("other", Tags.Number)], Tags.Boolean, static (@this, other) => @this > other);
			type.DeclareOperation("to_string", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				string result = Value.Format(@this.Unbox<double>(), "R");
				return Value.String(result);
			});
			type.DeclareOperation("to_string", [new("digits", Tags.Number)], Tags.String, static (@this, arguments, scope, range) =>
			{
				double digits = arguments[0].Unbox<double>();
				if (!double.IsInteger(digits) || digits < 0 || digits > 100) throw new OutOfRangeIssue($"Digits {Value.Format(digits, "R")}", 0, 101, range);
				double value = @this.Unbox<double>();
				if (digits <= 15) value = Round(value, (int) digits, MidpointRounding.AwayFromZero);
				string result = Value.Format(value, $"F{digits}");
				return Value.String(result);
			});
			type.DeclareOperation("is_integer", [], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(double.IsInteger(@this.Unbox<double>()));
			});
			type.DeclareOperation("is_finite", [], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(double.IsFinite(@this.Unbox<double>()));
			});
			type.DeclareOperation("to_character", [], Tags.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character(@this.Unbox<double>(), range);
			});
			type.DeclareOperation("absolute", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Abs(@this.Unbox<double>()));
			});
			type.DeclareOperation("sign", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				if (double.IsNaN(value)) return Value.Number(double.NaN);
				return Value.Number(Sign(value));
			});
			type.DeclareOperation("floor", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Floor(@this.Unbox<double>()));
			});
			type.DeclareOperation("ceiling", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Ceiling(@this.Unbox<double>()));
			});
			type.DeclareOperation("round", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Round(@this.Unbox<double>(), MidpointRounding.AwayFromZero));
			});
			type.DeclareOperation("round", [new("digits", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double digits = arguments[0].Unbox<double>();
				if (!double.IsInteger(digits) || digits < 0 || digits > 15) throw new OutOfRangeIssue($"Digits {Value.Format(digits, "R")}", 0, 16, range);
				return Value.Number(Round(value, (int) digits, MidpointRounding.AwayFromZero));
			});
			type.DeclareOperation("truncate", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Truncate(@this.Unbox<double>()));
			});
			type.DeclareOperation("snap", [new("step", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double step = arguments[0].Unbox<double>();
				return Value.Number(Round(value / step, MidpointRounding.AwayFromZero) * step);
			});
			type.DeclareOperation("square_root", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Sqrt(@this.Unbox<double>()));
			});
			type.DeclareOperation("cube_root", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Cbrt(@this.Unbox<double>()));
			});
			type.DeclareOperation("power", [new("exponent", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Pow(@this.Unbox<double>(), arguments[0].Unbox<double>()));
			});
			type.DeclareOperation("exponential", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Exp(@this.Unbox<double>()));
			});
			type.DeclareOperation("logarithm", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Log(@this.Unbox<double>()));
			});
			type.DeclareOperation("logarithm", [new("base", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Log(@this.Unbox<double>(), arguments[0].Unbox<double>()));
			});
			type.DeclareOperation("sine", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Sin(@this.Unbox<double>()));
			});
			type.DeclareOperation("cosine", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Cos(@this.Unbox<double>()));
			});
			type.DeclareOperation("tangent", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Tan(@this.Unbox<double>()));
			});
			type.DeclareOperation("arcsine", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Asin(@this.Unbox<double>()));
			});
			type.DeclareOperation("arccosine", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Acos(@this.Unbox<double>()));
			});
			type.DeclareOperation("arctangent", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Atan(@this.Unbox<double>()));
			});
			type.DeclareOperation("arctangent", [new("horizontal", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Atan2(@this.Unbox<double>(), arguments[0].Unbox<double>()));
			});
			type.DeclareOperation("hyperbolic_sine", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Sinh(@this.Unbox<double>()));
			});
			type.DeclareOperation("hyperbolic_cosine", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Cosh(@this.Unbox<double>()));
			});
			type.DeclareOperation("hyperbolic_tangent", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Tanh(@this.Unbox<double>()));
			});
			type.DeclareOperation("to_degrees", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(double.RadiansToDegrees(@this.Unbox<double>()));
			});
			type.DeclareOperation("to_radians", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(double.DegreesToRadians(@this.Unbox<double>()));
			});
			type.DeclareOperation("minimum", [new("other", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Min(@this.Unbox<double>(), arguments[0].Unbox<double>()));
			});
			type.DeclareOperation("maximum", [new("other", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Max(@this.Unbox<double>(), arguments[0].Unbox<double>()));
			});
			type.DeclareOperation("clamp", [new("minimum", Tags.Number), new("maximum", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return Value.Number(Min(Max(value, minimum), maximum));
			});
			type.DeclareOperation("wrap", [new("length", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double length = arguments[0].Unbox<double>();
				return Value.Number((value % length + length) % length);
			});
			type.DeclareOperation("wrap", [new("start", Tags.Number), new("length", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double start = arguments[0].Unbox<double>();
				double length = arguments[1].Unbox<double>();
				return Value.Number(((value - start) % length + length) % length + start);
			});
			type.DeclareOperation("interpolate", [new("end", Tags.Number), new("amount", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(double.Lerp(@this.Unbox<double>(), arguments[0].Unbox<double>(), arguments[1].Unbox<double>()));
			});
			type.DeclareOperation("ratio", [new("minimum", Tags.Number), new("maximum", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				return Value.Number((value - minimum) / (maximum - minimum));
			});
			type.DeclareOperation("rescale", [new("from_minimum", Tags.Number), new("from_maximum", Tags.Number), new("to_minimum", Tags.Number), new("to_maximum", Tags.Number)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				double ratio = (value - minimum) / (maximum - minimum);
				return Value.Number(double.Lerp(arguments[2].Unbox<double>(), arguments[3].Unbox<double>(), ratio));
			});
			type.DeclareStatic("pi", [], Tags.Number, static (arguments, scope, range) =>
			{
				return Value.Number(PI);
			});
			type.DeclareStatic("e", [], Tags.Number, static (arguments, scope, range) =>
			{
				return Value.Number(E);
			});
			type.DeclareStatic("tau", [], Tags.Number, static (arguments, scope, range) =>
			{
				return Value.Number(Tau);
			});
			type.DeclareStatic("maximum_value", [], Tags.Number, static (arguments, scope, range) =>
			{
				return Value.Number(double.MaxValue);
			});
			type.DeclareStatic("minimum_value", [], Tags.Number, static (arguments, scope, range) =>
			{
				return Value.Number(double.MinValue);
			});
			type.DeclareStatic("epsilon", [], Tags.Number, static (arguments, scope, range) =>
			{
				return Value.Number(double.BitIncrement(1) - 1);
			});
		});
		module.DeclareClass(Types.Character, [], [new("value", Tags.Character)], Tags.Any, typeof(char), static (type, _) =>
		{
			type.DeclareOperation(Notation.Operator(Operators.Plus), [new("offset", Tags.Number)], Tags.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character(@this.Unbox<char>() + arguments[0].Unbox<double>(), range);
			});
			type.DeclareOperation(Notation.Operator(Operators.Plus), [new("other", Tags.Character)], Tags.String, static (@this, arguments, scope, range) =>
			{
				string result = string.Concat(@this.Unbox<char>(), arguments[0].Unbox<char>());
				return Value.String(result);
			});
			type.DeclareOperation(Notation.Operator(Operators.Plus), [new("other", Tags.String)], Tags.String, static (@this, arguments, scope, range) =>
			{
				Value<string> other = arguments[0].As<string>();
				string result = @this.Unbox<char>().ToString() + other.Content;
				return Value.String(result);
			});
			type.DeclareOperation(Notation.Operator(Operators.Minus), [new("offset", Tags.Number)], Tags.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character(@this.Unbox<char>() - arguments[0].Unbox<double>(), range);
			});
			type.DeclareOperation(Notation.Operator(Operators.Minus), [new("other", Tags.Character)], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(@this.Unbox<char>() - arguments[0].Unbox<char>());
			});
			type.DeclareOperation(Notation.Operator(Operators.Less), [new("other", Tags.Character)], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				char other = arguments[0].Unbox<char>();
				return Value.Boolean(@this.Unbox<char>() < other);
			});
			type.DeclareOperation(Notation.Operator(Operators.Greater), [new("other", Tags.Character)], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				char other = arguments[0].Unbox<char>();
				return Value.Boolean(@this.Unbox<char>() > other);
			});
			type.DeclareOperation("to_string", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<char>().ToString());
			});
			type.DeclareOperation("to_number", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number((double) @this.Unbox<char>());
			});
			type.DeclareOperation("is_digit", [], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsDigit(@this.Unbox<char>()));
			});
			type.DeclareOperation("is_letter", [], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsLetter(@this.Unbox<char>()));
			});
			type.DeclareOperation("is_letter_or_digit", [], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsLetterOrDigit(@this.Unbox<char>()));
			});
			type.DeclareOperation("is_whitespace", [], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsWhiteSpace(@this.Unbox<char>()));
			});
			type.DeclareOperation("is_upper", [], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsUpper(@this.Unbox<char>()));
			});
			type.DeclareOperation("is_lower", [], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsLower(@this.Unbox<char>()));
			});
			type.DeclareOperation("to_upper", [], Tags.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character(char.ToUpperInvariant(@this.Unbox<char>()));
			});
			type.DeclareOperation("to_lower", [], Tags.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character(char.ToLowerInvariant(@this.Unbox<char>()));
			});
			type.DeclareOperation("repeat", [new("count", Tags.Number)], Tags.String, static (@this, arguments, scope, range) =>
			{
				double count = arguments[0].Unbox<double>();
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				return Value.String(new string(@this.Unbox<char>(), (int) count));
			});
			type.DeclareOperation("minimum", [new("other", Tags.Character)], Tags.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character((char) Min(@this.Unbox<char>(), arguments[0].Unbox<char>()));
			});
			type.DeclareOperation("maximum", [new("other", Tags.Character)], Tags.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character((char) Max(@this.Unbox<char>(), arguments[0].Unbox<char>()));
			});
			type.DeclareOperation("clamp", [new("minimum", Tags.Character), new("maximum", Tags.Character)], Tags.Character, static (@this, arguments, scope, range) =>
			{
				char value = @this.Unbox<char>();
				char minimum = arguments[0].Unbox<char>();
				char maximum = arguments[1].Unbox<char>();
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return Value.Character((char) Min(Max(value, minimum), maximum));
			});
		});
		module.DeclareClass(Types.String, [], [new("value", Tags.String)], new Tag(Types.Array, [Tags.Character]), typeof(string), static (type, _) =>
		{
			type.DeclareOperation(Notation.Operator(Operators.Spread), [], new Tag(Types.Sequence, [Tags.Character]), static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				Sequence sequence = new(text.Select(character => Value.Character(character)));
				return Value.Sequence(new Tag(Types.Character), sequence);
			});
			type.DeclareOperation(Operators.Indexer, [new("index", Tags.Number)], Tags.Character, static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				double index = arguments[0].Unbox<double>();
				if (!double.IsInteger(index) || index < 0 || index >= text.Length) throw new OutOfRangeIssue(index, text.Length, range);
				return Value.Character(text[(int) index]);
			});
			type.DeclareOperation(Notation.Operator(Operators.Plus), [new("other", Tags.Character)], Tags.String, static (@this, arguments, scope, range) =>
			{
				Value<char> other = arguments[0].As<char>();
				string result = @this.Unbox<string>() + other.Content;
				return Value.String(result);
			});
			type.DeclareOperation(Notation.Operator(Operators.Plus), [new("other", Tags.String)], Tags.String, static (@this, arguments, scope, range) =>
			{
				Value<string> other = arguments[0].As<string>();
				string result = @this.Unbox<string>() + other.Content;
				return Value.String(result);
			});
			type.DeclareOperation(Notation.Operator(Operators.Less), [new("other", Tags.String)], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(string.CompareOrdinal(@this.Unbox<string>(), arguments[0].Unbox<string>()) < 0);
			});
			type.DeclareOperation(Notation.Operator(Operators.Greater), [new("other", Tags.String)], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(string.CompareOrdinal(@this.Unbox<string>(), arguments[0].Unbox<string>()) > 0);
			});
			type.DeclareOperation("to_string", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				return @this;
			});
			type.DeclareOperation("length", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				return Value.Number(text.Length);
			});
			type.DeclareOperation("is_empty", [], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<string>().Length == 0);
			});
			type.DeclareOperation("is_whitespace", [], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(string.IsNullOrWhiteSpace(@this.Unbox<string>()));
			});
			type.DeclareOperation("to_upper", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().ToUpperInvariant());
			});
			type.DeclareOperation("to_lower", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().ToLowerInvariant());
			});
			type.DeclareOperation("trim", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().Trim());
			});
			type.DeclareOperation("trim", [new("value", Tags.Character)], Tags.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().Trim(arguments[0].Unbox<char>()));
			});
			type.DeclareOperation("trim_start", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().TrimStart());
			});
			type.DeclareOperation("trim_start", [new("value", Tags.Character)], Tags.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().TrimStart(arguments[0].Unbox<char>()));
			});
			type.DeclareOperation("trim_end", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().TrimEnd());
			});
			type.DeclareOperation("trim_end", [new("value", Tags.Character)], Tags.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().TrimEnd(arguments[0].Unbox<char>()));
			});
			type.DeclareOperation("contains", [new("value", Tags.String)], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<string>().Contains(arguments[0].Unbox<string>(), StringComparison.Ordinal));
			});
			type.DeclareOperation("starts_with", [new("value", Tags.Character)], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<string>().StartsWith(arguments[0].Unbox<char>()));
			});
			type.DeclareOperation("starts_with", [new("value", Tags.String)], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<string>().StartsWith(arguments[0].Unbox<string>(), StringComparison.Ordinal));
			});
			type.DeclareOperation("ends_with", [new("value", Tags.Character)], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<string>().EndsWith(arguments[0].Unbox<char>()));
			});
			type.DeclareOperation("ends_with", [new("value", Tags.String)], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<string>().EndsWith(arguments[0].Unbox<string>(), StringComparison.Ordinal));
			});
			type.DeclareOperation("index_of", [new("value", Tags.String)], new Tag(Types.Nullable, [Tags.Number]), static (@this, arguments, scope, range) =>
			{
				int found = @this.Unbox<string>().IndexOf(arguments[0].Unbox<string>(), StringComparison.Ordinal);
				if (found < 0) return Value.Null;
				return Value.Number(found);
			});
			type.DeclareOperation("index_of", [new("value", Tags.String), new("start", Tags.Number)], new Tag(Types.Nullable, [Tags.Number]), static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				double start = arguments[1].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > text.Length) throw new OutOfRangeIssue(start, text.Length + 1, range);
				int found = text.IndexOf(arguments[0].Unbox<string>(), (int) start, StringComparison.Ordinal);
				if (found < 0) return Value.Null;
				return Value.Number(found);
			});
			type.DeclareOperation("last_index_of", [new("value", Tags.String)], new Tag(Types.Nullable, [Tags.Number]), static (@this, arguments, scope, range) =>
			{
				int found = @this.Unbox<string>().LastIndexOf(arguments[0].Unbox<string>(), StringComparison.Ordinal);
				if (found < 0) return Value.Null;
				return Value.Number(found);
			});
			type.DeclareOperation("last_index_of", [new("value", Tags.String), new("start", Tags.Number)], new Tag(Types.Nullable, [Tags.Number]), static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				string value = arguments[0].Unbox<string>();
				double start = arguments[1].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > text.Length) throw new OutOfRangeIssue(start, text.Length + 1, range);
				string head = text.Substring(0, Min((int) start + value.Length, text.Length));
				int found = head.LastIndexOf(value, StringComparison.Ordinal);
				if (found < 0) return Value.Null;
				return Value.Number(found);
			});
			type.DeclareOperation("slice", [new("start", Tags.Number)], Tags.String, static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				double start = arguments[0].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > text.Length) throw new OutOfRangeIssue($"Index {Value.Format(start, "R")}", 0, text.Length + 1, range);
				return Value.String(text.Substring((int) start));
			});
			type.DeclareOperation("slice", [new("start", Tags.Number), new("end", Tags.Number)], Tags.String, static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				double start = arguments[0].Unbox<double>();
				double end = arguments[1].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > text.Length) throw new OutOfRangeIssue($"Index {Value.Format(start, "R")}", 0, text.Length + 1, range);
				if (!double.IsInteger(end) || end < start || end > text.Length) throw new OutOfRangeIssue($"Index {Value.Format(end, "R")}", (int) start, text.Length + 1, range);
				return Value.String(text.Substring((int) start, (int) (end - start)));
			});
			type.DeclareOperation("replace", [new("pattern", Tags.Character), new("replacement", Tags.Character)], Tags.String, static (@this, arguments, scope, range) =>
			{
				string result = @this.Unbox<string>().Replace(arguments[0].Unbox<char>(), arguments[1].Unbox<char>());
				return Value.String(result);
			});
			type.DeclareOperation("replace", [new("pattern", Tags.String), new("replacement", Tags.String)], Tags.String, static (@this, arguments, scope, range) =>
			{
				string pattern = arguments[0].Unbox<string>();
				string replacement = arguments[1].Unbox<string>();
				if (pattern.Length == 0) throw new InvalidArgumentIssue("pattern", "must not be empty", range);
				return Value.String(@this.Unbox<string>().Replace(pattern, replacement, StringComparison.Ordinal));
			});
			type.DeclareOperation("repeat", [new("count", Tags.Number)], Tags.String, static (@this, arguments, scope, range) =>
			{
				double count = arguments[0].Unbox<double>();
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				return Value.String(new StringBuilder().Insert(0, @this.Unbox<string>(), (int) count).ToString());
			});
			type.DeclareOperation("pad_start", [new("length", Tags.Number)], Tags.String, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("pad_start", [arguments[0], Value.Character(' ')], scope, range);
			});
			type.DeclareOperation("pad_start", [new("length", Tags.Number), new("padding", Tags.Character)], Tags.String, static (@this, arguments, scope, range) =>
			{
				double length = arguments[0].Unbox<double>();
				if (!double.IsInteger(length) || length < 0 || length >= int.MaxValue) throw new OutOfRangeIssue($"Length {Value.Format(length, "R")}", 0, int.MaxValue, range);
				return Value.String(@this.Unbox<string>().PadLeft((int) length, arguments[1].Unbox<char>()));
			});
			type.DeclareOperation("pad_end", [new("length", Tags.Number)], Tags.String, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("pad_end", [arguments[0], Value.Character(' ')], scope, range);
			});
			type.DeclareOperation("pad_end", [new("length", Tags.Number), new("padding", Tags.Character)], Tags.String, static (@this, arguments, scope, range) =>
			{
				double length = arguments[0].Unbox<double>();
				if (!double.IsInteger(length) || length < 0 || length >= int.MaxValue) throw new OutOfRangeIssue($"Length {Value.Format(length, "R")}", 0, int.MaxValue, range);
				return Value.String(@this.Unbox<string>().PadRight((int) length, arguments[1].Unbox<char>()));
			});
			type.DeclareOperation("split", [new("separator", Tags.Character)], new Tag(Types.Array, [Tags.String]), static (@this, arguments, scope, range) =>
			{
				string[] parts = @this.Unbox<string>().Split(arguments[0].Unbox<char>());
				return Value.Array(new Tag(Types.String), [.. parts.Select(part => Value.String(part))]);
			});
			type.DeclareOperation("split", [new("separator", Tags.String)], new Tag(Types.Array, [Tags.String]), static (@this, arguments, scope, range) =>
			{
				string[] parts = @this.Unbox<string>().Split(arguments[0].Unbox<string>());
				return Value.Array(new Tag(Types.String), [.. parts.Select(part => Value.String(part))]);
			});
			type.DeclareOperation("split", [new("separator", Tags.Character), new("count", Tags.Number)], new Tag(Types.Array, [Tags.String]), static (@this, arguments, scope, range) =>
			{
				double count = arguments[1].Unbox<double>();
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				string[] parts = @this.Unbox<string>().Split(arguments[0].Unbox<char>(), (int) count);
				return Value.Array(new Tag(Types.String), [.. parts.Select(part => Value.String(part))]);
			});
			type.DeclareOperation("split", [new("separator", Tags.String), new("count", Tags.Number)], new Tag(Types.Array, [Tags.String]), static (@this, arguments, scope, range) =>
			{
				double count = arguments[1].Unbox<double>();
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				string[] parts = @this.Unbox<string>().Split(arguments[0].Unbox<string>(), (int) count);
				return Value.Array(new Tag(Types.String), [.. parts.Select(part => Value.String(part))]);
			});
			type.DeclareOperation("to_number", [], Tags.Number, static (@this, arguments, scope, range) =>
			{
				if (!double.TryParse(@this.Unbox<string>(), NumberStyles.Float, CultureInfo.InvariantCulture, out double result)) throw new InvalidCastIssue(Types.String, Types.Number, range);
				return Value.Number(result);
			});
			type.DeclareStatic("empty", [], Tags.String, static (arguments, scope, range) =>
			{
				return Value.String(string.Empty);
			});
			type.DeclareStatic("new_line", [], Tags.String, static (arguments, scope, range) =>
			{
				return Value.String("\n");
			});
			type.DeclareStatic("join", [new("separator", Tags.Character), new("values", new Tag(Types.Array, [Tags.Boolean]))], Tags.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<char>().ToString();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Tags.String), new("values", new Tag(Types.Array, [Tags.Boolean]))], Tags.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<string>();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Tags.Character), new("values", new Tag(Types.Array, [Tags.Number]))], Tags.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<char>().ToString();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Tags.String), new("values", new Tag(Types.Array, [Tags.Number]))], Tags.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<string>();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Tags.Character), new("values", new Tag(Types.Array, [Tags.Character]))], Tags.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<char>().ToString();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Tags.String), new("values", new Tag(Types.Array, [Tags.Character]))], Tags.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<string>();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Tags.Character), new("values", new Tag(Types.Array, [Tags.String]))], Tags.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<char>().ToString();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Tags.String), new("values", new Tag(Types.Array, [Tags.String]))], Tags.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<string>();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
		});
		module.DeclareClass(Types.Sequence, ["C"], [], Tags.Any, typeof(Value), static (type, generics) =>
		{
			type.DeclareOperation("next", [], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<Sequence>().Next());
			});
			type.DeclareOperation("current", [], generics[0].Tag, static (@this, arguments, scope, range) =>
			{
				return @this.Unbox<Sequence>().ReadCurrent(range);
			});
		});
		module.DeclareClass(Types.Array, ["C"], [new("value", new Tag(Types.Array, [new Tag("C")]))], Tags.Any, typeof(Value), static (type, generics) =>
		{
			type.DeclareOperation(Notation.Operator(Operators.Spread), [], new Tag(Types.Sequence, [generics[0].Tag]), (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.Unbox<Value[]>();
				return Value.Sequence(generics[0].Tag, new Sequence(elements));
			});
			type.DeclareNative<Value, double, Range<Position>, Value>(Operators.Indexer, [new("index", Tags.Number)], generics[0].Tag, static (@this, index, range) => @this.ReadElement(index, range));
			type.DeclareOperation("to_string", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				IEnumerable<Value> elements = @this.RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				IEnumerable<string> strings = elements.Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>());
				return Value.String(Notation.Collection(strings));
			});
			type.DeclareNative<Value, double>("length", [], Tags.Number, static @this => @this.Unbox<Value[]>().Length);
			type.DeclareOperation("contains", [new("value", generics[0].Tag)], Tags.Boolean, static (@this, arguments, scope, range) =>
			{
				IEnumerable<Value> elements = @this.RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				return Value.Boolean(elements.Any(element => element.RunOperation(Notation.Operator(Operators.Equal), [arguments[0]], scope, range).Unbox<bool>()));
			});
			type.DeclareOperation("index_of", [new("value", generics[0].Tag)], new Tag(Types.Nullable, [Tags.Number]), static (@this, arguments, scope, range) =>
			{
				IEnumerable<Value> elements = @this.RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				int index = 0;
				foreach (Value element in elements)
				{
					if (element.RunOperation(Notation.Operator(Operators.Equal), [arguments[0]], scope, range).Unbox<bool>()) return Value.Number(index);
					index++;
				}
				return Value.Null;
			});
			type.DeclareOperation("index_of", [new("value", generics[0].Tag), new("start", Tags.Number)], new Tag(Types.Nullable, [Tags.Number]), static (@this, arguments, scope, range) =>
			{
				int length = (int) @this.RunOperation("length", [], scope, range).Unbox<double>();
				double start = arguments[1].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > length) throw new OutOfRangeIssue(start, length + 1, range);
				IEnumerable<Value> elements = @this.RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				int index = (int) start;
				foreach (Value element in elements.Skip(index))
				{
					if (element.RunOperation(Notation.Operator(Operators.Equal), [arguments[0]], scope, range).Unbox<bool>()) return Value.Number(index);
					index++;
				}
				return Value.Null;
			});
			type.DeclareOperation("last_index_of", [new("value", generics[0].Tag)], new Tag(Types.Nullable, [Tags.Number]), static (@this, arguments, scope, range) =>
			{
				int length = (int) @this.RunOperation("length", [], scope, range).Unbox<double>();
				for (int index = length - 1; index >= 0; index--)
				{
					Value element = @this.RunOperation(Operators.Indexer, [Value.Number(index)], scope, range);
					if (element.RunOperation(Notation.Operator(Operators.Equal), [arguments[0]], scope, range).Unbox<bool>()) return Value.Number(index);
				}
				return Value.Null;
			});
			type.DeclareOperation("last_index_of", [new("value", generics[0].Tag), new("start", Tags.Number)], new Tag(Types.Nullable, [Tags.Number]), static (@this, arguments, scope, range) =>
			{
				int length = (int) @this.RunOperation("length", [], scope, range).Unbox<double>();
				double start = arguments[1].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start >= length) throw new OutOfRangeIssue(start, length, range);
				for (int index = (int) start; index >= 0; index--)
				{
					Value element = @this.RunOperation(Operators.Indexer, [Value.Number(index)], scope, range);
					if (element.RunOperation(Notation.Operator(Operators.Equal), [arguments[0]], scope, range).Unbox<bool>()) return Value.Number(index);
				}
				return Value.Null;
			});
			type.DeclareOperation("slice", [new("start", Tags.Number)], new Tag(Types.Array, [generics[0].Tag]), (@this, arguments, scope, range) =>
			{
				int length = (int) @this.RunOperation("length", [], scope, range).Unbox<double>();
				double start = arguments[0].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > length) throw new OutOfRangeIssue($"Index {Value.Format(start, "R")}", 0, length + 1, range);
				IEnumerable<Value> elements = @this.RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				return Value.Array(generics[0].Tag, [.. elements.Skip((int) start)]);
			});
			type.DeclareOperation("slice", [new("start", Tags.Number), new("end", Tags.Number)], new Tag(Types.Array, [generics[0].Tag]), (@this, arguments, scope, range) =>
			{
				int length = (int) @this.RunOperation("length", [], scope, range).Unbox<double>();
				double start = arguments[0].Unbox<double>();
				double end = arguments[1].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > length) throw new OutOfRangeIssue($"Index {Value.Format(start, "R")}", 0, length + 1, range);
				if (!double.IsInteger(end) || end < start || end > length) throw new OutOfRangeIssue($"Index {Value.Format(end, "R")}", (int) start, length + 1, range);
				IEnumerable<Value> elements = @this.RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				return Value.Array(generics[0].Tag, [.. elements.Skip((int) start).Take((int) (end - start))]);
			});
		});
		module.DeclareClass(Types.MutableArray, ["C"], [new("value", new Tag(Types.MutableArray, [new Tag("C")]))], new Tag(Types.Array, [new Tag("C")]), typeof(Value), static (type, generics) =>
		{
			type.DeclareNative<Value, double, Value, Range<Position>, Value>(Operators.Indexer, [new("index", Tags.Number), new("value", generics[0].Tag)], Tags.Null, static (@this, index, value, range) => @this.WriteElement(index, value, range));
			type.DeclareOperation("reverse", [], Tags.Null, static (@this, arguments, scope, range) =>
			{
				Array.Reverse(@this.Unbox<Value[]>());
				return Value.Null;
			});
			type.DeclareOperation("sort", [], Tags.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.Unbox<Value[]>();
				PriorityQueue<Value, Value> queue = new(Comparer<Value>.Create((left, right) =>
				{
					// nan is neither less nor greater than any number, which breaks the sort; C# order puts it first.
					if (left.Content is double number && right.Content is double other) return number.CompareTo(other);
					if (left.RunOperation(Notation.Operator(Operators.Less), [right], scope, range).Unbox<bool>()) return -1;
					if (right.RunOperation(Notation.Operator(Operators.Less), [left], scope, range).Unbox<bool>()) return 1;
					return 0;
				}));
				queue.EnqueueRange(elements.Select(element => (element, element)));
				for (int index = 0; index < elements.Length; index++) elements[index] = queue.Dequeue();
				return Value.Null;
			});
			type.DeclareOperation("fill", [new("value", generics[0].Tag)], Tags.Null, static (@this, arguments, scope, range) =>
			{
				Array.Fill(@this.Unbox<Value[]>(), arguments[0]);
				return Value.Null;
			});
			type.DeclareOperation("fill", [new("value", generics[0].Tag), new("start", Tags.Number)], Tags.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.Unbox<Value[]>();
				return @this.RunOperation("fill", [arguments[0], arguments[1], Value.Number(elements.Length)], scope, range);
			});
			type.DeclareOperation("fill", [new("value", generics[0].Tag), new("start", Tags.Number), new("end", Tags.Number)], Tags.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.Unbox<Value[]>();
				double start = arguments[1].Unbox<double>();
				double end = arguments[2].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > elements.Length) throw new OutOfRangeIssue($"Index {Value.Format(start, "R")}", 0, elements.Length + 1, range);
				if (!double.IsInteger(end) || end < start || end > elements.Length) throw new OutOfRangeIssue($"Index {Value.Format(end, "R")}", (int) start, elements.Length + 1, range);
				Array.Fill(elements, arguments[0], (int) start, (int) (end - start));
				return Value.Null;
			});
			type.DeclareNative<Value, double, double, Range<Position>, Value>("swap", [new("first", Tags.Number), new("second", Tags.Number)], Tags.Null, static (@this, first, second, range) => @this.Swap(first, second, range));
			type.DeclareStatic("filled", [new("length", Tags.Number), new("value", generics[0].Tag)], new Tag(Types.MutableArray, [generics[0].Tag]), (arguments, scope, range) =>
			{
				double length = arguments[0].Unbox<double>();
				if (!double.IsInteger(length) || length < 0 || length >= int.MaxValue) throw new OutOfRangeIssue($"Length {Value.Format(length, "R")}", 0, int.MaxValue, range);
				Value[] result = new Value[(int) length];
				Array.Fill(result, arguments[1]);
				return Value.MutableArray(generics[0].Tag, result);
			});
			type.DeclareStatic("copy", [new("values", new Tag(Types.Array, [generics[0].Tag]))], new Tag(Types.MutableArray, [generics[0].Tag]), (arguments, scope, range) =>
			{
				IEnumerable<Value> elements = arguments[0].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				return Value.MutableArray(generics[0].Tag, [.. elements]);
			});
		});
		module.DeclareClass(Types.Function, [], [new("value", Tags.Function)], Tags.Any, typeof(Value), static (type, _) =>
		{
		});
		module.DeclareClass(Types.Type, [], [new("value", Tags.Type)], Tags.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareOperation("to_string", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				Class value = @this.Unbox<Class>();
				return Value.String(value.Name);
			});
		});
		module.DeclareClass(Types.Template, [], [new("value", Tags.Template)], Tags.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareOperation("to_string", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				Template value = @this.Unbox<Template>();
				return Value.String(value.Name);
			});
		});
		module.DeclareClass(Types.Iterator, [], [new("value", new Tag(Types.Iterator))], Tags.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareStatic("range", [new("maximum", Tags.Number)], new Tag(Types.Sequence, [Tags.Number]), static (arguments, scope, range) =>
			{
				double maximum = arguments[0].Unbox<double>();
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => (double) count).TakeWhile(number => number < maximum).Select(number => Value.Number(number)));
				return Value.Sequence(new Tag(Types.Number), sequence);
			});
			type.DeclareStatic("range", [new("minimum", Tags.Number), new("maximum", Tags.Number)], new Tag(Types.Sequence, [Tags.Number]), static (arguments, scope, range) =>
			{
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count).TakeWhile(number => number < maximum).Select(number => Value.Number(number)));
				return Value.Sequence(new Tag(Types.Number), sequence);
			});
			type.DeclareStatic("range", [new("minimum", Tags.Character), new("maximum", Tags.Character)], new Tag(Types.Sequence, [Tags.Character]), static (arguments, scope, range) =>
			{
				char minimum = arguments[0].Unbox<char>();
				char maximum = arguments[1].Unbox<char>();
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count).TakeWhile(code => code < maximum).Select(code => Value.Character((char) code)));
				return Value.Sequence(new Tag(Types.Character), sequence);
			});
			type.DeclareStatic("range", [new("minimum", Tags.Number), new("maximum", Tags.Number), new("step", Tags.Number)], new Tag(Types.Sequence, [Tags.Number]), static (arguments, scope, range) =>
			{
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				double step = arguments[2].Unbox<double>();
				if (step == 0 || !double.IsFinite(step)) throw new InvalidArgumentIssue("step", "must be a finite number other than 0", range);
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count * step).TakeWhile(number => (step > 0 && number < maximum) || (step < 0 && number > maximum)).Select(number => Value.Number(number)));
				return Value.Sequence(new Tag(Types.Number), sequence);
			});
			type.DeclareStatic("range", [new("minimum", Tags.Character), new("maximum", Tags.Character), new("step", Tags.Number)], new Tag(Types.Sequence, [Tags.Character]), static (arguments, scope, range) =>
			{
				char minimum = arguments[0].Unbox<char>();
				char maximum = arguments[1].Unbox<char>();
				double step = arguments[2].Unbox<double>();
				if (!double.IsInteger(step)) throw new InvalidArgumentIssue("step", "must be a whole number", range);
				if (step == 0 || !double.IsFinite(step)) throw new InvalidArgumentIssue("step", "must be a finite number other than 0", range);
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count * step).TakeWhile(code => (step > 0 && code < maximum) || (step < 0 && code > maximum)).Select(code => Value.Character((char) code)));
				return Value.Sequence(new Tag(Types.Character), sequence);
			});
		});
		module.DeclareClass(Types.Error, [], [new("value", Tags.Error)], Tags.Any, typeof(string), static (type, _) =>
		{
			type.DeclareOperation("message", [], Tags.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>());
			});
			type.DeclareStatic("new", [new("message", Tags.String)], Tags.Error, static (arguments, scope, range) =>
			{
				return Value.Error(arguments[0].Unbox<string>());
			});
		});
	}
}
