using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class MathTests
{
	[Theory]
	[InlineData("Number.pi()", "3.141592653589793")]
	[InlineData("Number.e()", "2.718281828459045")]
	[InlineData("Number.tau()", "6.283185307179586")]
	[InlineData("Number.tau() / 2 = Number.pi()", "true")]
	[InlineData("(-3).absolute()", "3")]
	[InlineData("(-infinity).absolute()", "infinity")]
	[InlineData("(-8).sign()", "-1")]
	[InlineData("0.sign()", "0")]
	[InlineData("5.sign()", "1")]
	[InlineData("nan.sign()", "nan")]
	[InlineData("2.7.floor()", "2")]
	[InlineData("(-2.1).floor()", "-3")]
	[InlineData("2.1.ceiling()", "3")]
	[InlineData("(-2.7).ceiling()", "-2")]
	[InlineData("2.5.round()", "3")]
	[InlineData("(-2.5).round()", "-3")]
	[InlineData("(-0.4).round()", "-0")]
	[InlineData("3.14159.round(2)", "3.14")]
	[InlineData("1.005.round(2)", "1")]
	[InlineData("1.25.round(1)", "1.3")]
	[InlineData("1.5.round(0)", "2")]
	[InlineData("1.123456789012345678.round(15)", "1.123456789012346")]
	[InlineData("(-2.7).truncate()", "-2")]
	[InlineData("2.7.truncate()", "2")]
	[InlineData("7.snap(5)", "5")]
	[InlineData("7.5.snap(5)", "10")]
	[InlineData("0.26.snap(0.25)", "0.25")]
	[InlineData("5.snap(0)", "nan")]
	[InlineData("16.square_root()", "4")]
	[InlineData("(-1).square_root()", "nan")]
	[InlineData("27.cube_root()", "3")]
	[InlineData("(-8).cube_root()", "-2")]
	[InlineData("2.power(10)", "1024")]
	[InlineData("2.power(-1)", "0.5")]
	[InlineData("0.power(0)", "1")]
	[InlineData("0.exponential()", "1")]
	[InlineData("1.exponential() = Number.e()", "true")]
	[InlineData("Number.e().logarithm()", "1")]
	[InlineData("0.logarithm()", "-infinity")]
	[InlineData("(-1).logarithm()", "nan")]
	[InlineData("8.logarithm(2)", "3")]
	[InlineData("1000.logarithm(10).round(10)", "3")]
	[InlineData("8.logarithm(1)", "nan")]
	[InlineData("0.sine()", "0")]
	[InlineData("0.cosine()", "1")]
	[InlineData("0.tangent()", "0")]
	[InlineData("1.arcsine() * 2 = Number.pi()", "true")]
	[InlineData("2.arcsine()", "nan")]
	[InlineData("1.arccosine()", "0")]
	[InlineData("1.arctangent() * 4 = Number.pi()", "true")]
	[InlineData("1.arctangent(1) * 4 = Number.pi()", "true")]
	[InlineData("1.arctangent(-1)", "2.356194490192345")]
	[InlineData("0.hyperbolic_sine()", "0")]
	[InlineData("0.hyperbolic_cosine()", "1")]
	[InlineData("infinity.hyperbolic_tangent()", "1")]
	[InlineData("Number.pi().to_degrees()", "180")]
	[InlineData("180.to_radians() = Number.pi()", "true")]
	public void Single(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("3.minimum(7)", "3")]
	[InlineData("3.maximum(7)", "7")]
	[InlineData("1.minimum(nan)", "nan")]
	[InlineData("'q'.minimum('c')", "c")]
	[InlineData("'q'.maximum('c')", "q")]
	[InlineData("15.clamp(0, 10)", "10")]
	[InlineData("(-5).clamp(0, 10)", "0")]
	[InlineData("5.clamp(0, 10)", "5")]
	[InlineData("5.clamp(3, 3)", "3")]
	[InlineData("nan.clamp(0, 1)", "nan")]
	[InlineData("'z'.clamp('a', 'f')", "f")]
	[InlineData("'a'.clamp('b', 'f')", "b")]
	[InlineData("(-1).wrap(5)", "4")]
	[InlineData("12.wrap(5)", "2")]
	[InlineData("5.wrap(5)", "0")]
	[InlineData("2.5.wrap(1)", "0.5")]
	[InlineData("5.wrap(0)", "nan")]
	[InlineData("12.wrap(5, 5)", "7")]
	[InlineData("4.wrap(5, 5)", "9")]
	[InlineData("100.interpolate(200, 0.25)", "125")]
	[InlineData("100.interpolate(200, 2)", "300")]
	[InlineData("5.ratio(0, 10)", "0.5")]
	[InlineData("1.ratio(2, 2)", "-infinity")]
	[InlineData("5.rescale(0, 10, 100, 200)", "150")]
	[InlineData("0.rescale(0, 10, 200, 100)", "200")]
	public void Pair(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("[1, 2].sum()", "No overload for 'Array<Number>.sum' matches arguments ()")]
	[InlineData("Iterator.range(1, 4).mean()", "No overload for 'Sequence<Number>.mean' matches arguments ()")]
	[InlineData("[4, 8].minimum()", "No overload for 'Array<Number>.minimum' matches arguments ()")]
	[InlineData("Iterator.range(3).maximum()", "No overload for 'Sequence<Number>.maximum' matches arguments ()")]
	public void Collection_HasNoAggregates(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message, 3, 15);
	}

	[Theory]
	[InlineData("1.5.round(-1)", "Digits -1 is out of range [0 - 16)")]
	[InlineData("1.5.round(16)", "Digits 16 is out of range [0 - 16)")]
	[InlineData("1.25.round(1.9)", "Digits 1.9 is out of range [0 - 16)")]
	[InlineData("1.5.round(nan)", "Digits nan is out of range [0 - 16)")]
	[InlineData("5.clamp(10, 0)", "Argument 'maximum' must not be less than 'minimum'")]
	[InlineData("5.clamp(0, nan)", "Argument 'maximum' must not be less than 'minimum'")]
	[InlineData("'a'.clamp('f', 'b')", "Argument 'maximum' must not be less than 'minimum'")]
	[InlineData("1.minimum('a')", "No overload for 'Number.minimum' matches arguments (Character)")]
	[InlineData("Number.nope()", "No overload for 'Number.nope' matches arguments ()")]
	public void Wrong_IsRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message, 3, 15);
	}

	[Fact]
	public void Math_IsGone()
	{
		Script.Run("from \"environment\" use { Math };\nDeveloper() { static main() Null { } }").ShouldFail("Type 'Math' not found", 1, 26);
	}
}
