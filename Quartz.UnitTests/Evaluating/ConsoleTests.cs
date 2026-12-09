using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class ConsoleTests
{
	[Theory]
	[InlineData("1", "1")]
	[InlineData("\"text\"", "text")]
	[InlineData("null", "null")]
	[InlineData("[1, [true]]", "[1, [true]]")]
	[InlineData("Console", "Console")]
	public void Write_Value(string value, string expected)
	{
		Script.Write(value).ShouldPrint(expected);
	}

	[Fact]
	public void Write_Nothing_IsEmptyLine()
	{
		Script.Main("Console.write();\nConsole.write(\"x\");").ShouldPrint(string.Empty, "x");
	}

	[Fact]
	public void Write_TwoValues_IsRefused()
	{
		Script.Write("\"a\", \"b\"").ShouldFail("No overload for 'write' matches arguments (Type, String, String)", 3, 1);
	}

	[Fact]
	public void Read_GivesLine()
	{
		Script.Main("name String : Console.read();\nConsole.write(\"Hello {name}\");", "Ada\nrest\n").ShouldPrint("Hello Ada");
	}

	[Fact]
	public void Read_WithMessage_WritesItFirst()
	{
		Script.Main("name String : Console.read(\"Name: \");\nConsole.write(name);", "Ada\n").ShouldPrint("Name: Ada");
	}

	[Fact]
	public void Read_EmptyLine_IsEmptyText()
	{
		Script.Main("Console.write(Console.read().is_empty());", "\n").ShouldPrint("true");
	}

	[Fact]
	public void Read_LinesInOrder()
	{
		Script.Main("Console.write(Console.read() + Console.read());", "a\r\nb\n").ShouldPrint("ab");
	}

	[Theory]
	[InlineData("Console.read();", 1)]
	[InlineData("Console.read(\"? \");", 1)]
	[InlineData("x String : Console.read();", 12)]
	public void Read_AtEndOfInput_IsRefused(string code, int column)
	{
		Script.Main(code, string.Empty).ShouldFail("No input left to read", 3, column);
	}

	[Fact]
	public void Read_NonTextMessage_IsRefused()
	{
		Script.Main("Console.read(1);").ShouldFail("No overload for 'read' matches arguments (Type, Number)", 3, 1);
	}
}
