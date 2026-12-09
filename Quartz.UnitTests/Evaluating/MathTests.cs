using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class MathTests
{
	[Theory]
	[InlineData("Math.pi()", "3.141592653589793")]
	[InlineData("Math.e()", "2.718281828459045")]
	[InlineData("Math.tau()", "6.283185307179586")]
	[InlineData("Math.tau() / 2 = Math.pi()", "true")]
	[InlineData("Math.absolute(-3)", "3")]
	[InlineData("Math.absolute(-infinity)", "infinity")]
	[InlineData("Math.sign(-8)", "-1")]
	[InlineData("Math.sign(0)", "0")]
	[InlineData("Math.sign(5)", "1")]
	[InlineData("Math.sign(nan)", "nan")]
	[InlineData("Math.floor(2.7)", "2")]
	[InlineData("Math.floor(-2.1)", "-3")]
	[InlineData("Math.ceiling(2.1)", "3")]
	[InlineData("Math.ceiling(-2.7)", "-2")]
	[InlineData("Math.round(2.5)", "3")]
	[InlineData("Math.round(-2.5)", "-3")]
	[InlineData("Math.round(-0.4)", "-0")]
	[InlineData("Math.round(3.14159, 2)", "3.14")]
	[InlineData("Math.round(1.005, 2)", "1")]
	[InlineData("Math.round(1.25, 1)", "1.3")]
	[InlineData("Math.round(1.5, 0)", "2")]
	[InlineData("Math.round(1.123456789012345678, 15)", "1.123456789012346")]
	[InlineData("Math.truncate(-2.7)", "-2")]
	[InlineData("Math.truncate(2.7)", "2")]
	[InlineData("Math.snap(7, 5)", "5")]
	[InlineData("Math.snap(7.5, 5)", "10")]
	[InlineData("Math.snap(0.26, 0.25)", "0.25")]
	[InlineData("Math.snap(5, 0)", "nan")]
	[InlineData("Math.square_root(16)", "4")]
	[InlineData("Math.square_root(-1)", "nan")]
	[InlineData("Math.cube_root(27)", "3")]
	[InlineData("Math.cube_root(-8)", "-2")]
	[InlineData("Math.power(2, 10)", "1024")]
	[InlineData("Math.power(2, -1)", "0.5")]
	[InlineData("Math.power(0, 0)", "1")]
	[InlineData("Math.exponential(0)", "1")]
	[InlineData("Math.exponential(1) = Math.e()", "true")]
	[InlineData("Math.logarithm(Math.e())", "1")]
	[InlineData("Math.logarithm(0)", "-infinity")]
	[InlineData("Math.logarithm(-1)", "nan")]
	[InlineData("Math.logarithm(8, 2)", "3")]
	[InlineData("Math.round(Math.logarithm(1000, 10), 10)", "3")]
	[InlineData("Math.logarithm(8, 1)", "nan")]
	[InlineData("Math.sine(0)", "0")]
	[InlineData("Math.cosine(0)", "1")]
	[InlineData("Math.tangent(0)", "0")]
	[InlineData("Math.arcsine(1) * 2 = Math.pi()", "true")]
	[InlineData("Math.arcsine(2)", "nan")]
	[InlineData("Math.arccosine(1)", "0")]
	[InlineData("Math.arctangent(1) * 4 = Math.pi()", "true")]
	[InlineData("Math.arctangent(1, 1) * 4 = Math.pi()", "true")]
	[InlineData("Math.arctangent(1, -1)", "2.356194490192345")]
	[InlineData("Math.hyperbolic_sine(0)", "0")]
	[InlineData("Math.hyperbolic_cosine(0)", "1")]
	[InlineData("Math.hyperbolic_tangent(infinity)", "1")]
	[InlineData("Math.to_degrees(Math.pi())", "180")]
	[InlineData("Math.to_radians(180) = Math.pi()", "true")]
	public void Single(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("Math.minimum(3, 7)", "3")]
	[InlineData("Math.maximum(3, 7)", "7")]
	[InlineData("Math.minimum(1, nan)", "nan")]
	[InlineData("Math.minimum('q', 'c')", "c")]
	[InlineData("Math.maximum('q', 'c')", "q")]
	[InlineData("Math.clamp(15, 0, 10)", "10")]
	[InlineData("Math.clamp(-5, 0, 10)", "0")]
	[InlineData("Math.clamp(5, 0, 10)", "5")]
	[InlineData("Math.clamp(5, 3, 3)", "3")]
	[InlineData("Math.clamp(nan, 0, 1)", "nan")]
	[InlineData("Math.clamp('z', 'a', 'f')", "f")]
	[InlineData("Math.clamp('a', 'b', 'f')", "b")]
	[InlineData("Math.wrap(-1, 5)", "4")]
	[InlineData("Math.wrap(12, 5)", "2")]
	[InlineData("Math.wrap(5, 5)", "0")]
	[InlineData("Math.wrap(2.5, 1)", "0.5")]
	[InlineData("Math.wrap(5, 0)", "nan")]
	[InlineData("Math.wrap(12, 5, 5)", "7")]
	[InlineData("Math.wrap(4, 5, 5)", "9")]
	[InlineData("Math.interpolate(100, 200, 0.25)", "125")]
	[InlineData("Math.interpolate(100, 200, 2)", "300")]
	[InlineData("Math.ratio(5, 0, 10)", "0.5")]
	[InlineData("Math.ratio(1, 2, 2)", "-infinity")]
	[InlineData("Math.rescale(5, 0, 10, 100, 200)", "150")]
	[InlineData("Math.rescale(0, 0, 10, 200, 100)", "200")]
	public void Pair(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("Math.minimum([4, 8, 15, 16, 23, 42])", "4")]
	[InlineData("Math.maximum([4, 8, 15, 16, 23, 42])", "42")]
	[InlineData("Math.sum([4, 8, 15, 16, 23, 42])", "108")]
	[InlineData("Math.mean([4, 8, 15, 16, 23, 42])", "18")]
	[InlineData("Math.minimum([7])", "7")]
	[InlineData("Math.minimum([1, nan])", "nan")]
	[InlineData("Math.sum(Iterator.range(1, 11))", "55")]
	[InlineData("Math.mean(Iterator.range(1, 4))", "2")]
	[InlineData("Math.minimum(Iterator.range(3, 9))", "3")]
	[InlineData("Math.maximum(Iterator.range(3, 9))", "8")]
	[InlineData("Math.sum(Iterator.range(0))", "0")]
	[InlineData("Math.sum([0].slice(1))", "0")]
	public void Collection(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("Math.minimum(Iterator.range(0))", "Argument 'values' must not be empty")]
	[InlineData("Math.maximum([0].slice(1))", "Argument 'values' must not be empty")]
	[InlineData("Math.mean(Iterator.range(0))", "Argument 'values' must not be empty")]
	[InlineData("Math.mean([0].slice(1))", "Argument 'values' must not be empty")]
	[InlineData("Math.sum([])", "No overload for 'sum' matches arguments (Type, Array<Any>)")]
	[InlineData("Math.round(1.5, -1)", "Digits -1 is out of range [0 - 16)")]
	[InlineData("Math.round(1.5, 16)", "Digits 16 is out of range [0 - 16)")]
	[InlineData("Math.round(1.25, 1.9)", "Digits 1.9 is out of range [0 - 16)")]
	[InlineData("Math.round(1.5, nan)", "Digits nan is out of range [0 - 16)")]
	[InlineData("Math.clamp(5, 10, 0)", "Argument 'maximum' must not be less than 'minimum'")]
	[InlineData("Math.clamp(5, 0, nan)", "Argument 'maximum' must not be less than 'minimum'")]
	[InlineData("Math.clamp('a', 'f', 'b')", "Argument 'maximum' must not be less than 'minimum'")]
	[InlineData("Math.minimum(1, 'a')", "No overload for 'minimum' matches arguments (Type, Number, Character)")]
	[InlineData("Math.nope()", "No overload for 'nope' matches arguments (Type)")]
	public void Wrong_IsRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message, 3, 15);
	}
}
