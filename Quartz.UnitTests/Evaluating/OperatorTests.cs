using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class OperatorTests
{
	[Theory]
	[InlineData("10 + 3", "13")]
	[InlineData("10 - 3", "7")]
	[InlineData("10 * 3", "30")]
	[InlineData("10 / 4", "2.5")]
	[InlineData("10 / 3", "3.3333333333333335")]
	[InlineData("10 % 3", "1")]
	[InlineData("-7 % 3", "-1")]
	[InlineData("7.5 % 2", "1.5")]
	[InlineData("0.1 + 0.2", "0.30000000000000004")]
	[InlineData("2 + 3 * 4", "14")]
	[InlineData("(2 + 3) * 4", "20")]
	[InlineData("10 - 2 - 3", "5")]
	[InlineData("100 / 10 / 5", "2")]
	[InlineData("2 * 3 % 4", "2")]
	[InlineData("(10 + 2) * 5 - 20 / 4", "55")]
	[InlineData("-3 * 2", "-6")]
	[InlineData("-(3 * 2)", "-6")]
	[InlineData("+5", "5")]
	[InlineData("-(-5)", "5")]
	[InlineData("1 / 0", "infinity")]
	[InlineData("-1 / 0", "-infinity")]
	[InlineData("0 / 0", "nan")]
	[InlineData("5 % 0", "nan")]
	[InlineData("infinity - infinity", "nan")]
	[InlineData("-infinity", "-infinity")]
	[InlineData("0 * -1", "-0")]
	public void Number_Arithmetic(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("5 < 10", "true")]
	[InlineData("10 < 5", "false")]
	[InlineData("5 > 10", "false")]
	[InlineData("5 <= 5", "true")]
	[InlineData("6 <= 5", "false")]
	[InlineData("5 >= 5", "true")]
	[InlineData("4 >= 5", "false")]
	[InlineData("5 = 5", "true")]
	[InlineData("5 = 6", "false")]
	[InlineData("5 != 6", "true")]
	[InlineData("5 != 5", "false")]
	[InlineData("0 = -0", "true")]
	[InlineData("nan = nan", "true")]
	[InlineData("0 / 0 = nan", "true")]
	[InlineData("nan != 1", "true")]
	[InlineData("nan < 1", "false")]
	[InlineData("nan > 1", "false")]
	[InlineData("nan <= nan", "true")]
	[InlineData("nan >= 1", "false")]
	[InlineData("1 / 0 = infinity", "true")]
	[InlineData("-infinity < 0", "true")]
	[InlineData("infinity >= infinity", "true")]
	[InlineData("1 + 2 = 3", "true")]
	[InlineData("1 < 2 = true", "true")]
	public void Number_Comparison(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("'a' < 'b'", "true")]
	[InlineData("'a' <= 'b'", "true")]
	[InlineData("'a' > 'b'", "false")]
	[InlineData("'b' >= 'b'", "true")]
	[InlineData("'a' = 'a'", "true")]
	[InlineData("'a' != 'A'", "true")]
	[InlineData("'Z' < 'a'", "true")]
	[InlineData("\"apple\" < \"banana\"", "true")]
	[InlineData("\"b\" >= \"b\"", "true")]
	[InlineData("\"b\" > \"abc\"", "true")]
	[InlineData("\"B\" < \"a\"", "true")]
	[InlineData("\"\" < \"a\"", "true")]
	[InlineData("\"ab\" <= \"a\"", "false")]
	[InlineData("\"a\" = \"a\"", "true")]
	[InlineData("\"a\" != \"b\"", "true")]
	[InlineData("true = true", "true")]
	[InlineData("true != false", "true")]
	[InlineData("null = null", "true")]
	[InlineData("null != null", "false")]
	[InlineData("Number = Number", "true")]
	[InlineData("Number = String", "false")]
	[InlineData("Array = Array", "true")]
	public void Comparison_OtherTypes(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("\"a\" = 'a'", "false")]
	[InlineData("1 = \"1\"", "false")]
	[InlineData("1 != \"1\"", "true")]
	[InlineData("true = 1", "false")]
	[InlineData("null = 0", "false")]
	[InlineData("0 = null", "false")]
	[InlineData("[1] = [1]", "false")]
	public void Equality_AcrossTypes_IsFalse(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Fact]
	public void Equality_SameArray_IsTrue()
	{
		Script.RunMain("values Array<Number> : [1];\nother Array<Number> : values;\nConsole.write(values = other);").ShouldPrint("true");
	}

	[Theory]
	[InlineData("(3).is_equal(3)", "true")]
	[InlineData("\"a\".is_equal(\"a\")", "true")]
	[InlineData("'a'.is_equal(\"a\")", "false")]
	[InlineData("null.is_equal(null)", "true")]
	public void IsEqual_IsValueEquality(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("true and true", "true")]
	[InlineData("true and false", "false")]
	[InlineData("false and true", "false")]
	[InlineData("false and false", "false")]
	[InlineData("true or true", "true")]
	[InlineData("true or false", "true")]
	[InlineData("false or true", "true")]
	[InlineData("false or false", "false")]
	[InlineData("!true", "false")]
	[InlineData("!false", "true")]
	[InlineData("true or false and false", "true")]
	[InlineData("(true or false) and false", "false")]
	[InlineData("5 < 10 and 10 > 5", "true")]
	[InlineData("!(1 = 1) or 2 = 2", "true")]
	[InlineData("false and 2", "false")]
	[InlineData("true or 2", "true")]
	public void Logic(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Fact]
	public void Logic_StopsWhenAnswerIsKnown()
	{
		Script.Run("from \"system\" use { Console };\nDeveloper() {\nstatic side(value Boolean) Boolean { Console.write(\"ran\"); return value; }\nstatic main() Null {\nConsole.write(false and this.side(true));\nConsole.write(true or this.side(true));\nConsole.write(true and this.side(false));\nConsole.write(false or this.side(true));\n}\n}").ShouldPrint("false", "true", "ran", "false", "ran", "true");
	}

	[Fact]
	public void Logic_GuardsIndex()
	{
		Script.RunMain("values Array<Number> : [7];\nConsole.write(values.length() > 1 and values[1] = 1);").ShouldPrint("false");
	}

	[Theory]
	[InlineData("1 and 2", "No overload for '[and]' matches arguments (Number, Number)", 17)]
	[InlineData("true and 2", "No overload for '[and]' matches arguments (Boolean, Number)", 20)]
	[InlineData("false or \"a\"", "No overload for '[or]' matches arguments (Boolean, String)", 21)]
	[InlineData("null or true", "No overload for '[or]' matches arguments (Null, Boolean)", 20)]
	[InlineData("!10", "No overload for '[!]' matches arguments (Number)", 15)]
	[InlineData("!null", "No overload for '[!]' matches arguments (Null)", 15)]
	[InlineData("-'a'", "No overload for '[-]' matches arguments (Character)", 15)]
	[InlineData("+\"a\"", "No overload for '[+]' matches arguments (String)", 15)]
	[InlineData("-true", "No overload for '[-]' matches arguments (Boolean)", 15)]
	[InlineData("10 + \"string\"", "No overload for '[+]' matches arguments (Number, String)", 18)]
	[InlineData("\"a\" + 5", "No overload for '[+]' matches arguments (String, Number)", 19)]
	[InlineData("\"a\" - \"b\"", "No overload for '[-]' matches arguments (String, String)", 19)]
	[InlineData("true + true", "No overload for '[+]' matches arguments (Boolean, Boolean)", 20)]
	[InlineData("null + 1", "No overload for '[+]' matches arguments (Null, Number)", 20)]
	[InlineData("true < false", "No overload for '[<]' matches arguments (Boolean, Boolean)", 20)]
	[InlineData("3 <= true", "No overload for '[<]' matches arguments (Number, Boolean)", 15)]
	[InlineData("3 >= \"a\"", "No overload for '[>]' matches arguments (Number, String)", 15)]
	[InlineData("null < null", "No overload for '[<]' matches arguments (Null, Null)", 20)]
	[InlineData("[1] < [2]", "No overload for '[<]' matches arguments (Array<Number>, Array<Number>)", 19)]
	[InlineData("'a' * 2", "No overload for '[*]' matches arguments (Character, Number)", 19)]
	[InlineData("[1] + \"a\"", "No overload for '[+]' matches arguments (Array<Number>, String)", 19)]
	[InlineData("[1] - [1]", "No overload for '[-]' matches arguments (Array<Number>, Array<Number>)", 19)]
	public void Operator_WithoutOverload_IsRefused(string expression, string message, int column)
	{
		Script.Write(expression).ShouldFail(message, 3, column);
	}

	[Theory]
	[InlineData("'a' + 'b'", "ab")]
	[InlineData("'a' + 1", "b")]
	[InlineData("'c' - 2", "a")]
	[InlineData("'c' - 'a'", "2")]
	[InlineData("'a' - 'c'", "-2")]
	[InlineData("'a' + \"bc\"", "abc")]
	[InlineData("\"ab\" + 'c'", "abc")]
	[InlineData("\"ab\" + \"cd\"", "abcd")]
	[InlineData("\"\" + \"\"", "")]
	[InlineData("\"Start \" + 'x' + \" end\"", "Start x end")]
	public void Plus_OnTexts(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("'a' + 1.5", "Code 98.5 is out of range [0 - 65536)")]
	[InlineData("'a' - nan", "Code nan is out of range [0 - 65536)")]
	[InlineData("'a' - 98", "Code -1 is out of range [0 - 65536)")]
	[InlineData("'a' + 70000", "Code 70097 is out of range [0 - 65536)")]
	[InlineData("'a' + 10000000000", "Code 10000000097 is out of range [0 - 65536)")]
	[InlineData("'a' - 10000000000", "Code -9999999903 is out of range [0 - 65536)")]
	public void Character_OffsetOutOfRange_IsRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message, 3, 15);
	}

	[Theory]
	[InlineData("[1] + 2", "No overload for '[+]' matches arguments (Array<Number>, Number)", 19)]
	[InlineData("[1] + [2, 3]", "No overload for '[+]' matches arguments (Array<Number>, Array<Number>)", 19)]
	[InlineData("[1] + []", "No overload for '[+]' matches arguments (Array<Number>, Array<Any>)", 19)]
	[InlineData("\"ab\" + ['c']", "No overload for '[+]' matches arguments (String, Array<Character>)", 20)]
	public void Array_Plus_IsRefused(string expression, string message, int column)
	{
		Script.Write(expression).ShouldFail(message, 3, column);
	}
}
