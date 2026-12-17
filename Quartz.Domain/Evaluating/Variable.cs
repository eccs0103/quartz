using System.Linq.Expressions;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class Variable(string name, string tag, Value value, bool mutable)
{
	public string Name { get; } = name;
	public string Tag { get; } = tag;
	public Value Value { get; private set; } = value;
	public bool Mutable { get; } = mutable;

	public void Assign(Value newValue, Scope scope, Range<Position> range)
	{
		if (!Mutable) throw new ImmutableAssignmentIssue(Name, range);
		if (!TypeHelper.IsCompatible(Tag, newValue.Tag, scope)) throw new TypeMismatchIssue(Tag, newValue.Tag, range);
		Value = newValue;
	}

	public Typed Read(Frame frame)
	{
		if (!Mutable) return frame.Wrap(Expression.Constant(Value, typeof(Value)), Value.Tag);
		return frame.Wrap(Expression.Property(Expression.Constant(this), nameof(Value)), Tag);
	}

	public Typed Write(Typed value, Range<Position> range)
	{
		Expression assignment = Expression.Call(Expression.Constant(this), new Action<Value, Scope, Range<Position>>(Assign).Method, value.Box(), Expression.Constant(value.Frame.Scope), Expression.Constant(range));
		return value.Frame.Statement(assignment);
	}
}
