using Quartz.Domain.Evaluating;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class ManglerTests
{
	[Theory]
	[InlineData("Array<Number>", "Array", new[] { "Number" })]
	[InlineData("Map<String, Array<Number>>", "Map", new[] { "String", "Array<Number>" })]
	[InlineData("Map<Array<A, B>, C>", "Map", new[] { "Array<A, B>", "C" })]
	public void IsGeneric_SplitsTopLevelArguments(string tag, string template, string[] arguments)
	{
		Mangler.IsGeneric(tag, out string? name, out IEnumerable<string>? parts).ShouldBeTrue();
		name.ShouldBe(template);
		parts.ShouldBe(arguments);
	}

	[Theory]
	[InlineData("Number")]
	[InlineData("<Number>")]
	[InlineData("Number>")]
	[InlineData("Array<Number")]
	public void IsGeneric_NotGeneric_IsFalse(string tag)
	{
		Mangler.IsGeneric(tag, out string? name, out IEnumerable<string>? parts).ShouldBeFalse();
		name.ShouldBeNull();
		parts.ShouldBeNull();
	}

	[Theory]
	[InlineData("Number?", "Number")]
	[InlineData("Nullable<Array<Number>>", "Array<Number>")]
	public void IsNullable_GivesInnerType(string tag, string expected)
	{
		Mangler.IsNullable(tag, out string? inner).ShouldBeTrue();
		inner.ShouldBe(expected);
	}

	[Theory]
	[InlineData("Number")]
	[InlineData("Array<Number>")]
	public void IsNullable_Plain_IsFalse(string tag)
	{
		Mangler.IsNullable(tag, out string? inner).ShouldBeFalse();
		inner.ShouldBeNull();
	}

	[Fact]
	public void Formats()
	{
		Mangler.List([1, 2]).ShouldBe("1, 2");
		Mangler.Parameters(["a"]).ShouldBe("(a)");
		Mangler.Collection<string>([]).ShouldBe("[]");
		Mangler.Generics("Map", ["A", "B"]).ShouldBe("Map<A, B>");
	}
}
