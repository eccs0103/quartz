using System.Globalization;
using Quartz.Domain;
using Quartz.Domain.Exceptions.Parsing;
using Quartz.Domain.Lexing;
using Quartz.Domain.Parsing;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Lexing.Token;

namespace Quartz.Application.Parsing;

public class Parser
{
	private static Dictionary<string, string> Brackets { get; } = new()
	{
		{ Definitions.Brackets.OpenParenthesis, Definitions.Brackets.CloseParenthesis },
		{ Definitions.Brackets.OpenBrace, Definitions.Brackets.CloseBrace },
		{ Definitions.Brackets.OpenBracket, Definitions.Brackets.CloseBracket },
	};

	public ModuleNode Parse(Token[] tokens)
	{
		Walker walker = new(tokens);
		return ParseModule(walker);
	}

	private ModuleNode ParseModule(Walker walker)
	{
		List<ImportNode> imports = [];
		while (walker.Peek(out Token? token1) && token1.Represents(Types.Keyword, Definitions.Keywords.From))
		{
			ImportNode import = ParseImport(walker);
			if (!walker.Peek(out Token? token2) || !token2.Represents(Types.Separator, Definitions.Separators.Semicolon)) throw new ExpectedIssue(Definitions.Separators.Semicolon, ~import.Range.End);
			walker.Index++;
			imports.Add(import);
		}

		List<TypeNode> types = [];
		while (walker.InRange) types.Add(ParseType(walker));

		return new ModuleNode([.. imports], [.. types], walker.RangePosition);
	}

	private ImportNode ParseImport(Walker walker)
	{
		if (!walker.Peek(out Token? token1) || !token1.Represents(Types.Keyword, Definitions.Keywords.From)) throw new ExpectedIssue(Definitions.Keywords.From, walker.RangePosition);
		walker.Index++;

		if (!walker.Peek(out Token? token2) || !token2.Represents(Types.Bracket, Definitions.Brackets.Quote)) throw new ExpectedIssue("module name", ~token1.Range.End);
		walker.Index++;

		if (!walker.Peek(out Token? token3) || !token3.Represents(Types.Literal)) throw new ExpectedIssue("module name", token2.Range);
		ValueNode literal = ParseLiteral(walker);

		if (!walker.Peek(out Token? token4) || !token4.Represents(Types.Bracket, Definitions.Brackets.Quote)) throw new ExpectedIssue("module name", token2.Range);
		ValueNode source = new(literal.Tag, literal.Value, token2.Range >> token4.Range);
		walker.Index++;

		if (!walker.Peek(out Token? token5) || !token5.Represents(Types.Keyword, Definitions.Keywords.Use)) throw new ExpectedIssue(Definitions.Keywords.Use, ~token4.Range.End);
		walker.Index++;

		if (!walker.Peek(out Token? token6) || !token6.Represents(Types.Bracket, Definitions.Brackets.OpenBrace)) throw new ExpectedIssue(Definitions.Brackets.OpenBrace, ~token5.Range.End);
		string open = token6.Value;
		if (!Brackets.TryGetValue(open, out string? close)) throw new UnmatchedBracketIssue(open, token6.Range);
		Walker subwalker = walker.GetSubwalker(open, close);
		IdentifierNode[] members = [.. ParseMembers(subwalker)];
		Token token7 = subwalker.Leave();

		return new ImportNode(source, members, token1.Range >> token7.Range);
	}

	private IEnumerable<IdentifierNode> ParseMembers(Walker walker)
	{
		while (true)
		{
			yield return ParseIdentifier(walker, "type name");
			if (!walker.Peek(out Token? token) || !token.Represents(Types.Separator, Definitions.Separators.Comma)) break;
			walker.Index++;
		}
	}

	private TypeNode ParseType(Walker walker)
	{
		IdentifierNode identifier = ParseIdentifier(walker, "type name");

		if (walker.Peek(out Token? token1) && token1.Represents(Types.Operator, Definitions.Brackets.OpenAngle))
		{
			walker.Index++;
			IdentifierNode[] generics = [.. ParseMembers(walker)];
			if (!walker.Peek(out Token? token2)) throw new ExpectedIssue(Definitions.Brackets.CloseAngle, ~walker.RangePosition.End);
			if (!token2.Represents(Types.Operator, Definitions.Brackets.CloseAngle)) throw new ExpectedIssue(Definitions.Brackets.CloseAngle, token2.Range);
			walker.Index++;
			identifier = new TemplateNode(identifier, generics, identifier.Range >> token2.Range);
		}

		ParameterNode[] parameters = ParseFormals(walker, identifier);

		InvocationNode? @base = null;
		if (walker.Peek(out Token? token3) && token3.Represents(Types.Keyword, Definitions.Keywords.From))
		{
			walker.Index++;
			IdentifierNode designator = ParseDesignator(walker);
			@base = ParseInvocation(walker, designator);
		}

		if (!walker.Peek(out Token? token4)) throw new ExpectedIssue(Definitions.Brackets.OpenBrace, ~walker.RangePosition.End);
		if (!token4.Represents(Types.Bracket, Definitions.Brackets.OpenBrace)) throw new ExpectedIssue(Definitions.Brackets.OpenBrace, token4.Range);
		string open = token4.Value;
		if (!Brackets.TryGetValue(open, out string? close)) throw new UnmatchedBracketIssue(open, token4.Range);
		Walker subwalker = walker.GetSubwalker(open, close);
		List<Node> statics = [];
		List<Node> instances = [];
		while (subwalker.InRange)
		{
			List<Node> members = instances;
			if (subwalker.Peek(out Token? token5) && token5.Represents(Types.Keyword, Definitions.Keywords.Static))
			{
				members = statics;
				subwalker.Index++;
			}
			if (subwalker.Peek(out Token? token6, 1) && token6.Represents(Types.Bracket, Definitions.Brackets.OpenParenthesis))
			{
				members.Add(ParseOperation(subwalker));
				continue;
			}

			members.Add(ParseData(subwalker));
			if (!subwalker.Peek(out Token? token7)) throw new ExpectedIssue(Definitions.Separators.Semicolon, ~subwalker.RangePosition.End);
			if (!token7.Represents(Types.Separator, Definitions.Separators.Semicolon)) throw new ExpectedIssue(Definitions.Separators.Semicolon, token7.Range);
			subwalker.Index++;
		}
		Token token8 = subwalker.Leave();

		return new TypeNode(identifier, parameters, @base, [.. statics], [.. instances], identifier.Range >> token8.Range);
	}

	private OperationNode ParseOperation(Walker walker)
	{
		IdentifierNode identifier = ParseIdentifier(walker, "identifier");

		ParameterNode[] parameters = ParseFormals(walker, identifier);

		TagNode result = ParseTag(walker);

		if (walker.Peek(out Token? token1) && token1.Represents(Types.Keyword, Definitions.Keywords.Return))
		{
			ReturnStatementNode statement = ParseReturnStatement(walker);
			if (!walker.Peek(out Token? token2)) throw new ExpectedIssue(Definitions.Separators.Semicolon, ~walker.RangePosition.End);
			if (!token2.Represents(Types.Separator, Definitions.Separators.Semicolon)) throw new ExpectedIssue(Definitions.Separators.Semicolon, token2.Range);
			walker.Index++;

			return new OperationNode(identifier, parameters, result, statement, identifier.Range >> statement.Range);
		}

		BlockNode block = ParseBlock(walker);

		return new OperationNode(identifier, parameters, result, block, identifier.Range >> block.Range);
	}

	private ParameterNode[] ParseFormals(Walker walker, IdentifierNode identifier)
	{
		if (!walker.Peek(out Token? token) || !token.Represents(Types.Bracket, Definitions.Brackets.OpenParenthesis)) throw new ExpectedIssue(Definitions.Brackets.OpenParenthesis, ~identifier.Range.End);
		string open = token.Value;
		if (!Brackets.TryGetValue(open, out string? close)) throw new UnmatchedBracketIssue(open, token.Range);
		Walker subwalker = walker.GetSubwalker(open, close);
		ParameterNode[] parameters = [];
		if (subwalker.InRange) parameters = [.. ParseParameters(subwalker)];
		subwalker.Leave();

		return parameters;
	}

	private IEnumerable<ParameterNode> ParseParameters(Walker walker)
	{
		while (true)
		{
			yield return ParseParameter(walker);
			if (!walker.Peek(out Token? token) || !token.Represents(Types.Separator, Definitions.Separators.Comma)) break;
			walker.Index++;
		}
	}

	private ParameterNode ParseParameter(Walker walker)
	{
		IdentifierNode identifier = ParseIdentifier(walker, "identifier");

		TagNode type = ParseTag(walker);

		return new ParameterNode(type, identifier, identifier.Range >> type.Range);
	}

	private BlockNode ParseBlock(Walker walker)
	{
		if (!walker.Peek(out Token? token1)) throw new ExpectedIssue(Definitions.Brackets.OpenBrace, ~walker.RangePosition.End);
		if (!token1.Represents(Types.Bracket, Definitions.Brackets.OpenBrace)) throw new ExpectedIssue(Definitions.Brackets.OpenBrace, token1.Range);
		string open = token1.Value;
		if (!Brackets.TryGetValue(open, out string? close)) throw new UnmatchedBracketIssue(open, token1.Range);
		Walker subwalker = walker.GetSubwalker(open, close);

		List<Node> statements = [];
		while (subwalker.InRange) statements.Add(ParseStatement(subwalker));

		Token token2 = subwalker.Leave();

		return new BlockNode([.. statements], token1.Range >> token2.Range);
	}

	private Node ParseStatement(Walker walker)
	{
		if (!walker.Peek(out Token? token1)) throw new ExpectedIssue("statement", ~walker.RangePosition.End);

		if (token1.Represents(Types.Keyword, Definitions.Keywords.If)) return ParseIfStatement(walker);

		if (token1.Represents(Types.Keyword, Definitions.Keywords.While)) return ParseWhileStatement(walker);
		if (token1.Represents(Types.Keyword, Definitions.Keywords.For)) return ParseForStatement(walker);

		if (token1.Represents(Types.Bracket, Definitions.Brackets.OpenBrace)) return ParseBlock(walker);

		Node statement = ParseSimpleStatement(walker);
		if (!walker.Peek(out Token? token2)) throw new ExpectedIssue(Definitions.Separators.Semicolon, ~walker.RangePosition.End);
		if (!token2.Represents(Types.Separator, Definitions.Separators.Semicolon)) throw new ExpectedIssue(Definitions.Separators.Semicolon, token2.Range);
		walker.Index++;

		return statement;
	}

	private Node ParseSimpleStatement(Walker walker)
	{
		if (!walker.Peek(out Token? token1)) throw new ExpectedIssue("statement", ~walker.RangePosition.End);

		if (token1.Represents(Types.Keyword, Definitions.Keywords.Break)) return ParseBreakStatement(walker);
		if (token1.Represents(Types.Keyword, Definitions.Keywords.Continue)) return ParseContinueStatement(walker);
		if (token1.Represents(Types.Keyword, Definitions.Keywords.Return)) return ParseReturnStatement(walker);
		if (token1.Represents(Types.Keyword, Definitions.Keywords.Throw)) return ParseThrowStatement(walker);

		if (token1.Represents(Types.Identifier) && walker.Peek(out Token? token2, 1) && token2.Represents(Types.Identifier)) return ParseData(walker);

		if (walker.Attempt(() => ParseAssignment(walker), out AssignmentNode? assignment)) return assignment;

		return ParseExpression(walker);
	}

	private BreakStatementNode ParseBreakStatement(Walker walker)
	{
		if (!walker.Peek(out Token? token) || !token.Represents(Types.Keyword, Definitions.Keywords.Break)) throw new ExpectedIssue(Definitions.Keywords.Break, walker.RangePosition);
		walker.Index++;

		return new BreakStatementNode(token.Range);
	}

	private ContinueStatementNode ParseContinueStatement(Walker walker)
	{
		if (!walker.Peek(out Token? token) || !token.Represents(Types.Keyword, Definitions.Keywords.Continue)) throw new ExpectedIssue(Definitions.Keywords.Continue, walker.RangePosition);
		walker.Index++;

		return new ContinueStatementNode(token.Range);
	}

	private DataNode ParseData(Walker walker)
	{
		IdentifierNode identifier = ParseIdentifier(walker, "identifier for data name");

		TagNode type = ParseTag(walker);
		if (!walker.Peek(out Token? token) || !token.Represents(Types.Operator, Definitions.Operators.Colon)) return new DataNode(type, identifier, null, identifier.Range >> type.Range);
		walker.Index++;

		Node value = ParseExpression(walker);
		return new DataNode(type, identifier, value, identifier.Range >> value.Range);
	}

	private AssignmentNode ParseAssignment(Walker walker)
	{
		Node target = ParsePrimary(walker);
		if (!walker.Peek(out Token? token) || !token.Represents(Types.Operator, Definitions.Operators.Colon)) throw new ExpectedIssue(Definitions.Operators.Colon, ~target.Range.End);
		walker.Index++;

		Node value = ParseExpression(walker);
		return new AssignmentNode(target, value, target.Range >> value.Range);
	}

	private IfStatementNode ParseIfStatement(Walker walker)
	{
		if (!walker.Peek(out Token? token1) || !token1.Represents(Types.Keyword, Definitions.Keywords.If)) throw new ExpectedIssue(Definitions.Keywords.If, walker.RangePosition);
		walker.Index++;

		if (!walker.Peek(out Token? token2) || !token2.Represents(Types.Bracket, Definitions.Brackets.OpenParenthesis)) throw new ExpectedIssue(Definitions.Brackets.OpenParenthesis, ~token1.Range.End);
		string open = token2.Value;
		if (!Brackets.TryGetValue(open, out string? close)) throw new UnmatchedBracketIssue(open, token2.Range);
		Walker subwalker = walker.GetSubwalker(open, close);
		Node condition = ParseExpression(subwalker);
		subwalker.Leave();

		Node then = ParseStatement(walker);
		if (!walker.Peek(out Token? token3) || !token3.Represents(Types.Keyword, Definitions.Keywords.Else)) return new IfStatementNode(condition, then, null, token1.Range >> then.Range);
		walker.Index++;

		Node @else = ParseStatement(walker);
		return new IfStatementNode(condition, then, @else, token1.Range >> @else.Range);
	}

	private WhileStatementNode ParseWhileStatement(Walker walker)
	{
		if (!walker.Peek(out Token? token1) || !token1.Represents(Types.Keyword, Definitions.Keywords.While)) throw new ExpectedIssue(Definitions.Keywords.While, walker.RangePosition);
		walker.Index++;

		if (!walker.Peek(out Token? token2) || !token2.Represents(Types.Bracket, Definitions.Brackets.OpenParenthesis)) throw new ExpectedIssue(Definitions.Brackets.OpenParenthesis, ~token1.Range.End);
		string open = token2.Value;
		if (!Brackets.TryGetValue(open, out string? close)) throw new UnmatchedBracketIssue(open, token2.Range);
		Walker subwalker = walker.GetSubwalker(open, close);
		Node condition = ParseExpression(subwalker);
		subwalker.Leave();

		Node body = ParseStatement(walker);
		return new WhileStatementNode(condition, body, token1.Range >> body.Range);
	}

	private ForStatementNode ParseForStatement(Walker walker)
	{
		if (!walker.Peek(out Token? token1) || !token1.Represents(Types.Keyword, Definitions.Keywords.For)) throw new ExpectedIssue(Definitions.Keywords.For, walker.RangePosition);
		walker.Index++;

		if (!walker.Peek(out Token? token2) || !token2.Represents(Types.Bracket, Definitions.Brackets.OpenParenthesis)) throw new ExpectedIssue(Definitions.Brackets.OpenParenthesis, ~token1.Range.End);
		string open = token2.Value;
		if (!Brackets.TryGetValue(open, out string? close)) throw new UnmatchedBracketIssue(open, token2.Range);
		Walker subwalker = walker.GetSubwalker(open, close);
		IdentifierNode item = ParseIdentifier(subwalker, "identifier for data name");

		TagNode type = ParseTag(subwalker);
		if (!subwalker.Peek(out Token? token3) || !token3.Represents(Types.Keyword, Definitions.Keywords.In)) throw new ExpectedIssue(Definitions.Keywords.In, ~type.Range.End);
		subwalker.Index++;

		Node iterator = ParseExpression(subwalker);
		subwalker.Leave();

		Node body = ParseStatement(walker);
		return new ForStatementNode(item, type, iterator, body, token1.Range >> body.Range);
	}

	private TagNode ParseTag(Walker walker)
	{
		IdentifierNode type = ParseIdentifier(walker, "identifier for type");

		if (walker.Peek(out Token? token1) && token1.Represents(Types.Operator, Definitions.Brackets.OpenAngle)) type = ParseTemplate(walker, type);

		if (walker.Peek(out Token? token2) && token2.Represents(Types.Operator, Definitions.Operators.Question))
		{
			type = new TemplateNode(new IdentifierNode(Definitions.Types.Nullable, type.Range), [new TagNode(type, type.Range)], type.Range >> token2.Range);
			walker.Index++;
		}

		return new TagNode(type, type.Range);
	}

	private ReturnStatementNode ParseReturnStatement(Walker walker)
	{
		if (!walker.Peek(out Token? token1) || !token1.Represents(Types.Keyword, Definitions.Keywords.Return)) throw new ExpectedIssue(Definitions.Keywords.Return, walker.RangePosition);
		walker.Index++;

		if (walker.Peek(out Token? token2) && token2.Represents(Types.Separator, Definitions.Separators.Semicolon)) return new ReturnStatementNode(null, token1.Range);

		if (walker.Attempt(() => ParseAssignment(walker), out AssignmentNode? assignment)) return new ReturnStatementNode(assignment, token1.Range >> assignment.Range);

		Node expression = ParseExpression(walker);

		return new ReturnStatementNode(expression, token1.Range >> expression.Range);
	}

	private ThrowStatementNode ParseThrowStatement(Walker walker)
	{
		if (!walker.Peek(out Token? token1) || !token1.Represents(Types.Keyword, Definitions.Keywords.Throw)) throw new ExpectedIssue(Definitions.Keywords.Throw, walker.RangePosition);
		walker.Index++;

		Node expression = ParseExpression(walker);

		return new ThrowStatementNode(expression, token1.Range >> expression.Range);
	}

	private Node ParseExpression(Walker walker)
	{
		return ParseDisjunction(walker);
	}

	private Node ParseDisjunction(Walker walker)
	{
		Node left = ParseConjunction(walker);
		while (walker.Peek(out Token? token) && token.Represents(Types.Keyword, Definitions.Keywords.Or))
		{
			IdentifierNode @operator = new(token.Value, token.Range);
			walker.Index++;

			Node right = ParseConjunction(walker);
			left = new DisjunctionNode(@operator, left, right, left.Range >> right.Range);
		}
		return left;
	}

	private Node ParseConjunction(Walker walker)
	{
		Node left = ParseRelation(walker);
		while (walker.Peek(out Token? token) && token.Represents(Types.Keyword, Definitions.Keywords.And))
		{
			IdentifierNode @operator = new(token.Value, token.Range);
			walker.Index++;

			Node right = ParseRelation(walker);
			left = new ConjunctionNode(@operator, left, right, left.Range >> right.Range);
		}
		return left;
	}

	private Node ParseRelation(Walker walker)
	{
		Node left = ParseAdditive(walker);
		while (walker.Peek(out Token? token) && token.Represents(Types.Operator, Definitions.Operators.NotEqual, Definitions.Operators.Equal, Definitions.Operators.LessOrEqual, Definitions.Operators.GreaterOrEqual, Definitions.Operators.Less, Definitions.Operators.Greater))
		{
			IdentifierNode @operator = new(token.Value, token.Range);
			walker.Index++;

			Node right = ParseAdditive(walker);
			left = new BinaryOperatorNode(@operator, left, right, left.Range >> right.Range);
		}
		return left;
	}

	private Node ParseAdditive(Walker walker)
	{
		Node left = ParseMultiplicative(walker);
		while (walker.Peek(out Token? token) && token.Represents(Types.Operator, Definitions.Operators.Plus, Definitions.Operators.Minus))
		{
			IdentifierNode @operator = new(token.Value, token.Range);
			walker.Index++;

			Node right = ParseMultiplicative(walker);
			left = new BinaryOperatorNode(@operator, left, right, left.Range >> right.Range);
		}
		return left;
	}

	private Node ParseMultiplicative(Walker walker)
	{
		Node left = ParsePrefix(walker);
		while (walker.Peek(out Token? token) && token.Represents(Types.Operator, Definitions.Operators.Multiply, Definitions.Operators.Divide, Definitions.Operators.Modulo))
		{
			IdentifierNode @operator = new(token.Value, token.Range);
			walker.Index++;

			Node right = ParsePrefix(walker);
			left = new BinaryOperatorNode(@operator, left, right, left.Range >> right.Range);
		}
		return left;
	}

	private Node ParsePrefix(Walker walker)
	{
		if (!walker.Peek(out Token? token) || !token.Represents(Types.Operator, Definitions.Operators.Plus, Definitions.Operators.Minus, Definitions.Operators.Not)) return ParsePrimary(walker);
		IdentifierNode @operator = new(token.Value, token.Range);
		walker.Index++;

		Node target = ParsePrimary(walker);
		return new UnaryOperatorNode(@operator, target, token.Range >> target.Range);
	}

	private Node ParsePrimary(Walker walker)
	{
		Node node = ParseAtomic(walker);
		while (walker.Peek(out Token? token) && (token.Represents(Types.Operator, Definitions.Operators.Dot) || token.Represents(Types.Bracket, Definitions.Brackets.OpenParenthesis) || token.Represents(Types.Bracket, Definitions.Brackets.OpenBracket))) node = ParsePostfix(walker, node);
		return node;
	}

	private Node ParseAtomic(Walker walker)
	{
		if (!walker.Peek(out Token? token1)) throw new ExpectedIssue("expression", ~walker.RangePosition.End);
		switch (token1.Type)
		{
		case Types.Number: return ParseNumber(walker);
		case Types.Character: return ParseCharacter(walker);
		case Types.Identifier: return ParseDesignator(walker);
		case Types.Keyword:
		{
			if (token1.Represents(Definitions.Keywords.True, Definitions.Keywords.False)) return ParseBoolean(walker);
			if (token1.Represents(Definitions.Keywords.Null))
			{
				walker.Index++;
				return new ValueNode(Definitions.Types.Null, null, token1.Range);
			}
			if (token1.Represents(Definitions.Keywords.NotANumber))
			{
				walker.Index++;
				return new ValueNode(Definitions.Types.Number, double.NaN, token1.Range);
			}
			if (token1.Represents(Definitions.Keywords.Infinity))
			{
				walker.Index++;
				return new ValueNode(Definitions.Types.Number, double.PositiveInfinity, token1.Range);
			}
			if (token1.Represents(Definitions.Keywords.This))
			{
				walker.Index++;
				return new IdentifierNode(token1.Value, token1.Range);
			}
			throw new UnexpectedIssue(token1.Value, token1.Range);
		}
		case Types.Bracket:
		{
			if (token1.Represents(Definitions.Brackets.Quote)) return ParseString(walker);
			if (token1.Represents(Definitions.Brackets.OpenParenthesis))
			{
				string open = token1.Value;
				if (!Brackets.TryGetValue(open, out string? close)) throw new UnmatchedBracketIssue(open, token1.Range);
				Walker subwalker = walker.GetSubwalker(open, close);
				Node expression = ParseExpression(subwalker);
				subwalker.Leave();

				return expression;
			}
			if (token1.Represents(Definitions.Brackets.OpenBracket))
			{
				string open = token1.Value;
				if (!Brackets.TryGetValue(open, out string? close)) throw new UnmatchedBracketIssue(open, token1.Range);
				Walker subwalker = walker.GetSubwalker(open, close);
				Node[] elements = [];
				if (subwalker.InRange) elements = [.. ParseArguments(subwalker)];
				Token token2 = subwalker.Leave();

				return new ArrayNode(elements, token1.Range >> token2.Range);
			}
			throw new UnexpectedIssue(token1.Value, token1.Range);
		}
		default: throw new UnexpectedIssue(token1.Value, token1.Range);
		}
	}

	private ValueNode ParseNumber(Walker walker)
	{
		if (!walker.Peek(out Token? token) || !token.Represents(Types.Number)) throw new ExpectedIssue("number", walker.RangePosition);
		ValueNode number = new(Definitions.Types.Number, double.Parse(token.Value, CultureInfo.InvariantCulture), token.Range);
		walker.Index++;

		return number;
	}

	private StringNode ParseString(Walker walker)
	{
		if (!walker.Peek(out Token? token1) || !token1.Represents(Types.Bracket, Definitions.Brackets.Quote)) throw new ExpectedIssue(Definitions.Brackets.Quote, walker.RangePosition);
		walker.Index++;

		List<Node> parts = [];
		while (walker.Peek(out Token? token2) && !token2.Represents(Types.Bracket, Definitions.Brackets.Quote))
		{
			if (token2.Represents(Types.Literal))
			{
				parts.Add(ParseLiteral(walker));
				continue;
			}
			Node? hole = ParseHole(walker);
			if (hole != null) parts.Add(hole);
		}
		if (!walker.Peek(out Token? token3)) throw new ExpectedIssue(Definitions.Brackets.Quote, ~walker.RangePosition.End);
		walker.Index++;

		return new StringNode([.. parts], token1.Range >> token3.Range);
	}

	private ValueNode ParseLiteral(Walker walker)
	{
		if (!walker.Peek(out Token? token) || !token.Represents(Types.Literal)) throw new ExpectedIssue("text", walker.RangePosition);
		ValueNode literal = new(Definitions.Types.String, Notation.Unescape(token.Value), token.Range);
		walker.Index++;

		return literal;
	}

	private Node? ParseHole(Walker walker)
	{
		if (!walker.Peek(out Token? token) || !token.Represents(Types.Bracket, Definitions.Brackets.OpenBrace)) throw new ExpectedIssue(Definitions.Brackets.OpenBrace, walker.RangePosition);
		string open = token.Value;
		if (!Brackets.TryGetValue(open, out string? close)) throw new UnmatchedBracketIssue(open, token.Range);
		Walker subwalker = walker.GetSubwalker(open, close);
		Node? expression = null;
		if (subwalker.InRange) expression = ParseExpression(subwalker);
		subwalker.Leave();

		return expression;
	}

	private ValueNode ParseCharacter(Walker walker)
	{
		if (!walker.Peek(out Token? token) || !token.Represents(Types.Character)) throw new ExpectedIssue("character", walker.RangePosition);
		ValueNode character = new(Definitions.Types.Character, Notation.Unescape(token.Value.Substring(1, token.Value.Length - 2)).Single(), token.Range);
		walker.Index++;

		return character;
	}

	private IdentifierNode ParseDesignator(Walker walker)
	{
		IdentifierNode identifier = ParseIdentifier(walker, "identifier expression");

		if (walker.Peek(out Token? token) && token.Represents(Types.Operator, Definitions.Brackets.OpenAngle) && walker.Attempt(() => ParseTemplate(walker, identifier), out TemplateNode? template)) return template;

		return identifier;
	}

	private TemplateNode ParseTemplate(Walker walker, IdentifierNode identifier)
	{
		if (!walker.Peek(out Token? token1) || !token1.Represents(Types.Operator, Definitions.Brackets.OpenAngle)) throw new ExpectedIssue(Definitions.Brackets.OpenAngle, walker.RangePosition);
		walker.Index++;

		IdentifierNode[] generics = [.. ParseGenerics(walker)];
		if (!walker.Peek(out Token? token2)) throw new ExpectedIssue(Definitions.Brackets.CloseAngle, ~walker.RangePosition.End);
		if (!token2.Represents(Types.Operator, Definitions.Brackets.CloseAngle)) throw new ExpectedIssue(Definitions.Brackets.CloseAngle, token2.Range);
		walker.Index++;

		return new TemplateNode(identifier, generics, identifier.Range >> token2.Range);
	}

	private IEnumerable<IdentifierNode> ParseGenerics(Walker walker)
	{
		while (true)
		{
			yield return ParseTag(walker);
			if (!walker.Peek(out Token? token) || !token.Represents(Types.Separator, Definitions.Separators.Comma)) break;
			walker.Index++;
		}
	}

	private ValueNode ParseBoolean(Walker walker)
	{
		if (!walker.Peek(out Token? token) || !token.Represents(Types.Keyword, Definitions.Keywords.True, Definitions.Keywords.False)) throw new ExpectedIssue("boolean", walker.RangePosition);
		ValueNode boolean = new(Definitions.Types.Boolean, bool.Parse(token.Value), token.Range);
		walker.Index++;

		return boolean;
	}

	private Node ParsePostfix(Walker walker, Node node)
	{
		if (!walker.Peek(out Token? token1)) throw new ExpectedIssue("postfix", ~node.Range.End);
		if (token1.Represents(Types.Operator, Definitions.Operators.Dot))
		{
			walker.Index++;
			IdentifierNode member = ParseIdentifier(walker, "member name");

			return new FieldNode(node, member, node.Range >> member.Range);
		}
		if (token1.Represents(Types.Bracket, Definitions.Brackets.OpenParenthesis)) return ParseInvocation(walker, node);
		if (token1.Represents(Types.Bracket, Definitions.Brackets.OpenBracket))
		{
			string open = token1.Value;
			if (!Brackets.TryGetValue(open, out string? close)) throw new UnmatchedBracketIssue(open, token1.Range);
			Walker subwalker = walker.GetSubwalker(open, close);
			Node index = ParseExpression(subwalker);
			Token token2 = subwalker.Leave();

			return new IndexNode(node, index, node.Range >> token2.Range);
		}
		throw new UnexpectedIssue(token1.Value, token1.Range);
	}

	private IdentifierNode ParseIdentifier(Walker walker, string expected)
	{
		if (!walker.Peek(out Token? token)) throw new ExpectedIssue(expected, ~walker.RangePosition.End);
		if (!token.Represents(Types.Identifier)) throw new ExpectedIssue(expected, token.Range);
		IdentifierNode identifier = new(token.Value, token.Range);
		walker.Index++;

		return identifier;
	}

	private InvocationNode ParseInvocation(Walker walker, Node target)
	{
		if (!walker.Peek(out Token? token1) || !token1.Represents(Types.Bracket, Definitions.Brackets.OpenParenthesis)) throw new ExpectedIssue(Definitions.Brackets.OpenParenthesis, ~target.Range.End);
		string open = token1.Value;
		if (!Brackets.TryGetValue(open, out string? close)) throw new UnmatchedBracketIssue(open, token1.Range);
		Walker subwalker = walker.GetSubwalker(open, close);
		Node[] arguments = [];
		if (subwalker.InRange) arguments = [.. ParseArguments(subwalker)];
		Token token2 = subwalker.Leave();

		return new InvocationNode(target, arguments, target.Range >> token2.Range);
	}

	private IEnumerable<Node> ParseArguments(Walker walker)
	{
		while (true)
		{
			yield return ParseExpression(walker);
			if (!walker.Peek(out Token? token) || !token.Represents(Types.Separator, Definitions.Separators.Comma)) break;
			walker.Index++;
		}
	}
}
