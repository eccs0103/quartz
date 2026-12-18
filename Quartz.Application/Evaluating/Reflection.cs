using System.Reflection;
using System.Text;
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
				if (container is Class type && !Mangler.IsGeneric(type.Name, out string? _, out string[]? _)) blocks.Add(FormatClass(type));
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
		StringBuilder builder = new();

		Operation constructor1 = GetScope(type.Constructor).ScanVariables(false).Select(variable => variable.Value.Content).OfType<Operation>().First();
		builder.Append($"{type.Name}{Mangler.Parameters(constructor1.Parameters)}");

		if (type.Name != Types.Any)
		{
			string @base = GetBase(type);
			if (!GetScope(type).TryReadClass(@base, out Class? parent)) throw new InvalidOperationException($"Class '{@base}' is not registered.");
			Operation constructor2 = GetScope(parent.Constructor).ScanVariables(false).Select(variable => variable.Value.Content).OfType<Operation>().First();
			builder.Append($" from {@base}({Mangler.List(constructor2.Parameters.Select(parameter => parameter.Name))})");
		}

		builder.AppendLine(" {");

		foreach (Variable variable in GetPropertyValue<Scope>(type, typeof(Class), "Statics").ScanVariables(false))
		{
			if (variable.Value.Content is Operator @operator) AppendOperatorSignatures(builder, @operator, true);
		}
		Scope scope = GetScope(type);
		foreach (Variable variable in scope.ScanVariables(false))
		{
			if (variable.Value.Content is Operator @operator)
			{
				AppendOperatorSignatures(builder, @operator, false);
				continue;
			}
			if (variable.Tag is Types.Type or Types.Template) continue;
			builder.AppendLine($"\t{variable.Name} {variable.Tag};");
		}

		builder.Append('}');
		return builder.ToString();
	}

	private static void AppendOperatorSignatures(StringBuilder builder, Operator @operator, bool @static)
	{
		HashSet<string> signatures = [];
		Scope scope = GetScope(@operator);
		foreach (Variable variable in scope.ScanVariables(false))
		{
			if (!(variable.Value.Content is Operation operation)) continue;
			string formatted = FormatOperation(@operator.Name, operation, @static);
			if (!signatures.Add(formatted)) continue;
			builder.AppendLine($"\t{formatted};");
		}
	}

	private static string FormatTemplate(Template template)
	{
		string[] generics = GetGenerics(template);
		Class[] arguments = [.. generics.Select(generic => new Class(generic, new Scope(generic), null))];
		string name = Mangler.Generics(template.Name, generics);
		Class assembled = template.Assemble(name, arguments, ~Position.Zero);
		return FormatClass(assembled);
	}

	private static string FormatOperation(string name, Operation operation, bool @static)
	{
		if (@static) return $"{Keywords.Static} {name}{Mangler.Parameters(operation.Parameters)} {operation.Result}";
		return $"{name}{Mangler.Parameters(operation.Parameters.Skip(1))} {operation.Result}";
	}

	private static Scope GetScope(Container container)
	{
		return GetPropertyValue<Scope>(container, typeof(Container), "Location");
	}

	private static string GetBase(Class type)
	{
		return GetFieldValue<string>(type, typeof(Class), "<base>P");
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
