using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class TextTests
{
	[Theory]
	[InlineData("\"{1 + 2}\"", "3")]
	[InlineData("\"{1.5}\"", "1.5")]
	[InlineData("\"{true}\"", "true")]
	[InlineData("\"{null}\"", "null")]
	[InlineData("\"{'c'}\"", "c")]
	[InlineData("\"{\"x\"}\"", "x")]
	[InlineData("\"{[1, 2]}\"", "[1, 2]")]
	[InlineData("\"{[\"a\", \"b\"]}\"", "[a, b]")]
	[InlineData("\"{Number}\"", "Number")]
	[InlineData("\"{Array<Number>}\"", "Array<Number>")]
	[InlineData("\"{Nullable<Number>}\"", "Nullable<Number>")]
	[InlineData("\"{Nullable}\"", "Nullable")]
	[InlineData("\"{Array}\"", "Array")]
	[InlineData("\"{Iterator.range(2)}\"", "[instance Sequence<Number>]")]
	[InlineData("\"{nan} {infinity} {-infinity}\"", "nan infinity -infinity")]
	[InlineData("\"{Console}\"", "Console")]
	public void Hole_AnyValue_BecomesText(string text, string expected)
	{
		Script.Write(text).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("\"a{1}b{2}c\"", "a1b2c")]
	[InlineData("\"{1}{2}\"", "12")]
	[InlineData("\"[{}]\"", "[]")]
	[InlineData("\"{}\"", "")]
	[InlineData("\"\"", "")]
	[InlineData("\"{\"{\"in\"}-{1}\"}\"", "in-1")]
	[InlineData("\"a}b\"", "a}b")]
	[InlineData("\"\\{x\\}\"", "{x}")]
	[InlineData("\"\\\" \\\\ \\'\"", "\" \\ '")]
	[InlineData("\"{'\\''} {'\\\\'}\"", "' \\")]
	public void Text_Shapes(string text, string expected)
	{
		Script.Write(text).ShouldPrint(expected);
	}

	[Fact]
	public void Text_ControlEscapes()
	{
		Script.Write("\"a\\tb\\nc\"").ShouldPrint("a\tb", "c");
		Script.Write("\"\\n\\t\\r\\0\".length()").ShouldPrint("4");
		Script.Write("'\\0'.to_number()").ShouldPrint("0");
		Script.Write("'\\r'.to_number()").ShouldPrint("13");
	}

	[Fact]
	public void Text_ZeroBeforeDigits()
	{
		Script.Write("\"\\012\".length()").ShouldPrint("3");
	}

	[Fact]
	public void Hole_UsesData()
	{
		Script.RunMain("first String : \"John\";\nage Number : 30;\nConsole.write(\"{first} is {age + 1}\");").ShouldPrint("John is 31");
	}

	[Fact]
	public void Hole_RunsOnce()
	{
		Script.Run("from \"environment\" use { Console };\nDeveloper() {\nstatic side() Number { Console.write(\"ran\"); return 1; }\nstatic main() Null return Console.write(\"{this.side()}\");\n}").ShouldPrint("ran", "1");
	}

	[Fact]
	public void Hole_WithError_IsRefusedInside()
	{
		Script.Write("\"a{missing}b\"").ShouldFail("Symbol 'missing' not found", 3, 18);
	}

	[Fact]
	public void Hole_Unicode_IsKept()
	{
		Script.Write("\"héllo ✓\"").ShouldPrint("héllo ✓");
	}
}
