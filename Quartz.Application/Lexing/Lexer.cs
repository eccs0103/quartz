using System.Text.RegularExpressions;
using Quartz.Domain;
using Quartz.Domain.Exceptions;
using Quartz.Domain.Exceptions.Lexing;
using Quartz.Domain.Exceptions.Parsing;
using Quartz.Domain.Lexing;
using Quartz.Shared.Extensions;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Lexing.Token;

namespace Quartz.Application.Lexing;

public partial class Lexer
{
	private class Nesting
	{
		private Stack<Token> Openers { get; } = [];

		public bool IsOpen => Openers.Count > 0;
		public bool InText => Openers.TryPeek(out Token? top) && top.Represents(Types.Bracket, Definitions.Brackets.Quote);

		public void Track(Token token)
		{
			if (token.Type != Types.Bracket) return;
			if (token.Represents(Definitions.Brackets.Quote) && InText)
			{
				Openers.Pop();
				return;
			}
			if (token.Represents(Definitions.Brackets.Quote) || (IsOpen && token.Represents(Definitions.Brackets.OpenBrace)))
			{
				Openers.Push(token);
				return;
			}
			if (IsOpen && token.Represents(Definitions.Brackets.CloseBrace)) Openers.Pop();
		}

		public Issue Unclosed()
		{
			if (Openers.Count > 1)
			{
				Token hole = Openers.ElementAt(Openers.Count - 2);
				return new UnmatchedBracketIssue(hole.Value, hole.RangePosition);
			}
			Token text = Openers.Peek();
			return new UnexpectedCharacterIssue(text.Value[0], text.RangePosition);
		}
	}

	private const string Number = Integer + @"(\." + Integer + ")?";
	private const string Integer = Digit + "+";
	private const string Literal = "([" + Any + @"-[""" + Backslash + "{" + LineBreak + "]]|" + Escape + ")+";
	private const string Character = "'([" + Any + "-['" + Backslash + LineBreak + "]]|" + Escape + ")'";
	private const string Escape = Backslash + "[ntr0" + Backslash + @"""'{}]";
	private const string Backslash = @"\\";
	private const string Identifier = Name;
	private const string Name = Letter + "(" + Letter + "|" + Digit + ")*";
	private const string Letter = "[A-Za-z_]";
	private const string Digit = "[0-9]";
	private static HashSet<string> Keywords { get; } = [.. Definitions.Keywords.All];
	private const string Comment = "//[" + Any + "-[" + LineBreak + "]]*";
	private const string Any = @"\s\S";
	private const string Whitespace = @"[ \t" + LineBreak + "]+";
	private const string LineBreak = @"\r\n";

	private static (Regex Pattern, Types? Type)[] Patterns { get; } =
	[
		(CharacterPattern(), Types.Character),
		(WhitespacePattern(), null),
		(CommentPattern(), null),
		(NumberPattern(), Types.Number),
		(OperatorPattern(), Types.Operator),
		(IdentifierPattern(), Types.Identifier),
		(BracketsPattern(), Types.Bracket),
		(SeparatorPattern(), Types.Separator),
	];
	private static (Regex Pattern, Types? Type)[] TextPatterns { get; } =
	[
		(LiteralPattern(), Types.Literal),
		(TextBracketsPattern(), Types.Bracket),
	];

	private static void FixKeyword(ref Types type, string value)
	{
		if (type != Types.Identifier || !Keywords.Contains(value)) return;
		type = Types.Keyword;
	}

	private static (Regex Pattern, Types? Type)[] Choose(Nesting nesting)
	{
		if (nesting.InText) return TextPatterns;
		return Patterns;
	}

	[GeneratedRegex(@"\G" + Whitespace, RegexOptions.Compiled)]
	private static partial Regex WhitespacePattern();

	[GeneratedRegex(@"\G" + Comment, RegexOptions.Compiled)]
	private static partial Regex CommentPattern();

	[GeneratedRegex(@"\G" + Number, RegexOptions.Compiled)]
	private static partial Regex NumberPattern();

	[GeneratedRegex(@"\G" + Literal, RegexOptions.Compiled)]
	private static partial Regex LiteralPattern();

	[GeneratedRegex(@"\G" + Character, RegexOptions.Compiled)]
	private static partial Regex CharacterPattern();

	[GeneratedRegex(@"\G(>=?|<=?|!=|=|\+|-|\*|/|%|:|\?|&|\||!|\.)", RegexOptions.Compiled)]
	private static partial Regex OperatorPattern();

	[GeneratedRegex(@"\G" + Identifier, RegexOptions.Compiled)]
	private static partial Regex IdentifierPattern();

	[GeneratedRegex(@"\G[(){}[\]""]", RegexOptions.Compiled)]
	private static partial Regex BracketsPattern();

	[GeneratedRegex(@"\G[{""]", RegexOptions.Compiled)]
	private static partial Regex TextBracketsPattern();

	[GeneratedRegex(@"\G[;,]", RegexOptions.Compiled)]
	private static partial Regex SeparatorPattern();

	public Token[] Tokenize(string code)
	{
		List<Token> tokens = [];
		Nesting nesting = new();
		Position begin = new(0, 0);
		int cursor = 0;
		while (cursor < code.Length)
		{
			bool hasChanges = false;
			foreach ((Regex regex, Types? unknown) in Choose(nesting))
			{
				Match match = regex.Match(code, cursor);
				if (!match.Success || match.Index != cursor) continue;
				(string value, int length) = match;
				cursor += length;

				MutablePosition position = new(begin);
				Position end = position.Increment(value.Take(length - 1)).ToImmutable();
				if (unknown is Types type)
				{
					FixKeyword(ref type, value);
					Token token = new(type, value, begin >> end);
					tokens.Add(token);
					nesting.Track(token);
				}
				else if (nesting.IsOpen && value.AsSpan().ContainsAny('\r', '\n')) throw nesting.Unclosed();
				begin = position.Increment(value.TakeLast(1)).ToImmutable();

				hasChanges = true;
				break;
			}
			if (!hasChanges && nesting.InText && (code[cursor] == '\r' || code[cursor] == '\n')) throw nesting.Unclosed();
			if (!hasChanges) throw new UnexpectedCharacterIssue(code[cursor], ~begin);
		}
		if (nesting.IsOpen) throw nesting.Unclosed();
		return [.. tokens];
	}
}
