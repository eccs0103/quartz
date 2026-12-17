using System.Linq.Expressions;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class DelegateOperation(Parameter[] parameters, string result, OperationContent content) : Operation(parameters, result)
{
	public override Value Invoke(Value[] arguments, Scope scope, Range<Position> range)
	{
		for (int index = 0; index < Parameters.Length; index++)
		{
			if (index == arguments.Length) throw new ArgumentCountIssue(Name, Parameters.Length, index, range);
			Parameter expected = Parameters[index];
			Value provided = arguments[index];
			if (!expected.Accepts(provided.Tag, scope)) throw new TypeMismatchIssue(expected.Type, provided.Tag, range);
		}
		Value[] results = arguments;
		if (arguments.Length > Parameters.Length) results = [.. arguments.AsSpan(0, Parameters.Length)];
		// A built-in asked for one oversized block (a huge repeat, pad or filled array); nothing else was allocated, so running on is safe.
		try
		{
			Value result = content.Invoke(results, scope, range);
			if (!TypeHelper.IsCompatible(Result, result.Tag, scope)) throw new TypeMismatchIssue(Result, result.Tag, range);
			return result;
		}
		catch (OutOfMemoryException)
		{
			throw new MemoryIssue(range);
		}
	}

	public override Typed Compile(Typed[] arguments, Frame frame, Range<Position> range)
	{
		Expression values = Expression.NewArrayInit(typeof(Value), arguments.Select(argument => argument.Box()));
		Expression call = Expression.Call(Expression.Constant(this), new OperationContent(Invoke).Method, values, Expression.Constant(frame.Scope), Expression.Constant(range));
		return frame.Wrap(call, Result);
	}
}
