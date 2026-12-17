namespace Quartz.Domain.Evaluating;

public class Instance(string tag, object content, Scope data) : Value<object>(tag, content)
{
	public Scope Data { get; } = data;

	public Instance(string tag, Scope data) : this(tag, data, data)
	{
	}

	public override Instance Extend(string tag)
	{
		return new Instance(tag, Content, Data);
	}
}
