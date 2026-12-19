namespace Quartz.Domain.Evaluating;

public class Instance(Tag tag, object content, Scope data) : Value<object>(tag, content)
{
	public Scope Data { get; } = data;

	public Instance(Tag tag, Scope data) : this(tag, data, data)
	{
	}

	public override Instance Extend(Tag tag)
	{
		return new Instance(tag, Content, Data);
	}
}
