using System.Linq.Expressions;
using Quartz.Domain.Evaluating;

namespace Quartz.Application.Compiling;

internal class Initializer(Module scope, Class type) : Body(scope, type, type.Tag)
{
	public override bool IsDeclared(string name)
	{
		return Type.Any(member => member.Name == name) || Type.Prototype.Any(member => member.Name == name);
	}

	public override Typed Define(string name, Class type, Typed value)
	{
		// Not uniform: no Variable exists while compiling, and C# has no open-instance method group (same as Typed.WriteMember).
		Expression<Func<Tag, Value, Variable>> variable = (tag, content) => new Variable(name, tag, content, true);
		Expression registration = Expression.Call(Expression.Constant(Type), nameof(Class.TryRegister), [], Expression.Constant(name), Expression.Invoke(variable, Expression.Constant(type.Tag), value.Box()));
		return Emitter.Statement(registration);
	}
}
