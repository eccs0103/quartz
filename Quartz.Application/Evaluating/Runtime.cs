using System.Diagnostics.CodeAnalysis;
using Quartz.Application.Compiling;
using Quartz.Application.Lexing;
using Quartz.Application.Parsing;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

internal delegate void ModuleConfigurator(ModuleBuilder module);

public class Runtime
{
	private Module Global { get; } = new(Modules.Global, null);
	private Dictionary<string, Lazy<Module>> Registry { get; } = [];
	internal string[] Arguments { get; private set; } = [];

	public Runtime(Lexer lexer, Parser parser)
	{
		DeclareModule(Global, GlobalModule.Declare);
		DeclareModule(new(Modules.Environment, Global), module => EnvironmentModule.Declare(module, this));
		DeclareModule(new(Modules.Generators, Global), lexer, parser);
		DeclareModule(new(Modules.Containers, Global), lexer, parser);
	}

	private void DeclareModule(Module module, ModuleConfigurator configurator)
	{
		Registry.Add(module.Name, new Lazy<Module>(module));
		configurator.Invoke(new ModuleBuilder(module));
	}

	private void DeclareModule(Module module, Lexer lexer, Parser parser)
	{
		Registry.Add(module.Name, new Lazy<Module>(() =>
		{
			using Stream stream = typeof(Runtime).Assembly.GetManifestResourceStream($"{module.Name}.qrz") ?? throw new InvalidOperationException($"Module '{module.Name}' is not embedded.");
			using StreamReader reader = new(stream);
			parser.Parse(lexer.Tokenize(reader.ReadToEnd())).Accept(new Compiler(this, module), new Frame(module.GetSubscope(module.Name), null));
			return module;
		}));
	}

	internal bool TryReadModule(string name, [NotNullWhen(true)] out Module? module)
	{
		module = null;
		if (name == Modules.Global || !Registry.TryGetValue(name, out Lazy<Module>? entry)) return false;
		module = entry.Value;
		return true;
	}

	internal IEnumerable<Module> ReadModules()
	{
		return Registry.Values.Select(entry => entry.Value);
	}

	public void Evaluate(ModuleNode node, string[] arguments)
	{
		Arguments = arguments;
		Module workspace = new(Modules.Workspace, Global);
		Frame frame = new(workspace.GetSubscope(workspace.Name), null);
		node.Accept(new Compiler(this, workspace), frame);
		if (!workspace.TryReadClass(new Tag(Types.Developer), out Class? developer, false) || !developer.TryReadStatic("main", [], frame.Scope, out Operation? main)) throw new SymbolNotFoundIssue("main", Types.Function, ~Position.Zero);
		main.Invoke([], frame.Scope, ~Position.Zero);
	}
}
