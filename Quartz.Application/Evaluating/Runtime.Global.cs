using System.Globalization;
using System.Runtime.ExceptionServices;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;
using static System.Math;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

public partial class Runtime
{
	private static void DeclareGlobal(ModuleBuilder module)
	{
		module.DeclareClass(Types.Any, [], null, static (type, _) =>
		{
			type.DeclareOperation($"[{Operators.Equal}]", [new("other", Types.Any)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value other = arguments[0];
				Value isEqual = @this.RunOperation("is_equal", [other], scope, range);
				return isEqual;
			});
			type.DeclareOperation($"[{Operators.NotEqual}]", [new("other", Types.Any)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value other = arguments[0];
				Value isEqual = @this.RunOperation($"[{Operators.Equal}]", [other], scope, range);
				Value isNotEqual = isEqual.RunOperation($"[{Operators.Not}]", [], scope, range);
				return isNotEqual;
			});
			type.DeclareOperation("is_equal", [new("other", Types.Any)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value other = arguments[0];
				object left = @this.Content;
				object right = other.Content;
				bool result = left.Equals(right);
				return result ? Value.True : Value.False;
			});
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return new Value<string>(Types.String, $"[instance {@this.Tag}]");
			});
		});
		module.DeclareClass(Types.Null, [], Types.Any, static (type, _) =>
		{
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return new Value<string>(Types.String, Keywords.Null);
			});
		});
		module.DeclareClass(Types.Nullable, ["Content"], Types.Any, static (type, generics) =>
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
		module.DeclareClass(Types.Boolean, [], Types.Any, static (type, _) =>
		{
			type.DeclareOperation($"[{Operators.Not}]", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				bool result = !@this.As<bool>().Content;
				return result ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.And}]", [new("other", Types.Boolean)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value<bool> other = arguments[0].As<bool>();
				bool result = @this.As<bool>().Content && other.Content;
				return result ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.Or}]", [new("other", Types.Boolean)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value<bool> other = arguments[0].As<bool>();
				bool result = @this.As<bool>().Content || other.Content;
				return result ? Value.True : Value.False;
			});
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				bool result = @this.As<bool>().Content;
				return new Value<string>(Types.String, result ? Keywords.True : Keywords.False);
			});
		});
		module.DeclareClass(Types.Number, [], Types.Any, static (type, _) =>
		{
			type.DeclareOperation($"[{Operators.Plus}]", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				double result = +@this.As<double>().Content;
				return new Value<double>(Types.Number, result);
			});
			type.DeclareOperation($"[{Operators.Plus}]", [new("other", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				double result = @this.As<double>().Content + other.Content;
				return new Value<double>(Types.Number, result);
			});
			type.DeclareOperation($"[{Operators.Minus}]", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				double result = -@this.As<double>().Content;
				return new Value<double>(Types.Number, result);
			});
			type.DeclareOperation($"[{Operators.Minus}]", [new("other", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				double result = @this.As<double>().Content - other.Content;
				return new Value<double>(Types.Number, result);
			});
			type.DeclareOperation($"[{Operators.Multiply}]", [new("other", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				double result = @this.As<double>().Content * other.Content;
				return new Value<double>(Types.Number, result);
			});
			type.DeclareOperation($"[{Operators.Divide}]", [new("other", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				double result = @this.As<double>().Content / other.Content;
				return new Value<double>(Types.Number, result);
			});
			type.DeclareOperation($"[{Operators.Modulo}]", [new("other", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				double result = @this.As<double>().Content % other.Content;
				return new Value<double>(Types.Number, result);
			});
			type.DeclareOperation($"[{Operators.Less}]", [new("other", Types.Number)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				bool result = @this.As<double>().Content < other.Content;
				return result ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.LessOrEqual}]", [new("other", Types.Number)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				Value<bool> isLess = @this.RunOperation($"[{Operators.Less}]", [other], scope, range).As<bool>();
				if (isLess.Content) return Value.True;
				Value<bool> isEqual = @this.RunOperation($"[{Operators.Equal}]", [other], scope, range).As<bool>();
				return isEqual.Content ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.Greater}]", [new("other", Types.Number)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				bool result = @this.As<double>().Content > other.Content;
				return result ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.GreaterOrEqual}]", [new("other", Types.Number)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				Value<bool> isGreater = @this.RunOperation($"[{Operators.Greater}]", [other], scope, range).As<bool>();
				if (isGreater.Content) return Value.True;
				Value<bool> isEqual = @this.RunOperation($"[{Operators.Equal}]", [other], scope, range).As<bool>();
				return isEqual.Content ? Value.True : Value.False;
			});
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				string result = @this.As<double>().Content.ToString(CultureInfo.InvariantCulture);
				return new Value<string>(Types.String, result);
			});
			type.DeclareOperation("is_integer", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(double.IsInteger(@this.As<double>().Content));
			});
			type.DeclareOperation("is_finite", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(double.IsFinite(@this.As<double>().Content));
			});
			type.DeclareOperation("is_nan", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(double.IsNaN(@this.As<double>().Content));
			});
			type.DeclareOperation("to_fixed", [new("digits", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				int digits = (int) arguments[0].As<double>().Content;
				if (digits < 0 || digits > 100) throw new OutOfRangeIssue($"Digits {digits}", 0, 101, range);
				string result = @this.As<double>().Content.ToString($"F{digits}", CultureInfo.InvariantCulture);
				return new Value<string>(Types.String, result);
			});
			type.DeclareOperation("clamp", [new("min", Types.Number), new("max", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double min = arguments[0].As<double>().Content;
				double max = arguments[1].As<double>().Content;
				return new Value<double>(Types.Number, Math.Min(Math.Max(@this.As<double>().Content, min), max));
			});
			type.DeclareOperation("snap", [new("step", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double step = arguments[0].As<double>().Content;
				return new Value<double>(Types.Number, Math.Round(@this.As<double>().Content / step, MidpointRounding.AwayFromZero) * step);
			});
			type.DeclareOperation("mod", [new("length", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double length = arguments[0].As<double>().Content;
				return new Value<double>(Types.Number, Wrap(@this.As<double>().Content, length));
			});
			type.DeclareOperation("mod", [new("start", Types.Number), new("length", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double start = arguments[0].As<double>().Content;
				double length = arguments[1].As<double>().Content;
				return new Value<double>(Types.Number, Wrap(@this.As<double>().Content - start, length) + start);
			});
			type.DeclareOperation("lerp", [new("min", Types.Number), new("max", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double min = arguments[0].As<double>().Content;
				double max = arguments[1].As<double>().Content;
				return new Value<double>(Types.Number, (@this.As<double>().Content - min) / (max - min));
			});
			type.DeclareOperation("lerp", [new("from_min", Types.Number), new("from_max", Types.Number), new("to_min", Types.Number), new("to_max", Types.Number)], Types.Number, static (@this, arguments, scope, range) =>
			{
				double ratio = @this.RunOperation("lerp", [arguments[0], arguments[1]], scope, range).As<double>().Content;
				double min = arguments[2].As<double>().Content;
				double max = arguments[3].As<double>().Content;
				return new Value<double>(Types.Number, min + (max - min) * ratio);
			});
			type.DeclareOperation("to_character", [], Types.Character, static (@this, arguments, scope, range) =>
			{
				return CreateCharacter(@this.As<double>().Content, range);
			});
			type.DeclareStatic("max_value", [], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, double.MaxValue);
			});
			type.DeclareStatic("min_value", [], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, double.MinValue);
			});
			type.DeclareStatic("epsilon", [], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, double.BitIncrement(1) - 1);
			});
			type.DeclareStatic("infinity", [], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, double.PositiveInfinity);
			});
			type.DeclareStatic("nan", [], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, double.NaN);
			});
		});
		module.DeclareClass(Types.Character, [], Types.Any, static (type, _) =>
		{
			type.DeclareOperation($"[{Operators.Plus}]", [new("offset", Types.Number)], Types.Character, static (@this, arguments, scope, range) =>
			{
				return CreateCharacter(@this.As<char>().Content + arguments[0].As<double>().Content, range);
			});
			type.DeclareOperation($"[{Operators.Plus}]", [new("other", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				string result = string.Concat(@this.As<char>().Content, arguments[0].As<char>().Content);
				return new Value<string>(Types.String, result);
			});
			type.DeclareOperation($"[{Operators.Plus}]", [new("other", Types.String)], Types.String, static (@this, arguments, scope, range) =>
			{
				Value<string> other = arguments[0].As<string>();
				string result = @this.As<char>().Content.ToString() + other.Content;
				return new Value<string>(Types.String, result);
			});
			type.DeclareOperation($"[{Operators.Minus}]", [new("offset", Types.Number)], Types.Character, static (@this, arguments, scope, range) =>
			{
				return CreateCharacter(@this.As<char>().Content - arguments[0].As<double>().Content, range);
			});
			type.DeclareOperation($"[{Operators.Minus}]", [new("other", Types.Character)], Types.Number, static (@this, arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, @this.As<char>().Content - arguments[0].As<char>().Content);
			});
			type.DeclareOperation($"[{Operators.Less}]", [new("other", Types.Character)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				char other = arguments[0].As<char>().Content;
				return @this.As<char>().Content < other ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.LessOrEqual}]", [new("other", Types.Character)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				char other = arguments[0].As<char>().Content;
				return @this.As<char>().Content <= other ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.Greater}]", [new("other", Types.Character)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				char other = arguments[0].As<char>().Content;
				return @this.As<char>().Content > other ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.GreaterOrEqual}]", [new("other", Types.Character)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				char other = arguments[0].As<char>().Content;
				return @this.As<char>().Content >= other ? Value.True : Value.False;
			});
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return new Value<string>(Types.String, @this.As<char>().Content.ToString());
			});
			type.DeclareOperation("to_number", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, (double) @this.As<char>().Content);
			});
			type.DeclareOperation("is_digit", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(char.IsDigit(@this.As<char>().Content));
			});
			type.DeclareOperation("is_letter", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(char.IsLetter(@this.As<char>().Content));
			});
			type.DeclareOperation("is_letter_or_digit", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(char.IsLetterOrDigit(@this.As<char>().Content));
			});
			type.DeclareOperation("is_whitespace", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(char.IsWhiteSpace(@this.As<char>().Content));
			});
			type.DeclareOperation("is_upper", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(char.IsUpper(@this.As<char>().Content));
			});
			type.DeclareOperation("is_lower", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(char.IsLower(@this.As<char>().Content));
			});
			type.DeclareOperation("to_upper", [], Types.Character, static (@this, arguments, scope, range) =>
			{
				return new Value<char>(Types.Character, char.ToUpperInvariant(@this.As<char>().Content));
			});
			type.DeclareOperation("to_lower", [], Types.Character, static (@this, arguments, scope, range) =>
			{
				return new Value<char>(Types.Character, char.ToLowerInvariant(@this.As<char>().Content));
			});
			type.DeclareOperation("repeat", [new("count", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				int count = (int) arguments[0].As<double>().Content;
				if (count < 0) throw new OutOfRangeIssue($"Count {count}", 0, int.MaxValue, range);
				return new Value<string>(Types.String, new string(@this.As<char>().Content, count));
			});
		});
		module.DeclareClass(Types.String, [], $"{Types.Array}<{Types.Character}>", static (type, _) =>
		{
			type.DeclareOperation($"[{Operators.Spread}]", [], $"{Types.Sequence}<{Types.Character}>", (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				IEnumerator<Value> enumerator = text.Select(character => new Value<char>(Types.Character, character)).GetEnumerator();
				return new Value<IEnumerator<Value>>($"{Types.Sequence}<{Types.Character}>", enumerator);
			});
			type.DeclareOperation(Operators.Indexer, [new("index", Types.Number)], Types.Character, static (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				int index = (int) arguments[0].As<double>().Content;
				if (index < 0 || index >= text.Length) throw new OutOfRangeIssue(index, text.Length, range);
				return new Value<char>(Types.Character, text[index]);
			});
			type.DeclareOperation(Operators.Indexer, [new("index", Types.Number), new("value", Types.Character)], Types.Null, static (@this, arguments, scope, range) =>
			{
				throw new ImmutableAssignmentIssue(Types.String, range);
			});
			type.DeclareOperation($"[{Operators.Plus}]", [new("other", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				Value<char> other = arguments[0].As<char>();
				string result = @this.As<string>().Content + other.Content;
				return new Value<string>(Types.String, result);
			});
			type.DeclareOperation($"[{Operators.Plus}]", [new("other", Types.String)], Types.String, static (@this, arguments, scope, range) =>
			{
				Value<string> other = arguments[0].As<string>();
				string result = @this.As<string>().Content + other.Content;
				return new Value<string>(Types.String, result);
			});
			type.DeclareOperation($"[{Operators.Less}]", [new("other", Types.String)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(string.CompareOrdinal(@this.As<string>().Content, arguments[0].As<string>().Content) < 0);
			});
			type.DeclareOperation($"[{Operators.LessOrEqual}]", [new("other", Types.String)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(string.CompareOrdinal(@this.As<string>().Content, arguments[0].As<string>().Content) <= 0);
			});
			type.DeclareOperation($"[{Operators.Greater}]", [new("other", Types.String)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(string.CompareOrdinal(@this.As<string>().Content, arguments[0].As<string>().Content) > 0);
			});
			type.DeclareOperation($"[{Operators.GreaterOrEqual}]", [new("other", Types.String)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(string.CompareOrdinal(@this.As<string>().Content, arguments[0].As<string>().Content) >= 0);
			});
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return @this;
			});
			type.DeclareOperation("length", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				return new Value<double>(Types.Number, text.Length);
			});
			type.DeclareOperation("is_empty", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(@this.As<string>().Content.Length == 0);
			});
			type.DeclareOperation("is_whitespace", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(string.IsNullOrWhiteSpace(@this.As<string>().Content));
			});
			type.DeclareOperation("to_upper", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return new Value<string>(Types.String, @this.As<string>().Content.ToUpperInvariant());
			});
			type.DeclareOperation("to_lower", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return new Value<string>(Types.String, @this.As<string>().Content.ToLowerInvariant());
			});
			type.DeclareOperation("trim", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return new Value<string>(Types.String, @this.As<string>().Content.Trim());
			});
			type.DeclareOperation("trim", [new("value", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				return new Value<string>(Types.String, @this.As<string>().Content.Trim(arguments[0].As<char>().Content));
			});
			type.DeclareOperation("trim_start", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return new Value<string>(Types.String, @this.As<string>().Content.TrimStart());
			});
			type.DeclareOperation("trim_start", [new("value", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				return new Value<string>(Types.String, @this.As<string>().Content.TrimStart(arguments[0].As<char>().Content));
			});
			type.DeclareOperation("trim_end", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return new Value<string>(Types.String, @this.As<string>().Content.TrimEnd());
			});
			type.DeclareOperation("trim_end", [new("value", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				return new Value<string>(Types.String, @this.As<string>().Content.TrimEnd(arguments[0].As<char>().Content));
			});
			type.DeclareOperation("contains", [new("value", Types.String)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(@this.As<string>().Content.Contains(arguments[0].As<string>().Content, StringComparison.Ordinal));
			});
			type.DeclareOperation("starts_with", [new("value", Types.Character)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(@this.As<string>().Content.StartsWith(arguments[0].As<char>().Content));
			});
			type.DeclareOperation("starts_with", [new("value", Types.String)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(@this.As<string>().Content.StartsWith(arguments[0].As<string>().Content, StringComparison.Ordinal));
			});
			type.DeclareOperation("ends_with", [new("value", Types.Character)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(@this.As<string>().Content.EndsWith(arguments[0].As<char>().Content));
			});
			type.DeclareOperation("ends_with", [new("value", Types.String)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(@this.As<string>().Content.EndsWith(arguments[0].As<string>().Content, StringComparison.Ordinal));
			});
			type.DeclareOperation("index_of", [new("value", Types.String)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				return CreateIndex(@this.As<string>().Content.IndexOf(arguments[0].As<string>().Content, StringComparison.Ordinal));
			});
			type.DeclareOperation("index_of", [new("value", Types.String), new("start", Types.Number)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				int start = (int) arguments[1].As<double>().Content;
				if (start < 0 || start > text.Length) throw new OutOfRangeIssue(start, text.Length + 1, range);
				return CreateIndex(text.IndexOf(arguments[0].As<string>().Content, start, StringComparison.Ordinal));
			});
			type.DeclareOperation("last_index_of", [new("value", Types.String)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				return CreateIndex(@this.As<string>().Content.LastIndexOf(arguments[0].As<string>().Content, StringComparison.Ordinal));
			});
			type.DeclareOperation("last_index_of", [new("value", Types.String), new("start", Types.Number)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				string value = arguments[0].As<string>().Content;
				int start = (int) arguments[1].As<double>().Content;
				if (start < 0 || start > text.Length) throw new OutOfRangeIssue(start, text.Length + 1, range);
				string head = text.Substring(0, Math.Min(start + value.Length, text.Length));
				return CreateIndex(head.LastIndexOf(value, StringComparison.Ordinal));
			});
			type.DeclareOperation("slice", [new("start", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				int start = (int) arguments[0].As<double>().Content;
				ValidateSlice(start, text.Length, text.Length, range);
				return new Value<string>(Types.String, text.Substring(start));
			});
			type.DeclareOperation("slice", [new("start", Types.Number), new("end", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				int start = (int) arguments[0].As<double>().Content;
				int end = (int) arguments[1].As<double>().Content;
				ValidateSlice(start, end, text.Length, range);
				return new Value<string>(Types.String, text.Substring(start, end - start));
			});
			type.DeclareOperation("replace", [new("pattern", Types.Character), new("replacement", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				string result = @this.As<string>().Content.Replace(arguments[0].As<char>().Content, arguments[1].As<char>().Content);
				return new Value<string>(Types.String, result);
			});
			type.DeclareOperation("replace", [new("pattern", Types.String), new("replacement", Types.String)], Types.String, static (@this, arguments, scope, range) =>
			{
				string pattern = arguments[0].As<string>().Content;
				string replacement = arguments[1].As<string>().Content;
				if (pattern.Length == 0) throw new InvalidArgumentIssue("pattern", "must not be empty", range);
				return new Value<string>(Types.String, @this.As<string>().Content.Replace(pattern, replacement, StringComparison.Ordinal));
			});
			type.DeclareOperation("repeat", [new("count", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				int count = (int) arguments[0].As<double>().Content;
				if (count < 0) throw new OutOfRangeIssue($"Count {count}", 0, int.MaxValue, range);
				return new Value<string>(Types.String, string.Concat(Enumerable.Repeat(@this.As<string>().Content, count)));
			});
			type.DeclareOperation("pad_start", [new("length", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("pad_start", [arguments[0], new Value<char>(Types.Character, ' ')], scope, range);
			});
			type.DeclareOperation("pad_start", [new("length", Types.Number), new("padding", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].As<double>().Content;
				if (length < 0) throw new OutOfRangeIssue($"Length {length}", 0, int.MaxValue, range);
				return new Value<string>(Types.String, @this.As<string>().Content.PadLeft(length, arguments[1].As<char>().Content));
			});
			type.DeclareOperation("pad_end", [new("length", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("pad_end", [arguments[0], new Value<char>(Types.Character, ' ')], scope, range);
			});
			type.DeclareOperation("pad_end", [new("length", Types.Number), new("padding", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].As<double>().Content;
				if (length < 0) throw new OutOfRangeIssue($"Length {length}", 0, int.MaxValue, range);
				return new Value<string>(Types.String, @this.As<string>().Content.PadRight(length, arguments[1].As<char>().Content));
			});
			type.DeclareOperation("split", [new("separator", Types.Character)], $"{Types.Array}<{Types.String}>", static (@this, arguments, scope, range) =>
			{
				return CreateTexts(@this.As<string>().Content.Split(arguments[0].As<char>().Content));
			});
			type.DeclareOperation("split", [new("separator", Types.String)], $"{Types.Array}<{Types.String}>", static (@this, arguments, scope, range) =>
			{
				return CreateTexts(@this.As<string>().Content.Split(arguments[0].As<string>().Content));
			});
			type.DeclareOperation("split", [new("separator", Types.Character), new("count", Types.Number)], $"{Types.Array}<{Types.String}>", static (@this, arguments, scope, range) =>
			{
				int count = ReadCount(arguments[1], range);
				return CreateTexts(@this.As<string>().Content.Split(arguments[0].As<char>().Content, count));
			});
			type.DeclareOperation("split", [new("separator", Types.String), new("count", Types.Number)], $"{Types.Array}<{Types.String}>", static (@this, arguments, scope, range) =>
			{
				int count = ReadCount(arguments[1], range);
				return CreateTexts(@this.As<string>().Content.Split(arguments[0].As<string>().Content, count));
			});
			type.DeclareOperation("to_number", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				if (!double.TryParse(@this.As<string>().Content, NumberStyles.Float, CultureInfo.InvariantCulture, out double result)) throw new InvalidCastIssue(Types.String, Types.Number, range);
				return new Value<double>(Types.Number, result);
			});
		});
		module.DeclareClass(Types.Sequence, ["Content"], Types.Any, static (type, generics) =>
		{
			type.DeclareOperation("next", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				IEnumerator<Value> enumerator = @this.As<IEnumerator<Value>>().Content;
				return enumerator.MoveNext() ? Value.True : Value.False;
			});
			type.DeclareOperation("current", [], generics[0].Name, static (@this, arguments, scope, range) =>
			{
				IEnumerator<Value> enumerator = @this.As<IEnumerator<Value>>().Content;
				return enumerator.Current;
			});
		});
		module.DeclareClass(Types.Array, ["Content"], Types.Any, static (type, generics) =>
		{
			type.DeclareOperation($"[{Operators.Spread}]", [], $"{Types.Sequence}<{generics[0].Name}>", (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.As<Value[]>().Content;
				IEnumerator<Value> enumerator = elements.AsEnumerable().GetEnumerator();
				return new Value<IEnumerator<Value>>($"{Types.Sequence}<{generics[0].Name}>", enumerator);
			});
			type.DeclareOperation(Operators.Indexer, [new("index", Types.Number)], generics[0].Name, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.As<Value[]>().Content;
				int index = (int) arguments[0].As<double>().Content;
				if (index < 0 || index >= elements.Length) throw new OutOfRangeIssue(index, elements.Length, range);
				return elements[index];
			});
			type.DeclareOperation(Operators.Indexer, [new("index", Types.Number), new("value", generics[0].Name)], Types.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.As<Value[]>().Content;
				int index = (int) arguments[0].As<double>().Content;
				Value value = arguments[1];
				if (index < 0 || index >= elements.Length) throw new OutOfRangeIssue(index, elements.Length, range);
				elements[index] = value;
				return Value.Null;
			});
			type.DeclareOperation($"[{Operators.Plus}]", [new("other", generics[0].Name)], $"{Types.Array}<{generics[0].Name}>", (@this, arguments, scope, range) =>
			{
				Value[] elements = [.. ReadElements(@this), arguments[0]];
				return new Value<Value[]>($"{Types.Array}<{generics[0].Name}>", elements);
			});
			type.DeclareOperation($"[{Operators.Plus}]", [new("other", $"{Types.Array}<{generics[0].Name}>")], $"{Types.Array}<{generics[0].Name}>", (@this, arguments, scope, range) =>
			{
				Value[] elements = [.. ReadElements(@this), .. ReadElements(arguments[0])];
				return new Value<Value[]>($"{Types.Array}<{generics[0].Name}>", elements);
			});
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.As<Value[]>().Content;
				IEnumerable<string> strings = elements.Select(value => value.RunOperation("to_string", [], scope, range).As<string>().Content);
				return new Value<string>(Types.String, Mangler.Collection(strings));
			});
			type.DeclareOperation("length", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.As<Value[]>().Content;
				return new Value<double>(Types.Number, elements.Length);
			});
			type.DeclareOperation("contains", [new("value", generics[0].Name)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadElements(@this);
				return CreateBoolean(elements.Any(element => IsEqual(element, arguments[0], scope, range)));
			});
			type.DeclareOperation("index_of", [new("value", generics[0].Name)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadElements(@this);
				return CreateIndex(Array.FindIndex(elements, element => IsEqual(element, arguments[0], scope, range)));
			});
			type.DeclareOperation("index_of", [new("value", generics[0].Name), new("start", Types.Number)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadElements(@this);
				int start = (int) arguments[1].As<double>().Content;
				if (start < 0 || start > elements.Length) throw new OutOfRangeIssue(start, elements.Length + 1, range);
				return CreateIndex(Array.FindIndex(elements, start, element => IsEqual(element, arguments[0], scope, range)));
			});
			type.DeclareOperation("last_index_of", [new("value", generics[0].Name)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadElements(@this);
				return CreateIndex(Array.FindLastIndex(elements, element => IsEqual(element, arguments[0], scope, range)));
			});
			type.DeclareOperation("last_index_of", [new("value", generics[0].Name), new("start", Types.Number)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadElements(@this);
				int start = (int) arguments[1].As<double>().Content;
				if (start < 0 || start >= elements.Length) throw new OutOfRangeIssue(start, elements.Length, range);
				return CreateIndex(Array.FindLastIndex(elements, start, element => IsEqual(element, arguments[0], scope, range)));
			});
			type.DeclareOperation("reverse", [], Types.Null, static (@this, arguments, scope, range) =>
			{
				Array.Reverse(ReadMutable(@this, range));
				return Value.Null;
			});
			type.DeclareOperation("sort", [], Types.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadMutable(@this, range);
				int Compare(Value left, Value right)
				{
					if (IsLess(left, right, scope, range)) return -1;
					if (IsLess(right, left, scope, range)) return 1;
					return 0;
				}
				// Array.Sort wraps every exception of the comparison in InvalidOperationException.
				try
				{
					Array.Sort(elements, Compare);
				}
				catch (InvalidOperationException exception) when (exception.InnerException is Issue issue)
				{
					ExceptionDispatchInfo.Throw(issue);
				}
				return Value.Null;
			});
			type.DeclareOperation("fill", [new("value", generics[0].Name)], Types.Null, static (@this, arguments, scope, range) =>
			{
				Array.Fill(ReadMutable(@this, range), arguments[0]);
				return Value.Null;
			});
			type.DeclareOperation("fill", [new("value", generics[0].Name), new("start", Types.Number)], Types.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadMutable(@this, range);
				return @this.RunOperation("fill", [arguments[0], arguments[1], new Value<double>(Types.Number, elements.Length)], scope, range);
			});
			type.DeclareOperation("fill", [new("value", generics[0].Name), new("start", Types.Number), new("end", Types.Number)], Types.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadMutable(@this, range);
				int start = (int) arguments[1].As<double>().Content;
				int end = (int) arguments[2].As<double>().Content;
				ValidateSlice(start, end, elements.Length, range);
				Array.Fill(elements, arguments[0], start, end - start);
				return Value.Null;
			});
			type.DeclareOperation("swap", [new("first", Types.Number), new("second", Types.Number)], Types.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadMutable(@this, range);
				int first = (int) arguments[0].As<double>().Content;
				int second = (int) arguments[1].As<double>().Content;
				if (first < 0 || first >= elements.Length) throw new OutOfRangeIssue(first, elements.Length, range);
				if (second < 0 || second >= elements.Length) throw new OutOfRangeIssue(second, elements.Length, range);
				(elements[first], elements[second]) = (elements[second], elements[first]);
				return Value.Null;
			});
			type.DeclareOperation("slice", [new("start", Types.Number)], $"{Types.Array}<{generics[0].Name}>", (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadElements(@this);
				int start = (int) arguments[0].As<double>().Content;
				ValidateSlice(start, elements.Length, elements.Length, range);
				return new Value<Value[]>($"{Types.Array}<{generics[0].Name}>", [.. elements.Skip(start)]);
			});
			type.DeclareOperation("slice", [new("start", Types.Number), new("end", Types.Number)], $"{Types.Array}<{generics[0].Name}>", (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadElements(@this);
				int start = (int) arguments[0].As<double>().Content;
				int end = (int) arguments[1].As<double>().Content;
				ValidateSlice(start, end, elements.Length, range);
				return new Value<Value[]>($"{Types.Array}<{generics[0].Name}>", [.. elements.Skip(start).Take(end - start)]);
			});
			type.DeclareOperation("join", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("join", [new Value<string>(Types.String, ",")], scope, range);
			});
			type.DeclareOperation("join", [new("separator", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("join", [new Value<string>(Types.String, arguments[0].As<char>().Content.ToString())], scope, range);
			});
			type.DeclareOperation("join", [new("separator", Types.String)], Types.String, static (@this, arguments, scope, range) =>
			{
				IEnumerable<string> strings = ReadElements(@this).Select(value => value.RunOperation("to_string", [], scope, range).As<string>().Content);
				return new Value<string>(Types.String, string.Join(arguments[0].As<string>().Content, strings));
			});
			type.DeclareOperation("resize", [new("length", Types.Number), new("value", generics[0].Name)], $"{Types.Array}<{generics[0].Name}>", (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadElements(@this);
				int length = (int) arguments[0].As<double>().Content;
				if (length < 0) throw new OutOfRangeIssue($"Length {length}", 0, int.MaxValue, range);
				Value[] result = [.. elements.Take(length), .. Enumerable.Repeat(arguments[1], Math.Max(length - elements.Length, 0))];
				return new Value<Value[]>($"{Types.Array}<{generics[0].Name}>", result);
			});
		});
		module.DeclareClass(Types.Function, [], Types.Any, static (type, _) =>
		{
		});
		module.DeclareClass(Types.Type, [], Types.Any, static (type, _) =>
		{
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				Class value = @this.As<Class>().Content;
				return new Value<string>(Types.String, value.Name);
			});
		});
		module.DeclareClass(Types.Template, [], Types.Any, static (type, _) =>
		{
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				Template value = @this.As<Template>().Content;
				return new Value<string>(Types.String, value.Name);
			});
		});
		module.DeclareClass(Types.Iterator, [], Types.Any, static (type, _) =>
		{
			type.DeclareStatic("range", [new("max", Types.Number)], $"{Types.Sequence}<{Types.Number}>", static (arguments, scope, range) =>
			{
				double max = arguments[0].As<double>().Content;
				return CreateRange(0, max, 1, range);
			});
			type.DeclareStatic("range", [new("min", Types.Number), new("max", Types.Number)], $"{Types.Sequence}<{Types.Number}>", static (arguments, scope, range) =>
			{
				double min = arguments[0].As<double>().Content;
				double max = arguments[1].As<double>().Content;
				return CreateRange(min, max, 1, range);
			});
			type.DeclareStatic("range", [new("min", Types.Character), new("max", Types.Character)], $"{Types.Sequence}<{Types.Character}>", static (arguments, scope, range) =>
			{
				char min = arguments[0].As<char>().Content;
				char max = arguments[1].As<char>().Content;
				return CreateCharacters(min, max, 1, range);
			});
			type.DeclareStatic("range", [new("min", Types.Number), new("max", Types.Number), new("step", Types.Number)], $"{Types.Sequence}<{Types.Number}>", static (arguments, scope, range) =>
			{
				double min = arguments[0].As<double>().Content;
				double max = arguments[1].As<double>().Content;
				double step = arguments[2].As<double>().Content;
				return CreateRange(min, max, step, range);
			});
			type.DeclareStatic("range", [new("min", Types.Character), new("max", Types.Character), new("step", Types.Number)], $"{Types.Sequence}<{Types.Character}>", static (arguments, scope, range) =>
			{
				char min = arguments[0].As<char>().Content;
				char max = arguments[1].As<char>().Content;
				double step = arguments[2].As<double>().Content;
				return CreateCharacters(min, max, step, range);
			});
		});
	}

	private static Value CreateRange(double min, double max, double step, Range<Position> range)
	{
		IEnumerator<Value> enumerator = Count(min, max, step, range).Select(number => (Value) new Value<double>(Types.Number, number)).GetEnumerator();
		return new Value<IEnumerator<Value>>($"{Types.Sequence}<{Types.Number}>", enumerator);
	}

	private static Value CreateCharacters(char min, char max, double step, Range<Position> range)
	{
		IEnumerator<Value> enumerator = Count(min, max, step, range).Select(number => (Value) new Value<char>(Types.Character, (char) number)).GetEnumerator();
		return new Value<IEnumerator<Value>>($"{Types.Sequence}<{Types.Character}>", enumerator);
	}

	private static IEnumerable<double> Count(double min, double max, double step, Range<Position> range)
	{
		static IEnumerable<double> Generate(double start, double end, double size)
		{
			for (double index = start; (size > 0 && index < end) || (size < 0 && index > end); index += size) yield return index;
		}
		if (step == 0 || !double.IsFinite(step)) throw new InvalidArgumentIssue("step", "must be a finite number other than 0", range);
		return Generate(min, max, step);
	}

	private static Value CreateCharacter(double code, Range<Position> range)
	{
		int value = (int) code;
		if (value < char.MinValue || value > char.MaxValue) throw new OutOfRangeIssue($"Code {value}", char.MinValue, char.MaxValue + 1, range);
		return new Value<char>(Types.Character, (char) value);
	}

	private static Value CreateTexts(string[] parts)
	{
		Value[] elements = [.. parts.Select(part => new Value<string>(Types.String, part))];
		return new Value<Value[]>($"{Types.Array}<{Types.String}>", elements);
	}

	private static int ReadCount(Value value, Range<Position> range)
	{
		int count = (int) value.As<double>().Content;
		if (count < 0) throw new OutOfRangeIssue($"Count {count}", 0, int.MaxValue, range);
		return count;
	}

	private static double Wrap(double value, double length)
	{
		return (value % length + length) % length;
	}

	private static Value[] ReadMutable(Value value, Range<Position> range)
	{
		if (value.Content is string) throw new ImmutableAssignmentIssue(Types.String, range);
		return value.As<Value[]>().Content;
	}

	private static Value CreateIndex(int found)
	{
		if (found < 0) return Value.Null;
		return new Value<double>(Types.Number, found);
	}

	private static Value[] ReadElements(Value value)
	{
		if (value.Content is string text) return [.. text.Select(character => new Value<char>(Types.Character, character))];
		return value.As<Value[]>().Content;
	}

	private static bool IsEqual(Value left, Value right, Scope scope, Range<Position> range)
	{
		return left.RunOperation($"[{Operators.Equal}]", [right], scope, range).As<bool>().Content;
	}

	private static bool IsLess(Value left, Value right, Scope scope, Range<Position> range)
	{
		return left.RunOperation($"[{Operators.Less}]", [right], scope, range).As<bool>().Content;
	}

	private static void ValidateSlice(int start, int end, int length, Range<Position> range)
	{
		if (start < 0 || start > length) throw new OutOfRangeIssue($"Index {start}", 0, length + 1, range);
		if (end < start || end > length) throw new OutOfRangeIssue($"Index {end}", start, length + 1, range);
	}
}
