using System.Linq.Expressions;
using Quartz.Domain;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

internal delegate Value OperationConfigurator(Value @this, Value[] arguments, Scope scope, Range<Position> range);

internal class ClassBuilder
{
	private Class Type { get; }

	public ClassBuilder(Container container, Class type, Parameter[] parameters)
	{
		Type = type;
		Tag tag = type.Tag;
		Expression<Func<Value>> root = () => new Instance(tag);
		Expression<Func<Value, Value>> identity = static value => value;
		Operation constructor = new NativeOperation([], tag, root);
		Parameter[] formals = [.. parameters.Select(parameter => new Parameter(parameter.Name, container.GetSubscope(type.Name).TryReadClass(parameter.Type, out Class? known) ? known.Tag : throw new SymbolNotFoundIssue(parameter.Type.Name, "Type class", ~Position.Zero)))];
		if (formals.Length > 0) constructor = new NativeOperation(formals, tag, identity);
		type.Constructor.TryRegister(constructor.Name, constructor);
	}

	public void DeclareOperation(string name, Parameter[] parameters, Tag result, OperationConfigurator configurator)
	{
		Value SelfOperationWrapper(Value[] arguments, Scope scope, Range<Position> range)
		{
			return configurator.Invoke(arguments[0], [.. arguments.AsSpan(1)], scope, range);
		}
		Operation operation = new DelegateOperation([new Parameter(Keywords.This, Type.Tag), .. parameters], result, SelfOperationWrapper);
		if (!Type.Prototype.TryRegister(name, operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Type))}", ~Position.Zero);
	}

	public void DeclareNative<TThis, TResult>(string name, Parameter[] parameters, Tag result, Expression<Func<TThis, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, Type.Tag), .. parameters], result, body);
		if (!Type.Prototype.TryRegister(name, operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Type))}", ~Position.Zero);
	}

	public void DeclareNative<TThis, TOther, TResult>(string name, Parameter[] parameters, Tag result, Expression<Func<TThis, TOther, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, Type.Tag), .. parameters], result, body);
		if (!Type.Prototype.TryRegister(name, operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Type))}", ~Position.Zero);
	}

	public void DeclareNative<TThis, TFirst, TSecond, TResult>(string name, Parameter[] parameters, Tag result, Expression<Func<TThis, TFirst, TSecond, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, Type.Tag), .. parameters], result, body);
		if (!Type.Prototype.TryRegister(name, operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Type))}", ~Position.Zero);
	}

	public void DeclareNative<TThis, TFirst, TSecond, TThird, TResult>(string name, Parameter[] parameters, Tag result, Expression<Func<TThis, TFirst, TSecond, TThird, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, Type.Tag), .. parameters], result, body);
		if (!Type.Prototype.TryRegister(name, operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Type))}", ~Position.Zero);
	}

	public void DeclareStatic(string name, Parameter[] parameters, Tag result, OperationContent content)
	{
		Operation operation = new DelegateOperation(parameters, result, content);
		if (!Type.TryRegister(name, operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Type))}", ~Position.Zero);
	}
}
