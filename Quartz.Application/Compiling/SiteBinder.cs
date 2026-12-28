using System.Collections.ObjectModel;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Quartz.Domain.Evaluating;

namespace Quartz.Application.Compiling;

internal class SiteBinder(Site site, Module scope) : CallSiteBinder
{
	public override Expression Bind(object[] arguments, ReadOnlyCollection<ParameterExpression> parameters, LabelTarget exit)
	{
		Emitter emitter = new(scope);
		List<Typed> values = [];
		Expression test = Expression.Constant(true);
		foreach ((ParameterExpression parameter, Value value) in parameters.Zip(arguments.OfType<Value>()))
		{
			test = Expression.AndAlso(test, Expression.Equal(Expression.Property(parameter, nameof(Value.Tag)), Expression.Constant(value.Tag)));
			Expression content = parameter;
			if (value.Content is Class)
			{
				test = Expression.AndAlso(test, Expression.ReferenceEqual(Expression.Property(parameter, nameof(Value.Content)), Expression.Constant(value.Content)));
				content = Expression.Constant(value, typeof(Value));
			}
			values.Add(emitter.Wrap(content, value.Tag));
		}
		return Expression.IfThen(test, Expression.Return(exit, site.Resolve([.. values], emitter).Box()));
	}
}
