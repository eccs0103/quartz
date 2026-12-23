namespace Quartz.Domain.Evaluating;

public class InstanceValue(Tag tag, object content, Instance instance) : Value<object>(tag, content)
{
	public Instance Instance { get; } = instance;

	public InstanceValue(Tag tag) : this(tag, new object(), new Instance(tag.Name))
	{
	}

	public override InstanceValue Extend(Tag tag)
	{
		return new InstanceValue(tag, Content, Instance);
	}
}
