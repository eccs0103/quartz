using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Layer<TKey, TItem>(Lazy<Layer<TKey, TItem>?>? next) : IRegistry<TKey, TItem>, IEnumerable<TItem>
	where TKey : notnull
	where TItem : class
{
	private Dictionary<TKey, TItem> Items { get; } = [];

	public IEnumerator<TItem> GetEnumerator()
	{
		return Items.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public bool TryRegister(TKey key, TItem item)
	{
		return Items.TryAdd(key, item);
	}

	public bool TryRead(TKey key, [NotNullWhen(true)] out TItem? item)
	{
		return Items.TryGetValue(key, out item) || next?.Value != null && next.Value.TryRead(key, out item);
	}
}
