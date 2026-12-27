using System.Collections;

namespace Quartz.Domain.Evaluating;

public abstract class Container<TKey, TItem>(string name, Lazy<Layer<TKey, TItem>?>? next) : IEnumerable<TItem>
	where TKey : notnull
	where TItem : class
{
	protected Layer<TKey, TItem> Items { get; } = new(next);
	public string Name { get; } = name;

	protected Container(string name) : this(name, null)
	{
	}

	public IEnumerator<TItem> GetEnumerator()
	{
		return Items.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
