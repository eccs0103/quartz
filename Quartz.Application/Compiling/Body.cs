using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Compiling;

internal class Body(Scope scope, Class owner) : Frame(scope, null)
{
	private LabelTarget Exit { get; } = Expression.Label(typeof(Value));
	public Class Owner { get; } = owner;

	public override bool TryReadBody([NotNullWhen(true)] out Body? body)
	{
		body = this;
		return true;
	}

	public Typed Leave(Typed value)
	{
		return Statement(Expression.Return(Exit, value.Box()));
	}

	public OperationContent Compile(Parameter[] parameters, Func<Frame, Typed> statements)
	{
		ParameterExpression arguments = Expression.Parameter(typeof(Value[]));
		ParameterExpression caller = Expression.Parameter(typeof(Scope));
		ParameterExpression range = Expression.Parameter(typeof(Range<Position>));
		List<Expression> prologue = [Expression.Call(new Action<Range<Position>>(CallDepthIssue.Ensure).Method, range)];
		for (int index = 0; index < parameters.Length; index++)
		{
			Local parameter = Declare(parameters[index].Name, ReadClass(parameters[index].Type), false);
			prologue.Add(parameter.Initialize(Wrap(Expression.ArrayIndex(arguments, Expression.Constant(index)), parameters[index].Type)).Content);
		}
		Typed body = statements.Invoke(this);
		Expression content = Expression.Block(Slots, [.. prologue, body.Content, Expression.Label(Exit, Expression.Constant(Value.Null))]);
		// Not simplified: the JIT here is ≈70% of a many-small-programs run, but interpreting loop-free bodies first gives two run modes chosen by body shape (owner, 2026-12-19: breaks uniform).
		return Expression.Lambda<OperationContent>(content, arguments, caller, range).Compile();
	}
}
