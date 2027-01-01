using Quartz.Application.Lexing;
using Quartz.Application.Parsing;
using Quartz.Domain.Exceptions;
using Quartz.Domain.Exceptions.Parsing;
using Quartz.Domain.Parsing;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests.Parsing;

public sealed class ParserTests
{
	private static Lexer Lexer { get; } = new();
	private static Parser Parser { get; } = new();

	private static ModuleNode Read(string code)
	{
		return Parser.Parse(Lexer.Tokenize(code));
	}

	private static string Parse(string code)
	{
		return $"{Read(code)}".ReplaceLineEndings("\n");
	}

	private static string Body(string statements)
	{
		return $"{Read($"T() {{ main() Null {{ {statements} }} }}").Types[0].Instances.OfType<OperationNode>().First().Body}".ReplaceLineEndings("\n");
	}

	private static string Expression(string expression)
	{
		return $"{Read($"T() {{ x Any : {expression}; }}").Types[0].Instances.OfType<DataNode>().First().Value}".ReplaceLineEndings("\n");
	}

	private static string Fail(string code)
	{
		return Should.Throw<ParsingIssue>(() => Read(code)).Message;
	}

	#region Module

	[Fact]
	public void Parse_Nothing_GivesNothing()
	{
		ModuleNode module = Read(string.Empty);
		module.Imports.ShouldBeEmpty();
		module.Types.ShouldBeEmpty();
	}

	[Fact]
	public void Parse_ImportsThenTypes()
	{
		Parse("from \"system\" use { Console, Math };\nfrom \"system\" use { Random };\nCounter(count Number) from Base(count) { limit Number : 3; static main() Null { } flag Boolean; }\nEmpty() { }").ShouldBe("from \"system\" use { Console, Math }\nfrom \"system\" use { Random }\nCounter(count Number) from Base(count) {\n  limit Number: 3\n  flag Boolean\n  static main() Null {\n  }\n}\nEmpty() {\n}");
	}

	[Theory]
	[InlineData("T() { }\nfrom \"environment\" use { Console };", "Expected type name at line 2 column 1")]
	[InlineData("Console.write(1);", "Expected ( at line 1 column 7")]
	[InlineData("write(1);", "Expected identifier at line 1 column 7")]
	[InlineData("x Number : 1", "Expected ( at line 1 column 1")]
	[InlineData("main() Null { }", "Expected { at line 1 column 8")]
	[InlineData("T() { x Number : 1 y Number; }", "Expected ; at line 1 column 20")]
	[InlineData("if (true) { }", "Expected type name at line 1 column 1")]
	[InlineData("5;", "Expected type name at line 1 column 1")]
	[InlineData("T() { main() Null { inner() Null { } } }", "Expected ; at line 1 column 29")]
	[InlineData("T() { U() { } }", "Expected identifier for type at line 1 column 11")]
	public void Parse_LooseCode_IsRefused(string code, string message)
	{
		Fail(code).ShouldBe(message);
	}

	[Theory]
	[InlineData("this() { }", "Expected type name at line 1 column 1")]
	[InlineData("static() { }", "Expected type name at line 1 column 1")]
	[InlineData("T(this Number) { }", "Expected identifier at line 1 column 3")]
	[InlineData("T() from this() { }", "Expected identifier expression at line 1 column 10")]
	[InlineData("T() { this Number; }", "Expected identifier for data name at line 1 column 7")]
	[InlineData("T() { static Number; }", "Expected identifier for type at line 1 column 20")]
	[InlineData("T() { static this Number; }", "Expected identifier for data name at line 1 column 14")]
	[InlineData("T() { static this() Null { } }", "Expected identifier at line 1 column 14")]
	[InlineData("T() { f(static Number) Null { } }", "Expected identifier at line 1 column 9")]
	[InlineData("T() { f() Null { this Number; } }", "Expected ; at line 1 column 23")]
	[InlineData("T() { f() Null { for (this Number in x) { } } }", "Expected identifier for data name at line 1 column 23")]
	[InlineData("T() { f() this { } }", "Expected identifier for type at line 1 column 11")]
	public void Parse_KeywordAsName_IsRefused(string code, string message)
	{
		Fail(code).ShouldBe(message);
	}

	[Theory]
	[InlineData("T", "Expected ( at line 1 column 1")]
	[InlineData("T(", "Expected ) at line 1 column 2")]
	[InlineData("T()", "Expected { at line 1 column 3")]
	[InlineData("T() from { }", "Expected identifier expression at line 1 column 10")]
	[InlineData("T() from U { }", "Expected ( at line 1 column 10")]
	[InlineData("T() from U() ;", "Expected { at line 1 column 14")]
	[InlineData("T() { ", "Expected } at line 1 column 5")]
	public void Parse_BrokenTypeLine_IsRefused(string code, string message)
	{
		Fail(code).ShouldBe(message);
	}

	#endregion

	#region Import

	[Theory]
	[InlineData("from system use { A };", "Expected module name at line 1 column 4")]
	[InlineData("from", "Expected module name at line 1 column 4")]
	[InlineData("from \"\" use { A };", "Expected module name at line 1 column 6")]
	[InlineData("from \"a{b}\" use { A };", "Expected module name at line 1 column 6")]
	[InlineData("from \"a\" { A };", "Expected use at line 1 column 8")]
	[InlineData("from \"a\" use A;", "Expected { at line 1 column 12")]
	[InlineData("from \"a\" use { };", "Expected type name at line 1 column 14")]
	[InlineData("from \"a\" use { A, };", "Expected type name at line 1 column 17")]
	[InlineData("from \"a\" use { A B };", "Unexpected B at line 1 column 18")]
	[InlineData("from \"a\" use { 1 };", "Expected type name at line 1 column 16")]
	[InlineData("from \"a\" use { A }", "Expected ; at line 1 column 18")]
	[InlineData("from \"a\" use { A", "Expected } at line 1 column 16")]
	[InlineData("from \"a\"", "Expected use at line 1 column 8")]
	[InlineData("from \"a\" use", "Expected { at line 1 column 12")]
	public void Parse_BrokenImport_IsRefused(string code, string message)
	{
		Fail(code).ShouldBe(message);
	}

	#endregion

	#region Operation

	[Fact]
	public void Parse_Operation_WithParameters()
	{
		Parse("T() { add(left Number, right Number?) Number return left; }").ShouldBe("T() {\n  add(left Number, right Nullable<Number>) Number return left\n}");
	}

	[Fact]
	public void Parse_Operation_WithGenericTypes()
	{
		Parse("T() { sum(values Array<Number>, pairs Array<Array<String?>>) Sequence<Number> { } }").ShouldBe("T() {\n  sum(values Array<Number>, pairs Array<Array<Nullable<String>>>) Sequence<Number> {\n  }\n}");
	}

	[Fact]
	public void Parse_StaticOperation_UsesThis()
	{
		Parse("T() { static make() T return this(); }").ShouldBe("T() {\n  static make() T return this()\n}");
	}

	[Theory]
	[InlineData("main() { }", "Expected identifier for type at line 2 column 8")]
	[InlineData("main()", "Expected identifier for type at line 2 column 6")]
	[InlineData("main() Null", "Expected { at line 2 column 11")]
	[InlineData("main(x) Null { }", "Expected identifier for type at line 2 column 6")]
	[InlineData("main(x Number,) Null { }", "Expected identifier at line 2 column 14")]
	[InlineData("main(x Number y Number) Null { }", "Unexpected y at line 2 column 15")]
	[InlineData("main(1) Null { }", "Expected identifier at line 2 column 6")]
	[InlineData("main( Null { }", "Expected ) at line 2 column 14")]
	[InlineData("main() Array<Number Null { }", "Expected > at line 2 column 21")]
	[InlineData("main() Array<Number] Null { }", "Expected > at line 2 column 20")]
	[InlineData("main() Null? ? { }", "Expected { at line 2 column 14")]
	[InlineData("main() Null;", "Expected { at line 2 column 12")]
	[InlineData("main() Number return 1", "Expected ; at line 2 column 22")]
	public void Parse_BrokenOperation_IsRefused(string code, string message)
	{
		Fail($"T() {{\n{code}\n}}").ShouldBe(message);
	}

	#endregion

	#region Statement

	[Fact]
	public void Parse_NestedBlocks()
	{
		Body("{ { x Number : 1; } }").ShouldBe("{\n  {\n    {\n      x Number: 1\n    }\n  }\n}");
	}

	[Fact]
	public void Parse_SimpleStatements()
	{
		Body("break; continue; x Number; y String : \"a\"; x : 1; a[0] : 2; a.b : 3; f(); 1 + 2;").ShouldBe("{\n  break\n  continue\n  x Number\n  y String: \"a\"\n  x: 1\n  a[0]: 2\n  a.b: 3\n  f()\n  1 + 2\n}");
	}

	[Fact]
	public void Parse_IfElseChain()
	{
		Body("if (a) b(); else if (c) { d(); } else e();").ShouldBe("{\n  if (a) b() else if (c) {\n    d()\n  } else e()\n}");
	}

	[Fact]
	public void Parse_DanglingElse_BelongsToNearestIf()
	{
		Body("if (a) if (b) c(); else d();").ShouldBe("{\n  if (a) if (b) c() else d()\n}");
	}

	[Fact]
	public void Parse_Loops()
	{
		Body("while (a) b(); for (item Number? in items) { break; }").ShouldBe("{\n  while (a) b()\n  for (item Nullable<Number> in items) {\n    break\n  }\n}");
	}

	[Fact]
	public void Parse_Returns()
	{
		Body("return; return 1 + 2;").ShouldBe("{\n  return\n  return 1 + 2\n}");
	}

	[Fact]
	public void Parse_Throws()
	{
		Body("throw Error.new(\"no\");").ShouldBe("{\n  throw Error.new(\"no\")\n}");
	}

	[Theory]
	[InlineData("main() Null { x Number : 1 }", "Expected ; at line 2 column 26")]
	[InlineData("main() Null { f() }", "Expected ; at line 2 column 17")]
	[InlineData("main() Null { break }", "Expected ; at line 2 column 19")]
	[InlineData("main() Null { return 1 }", "Expected ; at line 2 column 22")]
	[InlineData("main() Null { return }", "Expected expression at line 2 column 20")]
	[InlineData("main() Null { return 1 2; }", "Expected ; at line 2 column 24")]
	[InlineData("main() Null { throw Error.new(\"no\") }", "Expected ; at line 2 column 35")]
	[InlineData("main() Null { throw; }", "Unexpected ; at line 2 column 20")]
	[InlineData("main() Null { ; }", "Unexpected ; at line 2 column 15")]
	[InlineData("main() Null { f();; }", "Unexpected ; at line 2 column 19")]
	[InlineData("main() Null { if (true); }", "Unexpected ; at line 2 column 24")]
	[InlineData("x Array<Number", "Expected > at line 2 column 14")]
	[InlineData("main() Null { x Number : ; }", "Unexpected ; at line 2 column 26")]
	[InlineData("main() Null { if true { } }", "Expected ( at line 2 column 16")]
	[InlineData("main() Null { if (true { } }", "Expected ) at line 2 column 26")]
	[InlineData("main() Null { if () { } }", "Expected expression at line 2 column 18")]
	[InlineData("main() Null { if (true) }", "Expected statement at line 2 column 23")]
	[InlineData("main() Null { if (true) { } else }", "Expected statement at line 2 column 32")]
	[InlineData("main() Null { while true { } }", "Expected ( at line 2 column 19")]
	[InlineData("main() Null { while (true) }", "Expected statement at line 2 column 26")]
	[InlineData("main() Null { for x { } }", "Expected ( at line 2 column 17")]
	[InlineData("main() Null { for (x in y) { } }", "Expected identifier for type at line 2 column 22")]
	[InlineData("main() Null { for (x Number y) { } }", "Expected in at line 2 column 27")]
	[InlineData("main() Null { for (x Number in) { } }", "Expected expression at line 2 column 30")]
	[InlineData("main() Null { for (Number in y) { } }", "Expected identifier for type at line 2 column 27")]
	[InlineData("main() Null { for (1 Number in y) { } }", "Expected identifier for data name at line 2 column 20")]
	[InlineData("main() Null { { }", "Expected } at line 3 column 1")]
	[InlineData("main() Null { (1 + 2; }", "Expected ) at line 2 column 21")]
	[InlineData("main() Null { x : ; }", "Expected ; at line 2 column 17")]
	[InlineData("main() Null { 10 + if; }", "Unexpected if at line 2 column 20")]
	[InlineData("main() Null { else; }", "Unexpected else at line 2 column 15")]
	[InlineData("main() Null { ) }", "Unexpected ) at line 2 column 15")]
	[InlineData("main() Null { } }", "Expected type name at line 3 column 1")]
	public void Parse_BrokenStatement_IsRefused(string code, string message)
	{
		Fail($"T() {{\n{code}\n}}").ShouldBe(message);
	}

	#endregion

	#region Expression

	[Theory]
	[InlineData("1 + 2 * 3", "1 + 2 * 3")]
	[InlineData("(1 + 2) * 3", "(1 + 2) * 3")]
	[InlineData("1 * (2 + 3)", "1 * (2 + 3)")]
	[InlineData("a or b and c", "a or b and c")]
	[InlineData("(a or b) and c", "(a or b) and c")]
	[InlineData("a < b and c >= d", "a < b and c >= d")]
	[InlineData("a = b or c != d", "a = b or c != d")]
	[InlineData("1 + 2 = 3", "1 + 2 = 3")]
	[InlineData("-a * b", "-a * b")]
	[InlineData("!a and b", "!a and b")]
	[InlineData("+a % 2", "+a % 2")]
	[InlineData("-(a + b)", "-(a + b)")]
	[InlineData("10 - (5 - 2)", "10 - (5 - 2)")]
	[InlineData("a = (b < c)", "a = (b < c)")]
	[InlineData("-(-a)", "-(-a)")]
	[InlineData("(a + b).c", "(a + b).c")]
	[InlineData("(a + b)[c]", "(a + b)[c]")]
	[InlineData("(a + b)(c)", "(a + b)(c)")]
	[InlineData("a.b(c, d)[e].f", "a.b(c, d)[e].f")]
	[InlineData("f()()", "f()()")]
	[InlineData("[]", "[]")]
	[InlineData("[1, [2], \"x\"]", "[1, [2], \"x\"]")]
	[InlineData("'q'", "'q'")]
	[InlineData("true", "true")]
	[InlineData("false", "false")]
	[InlineData("null", "null")]
	[InlineData("nan", "nan")]
	[InlineData("infinity", "infinity")]
	[InlineData("2.50", "2.5")]
	[InlineData("((((1))))", "1")]
	public void Parse_Expression(string code, string expected)
	{
		Expression(code).ShouldBe(expected);
	}

	[Theory]
	[InlineData("Array<Number>", "Array<Number>")]
	[InlineData("Array<Array<Number>>", "Array<Array<Number>>")]
	[InlineData("Nullable<Number>", "Nullable<Number>")]
	[InlineData("Array<Number?>", "Array<Nullable<Number>>")]
	[InlineData("a < b", "a < b")]
	[InlineData("a < b and c > d", "a < b and c > d")]
	[InlineData("Map<A, B>", "Map<A, B>")]
	[InlineData("f<A>(1)", "f<A>(1)")]
	public void Parse_TemplateOrComparison(string code, string expected)
	{
		Expression(code).ShouldBe(expected);
	}

	[Fact]
	public void Parse_TemplateAndComparison_GiveDifferentNodes()
	{
		DataNode generic = Read("T() { x Any : Array<Number>; }").Types[0].Instances.OfType<DataNode>().First();
		DataNode compare = Read("T() { x Any : a < b; }").Types[0].Instances.OfType<DataNode>().First();

		generic.Value.ShouldBeOfType<TemplateNode>();
		compare.Value.ShouldBeOfType<BinaryOperatorNode>();
	}

	[Fact]
	public void Parse_LogicalOperators_GiveTheirNodes()
	{
		DataNode disjunction = Read("T() { x Any : a or b and c; }").Types[0].Instances.OfType<DataNode>().First();

		DisjunctionNode node = disjunction.Value.ShouldBeOfType<DisjunctionNode>();
		node.Right.ShouldBeOfType<ConjunctionNode>();
	}

	[Theory]
	[InlineData("\"plain\"", "\"plain\"")]
	[InlineData("\"\"", "\"\"")]
	[InlineData("\"a{b}c\"", "\"a{b}c\"")]
	[InlineData("\"{}\"", "\"\"")]
	[InlineData("\"{1 + 2}{x}\"", "\"{1 + 2}{x}\"")]
	[InlineData("\"tab\\tnew\\nline\"", "\"tab\\tnew\\nline\"")]
	[InlineData("\"\\{x\\}\"", "\"\\{x\\}\"")]
	public void Parse_Text(string code, string expected)
	{
		Expression(code).ShouldBe(expected);
	}

	[Theory]
	[InlineData("x Any : (1 2);", "Unexpected 2 at line 2 column 12")]
	[InlineData("x Any : f(1 2);", "Unexpected 2 at line 2 column 13")]
	[InlineData("x Any : [1 2];", "Unexpected 2 at line 2 column 12")]
	[InlineData("x Any : [1, ];", "Expected expression at line 2 column 11")]
	[InlineData("x Any : a[];", "Expected expression at line 2 column 10")]
	[InlineData("x Any : a[1 2];", "Unexpected 2 at line 2 column 13")]
	[InlineData("x Any : \"{1 2}\";", "Unexpected 2 at line 2 column 13")]
	[InlineData("x Any : a.;", "Expected member name at line 2 column 11")]
	[InlineData("x Any : a.1;", "Expected member name at line 2 column 11")]
	[InlineData("x Any : --a;", "Unexpected - at line 2 column 10")]
	[InlineData("x Any : !!a;", "Unexpected ! at line 2 column 10")]
	[InlineData("x Any : 1 +;", "Unexpected ; at line 2 column 12")]
	[InlineData("x Any : * 2;", "Unexpected * at line 2 column 9")]
	[InlineData("x Any : ();", "Expected expression at line 2 column 9")]
	[InlineData("x Any : );", "Unexpected ) at line 2 column 9")]
	[InlineData("x Any : 1 ? 2;", "Expected ; at line 2 column 11")]
	[InlineData("x Any : a : b;", "Expected ; at line 2 column 11")]
	[InlineData("x Any : {1};", "Unexpected { at line 2 column 9")]
	[InlineData("x Any : and;", "Unexpected and at line 2 column 9")]
	[InlineData("x Any : (1;", "Expected ) at line 2 column 11")]
	[InlineData("x Any : [1;", "Expected ] at line 2 column 11")]
	[InlineData("x Any : f(1;", "Expected ) at line 2 column 12")]
	public void Parse_BrokenExpression_IsRefused(string code, string message)
	{
		Fail($"T() {{\n{code}\n}}").ShouldBe(message);
	}

	#endregion

	#region Tag

	[Theory]
	[InlineData("x Number?;", "x Nullable<Number>")]
	[InlineData("x Array<Number>?;", "x Nullable<Array<Number>>")]
	[InlineData("x Array<Number?>;", "x Array<Nullable<Number>>")]
	[InlineData("x Map<String, Array<Number>>;", "x Map<String, Array<Number>>")]
	public void Parse_Tag(string code, string expected)
	{
		$"{Read($"T() {{ {code} }}").Types[0].Instances.OfType<DataNode>().First()}".ShouldBe(expected);
	}

	[Theory]
	[InlineData("x Number??;", "Expected ; at line 2 column 10")]
	[InlineData("x Array<>;", "Expected identifier for type at line 2 column 9")]
	[InlineData("x Array<Number,>;", "Expected identifier for type at line 2 column 16")]
	[InlineData("x Array<1>;", "Expected identifier for type at line 2 column 9")]
	[InlineData("x 1;", "Expected identifier for type at line 2 column 3")]
	[InlineData("x;", "Expected identifier for type at line 2 column 2")]
	[InlineData("1 Number;", "Expected identifier for data name at line 2 column 1")]
	public void Parse_BrokenTag_IsRefused(string code, string message)
	{
		Fail($"T() {{\n{code}\n}}").ShouldBe(message);
	}

	#endregion

	#region Spacing

	[Theory]
	[InlineData("T(){main()Null{x Number:1+2*f(a,b)[0].c;}}")]
	[InlineData("T ( ) { main ( ) Null { x Number : 1 + 2 * f ( a , b ) [ 0 ] . c ; } }")]
	[InlineData("T\t(\t)\t{\tmain\t(\t)\tNull\t{\tx\tNumber\t:\t1\t+\t2\t*\tf\t(\ta\t,\tb\t)\t[\t0\t]\t.\tc\t;\t}\t}")]
	[InlineData("T\n(\n)\n{\nmain\n(\n)\nNull\n{\nx\nNumber\n:\n1\n+\n2\n*\nf\n(\na\n,\nb\n)\n[\n0\n]\n.\nc\n;\n}\n}")]
	[InlineData("T//0\r\n(//1\r\n)//2\r\n{//3\r\nmain//a\r\n(//b\r\n)//c\r\nNull//d\r\n{//e\r\nx//f\r\nNumber//g\r\n://h\r\n1//i\r\n+//j\r\n2//k\r\n*//l\r\nf//m\r\n(//n\r\na//o\r\n,//p\r\nb//q\r\n)//r\r\n[//s\r\n0//t\r\n]//u\r\n.//v\r\nc//w\r\n;//x\r\n}//y\r\n}//z")]
	public void Parse_SpacingAndComments_DoNotChangeTree(string code)
	{
		Parse(code).ShouldBe("T() {\n  main() Null {\n    x Number: 1 + 2 * f(a, b)[0].c\n  }\n}");
	}

	#endregion

	[Fact]
	public void Parse_IssueIsParsingIssue()
	{
		Should.Throw<Issue>(() => Read("x Number")).ShouldBeAssignableTo<ParsingIssue>();
	}
}
