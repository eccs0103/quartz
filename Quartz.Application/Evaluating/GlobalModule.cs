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
		module.DeclareClass(Types.Any, [], null, typeof(Value), static (type, _) =>
		{
			type.DeclareOperation(Mangler.Operator(Operators.Equal), [new("other", Types.Any)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value other = arguments[0];
				Value isEqual = @this.RunOperation("is_equal", [other], scope, range);
				return isEqual;
			});
			type.DeclareOperation("is_equal", [new("other", Types.Any)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value other = arguments[0];
				object left = @this.Content;
				object right = other.Content;
				bool result = left.Equals(right);
				return Value.Boolean(result);
			});
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return Value.String($"[instance {@this.Tag}]");
			});
		});
		module.DeclareClass(Types.Null, [], Types.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(Keywords.Null);
			});
		});
		module.DeclareClass(Types.Nullable, ["Content"], Types.Any, typeof(Value), static (type, generics) =>
		{
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("to_string", [], scope, range);
			});
			type.DeclareOperation("get_value", [], generics[0].Name, static (@this, arguments, scope, range) =>
			{
				return TypeHelper.Unwrap(@this);
			});
		});
		module.DeclareClass(Types.Boolean, [], Types.Any, typeof(bool), static (type, _) =>
		{
			type.DeclareNative<bool, bool>(Mangler.Operator(Operators.Not), [], Types.Boolean, static @this => !@this);
			type.DeclareNative<bool, bool, bool>(Mangler.Operator(Keywords.And), [new("other", Types.Boolean)], Types.Boolean, static (@this, other) => @this && other);
			type.DeclareNative<bool, bool, bool>(Mangler.Operator(Keywords.Or), [new("other", Types.Boolean)], Types.Boolean, static (@this, other) => @this || other);
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				if (@this.Unbox<bool>()) return Value.String(Keywords.True);
				return Value.String(Keywords.False);
			});
		});
		module.DeclareClass(Types.Number, [], Types.Any, typeof(double), static (type, _) =>
		{
			type.DeclareNative<double, double>(Mangler.Operator(Operators.Plus), [], Types.Number, static @this => +@this);
			type.DeclareNative<double, double, double>(Mangler.Operator(Operators.Plus), [new("other", Types.Number)], Types.Number, static (@this, other) => @this + other);
			type.DeclareNative<double, double>(Mangler.Operator(Operators.Minus), [], Types.Number, static @this => -@this);
			type.DeclareNative<double, double, double>(Mangler.Operator(Operators.Minus), [new("other", Types.Number)], Types.Number, static (@this, other) => @this - other);
			type.DeclareNative<double, double, double>(Mangler.Operator(Operators.Multiply), [new("other", Types.Number)], Types.Number, static (@this, other) => @this * other);
			type.DeclareNative<double, double, double>(Mangler.Operator(Operators.Divide), [new("other", Types.Number)], Types.Number, static (@this, other) => @this / other);
			type.DeclareNative<double, double, double>(Mangler.Operator(Operators.Modulo), [new("other", Types.Number)], Types.Number, static (@this, other) => @this % other);
			type.DeclareNative<double, double, bool>(Mangler.Operator(Operators.Less), [new("other", Types.Number)], Types.Boolean, static (@this, other) => @this < other);
			type.DeclareNative<double, double, bool>(Mangler.Operator(Operators.Greater), [new("other", Types.Number)], Types.Boolean, static (@this, other) => @this > other);
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				string result = Value.Format(@this.Unbox<double>(), "R");
				return Value.String(result);
			});
			type.DeclareOperation("to_string", [new("digits", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				double digits = arguments[0].Unbox<double>();
				if (!double.IsInteger(digits) || digits < 0 || digits > 100) throw new OutOfRangeIssue($"Digits {Value.Format(digits, "R")}", 0, 101, range);
				double value = @this.Unbox<double>();
				if (digits <= 15) value = Round(value, (int) digits, MidpointRounding.AwayFromZero);
				string result = Value.Format(value, $"F{digits}");
				return Value.String(result);
			});
			type.DeclareOperation("is_integer", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(double.IsInteger(@this.Unbox<double>()));
			});
			type.DeclareOperation("is_finite", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(double.IsFinite(@this.Unbox<double>()));
			});
			type.DeclareOperation("to_character", [], Types.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character(@this.Unbox<double>(), range);
			});
			type.DeclareOperation("absolute", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Abs(@this.Unbox<double>()));
			});
			type.DeclareOperation("sign", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				if (double.IsNaN(value)) return Value.Number(double.NaN);
				return Value.Number(Sign(value));
			});
			type.DeclareOperation("floor", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Floor(@this.Unbox<double>()));
			});
			type.DeclareOperation("ceiling", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Ceiling(@this.Unbox<double>()));
			});
			type.DeclareOperation("round", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Round(@this.Unbox<double>(), MidpointRounding.AwayFromZero));
			});
			type.DeclareOperation("round", [new("digits", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double digits = arguments[0].Unbox<double>();
				if (!double.IsInteger(digits) || digits < 0 || digits > 15) throw new OutOfRangeIssue($"Digits {Value.Format(digits, "R")}", 0, 16, range);
				return Value.Number(Round(value, (int) digits, MidpointRounding.AwayFromZero));
			});
			type.DeclareOperation("truncate", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Truncate(@this.Unbox<double>()));
			});
			type.DeclareOperation("snap", [new("step", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double step = arguments[0].Unbox<double>();
				return Value.Number(Round(value / step, MidpointRounding.AwayFromZero) * step);
			});
			type.DeclareOperation("square_root", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Sqrt(@this.Unbox<double>()));
			});
			type.DeclareOperation("cube_root", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Cbrt(@this.Unbox<double>()));
			});
			type.DeclareOperation("power", [new("exponent", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Pow(@this.Unbox<double>(), arguments[0].Unbox<double>()));
			});
			type.DeclareOperation("exponential", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Exp(@this.Unbox<double>()));
			});
			type.DeclareOperation("logarithm", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Log(@this.Unbox<double>()));
			});
			type.DeclareOperation("logarithm", [new("base", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Log(@this.Unbox<double>(), arguments[0].Unbox<double>()));
			});
			type.DeclareOperation("sine", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Sin(@this.Unbox<double>()));
			});
			type.DeclareOperation("cosine", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Cos(@this.Unbox<double>()));
			});
			type.DeclareOperation("tangent", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Tan(@this.Unbox<double>()));
			});
			type.DeclareOperation("arcsine", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Asin(@this.Unbox<double>()));
			});
			type.DeclareOperation("arccosine", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Acos(@this.Unbox<double>()));
			});
			type.DeclareOperation("arctangent", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Atan(@this.Unbox<double>()));
			});
			type.DeclareOperation("arctangent", [new("horizontal", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Atan2(@this.Unbox<double>(), arguments[0].Unbox<double>()));
			});
			type.DeclareOperation("hyperbolic_sine", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Sinh(@this.Unbox<double>()));
			});
			type.DeclareOperation("hyperbolic_cosine", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Cosh(@this.Unbox<double>()));
			});
			type.DeclareOperation("hyperbolic_tangent", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Tanh(@this.Unbox<double>()));
			});
			type.DeclareOperation("to_degrees", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(@this.Unbox<double>() * 180 / PI);
			});
			type.DeclareOperation("to_radians", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(@this.Unbox<double>() * PI / 180);
			});
			type.DeclareOperation("minimum", [new("other", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Min(@this.Unbox<double>(), arguments[0].Unbox<double>()));
			});
			type.DeclareOperation("maximum", [new("other", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(Max(@this.Unbox<double>(), arguments[0].Unbox<double>()));
			});
			type.DeclareOperation("clamp", [new("minimum", Types.Number), new("maximum", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return Value.Number(Min(Max(value, minimum), maximum));
			});
			type.DeclareOperation("wrap", [new("length", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double length = arguments[0].Unbox<double>();
				return Value.Number((value % length + length) % length);
			});
			type.DeclareOperation("wrap", [new("start", Types.Number), new("length", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double start = arguments[0].Unbox<double>();
				double length = arguments[1].Unbox<double>();
				return Value.Number(((value - start) % length + length) % length + start);
			});
			type.DeclareOperation("interpolate", [new("end", Types.Number), new("amount", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(double.Lerp(@this.Unbox<double>(), arguments[0].Unbox<double>(), arguments[1].Unbox<double>()));
			});
			type.DeclareOperation("ratio", [new("minimum", Types.Number), new("maximum", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				return Value.Number((value - minimum) / (maximum - minimum));
			});
			type.DeclareOperation("rescale", [new("from_minimum", Types.Number), new("from_maximum", Types.Number), new("to_minimum", Types.Number), new("to_maximum", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double value = @this.Unbox<double>();
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				double ratio = (value - minimum) / (maximum - minimum);
				return Value.Number(double.Lerp(arguments[2].Unbox<double>(), arguments[3].Unbox<double>(), ratio));
			});
			type.DeclareStatic("pi", [], Types.Number, static (arguments, scope, range) =>
			{
				return Value.Number(PI);
			});
			type.DeclareStatic("e", [], Types.Number, static (arguments, scope, range) =>
			{
				return Value.Number(E);
			});
			type.DeclareStatic("tau", [], Types.Number, static (arguments, scope, range) =>
			{
				return Value.Number(Tau);
			});
			type.DeclareStatic("maximum_value", [], Types.Number, static (arguments, scope, range) =>
			{
				return Value.Number(double.MaxValue);
			});
			type.DeclareStatic("minimum_value", [], Types.Number, static (arguments, scope, range) =>
			{
				return Value.Number(double.MinValue);
			});
			type.DeclareStatic("epsilon", [], Types.Number, static (arguments, scope, range) =>
			{
				return Value.Number(double.BitIncrement(1) - 1);
			});
		});
		module.DeclareClass(Types.Character, [], Types.Any, typeof(char), static (type, _) =>
		{
			type.DeclareOperation(Mangler.Operator(Operators.Plus), [new("offset", Types.Number)], Types.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character(@this.Unbox<char>() + arguments[0].Unbox<double>(), range);
			});
			type.DeclareOperation(Mangler.Operator(Operators.Plus), [new("other", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				string result = string.Concat(@this.Unbox<char>(), arguments[0].Unbox<char>());
				return Value.String(result);
			});
			type.DeclareOperation(Mangler.Operator(Operators.Plus), [new("other", Types.String)], Types.String, static (@this, arguments, scope, range) =>
			{
				Value<string> other = arguments[0].As<string>();
				string result = @this.Unbox<char>().ToString() + other.Content;
				return Value.String(result);
			});
			type.DeclareOperation(Mangler.Operator(Operators.Minus), [new("offset", Types.Number)], Types.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character(@this.Unbox<char>() - arguments[0].Unbox<double>(), range);
			});
			type.DeclareOperation(Mangler.Operator(Operators.Minus), [new("other", Types.Character)], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number(@this.Unbox<char>() - arguments[0].Unbox<char>());
			});
			type.DeclareOperation(Mangler.Operator(Operators.Less), [new("other", Types.Character)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				char other = arguments[0].Unbox<char>();
				return Value.Boolean(@this.Unbox<char>() < other);
			});
			type.DeclareOperation(Mangler.Operator(Operators.Greater), [new("other", Types.Character)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				char other = arguments[0].Unbox<char>();
				return Value.Boolean(@this.Unbox<char>() > other);
			});
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<char>().ToString());
			});
			type.DeclareOperation("to_number", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return Value.Number((double) @this.Unbox<char>());
			});
			type.DeclareOperation("is_digit", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsDigit(@this.Unbox<char>()));
			});
			type.DeclareOperation("is_letter", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsLetter(@this.Unbox<char>()));
			});
			type.DeclareOperation("is_letter_or_digit", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsLetterOrDigit(@this.Unbox<char>()));
			});
			type.DeclareOperation("is_whitespace", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsWhiteSpace(@this.Unbox<char>()));
			});
			type.DeclareOperation("is_upper", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsUpper(@this.Unbox<char>()));
			});
			type.DeclareOperation("is_lower", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsLower(@this.Unbox<char>()));
			});
			type.DeclareOperation("to_upper", [], Types.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character(char.ToUpperInvariant(@this.Unbox<char>()));
			});
			type.DeclareOperation("to_lower", [], Types.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character(char.ToLowerInvariant(@this.Unbox<char>()));
			});
			type.DeclareOperation("repeat", [new("count", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				double count = arguments[0].Unbox<double>();
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				return Value.String(new string(@this.Unbox<char>(), (int) count));
			});
			type.DeclareOperation("minimum", [new("other", Types.Character)], Types.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character((char) Min(@this.Unbox<char>(), arguments[0].Unbox<char>()));
			});
			type.DeclareOperation("maximum", [new("other", Types.Character)], Types.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character((char) Max(@this.Unbox<char>(), arguments[0].Unbox<char>()));
			});
			type.DeclareOperation("clamp", [new("minimum", Types.Character), new("maximum", Types.Character)], Types.Character, static (@this, arguments, scope, range) =>
			{
				char value = @this.Unbox<char>();
				char minimum = arguments[0].Unbox<char>();
				char maximum = arguments[1].Unbox<char>();
				if (!(maximum >= minimum)) throw new InvalidArgumentIssue("maximum", "must not be less than 'minimum'", range);
				return Value.Character((char) Min(Max(value, minimum), maximum));
			});
		});
		module.DeclareClass(Types.String, [], Mangler.Generics(Types.ImmutableArray, [Types.Character]), typeof(string), static (type, _) =>
		{
			type.DeclareOperation(Mangler.Operator(Operators.Spread), [], Mangler.Generics(Types.Sequence, [Types.Character]), static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				Sequence sequence = new(text.Select(character => Value.Character(character)));
				return Value.Sequence(Types.Character, sequence);
			});
			type.DeclareOperation(Operators.Indexer, [new("index", Types.Number)], Types.Character, static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				double index = arguments[0].Unbox<double>();
				if (!double.IsInteger(index) || index < 0 || index >= text.Length) throw new OutOfRangeIssue(index, text.Length, range);
				return Value.Character(text[(int) index]);
			});
			type.DeclareOperation(Mangler.Operator(Operators.Plus), [new("other", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				Value<char> other = arguments[0].As<char>();
				string result = @this.Unbox<string>() + other.Content;
				return Value.String(result);
			});
			type.DeclareOperation(Mangler.Operator(Operators.Plus), [new("other", Types.String)], Types.String, static (@this, arguments, scope, range) =>
			{
				Value<string> other = arguments[0].As<string>();
				string result = @this.Unbox<string>() + other.Content;
				return Value.String(result);
			});
			type.DeclareOperation(Mangler.Operator(Operators.Less), [new("other", Types.String)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(string.CompareOrdinal(@this.Unbox<string>(), arguments[0].Unbox<string>()) < 0);
			});
			type.DeclareOperation(Mangler.Operator(Operators.Greater), [new("other", Types.String)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(string.CompareOrdinal(@this.Unbox<string>(), arguments[0].Unbox<string>()) > 0);
			});
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return @this;
			});
			type.DeclareOperation("length", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				return Value.Number(text.Length);
			});
			type.DeclareOperation("is_empty", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<string>().Length == 0);
			});
			type.DeclareOperation("is_whitespace", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(string.IsNullOrWhiteSpace(@this.Unbox<string>()));
			});
			type.DeclareOperation("to_upper", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().ToUpperInvariant());
			});
			type.DeclareOperation("to_lower", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().ToLowerInvariant());
			});
			type.DeclareOperation("trim", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().Trim());
			});
			type.DeclareOperation("trim", [new("value", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().Trim(arguments[0].Unbox<char>()));
			});
			type.DeclareOperation("trim_start", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().TrimStart());
			});
			type.DeclareOperation("trim_start", [new("value", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().TrimStart(arguments[0].Unbox<char>()));
			});
			type.DeclareOperation("trim_end", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().TrimEnd());
			});
			type.DeclareOperation("trim_end", [new("value", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				return Value.String(@this.Unbox<string>().TrimEnd(arguments[0].Unbox<char>()));
			});
			type.DeclareOperation("contains", [new("value", Types.String)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<string>().Contains(arguments[0].Unbox<string>(), StringComparison.Ordinal));
			});
			type.DeclareOperation("starts_with", [new("value", Types.Character)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<string>().StartsWith(arguments[0].Unbox<char>()));
			});
			type.DeclareOperation("starts_with", [new("value", Types.String)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<string>().StartsWith(arguments[0].Unbox<string>(), StringComparison.Ordinal));
			});
			type.DeclareOperation("ends_with", [new("value", Types.Character)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<string>().EndsWith(arguments[0].Unbox<char>()));
			});
			type.DeclareOperation("ends_with", [new("value", Types.String)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<string>().EndsWith(arguments[0].Unbox<string>(), StringComparison.Ordinal));
			});
			type.DeclareOperation("index_of", [new("value", Types.String)], $"{Types.Number}{Operators.Question}", static (@this, arguments, scope, range) =>
			{
				int found = @this.Unbox<string>().IndexOf(arguments[0].Unbox<string>(), StringComparison.Ordinal);
				if (found < 0) return Value.Null;
				return Value.Number(found);
			});
			type.DeclareOperation("index_of", [new("value", Types.String), new("start", Types.Number)], $"{Types.Number}{Operators.Question}", static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				double start = arguments[1].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > text.Length) throw new OutOfRangeIssue(start, text.Length + 1, range);
				int found = text.IndexOf(arguments[0].Unbox<string>(), (int) start, StringComparison.Ordinal);
				if (found < 0) return Value.Null;
				return Value.Number(found);
			});
			type.DeclareOperation("last_index_of", [new("value", Types.String)], $"{Types.Number}{Operators.Question}", static (@this, arguments, scope, range) =>
			{
				int found = @this.Unbox<string>().LastIndexOf(arguments[0].Unbox<string>(), StringComparison.Ordinal);
				if (found < 0) return Value.Null;
				return Value.Number(found);
			});
			type.DeclareOperation("last_index_of", [new("value", Types.String), new("start", Types.Number)], $"{Types.Number}{Operators.Question}", static (@this, arguments, scope, range) =>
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
			type.DeclareOperation("slice", [new("start", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				double start = arguments[0].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > text.Length) throw new OutOfRangeIssue($"Index {Value.Format(start, "R")}", 0, text.Length + 1, range);
				return Value.String(text.Substring((int) start));
			});
			type.DeclareOperation("slice", [new("start", Types.Number), new("end", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				string text = @this.Unbox<string>();
				double start = arguments[0].Unbox<double>();
				double end = arguments[1].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > text.Length) throw new OutOfRangeIssue($"Index {Value.Format(start, "R")}", 0, text.Length + 1, range);
				if (!double.IsInteger(end) || end < start || end > text.Length) throw new OutOfRangeIssue($"Index {Value.Format(end, "R")}", (int) start, text.Length + 1, range);
				return Value.String(text.Substring((int) start, (int) (end - start)));
			});
			type.DeclareOperation("replace", [new("pattern", Types.Character), new("replacement", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				string result = @this.Unbox<string>().Replace(arguments[0].Unbox<char>(), arguments[1].Unbox<char>());
				return Value.String(result);
			});
			type.DeclareOperation("replace", [new("pattern", Types.String), new("replacement", Types.String)], Types.String, static (@this, arguments, scope, range) =>
			{
				string pattern = arguments[0].Unbox<string>();
				string replacement = arguments[1].Unbox<string>();
				if (pattern.Length == 0) throw new InvalidArgumentIssue("pattern", "must not be empty", range);
				return Value.String(@this.Unbox<string>().Replace(pattern, replacement, StringComparison.Ordinal));
			});
			type.DeclareOperation("repeat", [new("count", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				double count = arguments[0].Unbox<double>();
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				return Value.String(new StringBuilder().Insert(0, @this.Unbox<string>(), (int) count).ToString());
			});
			type.DeclareOperation("pad_start", [new("length", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("pad_start", [arguments[0], Value.Character(' ')], scope, range);
			});
			type.DeclareOperation("pad_start", [new("length", Types.Number), new("padding", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				double length = arguments[0].Unbox<double>();
				if (!double.IsInteger(length) || length < 0 || length >= int.MaxValue) throw new OutOfRangeIssue($"Length {Value.Format(length, "R")}", 0, int.MaxValue, range);
				return Value.String(@this.Unbox<string>().PadLeft((int) length, arguments[1].Unbox<char>()));
			});
			type.DeclareOperation("pad_end", [new("length", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("pad_end", [arguments[0], Value.Character(' ')], scope, range);
			});
			type.DeclareOperation("pad_end", [new("length", Types.Number), new("padding", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				double length = arguments[0].Unbox<double>();
				if (!double.IsInteger(length) || length < 0 || length >= int.MaxValue) throw new OutOfRangeIssue($"Length {Value.Format(length, "R")}", 0, int.MaxValue, range);
				return Value.String(@this.Unbox<string>().PadRight((int) length, arguments[1].Unbox<char>()));
			});
			type.DeclareOperation("split", [new("separator", Types.Character)], Mangler.Generics(Types.Array, [Types.String]), static (@this, arguments, scope, range) =>
			{
				string[] parts = @this.Unbox<string>().Split(arguments[0].Unbox<char>());
				return Value.Array(Types.String, [.. parts.Select(part => Value.String(part))]);
			});
			type.DeclareOperation("split", [new("separator", Types.String)], Mangler.Generics(Types.Array, [Types.String]), static (@this, arguments, scope, range) =>
			{
				string[] parts = @this.Unbox<string>().Split(arguments[0].Unbox<string>());
				return Value.Array(Types.String, [.. parts.Select(part => Value.String(part))]);
			});
			type.DeclareOperation("split", [new("separator", Types.Character), new("count", Types.Number)], Mangler.Generics(Types.Array, [Types.String]), static (@this, arguments, scope, range) =>
			{
				double count = arguments[1].Unbox<double>();
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				string[] parts = @this.Unbox<string>().Split(arguments[0].Unbox<char>(), (int) count);
				return Value.Array(Types.String, [.. parts.Select(part => Value.String(part))]);
			});
			type.DeclareOperation("split", [new("separator", Types.String), new("count", Types.Number)], Mangler.Generics(Types.Array, [Types.String]), static (@this, arguments, scope, range) =>
			{
				double count = arguments[1].Unbox<double>();
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				string[] parts = @this.Unbox<string>().Split(arguments[0].Unbox<string>(), (int) count);
				return Value.Array(Types.String, [.. parts.Select(part => Value.String(part))]);
			});
			type.DeclareOperation("to_number", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				if (!double.TryParse(@this.Unbox<string>(), NumberStyles.Float, CultureInfo.InvariantCulture, out double result)) throw new InvalidCastIssue(Types.String, Types.Number, range);
				return Value.Number(result);
			});
			type.DeclareStatic("empty", [], Types.String, static (arguments, scope, range) =>
			{
				return Value.String(string.Empty);
			});
			type.DeclareStatic("new_line", [], Types.String, static (arguments, scope, range) =>
			{
				return Value.String("\n");
			});
			type.DeclareStatic("join", [new("separator", Types.Character), new("values", Mangler.Generics(Types.ImmutableArray, [Types.Boolean]))], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<char>().ToString();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Mangler.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Types.String), new("values", Mangler.Generics(Types.ImmutableArray, [Types.Boolean]))], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<string>();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Mangler.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Types.Character), new("values", Mangler.Generics(Types.ImmutableArray, [Types.Number]))], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<char>().ToString();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Mangler.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Types.String), new("values", Mangler.Generics(Types.ImmutableArray, [Types.Number]))], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<string>();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Mangler.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Types.Character), new("values", Mangler.Generics(Types.ImmutableArray, [Types.Character]))], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<char>().ToString();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Mangler.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Types.String), new("values", Mangler.Generics(Types.ImmutableArray, [Types.Character]))], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<string>();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Mangler.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Types.Character), new("values", Mangler.Generics(Types.ImmutableArray, [Types.String]))], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<char>().ToString();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Mangler.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
			type.DeclareStatic("join", [new("separator", Types.String), new("values", Mangler.Generics(Types.ImmutableArray, [Types.String]))], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].Unbox<string>();
				return Value.String(string.Join(separator, arguments[1].RunOperation(Mangler.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>())));
			});
		});
		module.DeclareClass(Types.Sequence, ["Content"], Types.Any, typeof(Value), static (type, generics) =>
		{
			type.DeclareOperation("next", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.Unbox<Sequence>().Next());
			});
			type.DeclareOperation("current", [], generics[0].Name, static (@this, arguments, scope, range) =>
			{
				return @this.Unbox<Sequence>().ReadCurrent(range);
			});
		});
		module.DeclareClass(Types.ImmutableArray, ["Content"], Types.Any, typeof(Value), static (type, generics) =>
		{
			type.DeclareOperation(Mangler.Operator(Operators.Spread), [], Mangler.Generics(Types.Sequence, [generics[0].Name]), (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.Unbox<Value[]>();
				return Value.Sequence(generics[0].Name, new Sequence(elements));
			});
			type.DeclareNative<Value, double, Range<Position>, Value>(Operators.Indexer, [new("index", Types.Number)], generics[0].Name, static (@this, index, range) => @this.ReadElement(index, range));
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				IEnumerable<Value> elements = @this.RunOperation(Mangler.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				IEnumerable<string> strings = elements.Select(value => value.RunOperation("to_string", [], scope, range).Unbox<string>());
				return Value.String(Mangler.Collection(strings));
			});
			type.DeclareNative<Value, double>("length", [], Types.Number, static @this => @this.Unbox<Value[]>().Length);
			type.DeclareOperation("contains", [new("value", generics[0].Name)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				IEnumerable<Value> elements = @this.RunOperation(Mangler.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				return Value.Boolean(elements.Any(element => element.RunOperation(Mangler.Operator(Operators.Equal), [arguments[0]], scope, range).Unbox<bool>()));
			});
			type.DeclareOperation("index_of", [new("value", generics[0].Name)], $"{Types.Number}{Operators.Question}", static (@this, arguments, scope, range) =>
			{
				IEnumerable<Value> elements = @this.RunOperation(Mangler.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				int index = 0;
				foreach (Value element in elements)
				{
					if (element.RunOperation(Mangler.Operator(Operators.Equal), [arguments[0]], scope, range).Unbox<bool>()) return Value.Number(index);
					index++;
				}
				return Value.Null;
			});
			type.DeclareOperation("index_of", [new("value", generics[0].Name), new("start", Types.Number)], $"{Types.Number}{Operators.Question}", static (@this, arguments, scope, range) =>
			{
				int length = (int) @this.RunOperation("length", [], scope, range).Unbox<double>();
				double start = arguments[1].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > length) throw new OutOfRangeIssue(start, length + 1, range);
				IEnumerable<Value> elements = @this.RunOperation(Mangler.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				int index = (int) start;
				foreach (Value element in elements.Skip(index))
				{
					if (element.RunOperation(Mangler.Operator(Operators.Equal), [arguments[0]], scope, range).Unbox<bool>()) return Value.Number(index);
					index++;
				}
				return Value.Null;
			});
			type.DeclareOperation("last_index_of", [new("value", generics[0].Name)], $"{Types.Number}{Operators.Question}", static (@this, arguments, scope, range) =>
			{
				int length = (int) @this.RunOperation("length", [], scope, range).Unbox<double>();
				for (int index = length - 1; index >= 0; index--)
				{
					Value element = @this.RunOperation(Operators.Indexer, [Value.Number(index)], scope, range);
					if (element.RunOperation(Mangler.Operator(Operators.Equal), [arguments[0]], scope, range).Unbox<bool>()) return Value.Number(index);
				}
				return Value.Null;
			});
			type.DeclareOperation("last_index_of", [new("value", generics[0].Name), new("start", Types.Number)], $"{Types.Number}{Operators.Question}", static (@this, arguments, scope, range) =>
			{
				int length = (int) @this.RunOperation("length", [], scope, range).Unbox<double>();
				double start = arguments[1].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start >= length) throw new OutOfRangeIssue(start, length, range);
				for (int index = (int) start; index >= 0; index--)
				{
					Value element = @this.RunOperation(Operators.Indexer, [Value.Number(index)], scope, range);
					if (element.RunOperation(Mangler.Operator(Operators.Equal), [arguments[0]], scope, range).Unbox<bool>()) return Value.Number(index);
				}
				return Value.Null;
			});
			type.DeclareOperation("slice", [new("start", Types.Number)], Mangler.Generics(Types.Array, [generics[0].Name]), (@this, arguments, scope, range) =>
			{
				int length = (int) @this.RunOperation("length", [], scope, range).Unbox<double>();
				double start = arguments[0].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > length) throw new OutOfRangeIssue($"Index {Value.Format(start, "R")}", 0, length + 1, range);
				IEnumerable<Value> elements = @this.RunOperation(Mangler.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				return Value.Array(generics[0].Name, [.. elements.Skip((int) start)]);
			});
			type.DeclareOperation("slice", [new("start", Types.Number), new("end", Types.Number)], Mangler.Generics(Types.Array, [generics[0].Name]), (@this, arguments, scope, range) =>
			{
				int length = (int) @this.RunOperation("length", [], scope, range).Unbox<double>();
				double start = arguments[0].Unbox<double>();
				double end = arguments[1].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > length) throw new OutOfRangeIssue($"Index {Value.Format(start, "R")}", 0, length + 1, range);
				if (!double.IsInteger(end) || end < start || end > length) throw new OutOfRangeIssue($"Index {Value.Format(end, "R")}", (int) start, length + 1, range);
				IEnumerable<Value> elements = @this.RunOperation(Mangler.Operator(Operators.Spread), [], scope, range).Unbox<Sequence>().ReadRest();
				return Value.Array(generics[0].Name, [.. elements.Skip((int) start).Take((int) (end - start))]);
			});
		});
		module.DeclareClass(Types.Array, ["Content"], Mangler.Generics(Types.ImmutableArray, ["Content"]), typeof(Value), static (type, generics) =>
		{
			type.DeclareNative<Value, double, Value, Range<Position>, Value>(Operators.Indexer, [new("index", Types.Number), new("value", generics[0].Name)], Types.Null, static (@this, index, value, range) => @this.WriteElement(index, value, range));
			type.DeclareOperation("reverse", [], Types.Null, static (@this, arguments, scope, range) =>
			{
				Array.Reverse(@this.Unbox<Value[]>());
				return Value.Null;
			});
			type.DeclareOperation("sort", [], Types.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.Unbox<Value[]>();
				PriorityQueue<Value, Value> queue = new(Comparer<Value>.Create((left, right) =>
				{
					// nan is neither less nor greater than any number, which breaks the sort; C# order puts it first.
					if (left.Content is double number && right.Content is double other) return number.CompareTo(other);
					if (left.RunOperation(Mangler.Operator(Operators.Less), [right], scope, range).Unbox<bool>()) return -1;
					if (right.RunOperation(Mangler.Operator(Operators.Less), [left], scope, range).Unbox<bool>()) return 1;
					return 0;
				}));
				queue.EnqueueRange(elements.Select(element => (element, element)));
				for (int index = 0; index < elements.Length; index++) elements[index] = queue.Dequeue();
				return Value.Null;
			});
			type.DeclareOperation("fill", [new("value", generics[0].Name)], Types.Null, static (@this, arguments, scope, range) =>
			{
				Array.Fill(@this.Unbox<Value[]>(), arguments[0]);
				return Value.Null;
			});
			type.DeclareOperation("fill", [new("value", generics[0].Name), new("start", Types.Number)], Types.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.Unbox<Value[]>();
				return @this.RunOperation("fill", [arguments[0], arguments[1], Value.Number(elements.Length)], scope, range);
			});
			type.DeclareOperation("fill", [new("value", generics[0].Name), new("start", Types.Number), new("end", Types.Number)], Types.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.Unbox<Value[]>();
				double start = arguments[1].Unbox<double>();
				double end = arguments[2].Unbox<double>();
				if (!double.IsInteger(start) || start < 0 || start > elements.Length) throw new OutOfRangeIssue($"Index {Value.Format(start, "R")}", 0, elements.Length + 1, range);
				if (!double.IsInteger(end) || end < start || end > elements.Length) throw new OutOfRangeIssue($"Index {Value.Format(end, "R")}", (int) start, elements.Length + 1, range);
				Array.Fill(elements, arguments[0], (int) start, (int) (end - start));
				return Value.Null;
			});
			type.DeclareNative<Value, double, double, Range<Position>, Value>("swap", [new("first", Types.Number), new("second", Types.Number)], Types.Null, static (@this, first, second, range) => @this.Swap(first, second, range));
			type.DeclareStatic("filled", [new("length", Types.Number), new("value", generics[0].Name)], Mangler.Generics(Types.Array, [generics[0].Name]), (arguments, scope, range) =>
			{
				double length = arguments[0].Unbox<double>();
				if (!double.IsInteger(length) || length < 0 || length >= int.MaxValue) throw new OutOfRangeIssue($"Length {Value.Format(length, "R")}", 0, int.MaxValue, range);
				Value[] result = new Value[(int) length];
				Array.Fill(result, arguments[1]);
				return Value.Array(generics[0].Name, result);
			});
		});
		module.DeclareClass(Types.Function, [], Types.Any, typeof(Value), static (type, _) =>
		{
		});
		module.DeclareClass(Types.Type, [], Types.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				Class value = @this.Unbox<Class>();
				return Value.String(value.Name);
			});
		});
		module.DeclareClass(Types.Template, [], Types.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				Template value = @this.Unbox<Template>();
				return Value.String(value.Name);
			});
		});
		module.DeclareClass(Types.Iterator, [], Types.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareStatic("range", [new("maximum", Types.Number)], Mangler.Generics(Types.Sequence, [Types.Number]), static (arguments, scope, range) =>
			{
				double maximum = arguments[0].Unbox<double>();
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => (double) count).TakeWhile(number => number < maximum).Select(number => Value.Number(number)));
				return Value.Sequence(Types.Number, sequence);
			});
			type.DeclareStatic("range", [new("minimum", Types.Number), new("maximum", Types.Number)], Mangler.Generics(Types.Sequence, [Types.Number]), static (arguments, scope, range) =>
			{
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count).TakeWhile(number => number < maximum).Select(number => Value.Number(number)));
				return Value.Sequence(Types.Number, sequence);
			});
			type.DeclareStatic("range", [new("minimum", Types.Character), new("maximum", Types.Character)], Mangler.Generics(Types.Sequence, [Types.Character]), static (arguments, scope, range) =>
			{
				char minimum = arguments[0].Unbox<char>();
				char maximum = arguments[1].Unbox<char>();
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count).TakeWhile(code => code < maximum).Select(code => Value.Character((char) code)));
				return Value.Sequence(Types.Character, sequence);
			});
			type.DeclareStatic("range", [new("minimum", Types.Number), new("maximum", Types.Number), new("step", Types.Number)], Mangler.Generics(Types.Sequence, [Types.Number]), static (arguments, scope, range) =>
			{
				double minimum = arguments[0].Unbox<double>();
				double maximum = arguments[1].Unbox<double>();
				double step = arguments[2].Unbox<double>();
				if (step == 0 || !double.IsFinite(step)) throw new InvalidArgumentIssue("step", "must be a finite number other than 0", range);
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count * step).TakeWhile(number => (step > 0 && number < maximum) || (step < 0 && number > maximum)).Select(number => Value.Number(number)));
				return Value.Sequence(Types.Number, sequence);
			});
			type.DeclareStatic("range", [new("minimum", Types.Character), new("maximum", Types.Character), new("step", Types.Number)], Mangler.Generics(Types.Sequence, [Types.Character]), static (arguments, scope, range) =>
			{
				char minimum = arguments[0].Unbox<char>();
				char maximum = arguments[1].Unbox<char>();
				double step = arguments[2].Unbox<double>();
				if (!double.IsInteger(step)) throw new InvalidArgumentIssue("step", "must be a whole number", range);
				if (step == 0 || !double.IsFinite(step)) throw new InvalidArgumentIssue("step", "must be a finite number other than 0", range);
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count * step).TakeWhile(code => (step > 0 && code < maximum) || (step < 0 && code > maximum)).Select(code => Value.Character((char) code)));
				return Value.Sequence(Types.Character, sequence);
			});
		});
	}
}
