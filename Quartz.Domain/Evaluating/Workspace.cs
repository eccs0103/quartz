using System.Linq.Expressions;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class Workspace(Scope scope) : Body(scope)
{
	public override bool IsDeclared(string name)
	{
		return Scope.TryReadVariable(name, out Variable? _, false);
	}

	public override Typed Define(string name, Class type, Typed value)
	{
		Expression registration = Expression.Call(Expression.Constant(Scope), new Func<string, string, Value, bool, bool>(Scope.TryRegisterVariable).Method, Expression.Constant(name), Expression.Constant(type.Name), value.Box(), Expression.Constant(true));
		return Statement(registration);
	}

	public void Run(Func<Frame, Typed> statements)
	{
		Compile([], statements).Invoke([], Scope, ~Position.Zero);
	}
}
