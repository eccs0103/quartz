using System.Collections;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class Elements(Value[] items) : IEnumerable<Value>
{
	public int Length => items.Length;

	public IEnumerator<Value> GetEnumerator()
	{
		return items.AsEnumerable().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public Value Read(double index, Range<Position> range)
	{
		if (!double.IsInteger(index) || index < 0 || index >= items.Length) throw new OutOfRangeIssue(index, items.Length, range);
		return items[(int) index];
	}

	public Value Write(double index, Value value, Range<Position> range)
	{
		if (!double.IsInteger(index) || index < 0 || index >= items.Length) throw new OutOfRangeIssue(index, items.Length, range);
		items[(int) index] = value;
		return Value.Null;
	}

	public Value Swap(double first, double second, Range<Position> range)
	{
		if (!double.IsInteger(first) || first < 0 || first >= items.Length) throw new OutOfRangeIssue(first, items.Length, range);
		if (!double.IsInteger(second) || second < 0 || second >= items.Length) throw new OutOfRangeIssue(second, items.Length, range);
		(items[(int) first], items[(int) second]) = (items[(int) second], items[(int) first]);
		return Value.Null;
	}

	public Value Reverse()
	{
		Array.Reverse(items);
		return Value.Null;
	}

	public Value Fill(Value value)
	{
		Array.Fill(items, value);
		return Value.Null;
	}

	public Value Fill(Value value, int start, int count)
	{
		Array.Fill(items, value, start, count);
		return Value.Null;
	}
}
