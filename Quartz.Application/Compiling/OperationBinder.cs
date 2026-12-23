using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;

namespace Quartz.Application.Compiling;

internal class OperationBinder(Site site, Scope scope) : CallSiteBinder
{
	protected Site Site { get; } = site;
	protected Scope Scope { get; } = scope;

	public override Expression Bind(object[] arguments, ReadOnlyCollection<ParameterExpression> parameters, LabelTarget exit)
	{
		Value[] values = [.. arguments.OfType<Value>()];
		Tag[] tags = [.. values.Select(value => value.Tag)];
		Frame frame = new(Scope, null);
		Typed[] typed = [.. parameters.Zip(tags, frame.Wrap)];
		Expression test = Expression.Constant(true);
		foreach ((ParameterExpression parameter, Tag tag) in parameters.Zip(tags)) test = Expression.AndAlso(test, Expression.Equal(Expression.Property(parameter, nameof(Value.Tag)), Expression.Constant(tag)));
		if (values[0].Content is Class) test = Expression.AndAlso(test, Expression.ReferenceEqual(Expression.Property(parameters[0], nameof(Value.Content)), Expression.Constant(values[0].Content)));
		Expression result = Miss(parameters[0], values[0], tags);
		if (TryReadOwned(values[0], [.. tags.Skip(1)], out Operation? owned))
		{
			test = Expression.AndAlso(test, Expression.ReferenceEqual(Expression.Property(parameters[0], nameof(Value.Content)), Expression.Constant(values[0].Content)));
			result = frame.Call(owned, [.. typed.Skip(1)], Site.Range).Box();
		}
		else if (TryReadOperation(tags, out Operation? operation)) result = frame.Call(operation, typed, Site.Range).Box();
		return Expression.IfThen(test, Expression.Return(exit, result));
	}

	protected virtual Expression Miss(ParameterExpression receiver, Value value, Tag[] tags)
	{
		string owner = value.Tag.Name;
		if (value.Content is Class type) owner = type.Name;
		return Expression.Throw(Expression.Constant(Site.Refuse(owner, [.. tags.Skip(1)], Scope)), typeof(Value));
	}

	private bool TryReadOwned(Value receiver, Tag[] tags, [NotNullWhen(true)] out Operation? operation)
	{
		operation = null;
		if (receiver.Content is Operator @operator) return @operator.TryRead(new Signature(@operator.Name, tags, Scope), out operation);
		return receiver.Content is Class owner && owner.TryRead(new Signature(Site.Name, tags, Scope), out operation);
	}

	private bool TryReadOperation(Tag[] tags, [NotNullWhen(true)] out Operation? operation)
	{
		operation = null;
		return Scope.TryReadClass(tags[0], out Class? type) && type.Prototype.TryRead(new Signature(Site.Name, tags, Scope), out operation);
	}
}

internal class SpreadBinder(Site site, Scope scope) : OperationBinder(site, scope)
{
	protected override Expression Miss(ParameterExpression receiver, Value value, Tag[] tags)
	{
		return receiver;
	}
}

internal class OperatorBinder(Site site, Scope scope) : OperationBinder(site, scope)
{
	protected override Expression Miss(ParameterExpression receiver, Value value, Tag[] tags)
	{
		return Expression.Throw(Expression.Constant(new NoMatchingOverloadIssue(Site.Name, [.. tags.Skip(1).Select(tag => tag.Describe(Scope))], Site.Miss)), typeof(Value));
	}
}
