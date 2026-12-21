using System.Reflection;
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
			// A copy: reading a base registers template classes into the scope being scanned.
			Container[] containers = [.. GetScope(module).ScanVariables(false).Select(variable => variable.Value.Content).OfType<Container>()];
			foreach (Container container in containers)
			{
				if (container is Class type && type.Tag.Arguments.Length == 0) blocks.Add(FormatClass(type));
				if (container is Template template) blocks.Add(FormatTemplate(template));
			}
			string content = string.Join("\n\n", blocks).ReplaceLineEndings("\n");
			yield return new Header(GetFileName(module), $"{content}\n");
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
		Operation constructor1 = GetScope(type.Constructor).ScanVariables(false).Select(variable => variable.Value.Content).OfType<Operation>().First();
		string line = $"{type.Name}{Notation.Parameters(constructor1.Parameters)}";

		if (type.Name != Types.Any)
		{
			Tag @base = GetBase(type);
			if (!GetScope(type).TryReadClass(@base, out Class? parent)) throw new InvalidOperationException($"Class '{@base}' is not registered.");
			Operation constructor2 = GetScope(parent.Constructor).ScanVariables(false).Select(variable => variable.Value.Content).OfType<Operation>().First();
			line += $" {Keywords.From} {@base}{Notation.Parameters(constructor2.Parameters.Select(parameter => parameter.Name))}";
		}

		List<string> members = [];
		foreach (Variable variable in GetPropertyValue<Scope>(type, typeof(Class), "Statics").ScanVariables(false))
		{
			if (variable.Value.Content is Operator @operator) members.AddRange(FormatSignatures(@operator, true));
		}
		Scope scope = GetScope(type);
		foreach (Variable variable in scope.ScanVariables(false))
		{
			if (variable.Value.Content is Operator @operator)
			{
				members.AddRange(FormatSignatures(@operator, false));
				continue;
			}
			if (variable.Tag.Name is Types.Type or Types.Template) continue;
			members.Add($"{variable.Name} {variable.Tag}");
		}

		return $"{line} {Notation.Block(members.Select(member => $"{member}{Separators.Semicolon}"), "\t")}";
	}

	private static IEnumerable<string> FormatSignatures(Operator @operator, bool @static)
	{
		return GetScope(@operator).ScanVariables(false).Select(variable => variable.Value.Content).OfType<Operation>().Select(operation => FormatOperation(@operator.Name, operation, @static)).Distinct();
	}

	private static string FormatTemplate(Template template)
	{
		string[] generics = GetGenerics(template);
		Class[] arguments = [.. generics.Select(generic => new Class(new Tag(generic), new Scope(generic), null))];
		Tag tag = new(template.Name, [.. arguments.Select(argument => argument.Tag)]);
		Class assembled = template.Assemble(tag, arguments, new Scope(tag.Name), ~Position.Zero);
		return FormatClass(assembled);
	}

	private static string FormatOperation(string name, Operation operation, bool @static)
	{
		if (@static) return $"{Keywords.Static} {name}{Notation.Parameters(operation.Parameters)} {operation.Result}";
		return $"{name}{Notation.Parameters(operation.Parameters.Skip(1))} {operation.Result}";
	}

	private static Scope GetScope(Container container)
	{
		return GetPropertyValue<Scope>(container, typeof(Container), "Location");
	}

	private static Tag GetBase(Class type)
	{
		return GetFieldValue<Tag>(type, typeof(Class), "<base>P");
	}

	private static string[] GetGenerics(Template template)
	{
		return GetFieldValue<string[]>(template, typeof(Template), "<generics>P");
	}

	private static T GetPropertyValue<T>(object instance, Type type, string name)
	{
		PropertyInfo property = type.GetProperty(name, BindingFlags.NonPublic | BindingFlags.Instance) ?? throw new InvalidOperationException($"Property '{name}' not found on {type.Name}.");
		if (!(property.GetValue(instance) is T value)) throw new InvalidOperationException($"Property '{name}' is null on {type.Name}.");
		return value;
	}

	private static T GetFieldValue<T>(object instance, Type type, string name)
	{
		FieldInfo field = type.GetField(name, BindingFlags.NonPublic | BindingFlags.Instance) ?? throw new InvalidOperationException($"Field '{name}' not found on {type.Name}.");
		if (!(field.GetValue(instance) is T value)) throw new InvalidOperationException($"Field '{name}' is null on {type.Name}.");
		return value;
	}
}
