using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public interface IRegistry<TKey, TItem>
	where TItem : class
{
	bool TryRegister(TKey key, TItem item);
	bool TryRead(TKey key, [NotNullWhen(true)] out TItem? item);
}
