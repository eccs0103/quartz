using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Compiling;

internal class Body(Module scope, Class type, Tag result) : Frame(scope, null)
{
	private LabelTarget Exit { get; } = Expression.Label(typeof(Value));
	public Class Type { get; } = type;
	public Tag Result { get; } = result;

	public override bool TryReadBody([NotNullWhen(true)] out Body? body)
	{
		body = this;
		return true;
	}

	public Typed Leave(Typed value)
	{
		return Emitter.Statement(Expression.Return(Exit, value.Box()));
	}

	public OperationContent Compile(Parameter[] parameters, Func<Frame, Typed> statements)
	{
		ParameterExpression arguments = Expression.Parameter(typeof(Value[]));
		ParameterExpression caller = Expression.Parameter(typeof(Module));
		ParameterExpression range = Expression.Parameter(typeof(Range<Position>));
		List<Typed> prologue = [Emitter.Statement(Expression.Call(new Action<Range<Position>>(CallDepthIssue.Ensure).Method, range))];
		for (int index = 0; index < parameters.Length; index++)
		{
			Local parameter = Declare(parameters[index].Name, Emitter.ReadClass(parameters[index].Tag), false);
			prologue.Add(parameter.Initialize(Emitter.Wrap(Expression.ArrayIndex(arguments, Expression.Constant(index)), parameters[index].Tag)));
		}
		Typed body = Enclose([.. prologue, statements.Invoke(this)]);
		Expression content = Expression.Block(body.Content, Expression.Label(Exit, Expression.Constant(Value.Null)));
		// Not simplified: the JIT here is ≈70% of a many-small-programs run, but interpreting loop-free bodies first gives two run modes chosen by body shape (owner, 2026-12-19: breaks uniform).
		return Expression.Lambda<OperationContent>(content, arguments, caller, range).Compile();
	}
}
