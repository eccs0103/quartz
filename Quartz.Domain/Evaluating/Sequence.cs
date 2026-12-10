using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class Sequence(IEnumerable<Value> source)
{
	private IEnumerator<Value> Enumerator { get; } = source.GetEnumerator();
	private Value? Item { get; set; } = null;

	public bool Next()
	{
		Item = null;
		if (!Enumerator.MoveNext()) return false;
		Item = Enumerator.Current;
		return true;
	}

	public Value ReadCurrent(Range<Position> range)
	{
		if (Item == null) throw new NoCurrentValueIssue(range);
		return Item;
	}

	public Value[] ReadRest()
	{
		List<Value> values = [];
		while (Enumerator.MoveNext()) values.Add(Enumerator.Current);
		Item = null;
		return [.. values];
	}
}
