using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Quartz.Application.Compiling;

internal class Loop(Frame parent) : Frame(parent.Scope, parent)
{
	private LabelTarget Exit { get; } = Expression.Label();
	private LabelTarget Next { get; } = Expression.Label();

	public override bool TryReadLoop([NotNullWhen(true)] out Loop? loop)
	{
		loop = this;
		return true;
	}

	public Typed Repeat(Typed condition, Typed body)
	{
		Expression test = Expression.IfThen(Expression.Not(condition.IsTrue()), Expression.Break(Exit));
		return Emitter.Statement(Expression.Loop(Expression.Block(test, body.Content), Exit, Next));
	}

	public Typed Leave()
	{
		return Emitter.Statement(Expression.Break(Exit));
	}

	public Typed Skip()
	{
		return Emitter.Statement(Expression.Continue(Next));
	}
}
