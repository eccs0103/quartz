using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Evaluating;

internal delegate Value OperationConfigurator(Value @this, Value[] arguments, Scope scope, Range<Position> range);

internal class ClassBuilder(Class type)
{
	public void DeclareVariable(string name, string tag, object value)
	{
		Value variable = new Value<object>(tag, value);
		if (!type.TryRegisterVariable(name, tag, variable, true)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
	}

	public void DeclareConstant(string name, string tag, object value)
	{
		Value constant = new Value<object>(tag, value);
		if (!type.TryRegisterVariable(name, tag, constant, false)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
	}

	public void DeclareOperation(string name, IEnumerable<Parameter> parameters, string result, OperationConfigurator configurator)
	{
		parameters = parameters.Prepend(new Parameter("this", type.Name));
		Value SelfOperationWrapper(Value[] arguments, Scope scopeCall, Range<Position> range)
		{
			return configurator.Invoke(arguments[0], [.. arguments.Skip(1)], scopeCall, range);
		}
		Operation selfOperation = new(parameters, result, SelfOperationWrapper);
		if (!type.TryRegisterOperation(name, selfOperation)) throw new SymbolAlreadyDeclaredIssue($"{name}{selfOperation.Name}", ~Position.Zero);
	}

	public void DeclareStatic(string name, IEnumerable<Parameter> parameters, string result, OperationContent content)
	{
		Operation operation = new(parameters, result, content);
		if (!type.TryRegisterStatic(name, operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{operation.Name}", ~Position.Zero);
	}
}
