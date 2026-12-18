using System.Globalization;
using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class ValueNode(string tag, object? value, Range<Position> range) : Node(range)
{
	public string Tag { get; } = tag;
	public object? Value { get; } = value;

	public override string ToString()
	{
		if (Value is string text) return Mangler.Escape(text);
		if (Value is char character) return $"{Brackets.Apostrophe}{Mangler.Escape(character.ToString())}{Brackets.Apostrophe}";
		if (Value is bool boolean) return boolean ? Keywords.True : Keywords.False;
		if (Value is double number) return number.ToString(CultureInfo.InvariantCulture);
		return Value?.ToString() ?? Keywords.Null;
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
