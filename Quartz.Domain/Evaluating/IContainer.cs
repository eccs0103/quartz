using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public interface IContainer<TKey, TItem>
	where TItem : class
{
	bool TryRegister(string name, TItem item);

	bool TryRead(TKey key, [NotNullWhen(true)] out TItem? item);
}
