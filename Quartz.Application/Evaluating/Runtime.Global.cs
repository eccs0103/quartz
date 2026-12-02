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
			type.DeclareOperation($"[{Operators.Equal}]", [Types.Any], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value other = arguments[0];
				Value isEqual = @this.RunOperation("is_equal", [other], scope, range);
				return isEqual;
			});
			type.DeclareOperation($"[{Operators.NotEqual}]", [Types.Any], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value other = arguments[0];
				Value isEqual = @this.RunOperation($"[{Operators.Equal}]", [other], scope, range);
				Value isNotEqual = isEqual.RunOperation($"[{Operators.Not}]", [], scope, range);
				return isNotEqual;
			});
			type.DeclareOperation("is_equal", [Types.Any], Types.Boolean, static (@this, arguments, scope, range) =>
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
		module.DeclareClass(Types.Number, [], Types.Any, static (type, _) =>
		{
			type.DeclareOperation($"[{Operators.Plus}]", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				double result = +@this.As<double>().Content;
				return new Value<double>(Types.Number, result);
			});
			type.DeclareOperation($"[{Operators.Plus}]", [Types.Number], Types.Number, static (@this, arguments, scope, range) =>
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
			type.DeclareOperation($"[{Operators.Minus}]", [Types.Number], Types.Number, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				double result = @this.As<double>().Content - other.Content;
				return new Value<double>(Types.Number, result);
			});
			type.DeclareOperation($"[{Operators.Multiply}]", [Types.Number], Types.Number, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				double result = @this.As<double>().Content * other.Content;
				return new Value<double>(Types.Number, result);
			});
			type.DeclareOperation($"[{Operators.Divide}]", [Types.Number], Types.Number, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				double result = @this.As<double>().Content / other.Content;
				return new Value<double>(Types.Number, result);
			});
			type.DeclareOperation($"[{Operators.Modulo}]", [Types.Number], Types.Number, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				double result = @this.As<double>().Content % other.Content;
				return new Value<double>(Types.Number, result);
			});
			type.DeclareOperation($"[{Operators.Less}]", [Types.Number], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				bool result = @this.As<double>().Content < other.Content;
				return result ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.LessOrEqual}]", [Types.Number], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				Value<bool> isLess = @this.RunOperation($"[{Operators.Less}]", [other], scope, range).As<bool>();
				if (isLess.Content) return Value.True;
				Value<bool> isEqual = @this.RunOperation($"[{Operators.Equal}]", [other], scope, range).As<bool>();
				return isEqual.Content ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.Greater}]", [Types.Number], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value<double> other = arguments[0].As<double>();
				bool result = @this.As<double>().Content > other.Content;
				return result ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.GreaterOrEqual}]", [Types.Number], Types.Boolean, static (@this, arguments, scope, range) =>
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
			type.DeclareOperation("to_fixed", [Types.Number], Types.String, static (@this, arguments, scope, range) =>
			{
				int digits = (int) arguments[0].As<double>().Content;
				if (digits < 0 || digits > 100) throw new OutOfRangeIssue($"Digits {digits}", 0, 101, range);
				string result = @this.As<double>().Content.ToString($"F{digits}", CultureInfo.InvariantCulture);
				return new Value<string>(Types.String, result);
			});
			type.DeclareOperation("clamp", [Types.Number, Types.Number], Types.Number, static (@this, arguments, scope, range) =>
			{
				double min = arguments[0].As<double>().Content;
				double max = arguments[1].As<double>().Content;
				return new Value<double>(Types.Number, Math.Min(Math.Max(@this.As<double>().Content, min), max));
			});
			type.DeclareOperation("snap", [Types.Number], Types.Number, static (@this, arguments, scope, range) =>
			{
				double step = arguments[0].As<double>().Content;
				return new Value<double>(Types.Number, Math.Round(@this.As<double>().Content / step, MidpointRounding.AwayFromZero) * step);
			});
			type.DeclareOperation("mod", [Types.Number], Types.Number, static (@this, arguments, scope, range) =>
			{
				double length = arguments[0].As<double>().Content;
				return new Value<double>(Types.Number, (@this.As<double>().Content % length + length) % length);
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
		module.DeclareClass(Types.Boolean, [], Types.Any, static (type, _) =>
		{
			type.DeclareOperation($"[{Operators.Not}]", [], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				bool result = !@this.As<bool>().Content;
				return result ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.And}]", [Types.Boolean], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value<bool> other = arguments[0].As<bool>();
				bool result = @this.As<bool>().Content && other.Content;
				return result ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.Or}]", [Types.Boolean], Types.Boolean, static (@this, arguments, scope, range) =>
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
		module.DeclareClass(Types.Character, [], Types.Any, static (type, _) =>
		{
			type.DeclareOperation($"[{Operators.Less}]", [Types.Character], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				char other = arguments[0].As<char>().Content;
				return @this.As<char>().Content < other ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.LessOrEqual}]", [Types.Character], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				char other = arguments[0].As<char>().Content;
				return @this.As<char>().Content <= other ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.Greater}]", [Types.Character], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				char other = arguments[0].As<char>().Content;
				return @this.As<char>().Content > other ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.GreaterOrEqual}]", [Types.Character], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				char other = arguments[0].As<char>().Content;
				return @this.As<char>().Content >= other ? Value.True : Value.False;
			});
			type.DeclareOperation($"[{Operators.Plus}]", [Types.String], Types.String, static (@this, arguments, scope, range) =>
			{
				Value<string> other = arguments[0].As<string>();
				string result = @this.As<char>().Content.ToString() + other.Content;
				return new Value<string>(Types.String, result);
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
		});
		module.DeclareClass(Types.String, [], $"{Types.Array}<{Types.Character}>", static (type, _) =>
		{
			type.DeclareOperation($"[{Operators.Spread}]", [], $"{Types.Sequence}<{Types.Character}>", (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				IEnumerator<Value> enumerator = text.Select(character => new Value<char>(Types.Character, character)).GetEnumerator();
				return new Value<IEnumerator<Value>>($"{Types.Sequence}<{Types.Character}>", enumerator);
			});
			type.DeclareOperation(Operators.Indexer, [Types.Number], Types.Character, static (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				int index = (int) arguments[0].As<double>().Content;
				if (index < 0 || index >= text.Length) throw new OutOfRangeIssue(index, text.Length, range);
				return new Value<char>(Types.Character, text[index]);
			});
			type.DeclareOperation(Operators.Indexer, [Types.Number, Types.Character], Types.Null, static (@this, arguments, scope, range) =>
			{
				throw new ImmutableAssignmentIssue(Types.String, range);
			});
			type.DeclareOperation($"[{Operators.Plus}]", [Types.Character], Types.String, static (@this, arguments, scope, range) =>
			{
				Value<char> other = arguments[0].As<char>();
				string result = @this.As<string>().Content + other.Content;
				return new Value<string>(Types.String, result);
			});
			type.DeclareOperation($"[{Operators.Plus}]", [Types.String], Types.String, static (@this, arguments, scope, range) =>
			{
				Value<string> other = arguments[0].As<string>();
				string result = @this.As<string>().Content + other.Content;
				return new Value<string>(Types.String, result);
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
			type.DeclareOperation("trim_start", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return new Value<string>(Types.String, @this.As<string>().Content.TrimStart());
			});
			type.DeclareOperation("trim_end", [], Types.String, static (@this, arguments, scope, range) =>
			{
				return new Value<string>(Types.String, @this.As<string>().Content.TrimEnd());
			});
			type.DeclareOperation("contains", [Types.String], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(@this.As<string>().Content.Contains(arguments[0].As<string>().Content, StringComparison.Ordinal));
			});
			type.DeclareOperation("starts_with", [Types.String], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(@this.As<string>().Content.StartsWith(arguments[0].As<string>().Content, StringComparison.Ordinal));
			});
			type.DeclareOperation("ends_with", [Types.String], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				return CreateBoolean(@this.As<string>().Content.EndsWith(arguments[0].As<string>().Content, StringComparison.Ordinal));
			});
			type.DeclareOperation("index_of", [Types.String], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				return CreateIndex(@this.As<string>().Content.IndexOf(arguments[0].As<string>().Content, StringComparison.Ordinal));
			});
			type.DeclareOperation("last_index_of", [Types.String], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				return CreateIndex(@this.As<string>().Content.LastIndexOf(arguments[0].As<string>().Content, StringComparison.Ordinal));
			});
			type.DeclareOperation("slice", [Types.Number], Types.String, static (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				int start = (int) arguments[0].As<double>().Content;
				ValidateSlice(start, text.Length, text.Length, range);
				return new Value<string>(Types.String, text.Substring(start));
			});
			type.DeclareOperation("slice", [Types.Number, Types.Number], Types.String, static (@this, arguments, scope, range) =>
			{
				string text = @this.As<string>().Content;
				int start = (int) arguments[0].As<double>().Content;
				int end = (int) arguments[1].As<double>().Content;
				ValidateSlice(start, end, text.Length, range);
				return new Value<string>(Types.String, text.Substring(start, end - start));
			});
			type.DeclareOperation("replace", [Types.String, Types.String], Types.String, static (@this, arguments, scope, range) =>
			{
				string pattern = arguments[0].As<string>().Content;
				string replacement = arguments[1].As<string>().Content;
				if (pattern.Length == 0) throw new OutOfRangeIssue("Length 0", 1, int.MaxValue, range);
				return new Value<string>(Types.String, @this.As<string>().Content.Replace(pattern, replacement, StringComparison.Ordinal));
			});
			type.DeclareOperation("repeat", [Types.Number], Types.String, static (@this, arguments, scope, range) =>
			{
				int count = (int) arguments[0].As<double>().Content;
				if (count < 0) throw new OutOfRangeIssue($"Count {count}", 0, int.MaxValue, range);
				return new Value<string>(Types.String, string.Concat(Enumerable.Repeat(@this.As<string>().Content, count)));
			});
			type.DeclareOperation("pad_start", [Types.Number, Types.Character], Types.String, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].As<double>().Content;
				if (length < 0) throw new OutOfRangeIssue($"Length {length}", 0, int.MaxValue, range);
				return new Value<string>(Types.String, @this.As<string>().Content.PadLeft(length, arguments[1].As<char>().Content));
			});
			type.DeclareOperation("pad_end", [Types.Number, Types.Character], Types.String, static (@this, arguments, scope, range) =>
			{
				int length = (int) arguments[0].As<double>().Content;
				if (length < 0) throw new OutOfRangeIssue($"Length {length}", 0, int.MaxValue, range);
				return new Value<string>(Types.String, @this.As<string>().Content.PadRight(length, arguments[1].As<char>().Content));
			});
			type.DeclareOperation("split", [Types.String], $"{Types.Array}<{Types.String}>", static (@this, arguments, scope, range) =>
			{
				string[] parts = @this.As<string>().Content.Split(arguments[0].As<string>().Content);
				Value[] elements = [.. parts.Select(part => new Value<string>(Types.String, part))];
				return new Value<Value[]>($"{Types.Array}<{Types.String}>", elements);
			});
			type.DeclareOperation("to_number", [], Types.Number, static (@this, arguments, scope, range) =>
			{
				if (!double.TryParse(@this.As<string>().Content, NumberStyles.Float, CultureInfo.InvariantCulture, out double result)) throw new InvalidCastIssue(Types.String, Types.Number, range);
				return new Value<double>(Types.Number, result);
			});
			type.DeclareOperation("reverse", [], Types.Null, static (@this, arguments, scope, range) =>
			{
				throw new ImmutableAssignmentIssue(Types.String, range);
			});
			type.DeclareOperation("sort", [], Types.Null, static (@this, arguments, scope, range) =>
			{
				throw new ImmutableAssignmentIssue(Types.String, range);
			});
			type.DeclareOperation("fill", [Types.Character], Types.Null, static (@this, arguments, scope, range) =>
			{
				throw new ImmutableAssignmentIssue(Types.String, range);
			});
			type.DeclareOperation("swap", [Types.Number, Types.Number], Types.Null, static (@this, arguments, scope, range) =>
			{
				throw new ImmutableAssignmentIssue(Types.String, range);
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
		module.DeclareClass("Iterator", [], Types.Any, static (type, _) =>
		{
			type.DeclareStatic("range", [Types.Number], $"{Types.Sequence}<{Types.Number}>", static (arguments, scope, range) =>
			{
				double max = arguments[0].As<double>().Content;
				return CreateRange(0, max);
			});
			type.DeclareStatic("range", [Types.Number, Types.Number], $"{Types.Sequence}<{Types.Number}>", static (arguments, scope, range) =>
			{
				double min = arguments[0].As<double>().Content;
				double max = arguments[1].As<double>().Content;
				return CreateRange(min, max);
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
			type.DeclareOperation(Operators.Indexer, [Types.Number], generics[0].Name, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.As<Value[]>().Content;
				int index = (int) arguments[0].As<double>().Content;
				if (index < 0 || index >= elements.Length) throw new OutOfRangeIssue(index, elements.Length, range);
				return elements[index];
			});
			type.DeclareOperation(Operators.Indexer, [Types.Number, generics[0].Name], Types.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.As<Value[]>().Content;
				int index = (int) arguments[0].As<double>().Content;
				Value value = arguments[1];
				if (index < 0 || index >= elements.Length) throw new OutOfRangeIssue(index, elements.Length, range);
				elements[index] = value;
				return Value.Null;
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
			type.DeclareOperation("contains", [generics[0].Name], Types.Boolean, static (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadElements(@this);
				return CreateBoolean(elements.Any(element => IsEqual(element, arguments[0], scope, range)));
			});
			type.DeclareOperation("index_of", [generics[0].Name], $"{Types.Number}?", static (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadElements(@this);
				return CreateIndex(Array.FindIndex(elements, element => IsEqual(element, arguments[0], scope, range)));
			});
			type.DeclareOperation("reverse", [], Types.Null, static (@this, arguments, scope, range) =>
			{
				Array.Reverse(@this.As<Value[]>().Content);
				return Value.Null;
			});
			type.DeclareOperation("sort", [], Types.Null, static (@this, arguments, scope, range) =>
			{
				int Compare(Value left, Value right)
				{
					if (IsLess(left, right, scope, range)) return -1;
					if (IsLess(right, left, scope, range)) return 1;
					return 0;
				}
				// Array.Sort wraps every exception of the comparison in InvalidOperationException.
				try
				{
					Array.Sort(@this.As<Value[]>().Content, Compare);
				}
				catch (InvalidOperationException exception) when (exception.InnerException is Issue issue)
				{
					ExceptionDispatchInfo.Throw(issue);
				}
				return Value.Null;
			});
			type.DeclareOperation("fill", [generics[0].Name], Types.Null, static (@this, arguments, scope, range) =>
			{
				Array.Fill(@this.As<Value[]>().Content, arguments[0]);
				return Value.Null;
			});
			type.DeclareOperation("swap", [Types.Number, Types.Number], Types.Null, static (@this, arguments, scope, range) =>
			{
				Value[] elements = @this.As<Value[]>().Content;
				int first = (int) arguments[0].As<double>().Content;
				int second = (int) arguments[1].As<double>().Content;
				if (first < 0 || first >= elements.Length) throw new OutOfRangeIssue(first, elements.Length, range);
				if (second < 0 || second >= elements.Length) throw new OutOfRangeIssue(second, elements.Length, range);
				(elements[first], elements[second]) = (elements[second], elements[first]);
				return Value.Null;
			});
			type.DeclareOperation("slice", [Types.Number], $"{Types.Array}<{generics[0].Name}>", (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadElements(@this);
				int start = (int) arguments[0].As<double>().Content;
				ValidateSlice(start, elements.Length, elements.Length, range);
				return new Value<Value[]>($"{Types.Array}<{generics[0].Name}>", [.. elements.Skip(start)]);
			});
			type.DeclareOperation("slice", [Types.Number, Types.Number], $"{Types.Array}<{generics[0].Name}>", (@this, arguments, scope, range) =>
			{
				Value[] elements = ReadElements(@this);
				int start = (int) arguments[0].As<double>().Content;
				int end = (int) arguments[1].As<double>().Content;
				ValidateSlice(start, end, elements.Length, range);
				return new Value<Value[]>($"{Types.Array}<{generics[0].Name}>", [.. elements.Skip(start).Take(end - start)]);
			});
			type.DeclareOperation("join", [Types.String], Types.String, static (@this, arguments, scope, range) =>
			{
				IEnumerable<string> strings = ReadElements(@this).Select(value => value.RunOperation("to_string", [], scope, range).As<string>().Content);
				return new Value<string>(Types.String, string.Join(arguments[0].As<string>().Content, strings));
			});
			type.DeclareOperation($"[{Operators.Plus}]", [$"{Types.Array}<{generics[0].Name}>"], $"{Types.Array}<{generics[0].Name}>", (@this, arguments, scope, range) =>
			{
				Value[] elements = [.. ReadElements(@this), .. ReadElements(arguments[0])];
				return new Value<Value[]>($"{Types.Array}<{generics[0].Name}>", elements);
			});
		});
	}

	private static Value CreateRange(double min, double max)
	{
		static IEnumerator<Value> Generate(double start, double end)
		{
			for (double index = start; index < end; index++) yield return new Value<double>(Types.Number, index);
		}
		IEnumerator<Value> enumerator = Generate(min, max);
		return new Value<IEnumerator<Value>>($"{Types.Sequence}<{Types.Number}>", enumerator);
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
