using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public abstract class Container<TKey, TItem>(string name) : IEnumerable<TItem>
	where TKey : notnull
	where TItem : class
{
	private Dictionary<TKey, TItem> Items { get; } = [];
	public string Name { get; } = name;
	protected virtual Container<TKey, TItem>? Layer => null;

	public IEnumerator<TItem> GetEnumerator()
	{
		return Items.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	protected bool TryRegisterItem(TKey key, TItem item)
	{
		return Items.TryAdd(key, item);
	}

	protected bool TryReadItem(TKey key, [NotNullWhen(true)] out TItem? item)
	{
		return Items.TryGetValue(key, out item) || Layer != null && Layer.TryReadItem(key, out item);
	}
}
