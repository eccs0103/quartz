using Quartz.Application.Evaluating;
using Quartz.Application.Lexing;
using Quartz.Application.Parsing;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class RuntimeTests
{
	private static ModuleNode Read(string code)
	{
		return new Parser().Parse(new Lexer().Tokenize(code));
	}

	[Fact]
	public void Runtimes_AreIndependent()
	{
		Runtime first = new(new Lexer(), new Parser());
		Runtime second = new(new Lexer(), new Parser());

		Should.NotThrow(() => first.Evaluate(Read("Developer() { static main() Null { } }"), []));
		Should.NotThrow(() => second.Evaluate(Read("Developer() { static main() Null { } }"), []));
	}

	[Fact]
	public void Evaluate_EachProgramStartsEmpty()
	{
		Runtime runtime = new(new Lexer(), new Parser());
		runtime.Evaluate(Read("Value() { }\nDeveloper() { static main() Null { } }"), []);

		Should.NotThrow(() => runtime.Evaluate(Read("Value() { }\nDeveloper() { static main() Null { } }"), []));
	}

	[Fact]
	public void Evaluate_WithoutMain_Throws()
	{
		Should.Throw<SymbolNotFoundIssue>(() => new Runtime(new Lexer(), new Parser()).Evaluate(Read("Helper() { static helper() Null { } }"), [])).Message.ShouldBe("Function 'main' not found at line 1 column 1");
	}
}
