using Quartz.Application.Evaluating;
using Quartz.Application.Lexing;
using Quartz.Application.Parsing;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Parsing;

namespace Quartz.Application.Compiling;

internal class ScriptModule : Module
{
	public ScriptModule(string name, Module? parent, ModuleNode node, Runtime runtime) : base(name, parent)
	{
		parent?.TryRegister(name, this);
		node.Accept(new Compiler(runtime, this), new Frame(this, null));
	}

	public ScriptModule(string name, Module? parent, Runtime runtime) : this(name, parent, new Parser().Parse(new Lexer().Tokenize(Shared.Helpers.Source.Fetch(typeof(ScriptModule).Assembly, $"{name}.qrz"))), runtime)
	{
	}
}
