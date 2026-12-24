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

public abstract class Container(string name) : Container<string, Variable>(name)
{
	protected override Container? Layer => null;

	protected bool TryRegisterValue(string name, Value value)
	{
		return TryRegisterItem(name, new Variable(name, value.Tag, value, false));
	}

	protected bool TryRegisterOverload(string name, Operation operation, Module scope)
	{
		TryRegisterValue(name, Value.Function(new Operator(name, scope)));
		return TryReadValue(name, out Operator? @operator) && @operator.TryRegister(operation.Name, operation);
	}

	protected bool TryReadVariable(string name, [NotNullWhen(true)] out Variable? variable)
	{
		// Not uniform: data asks the next layer first, so a child that repeats its parent's data name still reads the parent's.
		if (Layer != null && Layer.TryReadVariable(name, out variable)) return true;
		if (TryReadItem(name, out variable) && !(variable.Value is Value<Operator>)) return true;
		variable = null;
		return false;
	}

	protected bool TryReadValue<T>(string name, [NotNullWhen(true)] out T? content)
		where T : class
	{
		content = null;
		if (TryReadItem(name, out Variable? variable) && variable.Value is Value<T> typed) content = typed.Content;
		return content != null;
	}

	protected bool TryReadOverload(Tag tag, [NotNullWhen(true)] out Operation? operation)
	{
		if (TryReadValue(tag.Symbol, out Operator? @operator) && @operator.TryRead(tag, out operation)) return true;
		operation = null;
		return Layer != null && Layer.TryReadOverload(tag, out operation);
	}
}
