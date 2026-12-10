using System.Globalization;
using System.Text;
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
		module.DeclareClass(Types.Any, [], null, static (type, _) =>
		{
			type.DeclareOperation($"[{Operators.Equal}]", [new("other", Types.Any)], Types.Boolean, static (@this, arguments, scope, range) =>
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
				return Value.Boolean(result);
			});
			type.DeclareOperation($"[{Keywords.And}]", [new("other", Types.Boolean)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value<bool> other = arguments[0].As<bool>();
				bool result = @this.As<bool>().Content && other.Content;
				return Value.Boolean(result);
			});
			type.DeclareOperation($"[{Keywords.Or}]", [new("other", Types.Boolean)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value<bool> other = arguments[0].As<bool>();
				bool result = @this.As<bool>().Content || other.Content;
				return Value.Boolean(result);
			});
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				if (@this.As<bool>().Content) return new Value<string>(Types.String, Keywords.True);
				return new Value<string>(Types.String, Keywords.False);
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
				return Value.Boolean(result);
			});
			type.DeclareOperation($"[{Operators.Greater}]", [new("other", Types.Number)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				bool result = @this.As<double>().Content > other.Content;
				return Value.Boolean(result);
			});
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				string result = Value.Format(@this.As<double>().Content, "R");
				return new Value<string>(Types.String, result);
			});
			type.DeclareOperation("to_string", [new("digits", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				double digits = arguments[0].As<double>().Content;
				if (!double.IsInteger(digits) || digits < 0 || digits > 100) throw new OutOfRangeIssue($"Digits {Value.Format(digits, "R")}", 0, 101, range);
				double value = @this.As<double>().Content;
				if (digits <= 15) value = Round(value, (int) digits, MidpointRounding.AwayFromZero);
				string result = Value.Format(value, $"F{digits}");
				return new Value<string>(Types.String, result);
			});
			type.DeclareOperation("is_integer", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(double.IsInteger(@this.As<double>().Content));
			});
			type.DeclareOperation("is_finite", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(double.IsFinite(@this.As<double>().Content));
			});
			type.DeclareOperation("to_character", [], Types.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character(@this.As<double>().Content, range);
			});
			type.DeclareStatic("maximum_value", [], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, double.MaxValue);
			});
			type.DeclareStatic("minimum_value", [], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, double.MinValue);
			});
			type.DeclareStatic("epsilon", [], Types.Number, static (arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, double.BitIncrement(1) - 1);
			});
		});
		module.DeclareClass(Types.Character, [], Types.Any, static (type, _) =>
		{
			type.DeclareOperation($"[{Operators.Plus}]", [new("offset", Types.Number)], Types.Character, static (@this, arguments, scope, range) =>
			{
				return Value.Character(@this.As<char>().Content + arguments[0].As<double>().Content, range);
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
				return Value.Character(@this.As<char>().Content - arguments[0].As<double>().Content, range);
			});
			type.DeclareOperation($"[{Operators.Minus}]", [new("other", Types.Character)], Types.Number, static (@this, arguments, scope, range) =>
			{
				return new Value<double>(Types.Number, @this.As<char>().Content - arguments[0].As<char>().Content);
			});
			type.DeclareOperation($"[{Operators.Less}]", [new("other", Types.Character)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				char other = arguments[0].As<char>().Content;
				return Value.Boolean(@this.As<char>().Content < other);
			});
			type.DeclareOperation($"[{Operators.Greater}]", [new("other", Types.Character)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				char other = arguments[0].As<char>().Content;
				return Value.Boolean(@this.As<char>().Content > other);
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
				return Value.Boolean(char.IsDigit(@this.As<char>().Content));
			});
			type.DeclareOperation("is_letter", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsLetter(@this.As<char>().Content));
			});
			type.DeclareOperation("is_letter_or_digit", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsLetterOrDigit(@this.As<char>().Content));
			});
			type.DeclareOperation("is_whitespace", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsWhiteSpace(@this.As<char>().Content));
			});
			type.DeclareOperation("is_upper", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsUpper(@this.As<char>().Content));
			});
			type.DeclareOperation("is_lower", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(char.IsLower(@this.As<char>().Content));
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
				double count = arguments[0].As<double>().Content;
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				return new Value<string>(Types.String, new string(@this.As<char>().Content, (int) count));
			});
		});
		module.DeclareClass(Types.String, [], $"{Types.Array}<{Types.Character}>", static (type, _) =>
		{
			type.DeclareOperation($"[{Operators.Spread}]", [], $"{Types.Sequence}<{Types.Character}>", (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				Sequence sequence = new(text.Select(character => new Value<char>(Types.Character, character)));
				return new Value<Sequence>($"{Types.Sequence}<{Types.Character}>", sequence);
			});
			type.DeclareOperation(Operators.Indexer, [new("index", Types.Number)], Types.Character, static (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				double index = arguments[0].As<double>().Content;
				if (!double.IsInteger(index) || index < 0 || index >= text.Length) throw new OutOfRangeIssue(index, text.Length, range);
				return new Value<char>(Types.Character, text[(int) index]);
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
				return Value.Boolean(string.CompareOrdinal(@this.As<string>().Content, arguments[0].As<string>().Content) < 0);
			});
			type.DeclareOperation($"[{Operators.Greater}]", [new("other", Types.String)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(string.CompareOrdinal(@this.As<string>().Content, arguments[0].As<string>().Content) > 0);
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
				return Value.Boolean(@this.As<string>().Content.Length == 0);
			});
			type.DeclareOperation("is_whitespace", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(string.IsNullOrWhiteSpace(@this.As<string>().Content));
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
				return Value.Boolean(@this.As<string>().Content.Contains(arguments[0].As<string>().Content, StringComparison.Ordinal));
			});
			type.DeclareOperation("starts_with", [new("value", Types.Character)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.As<string>().Content.StartsWith(arguments[0].As<char>().Content));
			});
			type.DeclareOperation("starts_with", [new("value", Types.String)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.As<string>().Content.StartsWith(arguments[0].As<string>().Content, StringComparison.Ordinal));
			});
			type.DeclareOperation("ends_with", [new("value", Types.Character)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.As<string>().Content.EndsWith(arguments[0].As<char>().Content));
			});
			type.DeclareOperation("ends_with", [new("value", Types.String)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.As<string>().Content.EndsWith(arguments[0].As<string>().Content, StringComparison.Ordinal));
			});
			type.DeclareOperation("index_of", [new("value", Types.String)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				int found = @this.As<string>().Content.IndexOf(arguments[0].As<string>().Content, StringComparison.Ordinal);
				if (found < 0) return Value.Null;
				return new Value<double>(Types.Number, found);
			});
			type.DeclareOperation("index_of", [new("value", Types.String), new("start", Types.Number)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				double start = arguments[1].As<double>().Content;
				if (!double.IsInteger(start) || start < 0 || start > text.Length) throw new OutOfRangeIssue(start, text.Length + 1, range);
				int found = text.IndexOf(arguments[0].As<string>().Content, (int) start, StringComparison.Ordinal);
				if (found < 0) return Value.Null;
				return new Value<double>(Types.Number, found);
			});
			type.DeclareOperation("last_index_of", [new("value", Types.String)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				int found = @this.As<string>().Content.LastIndexOf(arguments[0].As<string>().Content, StringComparison.Ordinal);
				if (found < 0) return Value.Null;
				return new Value<double>(Types.Number, found);
			});
			type.DeclareOperation("last_index_of", [new("value", Types.String), new("start", Types.Number)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				string value = arguments[0].As<string>().Content;
				double start = arguments[1].As<double>().Content;
				if (!double.IsInteger(start) || start < 0 || start > text.Length) throw new OutOfRangeIssue(start, text.Length + 1, range);
				string head = text.Substring(0, Math.Min((int) start + value.Length, text.Length));
				int found = head.LastIndexOf(value, StringComparison.Ordinal);
				if (found < 0) return Value.Null;
				return new Value<double>(Types.Number, found);
			});
			type.DeclareOperation("slice", [new("start", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				double start = arguments[0].As<double>().Content;
				if (!double.IsInteger(start) || start < 0 || start > text.Length) throw new OutOfRangeIssue($"Index {Value.Format(start, "R")}", 0, text.Length + 1, range);
				return new Value<string>(Types.String, text.Substring((int) start));
			});
			type.DeclareOperation("slice", [new("start", Types.Number), new("end", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				double start = arguments[0].As<double>().Content;
				double end = arguments[1].As<double>().Content;
				if (!double.IsInteger(start) || start < 0 || start > text.Length) throw new OutOfRangeIssue($"Index {Value.Format(start, "R")}", 0, text.Length + 1, range);
				if (!double.IsInteger(end) || end < start || end > text.Length) throw new OutOfRangeIssue($"Index {Value.Format(end, "R")}", (int) start, text.Length + 1, range);
				return new Value<string>(Types.String, text.Substring((int) start, (int) (end - start)));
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
				double count = arguments[0].As<double>().Content;
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				return new Value<string>(Types.String, new StringBuilder().Insert(0, @this.As<string>().Content, (int) count).ToString());
			});
			type.DeclareOperation("pad_start", [new("length", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("pad_start", [arguments[0], new Value<char>(Types.Character, ' ')], scope, range);
			});
			type.DeclareOperation("pad_start", [new("length", Types.Number), new("padding", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				double length = arguments[0].As<double>().Content;
				if (!double.IsInteger(length) || length < 0 || length >= int.MaxValue) throw new OutOfRangeIssue($"Length {Value.Format(length, "R")}", 0, int.MaxValue, range);
				return new Value<string>(Types.String, @this.As<string>().Content.PadLeft((int) length, arguments[1].As<char>().Content));
			});
			type.DeclareOperation("pad_end", [new("length", Types.Number)], Types.String, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("pad_end", [arguments[0], new Value<char>(Types.Character, ' ')], scope, range);
			});
			type.DeclareOperation("pad_end", [new("length", Types.Number), new("padding", Types.Character)], Types.String, static (@this, arguments, scope, range) =>
			{
				double length = arguments[0].As<double>().Content;
				if (!double.IsInteger(length) || length < 0 || length >= int.MaxValue) throw new OutOfRangeIssue($"Length {Value.Format(length, "R")}", 0, int.MaxValue, range);
				return new Value<string>(Types.String, @this.As<string>().Content.PadRight((int) length, arguments[1].As<char>().Content));
			});
			type.DeclareOperation("split", [new("separator", Types.Character)], $"{Types.Array}<{Types.String}>", static (@this, arguments, scope, range) =>
			{
				string[] parts = @this.As<string>().Content.Split(arguments[0].As<char>().Content);
				return new Value<Value[]>($"{Types.Array}<{Types.String}>", [.. parts.Select(part => new Value<string>(Types.String, part))]);
			});
			type.DeclareOperation("split", [new("separator", Types.String)], $"{Types.Array}<{Types.String}>", static (@this, arguments, scope, range) =>
			{
				string[] parts = @this.As<string>().Content.Split(arguments[0].As<string>().Content);
				return new Value<Value[]>($"{Types.Array}<{Types.String}>", [.. parts.Select(part => new Value<string>(Types.String, part))]);
			});
			type.DeclareOperation("split", [new("separator", Types.Character), new("count", Types.Number)], $"{Types.Array}<{Types.String}>", static (@this, arguments, scope, range) =>
			{
				double count = arguments[1].As<double>().Content;
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				string[] parts = @this.As<string>().Content.Split(arguments[0].As<char>().Content, (int) count);
				return new Value<Value[]>($"{Types.Array}<{Types.String}>", [.. parts.Select(part => new Value<string>(Types.String, part))]);
			});
			type.DeclareOperation("split", [new("separator", Types.String), new("count", Types.Number)], $"{Types.Array}<{Types.String}>", static (@this, arguments, scope, range) =>
			{
				double count = arguments[1].As<double>().Content;
				if (!double.IsInteger(count) || count < 0 || count >= int.MaxValue) throw new OutOfRangeIssue($"Count {Value.Format(count, "R")}", 0, int.MaxValue, range);
				string[] parts = @this.As<string>().Content.Split(arguments[0].As<string>().Content, (int) count);
				return new Value<Value[]>($"{Types.Array}<{Types.String}>", [.. parts.Select(part => new Value<string>(Types.String, part))]);
			});
			type.DeclareOperation("to_number", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				if (!double.TryParse(@this.As<string>().Content, NumberStyles.Float, CultureInfo.InvariantCulture, out double result)) throw new InvalidCastIssue(Types.String, Types.Number, range);
				return new Value<double>(Types.Number, result);
			});
			type.DeclareStatic("empty", [], Types.String, static (arguments, scope, range) =>
			{
				return new Value<string>(Types.String, string.Empty);
			});
			type.DeclareStatic("new_line", [], Types.String, static (arguments, scope, range) =>
			{
				return new Value<string>(Types.String, "\n");
			});
			type.DeclareStatic("join", [new("separator", Types.Character), new("values", $"{Types.Array}<{Types.Boolean}>")], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].As<char>().Content.ToString();
				return new Value<string>(Types.String, string.Join(separator, arguments[1].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).As<string>().Content)));
			});
			type.DeclareStatic("join", [new("separator", Types.String), new("values", $"{Types.Array}<{Types.Boolean}>")], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].As<string>().Content;
				return new Value<string>(Types.String, string.Join(separator, arguments[1].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).As<string>().Content)));
			});
			type.DeclareStatic("join", [new("separator", Types.Character), new("values", $"{Types.Array}<{Types.Number}>")], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].As<char>().Content.ToString();
				return new Value<string>(Types.String, string.Join(separator, arguments[1].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).As<string>().Content)));
			});
			type.DeclareStatic("join", [new("separator", Types.String), new("values", $"{Types.Array}<{Types.Number}>")], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].As<string>().Content;
				return new Value<string>(Types.String, string.Join(separator, arguments[1].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).As<string>().Content)));
			});
			type.DeclareStatic("join", [new("separator", Types.Character), new("values", $"{Types.Array}<{Types.Character}>")], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].As<char>().Content.ToString();
				return new Value<string>(Types.String, string.Join(separator, arguments[1].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).As<string>().Content)));
			});
			type.DeclareStatic("join", [new("separator", Types.String), new("values", $"{Types.Array}<{Types.Character}>")], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].As<string>().Content;
				return new Value<string>(Types.String, string.Join(separator, arguments[1].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).As<string>().Content)));
			});
			type.DeclareStatic("join", [new("separator", Types.Character), new("values", $"{Types.Array}<{Types.String}>")], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].As<char>().Content.ToString();
				return new Value<string>(Types.String, string.Join(separator, arguments[1].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).As<string>().Content)));
			});
			type.DeclareStatic("join", [new("separator", Types.String), new("values", $"{Types.Array}<{Types.String}>")], Types.String, static (arguments, scope, range) =>
			{
				string separator = arguments[0].As<string>().Content;
				return new Value<string>(Types.String, string.Join(separator, arguments[1].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest().Select(value => value.RunOperation("to_string", [], scope, range).As<string>().Content)));
			});
		});
		module.DeclareClass(Types.Sequence, ["Content"], Types.Any, static (type, generics) =>
		{
			type.DeclareOperation("next", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return Value.Boolean(@this.As<Sequence>().Content.Next());
			});
			type.DeclareOperation("current", [], generics[0].Name, static (@this, arguments, scope, range) =>
			{
				return @this.As<Sequence>().Content.ReadCurrent(range);
			});
		});
		module.DeclareClass(Types.Array, ["Content"], Types.Any, static (type, generics) =>
		{
			type.DeclareOperation($"[{Operators.Spread}]", [], $"{Types.Sequence}<{generics[0].Name}>", (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.As<Value[]>().Content;
				return new Value<Sequence>($"{Types.Sequence}<{generics[0].Name}>", new Sequence(elements));
			});
			type.DeclareOperation(Operators.Indexer, [new("index", Types.Number)], generics[0].Name, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.As<Value[]>().Content;
				double index = arguments[0].As<double>().Content;
				if (!double.IsInteger(index) || index < 0 || index >= elements.Length) throw new OutOfRangeIssue(index, elements.Length, range);
				return elements[(int) index];
			});
			type.DeclareOperation(Operators.Indexer, [new("index", Types.Number), new("value", generics[0].Name)], Types.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.As<Value[]>().Content;
				double index = arguments[0].As<double>().Content;
				Value value = arguments[1];
				if (!double.IsInteger(index) || index < 0 || index >= elements.Length) throw new OutOfRangeIssue(index, elements.Length, range);
				elements[(int) index] = value;
				return Value.Null;
			});
			type.DeclareOperation($"[{Operators.Plus}]", [new("other", generics[0].Name)], $"{Types.Array}<{generics[0].Name}>", (@this, arguments, scope, range) =>
			{
				Value[] elements = [.. @this.RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest(), arguments[0]];
				return new Value<Value[]>($"{Types.Array}<{generics[0].Name}>", elements);
			});
			type.DeclareOperation($"[{Operators.Plus}]", [new("other", $"{Types.Array}<{generics[0].Name}>")], $"{Types.Array}<{generics[0].Name}>", (@this, arguments, scope, range) =>
			{
				Value[] elements = [.. @this.RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest(), .. arguments[0].RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest()];
				return new Value<Value[]>($"{Types.Array}<{generics[0].Name}>", elements);
			});
			type.DeclareOperation("to_string", [], Types.String, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				string[] strings = [.. elements.Select(value => value.RunOperation("to_string", [], scope, range).As<string>().Content)];
				return new Value<string>(Types.String, Mangler.Collection(strings));
			});
			type.DeclareOperation("length", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.As<Value[]>().Content;
				return new Value<double>(Types.Number, elements.Length);
			});
			type.DeclareOperation("contains", [new("value", generics[0].Name)], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				return Value.Boolean(elements.Any(element => element.RunOperation($"[{Operators.Equal}]", [arguments[0]], scope, range).As<bool>().Content));
			});
			type.DeclareOperation("index_of", [new("value", generics[0].Name)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				int found = Array.FindIndex(elements, element => element.RunOperation($"[{Operators.Equal}]", [arguments[0]], scope, range).As<bool>().Content);
				if (found < 0) return Value.Null;
				return new Value<double>(Types.Number, found);
			});
			type.DeclareOperation("index_of", [new("value", generics[0].Name), new("start", Types.Number)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				double start = arguments[1].As<double>().Content;
				if (!double.IsInteger(start) || start < 0 || start > elements.Length) throw new OutOfRangeIssue(start, elements.Length + 1, range);
				int found = Array.FindIndex(elements, (int) start, element => element.RunOperation($"[{Operators.Equal}]", [arguments[0]], scope, range).As<bool>().Content);
				if (found < 0) return Value.Null;
				return new Value<double>(Types.Number, found);
			});
			type.DeclareOperation("last_index_of", [new("value", generics[0].Name)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				int found = Array.FindLastIndex(elements, element => element.RunOperation($"[{Operators.Equal}]", [arguments[0]], scope, range).As<bool>().Content);
				if (found < 0) return Value.Null;
				return new Value<double>(Types.Number, found);
			});
			type.DeclareOperation("last_index_of", [new("value", generics[0].Name), new("start", Types.Number)], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				double start = arguments[1].As<double>().Content;
				if (!double.IsInteger(start) || start < 0 || start >= elements.Length) throw new OutOfRangeIssue(start, elements.Length, range);
				int found = Array.FindLastIndex(elements, (int) start, element => element.RunOperation($"[{Operators.Equal}]", [arguments[0]], scope, range).As<bool>().Content);
				if (found < 0) return Value.Null;
				return new Value<double>(Types.Number, found);
			});
			type.DeclareOperation("reverse", [], Types.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				for (int index = 0; index < elements.Length; index++) @this.RunOperation(Operators.Indexer, [new Value<double>(Types.Number, index), elements[elements.Length - 1 - index]], scope, range);
				return Value.Null;
			});
			type.DeclareOperation("sort", [], Types.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				PriorityQueue<Value, Value> queue = new(Comparer<Value>.Create((left, right) =>
				{
					// nan is neither less nor greater than any number, which breaks the sort; C# order puts it first.
					if (left.Content is double number && right.Content is double other) return number.CompareTo(other);
					if (left.RunOperation($"[{Operators.Less}]", [right], scope, range).As<bool>().Content) return -1;
					if (right.RunOperation($"[{Operators.Less}]", [left], scope, range).As<bool>().Content) return 1;
					return 0;
				}));
				queue.EnqueueRange(elements.Select(element => (element, element)));
				for (int index = 0; index < elements.Length; index++) @this.RunOperation(Operators.Indexer, [new Value<double>(Types.Number, index), queue.Dequeue()], scope, range);
				return Value.Null;
			});
			type.DeclareOperation("fill", [new("value", generics[0].Name)], Types.Null, static (@this, arguments, scope, range) =>
			{
				return @this.RunOperation("fill", [arguments[0], new Value<double>(Types.Number, 0)], scope, range);
			});
			type.DeclareOperation("fill", [new("value", generics[0].Name), new("start", Types.Number)], Types.Null, static (@this, arguments, scope, range) =>
			{
				Value length = @this.RunOperation("length", [], scope, range);
				return @this.RunOperation("fill", [arguments[0], arguments[1], length], scope, range);
			});
			type.DeclareOperation("fill", [new("value", generics[0].Name), new("start", Types.Number), new("end", Types.Number)], Types.Null, static (@this, arguments, scope, range) =>
			{
				double length = @this.RunOperation("length", [], scope, range).As<double>().Content;
				double start = arguments[1].As<double>().Content;
				double end = arguments[2].As<double>().Content;
				if (!double.IsInteger(start) || start < 0 || start > length) throw new OutOfRangeIssue($"Index {Value.Format(start, "R")}", 0, (int) length + 1, range);
				if (!double.IsInteger(end) || end < start || end > length) throw new OutOfRangeIssue($"Index {Value.Format(end, "R")}", (int) start, (int) length + 1, range);
				for (double index = start; index < end; index++) @this.RunOperation(Operators.Indexer, [new Value<double>(Types.Number, index), arguments[0]], scope, range);
				return Value.Null;
			});
			type.DeclareOperation("swap", [new("first", Types.Number), new("second", Types.Number)], Types.Null, static (@this, arguments, scope, range) =>
			{
				Value first = @this.RunOperation(Operators.Indexer, [arguments[0]], scope, range);
				Value second = @this.RunOperation(Operators.Indexer, [arguments[1]], scope, range);
				@this.RunOperation(Operators.Indexer, [arguments[0], second], scope, range);
				@this.RunOperation(Operators.Indexer, [arguments[1], first], scope, range);
				return Value.Null;
			});
			type.DeclareOperation("slice", [new("start", Types.Number)], $"{Types.Array}<{generics[0].Name}>", (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				double start = arguments[0].As<double>().Content;
				if (!double.IsInteger(start) || start < 0 || start > elements.Length) throw new OutOfRangeIssue($"Index {Value.Format(start, "R")}", 0, elements.Length + 1, range);
				return new Value<Value[]>($"{Types.Array}<{generics[0].Name}>", [.. elements.Skip((int) start)]);
			});
			type.DeclareOperation("slice", [new("start", Types.Number), new("end", Types.Number)], $"{Types.Array}<{generics[0].Name}>", (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				double start = arguments[0].As<double>().Content;
				double end = arguments[1].As<double>().Content;
				if (!double.IsInteger(start) || start < 0 || start > elements.Length) throw new OutOfRangeIssue($"Index {Value.Format(start, "R")}", 0, elements.Length + 1, range);
				if (!double.IsInteger(end) || end < start || end > elements.Length) throw new OutOfRangeIssue($"Index {Value.Format(end, "R")}", (int) start, elements.Length + 1, range);
				return new Value<Value[]>($"{Types.Array}<{generics[0].Name}>", [.. elements.Skip((int) start).Take((int) (end - start))]);
			});
			type.DeclareOperation("resize", [new("length", Types.Number), new("value", generics[0].Name)], $"{Types.Array}<{generics[0].Name}>", (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.RunOperation($"[{Operators.Spread}]", [], scope, range).As<Sequence>().Content.ReadRest();
				double length = arguments[0].As<double>().Content;
				if (!double.IsInteger(length) || length < 0 || length >= int.MaxValue) throw new OutOfRangeIssue($"Length {Value.Format(length, "R")}", 0, int.MaxValue, range);
				Value[] result = new Value[(int) length];
				Array.Copy(elements, result, Math.Min((int) length, elements.Length));
				if (length > elements.Length) Array.Fill(result, arguments[1], elements.Length, (int) length - elements.Length);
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
			type.DeclareStatic("range", [new("maximum", Types.Number)], $"{Types.Sequence}<{Types.Number}>", static (arguments, scope, range) =>
			{
				double maximum = arguments[0].As<double>().Content;
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => (double) count).TakeWhile(number => number < maximum).Select(number => new Value<double>(Types.Number, number)));
				return new Value<Sequence>($"{Types.Sequence}<{Types.Number}>", sequence);
			});
			type.DeclareStatic("range", [new("minimum", Types.Number), new("maximum", Types.Number)], $"{Types.Sequence}<{Types.Number}>", static (arguments, scope, range) =>
			{
				double minimum = arguments[0].As<double>().Content;
				double maximum = arguments[1].As<double>().Content;
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count).TakeWhile(number => number < maximum).Select(number => new Value<double>(Types.Number, number)));
				return new Value<Sequence>($"{Types.Sequence}<{Types.Number}>", sequence);
			});
			type.DeclareStatic("range", [new("minimum", Types.Character), new("maximum", Types.Character)], $"{Types.Sequence}<{Types.Character}>", static (arguments, scope, range) =>
			{
				char minimum = arguments[0].As<char>().Content;
				char maximum = arguments[1].As<char>().Content;
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count).TakeWhile(code => code < maximum).Select(code => new Value<char>(Types.Character, (char) code)));
				return new Value<Sequence>($"{Types.Sequence}<{Types.Character}>", sequence);
			});
			type.DeclareStatic("range", [new("minimum", Types.Number), new("maximum", Types.Number), new("step", Types.Number)], $"{Types.Sequence}<{Types.Number}>", static (arguments, scope, range) =>
			{
				double minimum = arguments[0].As<double>().Content;
				double maximum = arguments[1].As<double>().Content;
				double step = arguments[2].As<double>().Content;
				if (step == 0 || !double.IsFinite(step)) throw new InvalidArgumentIssue("step", "must be a finite number other than 0", range);
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count * step).TakeWhile(number => (step > 0 && number < maximum) || (step < 0 && number > maximum)).Select(number => new Value<double>(Types.Number, number)));
				return new Value<Sequence>($"{Types.Sequence}<{Types.Number}>", sequence);
			});
			type.DeclareStatic("range", [new("minimum", Types.Character), new("maximum", Types.Character), new("step", Types.Number)], $"{Types.Sequence}<{Types.Character}>", static (arguments, scope, range) =>
			{
				char minimum = arguments[0].As<char>().Content;
				char maximum = arguments[1].As<char>().Content;
				double step = arguments[2].As<double>().Content;
				if (!double.IsInteger(step)) throw new InvalidArgumentIssue("step", "must be a whole number", range);
				if (step == 0 || !double.IsFinite(step)) throw new InvalidArgumentIssue("step", "must be a finite number other than 0", range);
				Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => minimum + count * step).TakeWhile(code => (step > 0 && code < maximum) || (step < 0 && code > maximum)).Select(code => new Value<char>(Types.Character, (char) code)));
				return new Value<Sequence>($"{Types.Sequence}<{Types.Character}>", sequence);
			});
		});
	}
}
