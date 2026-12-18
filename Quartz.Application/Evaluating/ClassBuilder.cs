using System.Linq.Expressions;
using Quartz.Domain;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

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

	public void DeclareOperation(string name, Parameter[] parameters, string result, OperationConfigurator configurator)
	{
		Value SelfOperationWrapper(Value[] arguments, Scope scope, Range<Position> range)
		{
			return configurator.Invoke(arguments[0], [.. arguments.AsSpan(1)], scope, range);
		}
		Operation operation = new DelegateOperation([new Parameter(Keywords.This, type.Name), .. parameters], result, SelfOperationWrapper);
		if (!type.TryRegisterOperation(name, operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Mangler.Parameters(parameters.Select(parameter => parameter.Type))}", ~Position.Zero);
	}

	public void DeclareNative<TThis, TResult>(string name, Parameter[] parameters, string result, Expression<Func<TThis, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, type.Name), .. parameters], result, body);
		if (!type.TryRegisterOperation(name, operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Mangler.Parameters(parameters.Select(parameter => parameter.Type))}", ~Position.Zero);
	}

	public void DeclareNative<TThis, TOther, TResult>(string name, Parameter[] parameters, string result, Expression<Func<TThis, TOther, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, type.Name), .. parameters], result, body);
		if (!type.TryRegisterOperation(name, operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Mangler.Parameters(parameters.Select(parameter => parameter.Type))}", ~Position.Zero);
	}

	public void DeclareNative<TThis, TFirst, TSecond, TResult>(string name, Parameter[] parameters, string result, Expression<Func<TThis, TFirst, TSecond, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, type.Name), .. parameters], result, body);
		if (!type.TryRegisterOperation(name, operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Mangler.Parameters(parameters.Select(parameter => parameter.Type))}", ~Position.Zero);
	}

	public void DeclareNative<TThis, TFirst, TSecond, TThird, TResult>(string name, Parameter[] parameters, string result, Expression<Func<TThis, TFirst, TSecond, TThird, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, type.Name), .. parameters], result, body);
		if (!type.TryRegisterOperation(name, operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Mangler.Parameters(parameters.Select(parameter => parameter.Type))}", ~Position.Zero);
	}

	public void DeclareStatic(string name, Parameter[] parameters, string result, OperationContent content)
	{
		Operation operation = new DelegateOperation(parameters, result, content);
		if (!type.TryRegisterStatic(name, operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Mangler.Parameters(parameters.Select(parameter => parameter.Type))}", ~Position.Zero);
	}
}
