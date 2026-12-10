using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class StringTests
{
	[Theory]
	[InlineData("\"abc\"[0]", "a")]
	[InlineData("\"abc\"[2]", "c")]
	[InlineData("\"abc\"[1].to_upper()", "B")]
	public void Indexer_Reads(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("\"abc\"[3]", "Index 3 is out of range [0 - 3)")]
	[InlineData("\"abc\"[-1]", "Index -1 is out of range [0 - 3)")]
	[InlineData("\"\"[0]", "Index 0 is out of range [0 - 0)")]
	[InlineData("\"abc\"[1.7]", "Index 1.7 is out of range [0 - 3)")]
	[InlineData("\"abc\"[nan]", "Index nan is out of range [0 - 3)")]
	[InlineData("\"abc\"[-0.5]", "Index -0.5 is out of range [0 - 3)")]
	[InlineData("\"abc\"[\"0\"]", "No overload for '[]' matches arguments (String, String)")]
	public void Indexer_Wrong_IsRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message);
	}

	[Theory]
	[InlineData("text String : \"abc\";\ntext[0] : 'z';", "No overload for '[]' matches arguments (String, Number, Character)")]
	[InlineData("text String : \"abc\";\ntext.reverse();", "No overload for 'reverse' matches arguments (String)")]
	[InlineData("text String : \"abc\";\ntext.sort();", "No overload for 'sort' matches arguments (String)")]
	[InlineData("text String : \"abc\";\ntext.fill('x');", "No overload for 'fill' matches arguments (String, Character)")]
	[InlineData("text String : \"abc\";\ntext.fill('x', 1);", "No overload for 'fill' matches arguments (String, Character, Number)")]
	[InlineData("text String : \"abc\";\ntext.fill('x', 0, 1);", "No overload for 'fill' matches arguments (String, Character, Number, Number)")]
	[InlineData("text String : \"abc\";\ntext.swap(0, 1);", "No overload for 'swap' matches arguments (String, Number, Number)")]
	public void Change_IsRefused(string code, string message)
	{
		Script.Main(code).ShouldFail(message);
	}

	[Theory]
	[InlineData("\"abc\".length()", "3")]
	[InlineData("\"\".length()", "0")]
	[InlineData("\"😀\".length()", "2")]
	[InlineData("\"\".is_empty()", "true")]
	[InlineData("\" \".is_empty()", "false")]
	[InlineData("\" \\t\\n\".is_whitespace()", "true")]
	[InlineData("\"\".is_whitespace()", "true")]
	[InlineData("\" a \".is_whitespace()", "false")]
	[InlineData("\"Hello, Quartz\".to_upper()", "HELLO, QUARTZ")]
	[InlineData("\"Hello, Quartz\".to_lower()", "hello, quartz")]
	[InlineData("\"straße\".to_upper()", "STRAßE")]
	[InlineData("\"İ\".to_lower().length()", "1")]
	[InlineData("\"[{\"  a b  \".trim()}]\"", "[a b]")]
	[InlineData("\"[{\"  a b  \".trim_start()}]\"", "[a b  ]")]
	[InlineData("\"[{\"  a b  \".trim_end()}]\"", "[  a b]")]
	[InlineData("\"[{\"\\t\\na\\r\\n\".trim()}]\"", "[a]")]
	[InlineData("\"**hi**\".trim('*')", "hi")]
	[InlineData("\"**hi**\".trim_start('*')", "hi**")]
	[InlineData("\"**hi**\".trim_end('*')", "**hi")]
	[InlineData("\"***\".trim('*')", "")]
	[InlineData("\"hi\".trim('*')", "hi")]
	public void Shape(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("\"Hello\".contains(\"ell\")", "true")]
	[InlineData("\"Hello\".contains(\"ELL\")", "false")]
	[InlineData("\"Hello\".contains(\"\")", "true")]
	[InlineData("\"Hello\".contains('H')", "true")]
	[InlineData("\"Hello\".contains('x')", "false")]
	[InlineData("\"Hello\".starts_with(\"He\")", "true")]
	[InlineData("\"Hello\".starts_with(\"he\")", "false")]
	[InlineData("\"Hello\".starts_with(\"\")", "true")]
	[InlineData("\"Hello\".starts_with('H')", "true")]
	[InlineData("\"\".starts_with('H')", "false")]
	[InlineData("\"Hello\".ends_with(\"lo\")", "true")]
	[InlineData("\"Hello\".ends_with(\"Hello!\")", "false")]
	[InlineData("\"Hello\".ends_with('o')", "true")]
	[InlineData("\"\".ends_with('o')", "false")]
	public void Search_Contains(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("\"Hello, Quartz\".index_of(\"Quartz\")", "7")]
	[InlineData("\"Hello\".index_of(\"Ruby\")", "null")]
	[InlineData("\"Hello\".index_of(\"\")", "0")]
	[InlineData("\"Hello\".index_of('l')", "2")]
	[InlineData("\"Hello\".index_of('z')", "null")]
	[InlineData("\"Hello\".index_of(\"l\", 3)", "3")]
	[InlineData("\"Hello\".index_of(\"l\", 4)", "null")]
	[InlineData("\"Hello\".index_of(\"l\", 5)", "null")]
	[InlineData("\"Hello\".index_of(\"\", 5)", "5")]
	[InlineData("\"Hello\".index_of('l', 3)", "3")]
	[InlineData("\"Hello\".index_of('l', 4)", "null")]
	[InlineData("\"Hello\".index_of('l', 5)", "null")]
	[InlineData("\"Hello\".last_index_of(\"l\")", "3")]
	[InlineData("\"Hello\".last_index_of(\"z\")", "null")]
	[InlineData("\"Hello\".last_index_of(\"\")", "5")]
	[InlineData("\"Hello\".last_index_of('l')", "3")]
	[InlineData("\"Hello\".last_index_of(\"l\", 2)", "2")]
	[InlineData("\"Hello\".last_index_of(\"l\", 1)", "null")]
	[InlineData("\"Hello\".last_index_of(\"lo\", 3)", "3")]
	[InlineData("\"Hello\".last_index_of(\"l\", 5)", "3")]
	[InlineData("\"Hello\".last_index_of('l', 2)", "2")]
	[InlineData("\"Hello\".last_index_of('l', 1)", "null")]
	public void Search_Index(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("\"Hello\".index_of(\"l\", -1)", "Index -1 is out of range [0 - 6)")]
	[InlineData("\"Hello\".index_of(\"l\", 6)", "Index 6 is out of range [0 - 6)")]
	[InlineData("\"Hello\".index_of(\"l\", 1.5)", "Index 1.5 is out of range [0 - 6)")]
	[InlineData("\"Hello\".last_index_of(\"l\", -1)", "Index -1 is out of range [0 - 6)")]
	[InlineData("\"Hello\".last_index_of(\"l\", 6)", "Index 6 is out of range [0 - 6)")]
	[InlineData("\"Hello\".last_index_of('l', 5)", "Index 5 is out of range [0 - 5)")]
	public void Search_WrongStart_IsRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message);
	}

	[Theory]
	[InlineData("\"Hello\".slice(1)", "ello")]
	[InlineData("\"Hello\".slice(0)", "Hello")]
	[InlineData("\"Hello\".slice(5)", "")]
	[InlineData("\"Hello\".slice(1, 3)", "el")]
	[InlineData("\"Hello\".slice(2, 2)", "")]
	[InlineData("\"Hello\".slice(0, 5)", "Hello")]
	[InlineData("\"Hello\".replace('l', 'L')", "HeLLo")]
	[InlineData("\"Hello\".replace(\"l\", \"\")", "Heo")]
	[InlineData("\"Hello\".replace(\"ll\", \"y\")", "Heyo")]
	[InlineData("\"aaa\".replace(\"aa\", \"b\")", "ba")]
	[InlineData("\"Hello\".replace(\"L\", \"x\")", "Hello")]
	[InlineData("\"ab\".repeat(3)", "ababab")]
	[InlineData("\"ab\".repeat(0)", "")]
	[InlineData("\"\".repeat(5)", "")]
	[InlineData("\"7\".pad_start(3, '0')", "007")]
	[InlineData("\"7\".pad_end(3, '.')", "7..")]
	[InlineData("\"[{\"7\".pad_start(3)}]\"", "[  7]")]
	[InlineData("\"[{\"7\".pad_end(3)}]\"", "[7  ]")]
	[InlineData("\"long\".pad_start(2)", "long")]
	[InlineData("\"long\".pad_end(0, '.')", "long")]
	public void Change_GivesNewText(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("\"Hello\".slice(-1)", "Index -1 is out of range [0 - 6)")]
	[InlineData("\"Hello\".slice(6)", "Index 6 is out of range [0 - 6)")]
	[InlineData("\"Hello\".slice(3, 2)", "Index 2 is out of range [3 - 6)")]
	[InlineData("\"Hello\".slice(0, 6)", "Index 6 is out of range [0 - 6)")]
	[InlineData("\"Hello\".slice(0.5)", "Index 0.5 is out of range [0 - 6)")]
	[InlineData("\"Hello\".slice(0, 2.5)", "Index 2.5 is out of range [0 - 6)")]
	[InlineData("\"Hello\".replace(\"\", \"x\")", "Argument 'pattern' must not be empty")]
	[InlineData("\"ab\".repeat(-1)", "Count -1 is out of range [0 - 2147483647)")]
	[InlineData("\"ab\".repeat(1.5)", "Count 1.5 is out of range [0 - 2147483647)")]
	[InlineData("\"ab\".repeat(10000000000)", "Count 10000000000 is out of range [0 - 2147483647)")]
	[InlineData("\"ab\".repeat(2000000000)", "Not enough memory for the result")]
	[InlineData("\"7\".pad_start(-1)", "Length -1 is out of range [0 - 2147483647)")]
	[InlineData("\"7\".pad_end(-1, '.')", "Length -1 is out of range [0 - 2147483647)")]
	[InlineData("\"7\".pad_start(2.5)", "Length 2.5 is out of range [0 - 2147483647)")]
	[InlineData("\"7\".pad_end(2000000000)", "Not enough memory for the result")]
	public void Change_Wrong_IsRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message);
	}

	[Theory]
	[InlineData("\"1, 2, 3\".split(\", \")", "[1, 2, 3]")]
	[InlineData("\"1, 2, 3\".split(\", \").length()", "3")]
	[InlineData("\"a,b,,c\".split(',')", "[a, b, , c]")]
	[InlineData("\"a,b,,c\".split(',').length()", "4")]
	[InlineData("\"abc\".split(',')", "[abc]")]
	[InlineData("\"\".split(',').length()", "1")]
	[InlineData("\"a\".split(\"\")", "[a]")]
	[InlineData("\"a-b-c\".split('-', 2)", "[a, b-c]")]
	[InlineData("\"a-b-c\".split(\"-\", 1)", "[a-b-c]")]
	[InlineData("\"a-b-c\".split(\"-\", 0)", "[]")]
	[InlineData("\"a-b-c\".split('-', 9)", "[a, b, c]")]
	public void Split(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("\"a-b\".split('-', -1)", "Count -1 is out of range [0 - 2147483647)")]
	[InlineData("\"a-b\".split(\"-\", 1.5)", "Count 1.5 is out of range [0 - 2147483647)")]
	public void Split_WrongCount_IsRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message);
	}

	[Theory]
	[InlineData("\"42.5\".to_number() + 1", "43.5")]
	[InlineData("\"-7\".to_number()", "-7")]
	[InlineData("\" 12 \".to_number()", "12")]
	[InlineData("\"1e3\".to_number()", "1000")]
	[InlineData("\".5\".to_number()", "0.5")]
	public void ToNumber(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("\"abc\".to_number()")]
	[InlineData("\"\".to_number()")]
	[InlineData("\"1,5\".to_number()")]
	[InlineData("\"0x10\".to_number()")]
	public void ToNumber_NotANumber_IsRefused(string expression)
	{
		Script.Write(expression).ShouldFail("Cannot cast type 'String' to 'Number'", 3, 15);
	}

	[Theory]
	[InlineData("String.empty()", "")]
	[InlineData("String.empty().length()", "0")]
	[InlineData("String.new_line() = \"\\n\"", "true")]
	[InlineData("String.join(\"-\", \"abc\")", "a-b-c")]
	[InlineData("String.join(';', \"abc\")", "a;b;c")]
	[InlineData("String.join(\";\", [5, 1.5])", "5;1.5")]
	[InlineData("String.join(',', [1, 2])", "1,2")]
	[InlineData("String.join(\"+\", [\"x\", \"y\"])", "x+y")]
	[InlineData("String.join('+', [\"x\", \"y\"])", "x+y")]
	[InlineData("String.join('/', [true, false])", "true/false")]
	[InlineData("String.join(\"/\", [true])", "true")]
	[InlineData("String.join(\", \", ['a', 'b'])", "a, b")]
	[InlineData("String.join('.', ['a', 'b'])", "a.b")]
	[InlineData("String.join(\"\", [1, 2, 3])", "123")]
	[InlineData("String.join(\"-\", [1 / 0, 0 / 0])", "infinity-nan")]
	public void Statics(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("String.join(\"-\", [])", "No overload for 'join' matches arguments (Type, String, Array<Any>)")]
	[InlineData("String.join(\"-\", [[1]])", "No overload for 'join' matches arguments (Type, String, Array<Array<Number>>)")]
	[InlineData("String.join(1, [1])", "No overload for 'join' matches arguments (Type, Number, Array<Number>)")]
	[InlineData("String.nope()", "No overload for 'nope' matches arguments (Type)")]
	public void Statics_Wrong_AreRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message);
	}

	[Theory]
	[InlineData("\"ab\".resize(3, 'x')", "[a, b, x]")]
	[InlineData("\"abc\".resize(1, 'x')", "[a]")]
	[InlineData("\"ab\" + ['c']", "[a, b, c]")]
	[InlineData("\"cab\".index_of('a', 1)", "1")]
	[InlineData("\"ab\".to_string()", "ab")]
	public void ArrayOperations_OnText(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Fact]
	public void Sort_Texts_ByCodeOrder()
	{
		Script.Main("names Array<String> : [\"Linus\", \"ada\", \"Ada\", \"Grace\"];\nnames.sort();\nConsole.write(names);").ShouldPrint("[Ada, Grace, Linus, ada]");
	}
}
