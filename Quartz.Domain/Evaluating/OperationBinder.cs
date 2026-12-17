using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace Quartz.Domain.Evaluating;

public class OperationBinder(Site site, Scope scope) : CallSiteBinder
{
	protected Site Site { get; } = site;

	public override Expression Bind(object[] arguments, ReadOnlyCollection<ParameterExpression> parameters, LabelTarget exit)
	{
		Value[] values = [.. arguments.OfType<Value>()];
		string[] tags = [.. values.Select(value => value.Tag)];
		Frame frame = new(scope, null);
		Typed[] typed = [.. parameters.Zip(tags, frame.Wrap)];
		Expression test = Expression.Constant(true);
		foreach ((ParameterExpression parameter, string tag) in parameters.Zip(tags)) test = Expression.AndAlso(test, Expression.Equal(Expression.Property(parameter, nameof(Value.Tag)), Expression.Constant(tag)));
		Expression result = Miss(parameters[0], tags);
		if (TryReadOwned(values[0], [.. tags.Skip(1)], out Operation? owned))
		{
			test = Expression.AndAlso(test, Expression.ReferenceEqual(Expression.Property(parameters[0], nameof(Value.Content)), Expression.Constant(values[0].Content)));
			result = owned.Compile([.. typed.Skip(1)], frame, Site.Range).Box();
		}
		else if (TryReadOperation(tags, out Operation? operation)) result = operation.Compile(typed, frame, Site.Range).Box();
		return Expression.IfThen(test, Expression.Return(exit, result));
	}

	protected virtual Expression Miss(ParameterExpression receiver, string[] tags)
	{
		return Expression.Throw(Expression.Constant(Site.Refuse(tags)), typeof(Value));
	}

	private bool TryReadOwned(Value receiver, string[] tags, [NotNullWhen(true)] out Operation? operation)
	{
		operation = null;
		if (receiver.Content is Operator @operator) return @operator.TryReadOperation(tags, out operation);
		return receiver.Content is Class owner && owner.TryReadStatic(Site.Name, tags, out operation);
	}

	private bool TryReadOperation(string[] tags, [NotNullWhen(true)] out Operation? operation)
	{
		operation = null;
		return scope.TryReadClass(tags[0], out Class? type) && type.TryReadOperation(Site.Name, tags, out operation);
	}
}

public class SpreadBinder(Site site, Scope scope) : OperationBinder(site, scope)
{
	protected override Expression Miss(ParameterExpression receiver, string[] tags)
	{
		return receiver;
	}
}

public class OperatorBinder(Site site, Scope scope) : OperationBinder(site, scope)
{
	protected override Expression Miss(ParameterExpression receiver, string[] tags)
	{
		return Expression.Throw(Expression.Constant(Site.Refuse([.. tags.Skip(1)])), typeof(Value));
	}
}
