using Quartz.Application.Lexing;
using Quartz.Domain.Exceptions;
using Quartz.Domain.Exceptions.Lexing;
using Quartz.Domain.Exceptions.Parsing;
using Quartz.Domain.Lexing;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests.Lexing;

public sealed class LexerTests
{
	private static Lexer Lexer { get; } = new();

	private static string[] Describe(string code)
	{
		return [.. Lexer.Tokenize(code).Select(token => $"{token.Type} {token.Value}")];
	}

	private static string Fail(string code)
	{
		return Should.Throw<Issue>(() => Lexer.Tokenize(code)).Message;
	}

	[Fact]
	public void Tokenize_Empty_GivesNothing()
	{
		Lexer.Tokenize(string.Empty).ShouldBeEmpty();
	}

	[Fact]
	public void Tokenize_OnlySpaceAndComments_GivesNothing()
	{
		Lexer.Tokenize(" \t\r\n// comment\n//\r\n").ShouldBeEmpty();
	}

	[Fact]
	public void Tokenize_EveryKind()
	{
		Describe("x Number : 1.5 + 'c'; f(\"t\", [true])").ShouldBe(
		[
			"Identifier x", "Identifier Number", "Operator :", "Number 1.5", "Operator +", "Character 'c'", "Separator ;",
			"Identifier f", "Bracket (", "Bracket \"", "Literal t", "Bracket \"", "Separator ,", "Bracket [", "Keyword true", "Bracket ]", "Bracket )",
		]);
	}

	[Theory]
	[InlineData("true")]
	[InlineData("false")]
	[InlineData("null")]
	[InlineData("nan")]
	[InlineData("infinity")]
	[InlineData("and")]
	[InlineData("or")]
	[InlineData("if")]
	[InlineData("else")]
	[InlineData("while")]
	[InlineData("for")]
	[InlineData("in")]
	[InlineData("continue")]
	[InlineData("break")]
	[InlineData("return")]
	[InlineData("throw")]
	[InlineData("from")]
	[InlineData("use")]
	public void Tokenize_Keyword(string word)
	{
		Describe(word).ShouldBe([$"Keyword {word}"]);
	}

	[Theory]
	[InlineData("iffy")]
	[InlineData("and_x")]
	[InlineData("_")]
	[InlineData("_1")]
	[InlineData("x1")]
	[InlineData("True")]
	[InlineData("NULL")]
	[InlineData("Infinity")]
	public void Tokenize_NameThatIsNotKeyword_IsIdentifier(string word)
	{
		Describe(word).ShouldBe([$"Identifier {word}"]);
	}

	[Theory]
	[InlineData("0", new[] { "Number 0" })]
	[InlineData("007", new[] { "Number 007" })]
	[InlineData("3.25", new[] { "Number 3.25" })]
	[InlineData("1.", new[] { "Number 1", "Operator ." })]
	[InlineData(".5", new[] { "Operator .", "Number 5" })]
	[InlineData("1.2.3", new[] { "Number 1.2", "Operator .", "Number 3" })]
	[InlineData("12ab", new[] { "Number 12", "Identifier ab" })]
	[InlineData("-4", new[] { "Operator -", "Number 4" })]
	public void Tokenize_Numbers(string code, string[] expected)
	{
		Describe(code).ShouldBe(expected);
	}

	[Theory]
	[InlineData(">=")]
	[InlineData("<=")]
	[InlineData("!=")]
	[InlineData("=")]
	[InlineData(">")]
	[InlineData("<")]
	[InlineData("+")]
	[InlineData("-")]
	[InlineData("*")]
	[InlineData("/")]
	[InlineData("%")]
	[InlineData(":")]
	[InlineData("?")]
	[InlineData("!")]
	[InlineData(".")]
	public void Tokenize_Operator(string symbol)
	{
		Describe(symbol).ShouldBe([$"Operator {symbol}"]);
	}

	[Fact]
	public void Tokenize_OperatorsTakeLongestMatch()
	{
		Describe(">==<!!=").ShouldBe(["Operator >=", "Operator =", "Operator <", "Operator !", "Operator !="]);
	}

	[Fact]
	public void Tokenize_BracketsAndSeparators()
	{
		Describe("(){}[];,").ShouldBe(["Bracket (", "Bracket )", "Bracket {", "Bracket }", "Bracket [", "Bracket ]", "Separator ;", "Separator ,"]);
	}

	[Fact]
	public void Tokenize_Comment_RunsToLineEnd()
	{
		Describe("a // b c\nd // e\r\nf").ShouldBe(["Identifier a", "Identifier d", "Identifier f"]);
	}

	[Fact]
	public void Tokenize_CommentInsideText_IsText()
	{
		Describe("\"a // b\"").ShouldBe(["Bracket \"", "Literal a // b", "Bracket \""]);
	}

	[Fact]
	public void Tokenize_EmptyText()
	{
		Describe("\"\"").ShouldBe(["Bracket \"", "Bracket \""]);
	}

	[Fact]
	public void Tokenize_TextWithHole()
	{
		Describe("\"a{b + 1}c\"").ShouldBe(["Bracket \"", "Literal a", "Bracket {", "Identifier b", "Operator +", "Number 1", "Bracket }", "Literal c", "Bracket \""]);
	}

	[Fact]
	public void Tokenize_EmptyHole()
	{
		Describe("\"{}\"").ShouldBe(["Bracket \"", "Bracket {", "Bracket }", "Bracket \""]);
	}

	[Fact]
	public void Tokenize_TextInsideHole()
	{
		Describe("\"a{\"b{c}\"}\"").ShouldBe(["Bracket \"", "Literal a", "Bracket {", "Bracket \"", "Literal b", "Bracket {", "Identifier c", "Bracket }", "Bracket \"", "Bracket }", "Bracket \""]);
	}

	[Fact]
	public void Tokenize_BracesInsideHole_AreCounted()
	{
		Describe("\"{f({})}\"").ShouldBe(["Bracket \"", "Bracket {", "Identifier f", "Bracket (", "Bracket {", "Bracket }", "Bracket )", "Bracket }", "Bracket \""]);
	}

	[Fact]
	public void Tokenize_ClosingBraceInText_IsText()
	{
		Describe("\"a}b\"").ShouldBe(["Bracket \"", "Literal a}b", "Bracket \""]);
	}

	[Theory]
	[InlineData("\\n")]
	[InlineData("\\t")]
	[InlineData("\\r")]
	[InlineData("\\0")]
	[InlineData("\\\\")]
	[InlineData("\\\"")]
	[InlineData("\\'")]
	[InlineData("\\{")]
	[InlineData("\\}")]
	public void Tokenize_EscapeInText_StaysInLiteral(string escape)
	{
		Describe($"\"a{escape}b\"").ShouldBe(["Bracket \"", $"Literal a{escape}b", "Bracket \""]);
	}

	[Theory]
	[InlineData("\\n")]
	[InlineData("\\t")]
	[InlineData("\\r")]
	[InlineData("\\0")]
	[InlineData("\\\\")]
	[InlineData("\\\"")]
	[InlineData("\\'")]
	[InlineData("\\{")]
	[InlineData("\\}")]
	public void Tokenize_EscapeInCharacter(string escape)
	{
		Describe($"'{escape}'").ShouldBe([$"Character '{escape}'"]);
	}

	[Theory]
	[InlineData("\"a\\qb\"", "Unexpected character '\\' at line 1 column 3")]
	[InlineData("\"\\u0041\"", "Unexpected character '\\' at line 1 column 2")]
	[InlineData("\"a\\", "Unexpected character '\\' at line 1 column 3")]
	[InlineData("'\\q'", "Unexpected character ''' at line 1 column 1")]
	public void Tokenize_UnknownEscape_IsRefused(string code, string message)
	{
		Fail(code).ShouldBe(message);
	}

	[Theory]
	[InlineData("'a'")]
	[InlineData("' '")]
	[InlineData("'\"'")]
	[InlineData("'{'")]
	[InlineData("'é'")]
	public void Tokenize_Character(string code)
	{
		Describe(code).ShouldBe([$"Character {code}"]);
	}

	[Theory]
	[InlineData("''", "Unexpected character ''' at line 1 column 1")]
	[InlineData("'ab'", "Unexpected character ''' at line 1 column 1")]
	[InlineData("'a", "Unexpected character ''' at line 1 column 1")]
	[InlineData("'\n'", "Unexpected character ''' at line 1 column 1")]
	[InlineData("x '", "Unexpected character ''' at line 1 column 3")]
	public void Tokenize_BrokenCharacter_IsRefused(string code, string message)
	{
		Fail(code).ShouldBe(message);
	}

	[Theory]
	[InlineData("$", "Unexpected character '$' at line 1 column 1")]
	[InlineData("a & b", "Unexpected character '&' at line 1 column 3")]
	[InlineData("a | b", "Unexpected character '|' at line 1 column 3")]
	[InlineData("café", "Unexpected character 'é' at line 1 column 4")]
	[InlineData("١٢", "Unexpected character '١' at line 1 column 1")]
	[InlineData("a\u00A0b", "Unexpected character '\u00A0' at line 1 column 2")]
	[InlineData("#", "Unexpected character '#' at line 1 column 1")]
	[InlineData("@", "Unexpected character '@' at line 1 column 1")]
	[InlineData("\\", "Unexpected character '\\' at line 1 column 1")]
	[InlineData("'", "Unexpected character ''' at line 1 column 1")]
	public void Tokenize_UnknownCharacter_IsRefused(string code, string message)
	{
		Fail(code).ShouldBe(message);
	}

	[Theory]
	[InlineData("\"abc", "Unexpected character '\"' at line 1 column 1")]
	[InlineData("x \"a\nb\"", "Unexpected character '\"' at line 1 column 3")]
	[InlineData("\"a\r\n\"", "Unexpected character '\"' at line 1 column 1")]
	[InlineData("\"a{b", "Unmatched bracket '{' at line 1 column 3")]
	[InlineData("\"a{b\"", "Unmatched bracket '{' at line 1 column 3")]
	[InlineData("\"a{b\n}\"", "Unmatched bracket '{' at line 1 column 3")]
	[InlineData("\"{\"x\"", "Unmatched bracket '{' at line 1 column 2")]
	[InlineData("\"{ // c\n}\"", "Unmatched bracket '{' at line 1 column 2")]
	public void Tokenize_UnclosedText_IsRefused(string code, string message)
	{
		Fail(code).ShouldBe(message);
	}

	[Fact]
	public void Tokenize_UnclosedText_IsLexingOrParsingIssue()
	{
		Should.Throw<UnexpectedCharacterIssue>(() => Lexer.Tokenize("\"a"));
		Should.Throw<UnmatchedBracketIssue>(() => Lexer.Tokenize("\"{"));
	}

	[Fact]
	public void Tokenize_Positions_CountLinesAndColumns()
	{
		Token[] tokens = Lexer.Tokenize("ab cd\n\tef\r\ngh\ri");

		tokens.Select(token => $"{token.Value} {token.RangePosition}").ShouldBe(
		[
			"ab from line 1 column 1 to line 1 column 2",
			"cd from line 1 column 4 to line 1 column 5",
			"ef from line 2 column 2 to line 2 column 3",
			"gh from line 3 column 1 to line 3 column 2",
			"i from line 4 column 1 to line 4 column 1",
		]);
	}

	[Fact]
	public void Tokenize_PositionAfterComment_IsOnNextLine()
	{
		Fail("// note\r\n  $").ShouldBe("Unexpected character '$' at line 2 column 3");
	}

	[Fact]
	public void Tokenize_PositionInsideText_CountsTextCharacters()
	{
		Token[] tokens = Lexer.Tokenize("\"ab{c}\"");

		tokens.Select(token => token.RangePosition.Begin.Column).ShouldBe([0u, 1u, 3u, 4u, 5u, 6u]);
	}

	[Fact]
	public void Token_ToString_NamesTypeValueAndPlace()
	{
		Lexer.Tokenize("\n  x")[0].ToString().ShouldBe("Identifier 'x' at line 2 column 3");
	}

	[Fact]
	public void Token_Represents()
	{
		Token token = Lexer.Tokenize("+")[0];

		token.Represents().ShouldBeTrue();
		token.Represents("-", "+").ShouldBeTrue();
		token.Represents("-").ShouldBeFalse();
		token.Represents(Token.Types.Operator, "+").ShouldBeTrue();
		token.Represents(Token.Types.Bracket, "+").ShouldBeFalse();
	}
}
