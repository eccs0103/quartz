using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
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
		string[] known = ["Class.Inherits", "Module.IsExtended", "Template.Assemble"];
		List<string> found = [];
		foreach (Type type in ReadContainers())
		{
			IEnumerable<MethodInfo> registry = type.GetInterfaces().Where(face => face.IsGenericType && face.GetGenericTypeDefinition() == typeof(IRegistry<,>)).SelectMany(face => type.GetInterfaceMap(face).TargetMethods);
			found.AddRange(ReadMethods(type).Except(registry).Select(method => $"{type.Name}.{method.Name}"));
		}
		Assert.Equal(known, found.Order());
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

	private static IEnumerable<Type> ReadContainers()
	{
		return typeof(Value).Assembly.GetTypes().Where(type => type.BaseType is Type { IsGenericType: true } parent && parent.GetGenericTypeDefinition() == typeof(Container<,>));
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
