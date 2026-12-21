using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class NumberTests
{
	[Theory]
	[InlineData("0", "0")]
	[InlineData("007", "7")]
	[InlineData("1.50", "1.5")]
	[InlineData("-2.25", "-2.25")]
	[InlineData("123456789", "123456789")]
	[InlineData("99999999999999999999", "1E+20")]
	[InlineData("0.000001", "1E-06")]
	[InlineData("nan", "nan")]
	[InlineData("infinity", "infinity")]
	[InlineData("-infinity", "-infinity")]
	[InlineData("-0", "-0")]
	[InlineData("0 * -1", "-0")]
	[InlineData("(0 * -1).to_string()", "-0")]
	public void ToString_Default(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("(3.14159).to_string(2)", "3.14")]
	[InlineData("(2.5).to_string(0)", "3")]
	[InlineData("(1).to_string(3)", "1.000")]
	[InlineData("(-0.001).to_string(2)", "-0.00")]
	[InlineData("(-0.5).to_string(2)", "-0.50")]
	[InlineData("nan.to_string(2)", "nan")]
	[InlineData("infinity.to_string(1)", "infinity")]
	[InlineData("(-infinity).to_string(1)", "-infinity")]
	[InlineData("(1).to_string(100).length()", "102")]
	public void ToString_Digits(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("(1).to_string(-1)", "Digits -1 is out of range [0 - 101)")]
	[InlineData("(1).to_string(101)", "Digits 101 is out of range [0 - 101)")]
	[InlineData("(1).to_string(2.5)", "Digits 2.5 is out of range [0 - 101)")]
	[InlineData("(1).to_string(nan)", "Digits nan is out of range [0 - 101)")]
	[InlineData("(1).to_string(infinity)", "Digits infinity is out of range [0 - 101)")]
	public void ToString_WrongDigits_IsRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message);
	}

	[Theory]
	[InlineData("(2.5).is_integer()", "false")]
	[InlineData("(4).is_integer()", "true")]
	[InlineData("(-4).is_integer()", "true")]
	[InlineData("nan.is_integer()", "false")]
	[InlineData("infinity.is_integer()", "false")]
	[InlineData("(1).is_finite()", "true")]
	[InlineData("infinity.is_finite()", "false")]
	[InlineData("nan.is_finite()", "false")]
	[InlineData("(65).to_character()", "A")]
	[InlineData("(0).to_character().to_number()", "0")]
	[InlineData("(65535).to_character().to_number()", "65535")]
	[InlineData("Number.maximum_value() > 1000000", "true")]
	[InlineData("Number.maximum_value()", "1.7976931348623157E+308")]
	[InlineData("Number.minimum_value()", "-1.7976931348623157E+308")]
	[InlineData("Number.epsilon()", "2.220446049250313E-16")]
	[InlineData("1 + Number.epsilon() > 1", "true")]
	public void Operations(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("(65.5).to_character()", "Code 65.5 is out of range [0 - 65536)")]
	[InlineData("(nan).to_character()", "Code nan is out of range [0 - 65536)")]
	[InlineData("(-1).to_character()", "Code -1 is out of range [0 - 65536)")]
	[InlineData("(65536).to_character()", "Code 65536 is out of range [0 - 65536)")]
	[InlineData("(10000000000).to_character()", "Code 10000000000 is out of range [0 - 65536)")]
	public void ToCharacter_WrongCode_IsRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message, 3, 16);
	}

	[Theory]
	[InlineData("(1).length()", "No overload for 'Number.length' matches arguments ()")]
	[InlineData("(1).to_string(\"2\")", "No overload for 'Number.to_string' matches arguments (String)")]
	[InlineData("Number.nope()", "No overload for 'Number.nope' matches arguments ()")]
	[InlineData("(1).nope", "Member variable 'nope' not found")]
	[InlineData("(1).to_string", "Member variable 'to_string' not found")]
	[InlineData("\"abc\".length", "Member variable 'length' not found")]
	[InlineData("[1].Content", "Member variable 'Content' not found")]
	[InlineData("[1].length", "Member variable 'length' not found")]
	[InlineData("Number.to_string", "Member variable 'to_string' not found")]
	[InlineData("Console.write", "Member variable 'write' not found")]
	public void Unknown_IsRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message);
	}
}
