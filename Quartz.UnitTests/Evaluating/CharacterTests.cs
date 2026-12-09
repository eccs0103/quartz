using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class CharacterTests
{
	[Theory]
	[InlineData("'a'.to_string()", "a")]
	[InlineData("'a'.to_number()", "97")]
	[InlineData("'7'.to_number()", "55")]
	[InlineData("'7'.is_digit()", "true")]
	[InlineData("'x'.is_digit()", "false")]
	[InlineData("'q'.is_letter()", "true")]
	[InlineData("'é'.is_letter()", "true")]
	[InlineData("'1'.is_letter()", "false")]
	[InlineData("'1'.is_letter_or_digit()", "true")]
	[InlineData("'_'.is_letter_or_digit()", "false")]
	[InlineData("' '.is_whitespace()", "true")]
	[InlineData("'\\t'.is_whitespace()", "true")]
	[InlineData("'a'.is_whitespace()", "false")]
	[InlineData("'A'.is_upper()", "true")]
	[InlineData("'a'.is_upper()", "false")]
	[InlineData("'a'.is_lower()", "true")]
	[InlineData("'1'.is_lower()", "false")]
	[InlineData("'a'.to_upper()", "A")]
	[InlineData("'A'.to_lower()", "a")]
	[InlineData("'1'.to_upper()", "1")]
	[InlineData("'é'.to_upper()", "É")]
	[InlineData("'x'.repeat(3)", "xxx")]
	[InlineData("'x'.repeat(0)", "")]
	public void Operations(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("'x'.repeat(-1)", "Count -1 is out of range [0 - 2147483647)")]
	[InlineData("'x'.repeat(1.5)", "Count 1.5 is out of range [0 - 2147483647)")]
	[InlineData("'x'.repeat(2000000000)", "Not enough memory for the result")]
	public void Repeat_WrongCount_IsRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message, 3, 15);
	}
}
