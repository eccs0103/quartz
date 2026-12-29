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
			type.DeclareOperation(Notation.Operator(Operators.Equal), [new("other", Tag.Any)], Tag.Boolean, static (@this, arguments, scope, range) =>
			{
				Value other = arguments[0];
				Value isEqual = @this.RunOperation("is_equal", [other], scope, range);
				return isEqual;
			});
			type.DeclareOperation("is_equal", [new("other", Tag.Any)], Tag.Boolean, static (@this, arguments, scope, range) =>
			{
				Value other = arguments[0];
				object left = @this.Unbox<object>();
				object right = other.Unbox<object>();
				bool result = left.Equals(right);
				return Value.Boolean(result);
			});
			type.DeclareNative<Value, string>("to_string", [], Tag.String, static @this => $"[instance {@this.Tag}]");
		});
		module.DeclareClass(Types.Null, [], [new("value", Tag.Null)], Tag.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareNative<Value, string>("to_string", [], Tag.String, static @this => Keywords.Null);
		});
		module.DeclareClass(Types.Nullable, ["C"], [new("value", new Tag(Types.Nullable, [new Tag("C")]))], Tag.Any, typeof(Value), static (type, generics) =>
		{
			type.DeclareOperation("to_string", [], Tag.String, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("to_string", [], scope, range);
			});
			type.DeclareNative<Value, Value>("get_value", [], generics[0].Tag, static @this => @this.Unwrap());
		});
		module.DeclareClass(Types.Boolean, [], [new("value", Tag.Boolean)], Tag.Any, typeof(bool), static (type, _) =>
		{
			type.DeclareNative<bool, bool>(Notation.Operator(Operators.Not), [], Tag.Boolean, static @this => !@this);
			type.DeclareNative<bool, bool, bool>(Notation.Operator(Keywords.And), [new("other", Tag.Boolean)], Tag.Boolean, static (@this, other) => @this && other);
			type.DeclareNative<bool, bool, bool>(Notation.Operator(Keywords.Or), [new("other", Tag.Boolean)], Tag.Boolean, static (@this, other) => @this || other);
			type.DeclareOperation("to_string", [], Tag.String, static (@this, arguments, scope, range) =>
			{
				if (@this.Unbox<bool>()) return Value.String(Keywords.True);
				return Value.String(Keywords.False);
			});
		});
		module.DeclareClass(Types.Number, [], [new("value", Tag.Number)], Tag.Any, typeof(double), static (type, _) =>
		{
			type.DeclareNative<double, double>(Notation.Operator(Operators.Plus), [], Tag.Number, static @this => +@this);
			type.DeclareNative<double, double, double>(Notation.Operator(Operators.Plus), [new("other", Tag.Number)], Tag.Number, static (@this, other) => @this + other);
			type.DeclareNative<double, double>(Notation.Operator(Operators.Minus), [], Tag.Number, static @this => -@this);
			type.DeclareNative<double, double, double>(Notation.Operator(Operators.Minus), [new("other", Tag.Number)], Tag.Number, static (@this, other) => @this - other);
			type.DeclareNative<double, double, double>(Notation.Operator(Operators.Multiply), [new("other", Tag.Number)], Tag.Number, static (@this, other) => @this * other);
			type.DeclareNative<double, double, double>(Notation.Operator(Operators.Divide), [new("other", Tag.Number)], Tag.Number, static (@this, other) => @this / other);
			type.DeclareNative<double, double, double>(Notation.Operator(Operators.Modulo), [new("other", Tag.Number)], Tag.Number, static (@this, other) => @this % other);
			type.DeclareNative<double, double, bool>(Notation.Operator(Operators.Less), [new("other", Tag.Number)], Tag.Boolean, static (@this, other) => @this < other);
			type.DeclareNative<double, double, bool>(Notation.Operator(Operators.Greater), [new("other", Tag.Number)], Tag.Boolean, static (@this, other) => @this > other);
			type.DeclareNative<double, string>("to_string", [], Tag.String, static @this => Value.Format(@this, "R"));
			type.DeclareOperation("to_string", [new("digits", Tag.Number)], Tag.String, static (@this, arguments, scope, range) =>
			{
				double digits = arguments[0].Unbox<double>();
				if (!double.IsInteger(digits) || digits < 0 || digits > 100) throw new OutOfRangeIssue($"Digits {Value.Format(digits, "R")}", 0, 101, range);
				double value = @this.Unbox<double>();
				if (digits <= 15) value = Round(value, (int) digits, MidpointRounding.AwayFromZero);
				string result = Value.Format(value, $"F{digits}");
				return Value.String(result);
			});
			type.DeclareNative<double, bool>("is_integer", [], Tag.Boolean, static @this => double.IsInteger(@this));
			type.DeclareNative<double, bool>("is_finite", [], Tag.Boolean, static @this => double.IsFinite(@this));
			type.DeclareNative<double, Range<Position>, Value>("to_character", [], Tag.Character, static (@this, range) => Value.Character(@this, range));
			type.DeclareNative<double, double>("absolute", [], Tag.Number, static @this => Abs(@this));
			type.DeclareOperation("sign", [], Tag.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				if (double.IsNaN(value)) return Value.Number(double.NaN);
				return Value.Number(Sign(value));
			});
			type.DeclareNative<double, double>("floor", [], Tag.Number, static @this => Floor(@this));
			type.DeclareNative<double, double>("ceiling", [], Tag.Number, static @this => Ceiling(@this));
			type.DeclareNative<double, double>("round", [], Tag.Number, static @this => Round(@this, MidpointRounding.AwayFromZero));
			type.DeclareOperation("round", [new("digits", Tag.Number)], Tag.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double digits = arguments[0].Unbox<double>();
				if (!double.IsInteger(digits) || digits < 0 || digits > 15) throw new OutOfRangeIssue($"Digits {Value.Format(digits, "R")}", 0, 16, range);
				return Value.Number(Round(value, (int) digits, MidpointRounding.AwayFromZero));
			});
			type.DeclareNative<double, double>("truncate", [], Tag.Number, static @this => Truncate(@this));
			type.DeclareOperation("snap", [new("step", Tag.Number)], Tag.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double step = arguments[0].Unbox<double>();
				return Value.Number(Round(value / step, MidpointRounding.AwayFromZero) * step);
			});
			type.DeclareNative<double, double>("square_root", [], Tag.Number, static @this => Sqrt(@this));
			type.DeclareNative<double, double>("cube_root", [], Tag.Number, static @this => Cbrt(@this));
			type.DeclareNative<double, double, double>("power", [new("exponent", Tag.Number)], Tag.Number, static (@this, exponent) => Pow(@this, exponent));
			type.DeclareNative<double, double>("exponential", [], Tag.Number, static @this => Exp(@this));
			type.DeclareNative<double, double>("logarithm", [], Tag.Number, static @this => Log(@this));
			type.DeclareNative<double, double, double>("logarithm", [new("base", Tag.Number)], Tag.Number, static (@this, @base) => Log(@this, @base));
			type.DeclareNative<double, double>("sine", [], Tag.Number, static @this => Sin(@this));
			type.DeclareNative<double, double>("cosine", [], Tag.Number, static @this => Cos(@this));
			type.DeclareNative<double, double>("tangent", [], Tag.Number, static @this => Tan(@this));
			type.DeclareNative<double, double>("arcsine", [], Tag.Number, static @this => Asin(@this));
			type.DeclareNative<double, double>("arccosine", [], Tag.Number, static @this => Acos(@this));
			type.DeclareNative<double, double>("arctangent", [], Tag.Number, static @this => Atan(@this));
			type.DeclareNative<double, double, double>("arctangent", [new("horizontal", Tag.Number)], Tag.Number, static (@this, horizontal) => Atan2(@this, horizontal));
			type.DeclareNative<double, double>("hyperbolic_sine", [], Tag.Number, static @this => Sinh(@this));
			type.DeclareNative<double, double>("hyperbolic_cosine", [], Tag.Number, static @this => Cosh(@this));
			type.DeclareNative<double, double>("hyperbolic_tangent", [], Tag.Number, static @this => Tanh(@this));
			type.DeclareNative<double, double>("to_degrees", [], Tag.Number, static @this => double.RadiansToDegrees(@this));
			type.DeclareNative<double, double>("to_radians", [], Tag.Number, static @this => double.DegreesToRadians(@this));
			type.DeclareNative<double, double, double>("minimum", [new("other", Tag.Number)], Tag.Number, static (@this, other) => Min(@this, other));
			type.DeclareNative<double, double, double>("maximum", [new("other", Tag.Number)], Tag.Number, static (@this, other) => Max(@this, other));
			type.DeclareOperation("clamp", [new("minimum", Tag.Number), new("maximum", Tag.Number)], Tag.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return Value.Number(Min(Max(value, minimum), maximum));
			});
			type.DeclareOperation("wrap", [new("length", Tag.Number)], Tag.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double length = arguments[0].Unbox<double>();
				return Value.Number((value % length + length) % length);
			});
			type.DeclareOperation("wrap", [new("start", Tag.Number), new("length", Tag.Number)], Tag.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double start = arguments[0].Unbox<double>();
				double length = arguments[1].Unbox<double>();
				return Value.Number(((value - start) % length + length) % length + start);
			});
			type.DeclareNative<double, double, double, double>("interpolate", [new("end", Tag.Number), new("amount", Tag.Number)], Tag.Number, static (@this, end, amount) => double.Lerp(@this, end, amount));
			type.DeclareOperation("ratio", [new("minimum", Tag.Number), new("maximum", Tag.Number)], Tag.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				return Value.Number((value - minimum) / (maximum - minimum));
			});
			type.DeclareOperation("rescale", [new("from_minimum", Tag.Number), new("from_maximum", Tag.Number), new("to_minimum", Tag.Number), new("to_maximum", Tag.Number)], Tag.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				double ratio = (value - minimum) / (maximum - minimum);
				return Value.Number(double.Lerp(arguments[2].Unbox<double>(), arguments[3].Unbox<double>(), ratio));
			});
			type.DeclareStatic("pi", [], Tag.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(PI);
			});
			type.DeclareStatic("e", [], Tag.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(E);
			});
			type.DeclareStatic("tau", [], Tag.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Tau);
			});
			type.DeclareStatic("maximum_value", [], Tag.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(double.MaxValue);
			});
			type.DeclareStatic("minimum_value", [], Tag.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(double.MinValue);
			});
			type.DeclareStatic("epsilon", [], Tag.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(double.BitIncrement(1) - 1);
			});
		});
		module.DeclareClass(Types.Character, [], [new("value", Tag.Character)], Tag.Any, typeof(char), static (type, _) =>
		{
			type.DeclareNative<char, double, Range<Position>, Value>(Notation.Operator(Operators.Plus), [new("offset", Tag.Number)], Tag.Character, static (@this, offset, range) => Value.Character(@this + offset, range));
			type.DeclareNative<char, char, string>(Notation.Operator(Operators.Plus), [new("other", Tag.Character)], Tag.String, static (@this, other) => string.Concat(@this.ToString(), other.ToString()));
			type.DeclareNative<char, string, string>(Notation.Operator(Operators.Plus), [new("other", Tag.String)], Tag.String, static (@this, other) => @this.ToString() + other);
			type.DeclareNative<char, double, Range<Position>, Value>(Notation.Operator(Operators.Minus), [new("offset", Tag.Number)], Tag.Character, static (@this, offset, range) => Value.Character(@this - offset, range));
			type.DeclareNative<char, char, double>(Notation.Operator(Operators.Minus), [new("other", Tag.Character)], Tag.Number, static (@this, other) => @this - other);
			type.DeclareNative<char, char, bool>(Notation.Operator(Operators.Less), [new("other", Tag.Character)], Tag.Boolean, static (@this, other) => @this < other);
			type.DeclareNative<char, char, bool>(Notation.Operator(Operators.Greater), [new("other", Tag.Character)], Tag.Boolean, static (@this, other) => @this > other);
			type.DeclareNative<char, string>("to_string", [], Tag.String, static @this => @this.ToString());
			type.DeclareNative<char, double>("to_number", [], Tag.Number, static @this => (double) @this);
			type.DeclareNative<char, bool>("is_digit", [], Tag.Boolean, static @this => char.IsDigit(@this));
			type.DeclareNative<char, bool>("is_letter", [], Tag.Boolean, static @this => char.IsLetter(@this));
			type.DeclareNative<char, bool>("is_letter_or_digit", [], Tag.Boolean, static @this => char.IsLetterOrDigit(@this));
			type.DeclareNative<char, bool>("is_whitespace", [], Tag.Boolean, static @this => char.IsWhiteSpace(@this));
			type.DeclareNative<char, bool>("is_upper", [], Tag.Boolean, static @this => char.IsUpper(@this));
			type.DeclareNative<char, bool>("is_lower", [], Tag.Boolean, static @this => char.IsLower(@this));
			type.DeclareNative<char, char>("to_upper", [], Tag.Character, static @this => char.ToUpperInvariant(@this));
			type.DeclareNative<char, char>("to_lower", [], Tag.Character, static @this => char.ToLowerInvariant(@this));
			type.DeclareOperation("repeat", [new("count", Tag.Number)], Tag.String, static (@this, arguments, scope, range) =>
			{
				double count = arguments[0].Unbox<double>();
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				return Value.String(new string(@this.Unbox<char>(), (int) count));
			});
			type.DeclareNative<char, char, char>("minimum", [new("other", Tag.Character)], Tag.Character, static (@this, other) => (char) Min(@this, other));
			type.DeclareNative<char, char, char>("maximum", [new("other", Tag.Character)], Tag.Character, static (@this, other) => (char) Max(@this, other));
			type.DeclareOperation("clamp", [new("minimum", Tag.Character), new("maximum", Tag.Character)], Tag.Character, static (@this, arguments, scope, range) =>
			{
				char value = @this.Unbox<char>();
				char minimum = arguments[0].Unbox<char>();
				char maximum = arguments[1].Unbox<char>();
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return Value.Character((char) Min(Max(value, minimum), maximum));
			});
		});
		module.DeclareClass(Types.String, [], [new("value", Tag.String)], new Tag(Types.Array, [Tag.Character]), typeof(string), static (type, _) =>
		{
			type.DeclareOperation(Notation.Operator(Operators.Spread), [], new Tag(Types.Sequence, [Tag.Character]), static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				Sequence sequence = new(text.Select(character => Value.Character(character)));
				return Value.Sequence(new Tag(Types.Character), sequence);
			});
			type.DeclareOperation(Operators.Indexer, [new("index", Tag.Number)], Tag.Character, static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				double index = arguments[0].Unbox<double>();
				if (!double.IsInteger(index) || index < 0 || index >= text.Length) throw new OutOfRangeIssue(index, text.Length, range);
				return Value.Character(text[(int) index]);
			});
			type.DeclareNative<string, char, string>(Notation.Operator(Operators.Plus), [new("other", Tag.Character)], Tag.String, static (@this, other) => @this + other);
			type.DeclareNative<string, string, string>(Notation.Operator(Operators.Plus), [new("other", Tag.String)], Tag.String, static (@this, other) => @this + other);
			type.DeclareNative<string, string, bool>(Notation.Operator(Operators.Less), [new("other", Tag.String)], Tag.Boolean, static (@this, other) => string.CompareOrdinal(@this, other) < 0);
			type.DeclareNative<string, string, bool>(Notation.Operator(Operators.Greater), [new("other", Tag.String)], Tag.Boolean, static (@this, other) => string.CompareOrdinal(@this, other) > 0);
			type.DeclareNative<Value, Value>("to_string", [], Tag.String, static @this => @this);
			type.DeclareNative<string, double>("length", [], Tag.Number, static @this => @this.Length);
			type.DeclareNative<string, bool>("is_empty", [], Tag.Boolean, static @this => @this.Length == 0);
			type.DeclareNative<string, bool>("is_whitespace", [], Tag.Boolean, static @this => string.IsNullOrWhiteSpace(@this));
			type.DeclareNative<string, string>("to_upper", [], Tag.String, static @this => @this.ToUpperInvariant());
			type.DeclareNative<string, string>("to_lower", [], Tag.String, static @this => @this.ToLowerInvariant());
			type.DeclareNative<string, string>("trim", [], Tag.String, static @this => @this.Trim());
			type.DeclareNative<string, char, string>("trim", [new("value", Tag.Character)], Tag.String, static (@this, value) => @this.Trim(value));
			type.DeclareNative<string, string>("trim_start", [], Tag.String, static @this => @this.TrimStart());
			type.DeclareNative<string, char, string>("trim_start", [new("value", Tag.Character)], Tag.String, static (@this, value) => @this.TrimStart(value));
			type.DeclareNative<string, string>("trim_end", [], Tag.String, static @this => @this.TrimEnd());
			type.DeclareNative<string, char, string>("trim_end", [new("value", Tag.Character)], Tag.String, static (@this, value) => @this.TrimEnd(value));
			type.DeclareNative<string, string, bool>("contains", [new("value", Tag.String)], Tag.Boolean, static (@this, value) => @this.Contains(value, StringComparison.Ordinal));
			type.DeclareNative<string, char, bool>("starts_with", [new("value", Tag.Character)], Tag.Boolean, static (@this, value) => @this.StartsWith(value));
			type.DeclareNative<string, string, bool>("starts_with", [new("value", Tag.String)], Tag.Boolean, static (@this, value) => @this.StartsWith(value, StringComparison.Ordinal));
			type.DeclareNative<string, char, bool>("ends_with", [new("value", Tag.Character)], Tag.Boolean, static (@this, value) => @this.EndsWith(value));
			type.DeclareNative<string, string, bool>("ends_with", [new("value", Tag.String)], Tag.Boolean, static (@this, value) => @this.EndsWith(value, StringComparison.Ordinal));
			type.DeclareOperation("index_of", [new("value", Tag.String)], new Tag(Types.Nullable, [Tag.Number]), static (@this, arguments, scope, range) =>
			{
				int found = @this.Unbox<string>().IndexOf(arguments[0].Unbox<string>(), StringComparison.Ordinal);
				if (found < 0) return Value.Null;
				return Value.Number(found);
			});
			type.DeclareOperation("index_of", [new("value", Tag.String), new("start", Tag.Number)], new Tag(Types.Nullable, [Tag.Number]), static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				double start = arguments[1].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > text.Length) throw new OutOfRangeIssue(start, text.Length + 1, range);
				int found = text.IndexOf(arguments[0].Unbox<string>(), (int) start, StringComparison.Ordinal);
				if (found < 0) return Value.Null;
				return Value.Number(found);
			});
			type.DeclareOperation("last_index_of", [new("value", Tag.String)], new Tag(Types.Nullable, [Tag.Number]), static (@this, arguments, scope, range) =>
			{
				int found = @this.Unbox<string>().LastIndexOf(arguments[0].Unbox<string>(), StringComparison.Ordinal);
				if (found < 0) return Value.Null;
				return Value.Number(found);
			});
			type.DeclareOperation("last_index_of", [new("value", Tag.String), new("start", Tag.Number)], new Tag(Types.Nullable, [Tag.Number]), static (@this, arguments, scope, range) =>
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
			type.DeclareOperation("slice", [new("start", Tag.Number)], Tag.String, static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				double start = arguments[0].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > text.Length) throw new OutOfRangeIssue(start, text.Length + 1, range);
				return Value.String(text.Substring((int) start));
			});
			type.DeclareOperation("slice", [new("start", Tag.Number), new("end", Tag.Number)], Tag.String, static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				double start = arguments[0].Unbox<double>();
				double end = arguments[1].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > text.Length) throw new OutOfRangeIssue(start, text.Length + 1, range);
				if (!double.IsInteger(end) || end < start || end > text.Length) throw new OutOfRangeIssue($"Index {Value.Format(end, "R")}", (int) start, text.Length + 1, range);
				return Value.String(text.Substring((int) start, (int) (end - start)));
			});
			type.DeclareOperation("replace", [new("pattern", Tag.Character), new("replacement", Tag.Character)], Tag.String, static (@this, arguments, scope, range) =>
			{
				string result = @this.Unbox<string>().Replace(arguments[0].Unbox<char>(), arguments[1].Unbox<char>());
				return Value.String(result);
			});
			type.DeclareOperation("replace", [new("pattern", Tag.String), new("replacement", Tag.String)], Tag.String, static (@this, arguments, scope, range) =>
			{
				string pattern = arguments[0].Unbox<string>();
				string replacement = arguments[1].Unbox<string>();
				if (pattern.Length == 0) throw new InvalidArgumentIssue("pattern", "must not be empty", range);
				return Value.String(@this.Unbox<string>().Replace(pattern, replacement, StringComparison.Ordinal));
			});
			type.DeclareOperation("repeat", [new("count", Tag.Number)], Tag.String, static (@this, arguments, scope, range) =>
			{
				double count = arguments[0].Unbox<double>();
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				return Value.String(new StringBuilder().Insert(0, @this.Unbox<string>(), (int) count).ToString());
			});
			type.DeclareOperation("pad_start", [new("length", Tag.Number)], Tag.String, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("pad_start", [arguments[0], Value.Character(' ')], scope, range);
			});
			type.DeclareOperation("pad_start", [new("length", Tag.Number), new("padding", Tag.Character)], Tag.String, static (@this, arguments, scope, range) =>
			{
				double length = arguments[0].Unbox<double>();
				if (!double.IsInteger(length) || length < 0 || length >= int.MaxValue) throw new OutOfRangeIssue($"Length {Value.Format(length, "R")}", 0, int.MaxValue, range);
				return Value.String(@this.Unbox<string>().PadLeft((int) length, arguments[1].Unbox<char>()));
			});
			type.DeclareOperation("pad_end", [new("length", Tag.Number)], Tag.String, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("pad_end", [arguments[0], Value.Character(' ')], scope, range);
			});
			type.DeclareOperation("pad_end", [new("length", Tag.Number), new("padding", Tag.Character)], Tag.String, static (@this, arguments, scope, range) =>
			{
				double length = arguments[0].Unbox<double>();
				if (!double.IsInteger(length) || length < 0 || length >= int.MaxValue) throw new OutOfRangeIssue($"Length {Value.Format(length, "R")}", 0, int.MaxValue, range);
				return Value.String(@this.Unbox<string>().PadRight((int) length, arguments[1].Unbox<char>()));
			});
			type.DeclareOperation("split", [new("separator", Tag.Character)], new Tag(Types.Array, [Tag.String]), static (@this, arguments, scope, range) =>
			{
				string[] parts = @this.Unbox<string>().Split(arguments[0].Unbox<char>());
				return Value.Array(new Tag(Types.String), [.. parts.Select(part => Value.String(part))]);
			});
			type.DeclareOperation("split", [new("separator", Tag.String)], new Tag(Types.Array, [Tag.String]), static (@this, arguments, scope, range) =>
			{
				string[] parts = @this.Unbox<string>().Split(arguments[0].Unbox<string>());
				return Value.Array(new Tag(Types.String), [.. parts.Select(part => Value.String(part))]);
			});
			type.DeclareOperation("split", [new("separator", Tag.Character), new("count", Tag.Number)], new Tag(Types.Array, [Tag.String]), static (@this, arguments, scope, range) =>
			{
				double count = arguments[1].Unbox<double>();
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				string[] parts = @this.Unbox<string>().Split(arguments[0].Unbox<char>(), (int) count);
				return Value.Array(new Tag(Types.String), [.. parts.Select(part => Value.String(part))]);
			});
			type.DeclareOperation("split", [new("separator", Tag.String), new("count", Tag.Number)], new Tag(Types.Array, [Tag.String]), static (@this, arguments, scope, range) =>
			{
				double count = arguments[1].Unbox<double>();
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				string[] parts = @this.Unbox<string>().Split(arguments[0].Unbox<string>(), (int) count);
				return Value.Array(new Tag(Types.String), [.. parts.Select(part => Value.String(part))]);
			});
			type.DeclareOperation("to_number", [], Tag.Number, static (@this, arguments, scope, range) =>
			{
				if (!double.TryParse(@this.Unbox<string>(), NumberStyles.Float, CultureInfo.InvariantCulture, out double result)) throw new InvalidCastIssue(Types.String, Types.Number, range);
				return Value.Number(result);
			});
			type.DeclareStatic("empty", [], Tag.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(string.Empty);
			});
			type.DeclareStatic("new_line", [], Tag.String, static (@this, arguments, scope, range) =>
			{
				return Value.String("\n");
			});
			type.DeclareStatic("join", [new("separator", Tag.Character), new("values", new Tag(Types.Array, [Tag.Boolean]))], Tag.String, static (@this, arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<char>().ToString();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Tag.String), new("values", new Tag(Types.Array, [Tag.Boolean]))], Tag.String, static (@this, arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<string>();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Tag.Character), new("values", new Tag(Types.Array, [Tag.Number]))], Tag.String, static (@this, arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<char>().ToString();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Tag.String), new("values", new Tag(Types.Array, [Tag.Number]))], Tag.String, static (@this, arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<string>();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Tag.Character), new("values", new Tag(Types.Array, [Tag.Character]))], Tag.String, static (@this, arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<char>().ToString();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Tag.String), new("values", new Tag(Types.Array, [Tag.Character]))], Tag.String, static (@this, arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<string>();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Tag.Character), new("values", new Tag(Types.Array, [Tag.String]))], Tag.String, static (@this, arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<char>().ToString();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Tag.String), new("values", new Tag(Types.Array, [Tag.String]))], Tag.String, static (@this, arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<string>();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
		});
		module.DeclareClass(Types.Sequence, ["C"], [], Tag.Any, typeof(Value), static (type, generics) =>
		{
			type.DeclareNative<Sequence, bool>("next", [], Tag.Boolean, static @this => @this.Next());
			type.DeclareNative<Sequence, Range<Position>, Value>("current", [], generics[0].Tag, static (@this, range) => @this.ReadCurrent(range));
		});
		module.DeclareClass(Types.Array, ["C"], [new("value", new Tag(Types.Array, [new Tag("C")]))], Tag.Any, typeof(Value), static (type, generics) =>
		{
			type.DeclareOperation(Notation.Operator(Operators.Spread), [], new Tag(Types.Sequence, [generics[0].Tag]), (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.Unbox<Value[]>();
				return Value.Sequence(generics[0].Tag, new Sequence(elements));
			});
			type.DeclareNative<Value, double, Range<Position>, Value>(Operators.Indexer, [new("index", Tag.Number)], generics[0].Tag, static (@this, index, range) => @this.ReadElement(index, range));
			type.DeclareOperation("to_string", [], Tag.String, static (@this, arguments, scope, range) =>
			{
				IEnumerable<Value> elements = @this.RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				IEnumerable<string> strings = elements.Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>());
				return Value.String(Notation.Collection(strings));
			});
			type.DeclareNative<Value, double>("length", [], Tag.Number, static @this => @this.Unbox<Value[]>().Length);
			type.DeclareOperation("contains", [new("value", generics[0].Tag)], Tag.Boolean, static (@this, arguments, scope, range) =>
			{
				IEnumerable<Value> elements = @this.RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				return Value.Boolean(elements.Any(element => element.RunOperation(Notation.Operator(Operators.Equal), [arguments[0]], scope, range).Unbox<bool>()));
			});
			type.DeclareOperation("index_of", [new("value", generics[0].Tag)], new Tag(Types.Nullable, [Tag.Number]), static (@this, arguments, scope, range) =>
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
			type.DeclareOperation("index_of", [new("value", generics[0].Tag), new("start", Tag.Number)], new Tag(Types.Nullable, [Tag.Number]), static (@this, arguments, scope, range) =>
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
			type.DeclareOperation("last_index_of", [new("value", generics[0].Tag)], new Tag(Types.Nullable, [Tag.Number]), static (@this, arguments, scope, range) =>
			{
				int length = (int) @this.RunOperation("length", [], scope, range).Unbox<double>();
				for (int index = length - 1; index >= 0; index--)
				{
					Value element = @this.RunOperation(Operators.Indexer, [Value.Number(index)], scope, range);
					if (element.RunOperation(Notation.Operator(Operators.Equal), [arguments[0]], scope, range).Unbox<bool>()) return Value.Number(index);
				}
				return Value.Null;
			});
			type.DeclareOperation("last_index_of", [new("value", generics[0].Tag), new("start", Tag.Number)], new Tag(Types.Nullable, [Tag.Number]), static (@this, arguments, scope, range) =>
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
			type.DeclareOperation("slice", [new("start", Tag.Number)], new Tag(Types.Array, [generics[0].Tag]), (@this, arguments, scope, range) =>
			{
				int length = (int) @this.RunOperation("length", [], scope, range).Unbox<double>();
				double start = arguments[0].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > length) throw new OutOfRangeIssue(start, length + 1, range);
				IEnumerable<Value> elements = @this.RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				return Value.Array(generics[0].Tag, [.. elements.Skip((int) start)]);
			});
			type.DeclareOperation("slice", [new("start", Tag.Number), new("end", Tag.Number)], new Tag(Types.Array, [generics[0].Tag]), (@this, arguments, scope, range) =>
			{
				int length = (int) @this.RunOperation("length", [], scope, range).Unbox<double>();
				double start = arguments[0].Unbox<double>();
				double end = arguments[1].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > length) throw new OutOfRangeIssue(start, length + 1, range);
				if (!double.IsInteger(end) || end < start || end > length) throw new OutOfRangeIssue($"Index {Value.Format(end, "R")}", (int) start, length + 1, range);
				IEnumerable<Value> elements = @this.RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				return Value.Array(generics[0].Tag, [.. elements.Skip((int) start).Take((int) (end - start))]);
			});
		});
		module.DeclareClass(Types.MutableArray, ["C"], [new("value", new Tag(Types.MutableArray, [new Tag("C")]))], new Tag(Types.Array, [new Tag("C")]), typeof(Value), static (type, generics) =>
		{
			type.DeclareNative<Value, double, Value, Range<Position>, Value>(Operators.Indexer, [new("index", Tag.Number), new("value", generics[0].Tag)], Tag.Null, static (@this, index, value, range) => @this.WriteElement(index, value, range));
			type.DeclareOperation("reverse", [], Tag.Null, static (@this, arguments, scope, range) =>
			{
				Array.Reverse(@this.Unbox<Value[]>());
				return Value.Null;
			});
			type.DeclareOperation("sort", [], Tag.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.Unbox<Value[]>();
				PriorityQueue<Value, Value> queue = new(Comparer<Value>.Create((left, right) =>
				{
					// nan is neither less nor greater than any number, which breaks the sort; C# order puts it first.
					if (left.Unbox<object>() is double number && right.Unbox<object>() is double other) return number.CompareTo(other);
					if (left.RunOperation(Notation.Operator(Operators.Less), [right], scope, range).Unbox<bool>()) return -1;
					if (right.RunOperation(Notation.Operator(Operators.Less), [left], scope, range).Unbox<bool>()) return 1;
					return 0;
				}));
				queue.EnqueueRange(elements.Select(element => (element, element)));
				for (int index = 0; index < elements.Length; index++) elements[index] = queue.Dequeue();
				return Value.Null;
			});
			type.DeclareOperation("fill", [new("value", generics[0].Tag)], Tag.Null, static (@this, arguments, scope, range) =>
			{
				Array.Fill(@this.Unbox<Value[]>(), arguments[0]);
				return Value.Null;
			});
			type.DeclareOperation("fill", [new("value", generics[0].Tag), new("start", Tag.Number)], Tag.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.Unbox<Value[]>();
				return @this.RunOperation("fill", [arguments[0], arguments[1], Value.Number(elements.Length)], scope, range);
			});
			type.DeclareOperation("fill", [new("value", generics[0].Tag), new("start", Tag.Number), new("end", Tag.Number)], Tag.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.Unbox<Value[]>();
				double start = arguments[1].Unbox<double>();
				double end = arguments[2].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > elements.Length) throw new OutOfRangeIssue(start, elements.Length + 1, range);
				if (!double.IsInteger(end) || end < start || end > elements.Length) throw new OutOfRangeIssue($"Index {Value.Format(end, "R")}", (int) start, elements.Length + 1, range);
				Array.Fill(elements, arguments[0], (int) start, (int) (end - start));
				return Value.Null;
			});
			type.DeclareNative<Value, double, double, Range<Position>, Value>("swap", [new("first", Tag.Number), new("second", Tag.Number)], Tag.Null, static (@this, first, second, range) => @this.Swap(first, second, range));
			type.DeclareStatic("filled", [new("length", Tag.Number), new("value", generics[0].Tag)], new Tag(Types.MutableArray, [generics[0].Tag]), (@this, arguments, scope, range) =>
			{
				double length = arguments[0].Unbox<double>();
				if (!double.IsInteger(length) || length < 0 || length >= int.MaxValue) throw new OutOfRangeIssue($"Length {Value.Format(length, "R")}", 0, int.MaxValue, range);
				Value[] result = new Value[(int) length];
				Array.Fill(result, arguments[1]);
				return Value.MutableArray(generics[0].Tag, result);
			});
			type.DeclareStatic("copy", [new("values", new Tag(Types.Array, [generics[0].Tag]))], new Tag(Types.MutableArray, [generics[0].Tag]), (@this, arguments, scope, range) =>
			{
				IEnumerable<Value> elements = arguments[0].RunOperation(Notation.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				return Value.MutableArray(generics[0].Tag, [.. elements]);
			});
		});
		module.DeclareClass(Types.Function, [], [new("value", Tag.Function)], Tag.Any, typeof(Value), static (type, _) =>
		{
		});
		module.DeclareClass(Types.Type, [], [new("value", Tag.Type)], Tag.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareOperation("to_string", [], Tag.String, static (@this, arguments, scope, range) =>
			{
				Class value = @this.Unbox<Class>();
				return Value.String(value.Name);
			});
		});
		module.DeclareClass(Types.Template, [], [new("value", Tag.Template)], Tag.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareOperation("to_string", [], Tag.String, static (@this, arguments, scope, range) =>
			{
				Template value = @this.Unbox<Template>();
				return Value.String(value.Name);
			});
		});
		module.DeclareClass(Types.Iterator, [], [], Tag.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareStatic("range", [new("maximum", Tag.Number)], new Tag(Types.Sequence, [Tag.Number]), static (@this, arguments, scope, range) =>
			{
				double maximum = arguments[0].Unbox<double>();
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => (double) count).TakeWhile(number => number < maximum).Select(number => Value.Number(number)));
				return Value.Sequence(new Tag(Types.Number), sequence);
			});
			type.DeclareStatic("range", [new("minimum", Tag.Number), new("maximum", Tag.Number)], new Tag(Types.Sequence, [Tag.Number]), static (@this, arguments, scope, range) =>
			{
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count).TakeWhile(number => number < maximum).Select(number => Value.Number(number)));
				return Value.Sequence(new Tag(Types.Number), sequence);
			});
			type.DeclareStatic("range", [new("minimum", Tag.Character), new("maximum", Tag.Character)], new Tag(Types.Sequence, [Tag.Character]), static (@this, arguments, scope, range) =>
			{
				char minimum = arguments[0].Unbox<char>();
				char maximum = arguments[1].Unbox<char>();
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count).TakeWhile(code => code < maximum).Select(code => Value.Character((char) code)));
				return Value.Sequence(new Tag(Types.Character), sequence);
			});
			type.DeclareStatic("range", [new("minimum", Tag.Number), new("maximum", Tag.Number), new("step", Tag.Number)], new Tag(Types.Sequence, [Tag.Number]), static (@this, arguments, scope, range) =>
			{
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				double step = arguments[2].Unbox<double>();
				if (step == 0 || !double.IsFinite(step)) throw new InvalidArgumentIssue("step", "must be a finite number other than 0", range);
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count * step).TakeWhile(number => (step > 0 && number < maximum) || (step < 0 && number > maximum)).Select(number => Value.Number(number)));
				return Value.Sequence(new Tag(Types.Number), sequence);
			});
			type.DeclareStatic("range", [new("minimum", Tag.Character), new("maximum", Tag.Character), new("step", Tag.Number)], new Tag(Types.Sequence, [Tag.Character]), static (@this, arguments, scope, range) =>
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
		module.DeclareClass(Types.Error, [], [new("value", Tag.Error)], Tag.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareNative<string, string>("to_string", [], Tag.String, static @this => @this);
			type.DeclareNative<string, string>("message", [], Tag.String, static @this => @this);
			type.DeclareStatic("new", [new("message", Tag.String)], Tag.Error, static (@this, arguments, scope, range) =>
			{
				return Value.Error(arguments[0].Unbox<string>());
			});
		});
	}
}
