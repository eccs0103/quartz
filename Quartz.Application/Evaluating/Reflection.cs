using Quartz.Domain;
using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;
using Module = Quartz.Domain.Evaluating.Module;

namespace Quartz.Application.Evaluating;

public record Header(string Name, string Content);

public static class Reflection
{
	public static IEnumerable<Header> Generate(Runtime runtime)
	{
		foreach (Module module in runtime.ReadModules())
		{
			List<string> blocks = [];
			foreach (object content in module.ScanVariables().Select(variable => variable.Value.Content))
			{
				if (content is Class type && type.Source == module.Name) blocks.Add(FormatClass(type));
				if (content is Template template && template.Source == module.Name) blocks.Add(FormatTemplate(module, template));
			}
			string text = string.Join("\n\n", blocks).ReplaceLineEndings("\n");
			yield return new Header(GetFileName(module), $"{text}\n");
		}
	}

	private static string GetFileName(Module module)
	{
		string name = module.Name;
		if (name == Modules.Global) name = Headers.Global;
		return $"{name}{Headers.Extension}";
	}

	private static string FormatClass(Class type)
	{
		Operation constructor1 = type.Constructor.ScanVariables().Select(variable => variable.Value.Content).OfType<Operation>().First();
		string line = $"{type.Name}{Notation.Parameters(constructor1.Parameters)}";

		if (type.Name != Types.Any)
		{
			Class @base = type.Base ?? throw new InvalidOperationException($"Class '{type.Name}' has no base.");
			Operation constructor2 = @base.Constructor.ScanVariables().Select(variable => variable.Value.Content).OfType<Operation>().First();
			line += $" {Keywords.From} {@base.Name}{Notation.Parameters(constructor2.Parameters.Select(parameter => parameter.Name))}";
		}

		List<string> members = [];
		foreach (Variable variable in type.ScanVariables())
		{
			if (variable.Value.Content is Operator @operator) members.AddRange(FormatSignatures(@operator, true));
		}
		foreach (Variable variable in type.Prototype.ScanVariables())
		{
			if (variable.Value.Content is Operator @operator) members.AddRange(FormatSignatures(@operator, false));
		}

		return $"{line} {Notation.Block(members.Select(member => $"{member}{Separators.Semicolon}"), "\t")}";
	}

	private static IEnumerable<string> FormatSignatures(Operator @operator, bool @static)
	{
		return @operator.ScanVariables().Select(variable => variable.Value.Content).OfType<Operation>().Select(operation => FormatOperation(@operator.Name, operation, @static)).Distinct();
	}

	private static string FormatTemplate(Module module, Template template)
	{
		string[] generics = [.. template.ScanVariables().Select(generic => generic.Name)];
		Class[] arguments = [.. generics.Select(generic => new Class(new Tag(generic), Tag.Any, typeof(Value), module))];
		Tag tag = new(template.Name, [.. arguments.Select(argument => argument.Tag)]);
		Class assembled = template.Assemble(tag, arguments, ~Position.Zero);
		return FormatClass(assembled);
	}

	private static string FormatOperation(string name, Operation operation, bool @static)
	{
		if (@static) return $"{Keywords.Static} {name}{Notation.Parameters(operation.Parameters)} {operation.Result}";
		return $"{name}{Notation.Parameters(operation.Parameters.Skip(1))} {operation.Result}";
	}
}
