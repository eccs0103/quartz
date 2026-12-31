using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Quartz.Application;
using Quartz.Application.Evaluating;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Parsing;
using Quartz.Shared.Helpers;
using Xunit;

namespace Quartz.UnitTests;

// A red test here means the new code breaks the shape of the project: change that code, not this test.
public class ShapeTests
{
	private const BindingFlags Declared = BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

	[Fact]
	public void Containers_HaveNoFunctionsBesideTheirRegistry()
	{
		string[] known = ["Class.Inherits", "Module.IsExtended", "Runtime.Evaluate", "Template.Assemble"];
		List<string> found = [];
		foreach (Type type in ReadContainers())
		{
			IEnumerable<MethodInfo> registry = type.GetInterfaces().Where(face => face.IsGenericType && face.GetGenericTypeDefinition() == typeof(IRegistry<,>)).SelectMany(face => type.GetInterfaceMap(face).TargetMethods);
			found.AddRange(ReadMethods(type).Except(registry).Select(method => $"{type.Name}.{method.Name}"));
		}
		Assert.Equal(known, found.Order());
	}

	[Theory]
	[InlineData(typeof(Quartz.Domain.Evaluating.Module), "Class", "Module", "Template")]
	[InlineData(typeof(Class), "Operation", "Variable")]
	[InlineData(typeof(Prototype), "Operation", "Variable")]
	[InlineData(typeof(Operator), "Operation")]
	[InlineData(typeof(Instance), "Variable")]
	[InlineData(typeof(Template))]
	[InlineData(typeof(Runtime), "Lazy`1")]
	public void Containers_RegisterOnlyWhatQuartzDeclares(Type container, params string[] kinds)
	{
		IEnumerable<string> found = container.GetInterfaces().Where(face => face.IsGenericType && face.GetGenericTypeDefinition() == typeof(IRegistry<,>)).Select(face => face.GetGenericArguments()[1].Name);
		Assert.Equal(kinds, found.Order());
	}

	// Finding a thing by its name is the job of a registry: a class with a search of its own answers differently from the registry beside it. Variable has no names to search, it opens its own value.
	[Fact]
	public void Search_BelongsToRegistries()
	{
		IEnumerable<Type> types = new[] { typeof(Value).Assembly, typeof(Interpreter).Assembly }.SelectMany(assembly => assembly.GetTypes()).Where(type => !type.GetInterfaces().Append(type).Any(face => face.IsGenericType && face.GetGenericTypeDefinition() == typeof(IRegistry<,>)));
		IEnumerable<string> found = types.SelectMany(type => ReadMethods(type)).Where(method => method.GetParameters() is [ParameterInfo first, ..] parameters && (first.ParameterType == typeof(string) || first.ParameterType == typeof(Tag)) && parameters.Any(parameter => parameter.IsOut)).Select(method => $"{method.DeclaringType?.Name}.{method.Name}");
		Assert.Empty(found);
	}

	[Fact]
	public void Containers_KeepNothingBesideTheirLayer()
	{
		IEnumerable<string> found = ReadContainers().SelectMany(type => type.GetFields(Declared)).Where(field => IsCollection(field.FieldType)).Select(field => $"{field.DeclaringType?.Name}.{field.Name}");
		Assert.Empty(found);
	}

	[Fact]
	public void Storage_IsOneLayer()
	{
		IEnumerable<string> dictionaries = typeof(Value).Assembly.GetTypes().Where(type => type.Namespace == typeof(Value).Namespace).SelectMany(type => type.GetFields(Declared)).Where(field => field.FieldType.IsAssignableTo(typeof(IDictionary))).Select(field => $"{field.DeclaringType?.Name}.{field.Name}");
		Assert.Equal(["Layer`2.<Items>k__BackingField"], dictionaries);
		Assert.Equal(["GetEnumerator", "TryRead", "TryRegister"], ReadMethods(typeof(Layer<,>)).Where(method => method.IsPublic).Select(method => method.Name).Order());
		Assert.Equal(["GetEnumerator"], ReadMethods(typeof(Container<,>)).Where(method => method.IsPublic).Select(method => method.Name));
		Assert.All([typeof(Layer<,>), typeof(Container<,>)], type => Assert.DoesNotContain(ReadMethods(type), method => !method.IsPublic && !method.IsVirtual));
	}

	[Fact]
	public void Names_FollowTheirFamily()
	{
		Type[] types = typeof(Value).Assembly.GetTypes();
		IEnumerable<PropertyInfo> properties = types.SelectMany(type => type.GetProperties(Declared));
		Assert.All(properties.Where(property => property.PropertyType == typeof(Range<Position>) && property.GetMethod?.IsPublic == true), property => Assert.Equal("Range", property.Name));
		Assert.All(properties.Where(property => property.PropertyType == typeof(Tag) || property.PropertyType == typeof(TagNode)).Where(property => property.GetMethod?.IsStatic == false), property => Assert.NotEqual("Type", property.Name));
		Assert.All(types.Where(type => type.IsSubclassOf(typeof(Node))), type => Assert.EndsWith("Node", type.Name));
	}

	[Fact]
	public void Compiler_HasOnlyVisits()
	{
		Type compiler = ReadType("Compiler");
		Assert.All(ReadMethods(compiler), method => Assert.Equal("Visit", method.Name));
	}

	[Theory]
	[InlineData("GlobalModule")]
	[InlineData("EnvironmentModule")]
	public void BuiltInModules_HaveNoHelpers(string name)
	{
		Assert.DoesNotContain(ReadMethods(ReadType(name)), method => method.IsPrivate);
	}

	// Every module is made alike: built by C#, read from a script or filled by a template, and nothing else is special about it.
	[Fact]
	public void Modules_HaveOnlyAConstructor()
	{
		Type[] modules = [.. typeof(Interpreter).Assembly.GetTypes().Concat(typeof(Quartz.Domain.Evaluating.Module).Assembly.GetTypes()).Where(type => type.IsSubclassOf(typeof(Quartz.Domain.Evaluating.Module))).OrderBy(type => type.Name)];
		Assert.Equal(["NativeModule", "ScriptModule", "Substitution"], modules.Select(type => type.Name));
		Assert.All(modules, type => Assert.Empty(ReadMethods(type)));
	}

	// A built-in module finds the children that a script gives to a type only through the parent they share.
	[Fact]
	public void Modules_AreListedInTheirParent()
	{
		Quartz.Domain.Evaluating.Module[] modules = [.. new Runtime([]).Select(entry => entry.Value)];
		Assert.Equal(modules.Skip(1), modules[0].Select(variable => variable.Value.Content).OfType<Quartz.Domain.Evaluating.Module>());
	}

	// A static operation is an operation too: it is declared through Static, under the same name.
	[Fact]
	public void Builders_OnlyDeclare()
	{
		IEnumerable<string> found = typeof(Interpreter).Assembly.GetTypes().Where(type => type.Name.Split('`')[0].EndsWith("Builder")).SelectMany(type => ReadMethods(type)).Select(method => method.Name).Distinct().Order();
		Assert.Equal(["DeclareClass", "DeclareData", "DeclareOperation"], found);
	}

	// Built-in types describe the language, so they work without knowing how a script is compiled. Only Runtime starts the compiler.
	[Fact]
	public void BuiltInModules_NeverUseTheCompiler()
	{
		IEnumerable<string> found = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Evaluating"), "*.cs").Where(path => File.ReadAllText(path).Contains("Quartz.Application.Compiling")).Select(path => Path.GetFileName(path)).Order();
		Assert.Equal(["Runtime.cs"], found);
	}

	// A script runs like any other script, so only what Quartz cannot say itself is native. There a native body goes straight into the program; a body stays boxed when it calls another Quartz operation (a child may replace that one), throws, has a function of its own or gives null.
	[Fact]
	public void BuiltIns_AreScriptsThenNative()
	{
		string folder = Path.Combine(AppContext.BaseDirectory, "Evaluating");
		Dictionary<string, string> modules = Directory.GetFiles(folder, "*.cs").Where(path => File.ReadAllText(path).Contains("Declare(ModuleBuilder")).ToDictionary(path => Path.GetFileName(path), path => File.ReadAllText(path).ReplaceLineEndings("\n"));
		Assert.Equal(["EnvironmentModule.cs", "GlobalModule.cs"], modules.Keys.Order());
		IEnumerable<string> found = modules.Values.SelectMany(source => Regex.Matches(source, @"DeclareOperation\((.+), \[.*\], .+ =>\n\t+\{\n((?:\t{4}.*\n)+)\t+\}\);")).Where(match => !Regex.IsMatch(match.Groups[2].Value, "scope|throw|=>|return Value.Null;")).Select(match => match.Groups[1].Value);
		Assert.Empty(found);
	}

	[Fact]
	public void Frames_KeepNothingBesideTheirLayer()
	{
		Type frame = ReadType("Frame");
		IEnumerable<string> found = frame.Assembly.GetTypes().Where(type => type.IsAssignableTo(frame)).SelectMany(type => type.GetFields(Declared)).Where(field => IsCollection(field.FieldType) && field.FieldType.Assembly != frame.Assembly).Select(field => $"{field.DeclaringType?.Name}.{field.Name}");
		Assert.Empty(found);
	}

	[Fact]
	public void Parser_FollowsTheGrammar()
	{
		string grammar = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "grammar.ebnf"));
		HashSet<string> rules = [.. Regex.Matches(grammar, @"^([\w ]+?)\s*=", RegexOptions.Multiline).Select(match => match.Groups[1].Value.Replace(" ", "").Replace("_", "").ToLowerInvariant())];
		IEnumerable<string> found = ReadMethods(ReadType("Parser")).Select(method => method.Name).Where(name => name != "Parse" && !rules.Contains(name.Substring("Parse".Length).ToLowerInvariant()));
		Assert.Empty(found);
	}

	// Early and late calls ask the same Site: two searches for one call gave two answers, by how the data was declared.
	[Fact]
	public void Calls_AreSearchedOnlyInSites()
	{
		IEnumerable<string> found = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Compiling"), "*.cs").Where(path => File.ReadAllText(path).Contains("out Operation? ")).Select(path => Path.GetFileName(path)).Order();
		Assert.Equal(["ConstructorSite.cs", "Site.cs", "SpreadSite.cs"], found);
	}

	// The compiler finds the type of an unboxed value by its C# type alone: Error and String were both a string, and an Error became a String.
	[Fact]
	public void Representations_BelongToOneType()
	{
		string source = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Evaluating", "GlobalModule.cs"));
		IEnumerable<string> found = Regex.Matches(source, @"DeclareClass\(.+ typeof\((\w+)\), static").Select(match => match.Groups[1].Value).Where(name => name != nameof(Value)).Order();
		Assert.Equal(["bool", "char", "double", "string"], found);
	}

	[Fact]
	public void Contributing_IsOneTable()
	{
		string[] lines = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "CONTRIBUTING.md")).ReplaceLineEndings("\n").TrimEnd('\n').Split('\n');
		Assert.Equal("# Contributing", lines[0]);
		Assert.Equal(["", ""], [lines[1], lines[3]]);
		Assert.Matches(@"^\| Shape +\| Test +\|$", lines[4]);
		Assert.Matches(@"^\| -+ \| -+ \|$", lines[5]);
		string[] rows = [.. lines.Skip(6)];
		Assert.All(rows, row => Assert.Matches(@"^\| [^|]+\. +\| `\w+` +\|$", row));
		string[] found = [.. rows.Select(row => row.Split('`')).Select(parts => parts[parts.Length - 2])];
		IEnumerable<MethodInfo> tests = typeof(ShapeTests).Assembly.GetTypes().SelectMany(type => type.GetMethods(Declared)).Where(method => method.IsDefined(typeof(FactAttribute)));
		Assert.Empty(found.Except(tests.Select(method => method.Name)));
		Assert.Empty(tests.Where(method => method.DeclaringType == typeof(ShapeTests)).Select(method => method.Name).Except(found));
	}

	private static Type ReadType(string name)
	{
		return typeof(Interpreter).Assembly.GetTypes().Single(type => type.Name == name);
	}

	private static IEnumerable<Type> ReadContainers()
	{
		return new[] { typeof(Value).Assembly, typeof(Interpreter).Assembly }.SelectMany(assembly => assembly.GetTypes()).Where(type => type != ReadType("Frame") && type.BaseType is Type { IsGenericType: true } parent && parent.GetGenericTypeDefinition() == typeof(Container<,>));
	}

	private static IEnumerable<MethodInfo> ReadMethods(Type type)
	{
		return type.GetMethods(Declared).Where(method => !method.IsSpecialName && !method.IsDefined(typeof(CompilerGeneratedAttribute)));
	}

	private static bool IsCollection(Type type)
	{
		return !type.IsArray && type != typeof(string) && type.IsAssignableTo(typeof(IEnumerable)) && type.Assembly != typeof(Value).Assembly;
	}
}
