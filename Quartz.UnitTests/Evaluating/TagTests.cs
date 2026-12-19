using Quartz.Domain.Evaluating;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class TagTests
{
	[Theory]
	[InlineData("Array<Number>", "Array", new[] { "Number" })]
	[InlineData("Map<String, Array<Number>>", "Map", new[] { "String", "Array<Number>" })]
	[InlineData("Map<Array<A, B>, C>", "Map", new[] { "Array<A, B>", "C" })]
	public void Parse_SplitsTopLevelArguments(string text, string template, string[] arguments)
	{
		Tag tag = Tag.Parse(text);
		tag.Template.ShouldBe(template);
		tag.Arguments.Select(argument => argument.Name).ShouldBe(arguments);
		tag.Name.ShouldBe(text);
	}

	[Theory]
	[InlineData("Number")]
	[InlineData("<Number>")]
	[InlineData("Number>")]
	[InlineData("Array<Number")]
	public void Parse_NotGeneric_HasNoArguments(string text)
	{
		Tag tag = Tag.Parse(text);
		tag.Template.ShouldBe(text);
		tag.Arguments.ShouldBeEmpty();
	}

	[Theory]
	[InlineData("Number?", "Number")]
	[InlineData("Nullable<Array<Number>>", "Array<Number>")]
	public void TryReadInner_GivesInnerType(string text, string expected)
	{
		Tag.Parse(text).TryReadInner(out Tag? inner).ShouldBeTrue();
		inner.ShouldNotBeNull().Name.ShouldBe(expected);
	}

	[Theory]
	[InlineData("Number")]
	[InlineData("Array<Number>")]
	public void TryReadInner_Plain_IsFalse(string text)
	{
		Tag.Parse(text).TryReadInner(out Tag? inner).ShouldBeFalse();
		inner.ShouldBeNull();
	}

	[Fact]
	public void Formats()
	{
		new Tag("Map", [new Tag("A"), new Tag("B")]).Name.ShouldBe("Map<A, B>");
	}
}
