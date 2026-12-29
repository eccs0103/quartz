using System.Linq.Expressions;
using Quartz.Domain;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

internal delegate Value OperationConfigurator(Value @this, Value[] arguments, Module scope, Range<Position> range);

internal class ClassBuilder
{
	private Class Type { get; }

	public ClassBuilder(Module scope, Class type, Parameter[] parameters)
	{
		Type = type;
		Tag tag = type.Tag;
		Expression<Func<Value>> root = () => Value.Instance(tag, new Instance(tag.Name, null));
		Expression<Func<Value, Value>> identity = static value => value;
		Operation constructor = new NativeOperation([], tag, root);
		Parameter[] formals = [.. parameters.Select(parameter => new Parameter(parameter.Name, scope.TryRead(parameter.Tag, out Class? known) ? known.Tag : throw new SymbolNotFoundIssue(parameter.Tag.Name, Types.Type, ~Position.Zero)))];
		if (formals.Length > 0) constructor = new NativeOperation(formals, tag, identity);
		type.Constructor.TryRegister(new Tag(constructor.Name), constructor);
	}

	public void DeclareOperation(string name, Parameter[] parameters, Tag result, OperationConfigurator configurator)
	{
		Value SelfOperationWrapper(Value[] arguments, Module scope, Range<Position> range)
		{
			return configurator.Invoke(arguments[0], [.. arguments.AsSpan(1)], scope, range);
		}
		Operation operation = new DelegateOperation([new Parameter(Keywords.This, Type.Tag), .. parameters], result, SelfOperationWrapper);
		if (!Type.Prototype.TryRegister(new Tag(name), operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Tag))}", ~Position.Zero);
	}

	public void DeclareNative<TThis, TResult>(string name, Parameter[] parameters, Tag result, Expression<Func<TThis, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, Type.Tag), .. parameters], result, body);
		if (!Type.Prototype.TryRegister(new Tag(name), operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Tag))}", ~Position.Zero);
	}

	public void DeclareNative<TThis, TFirst, TResult>(string name, Parameter[] parameters, Tag result, Expression<Func<TThis, TFirst, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, Type.Tag), .. parameters], result, body);
		if (!Type.Prototype.TryRegister(new Tag(name), operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Tag))}", ~Position.Zero);
	}

	public void DeclareNative<TThis, TFirst, TSecond, TResult>(string name, Parameter[] parameters, Tag result, Expression<Func<TThis, TFirst, TSecond, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, Type.Tag), .. parameters], result, body);
		if (!Type.Prototype.TryRegister(new Tag(name), operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Tag))}", ~Position.Zero);
	}

	public void DeclareNative<TThis, TFirst, TSecond, TThird, TResult>(string name, Parameter[] parameters, Tag result, Expression<Func<TThis, TFirst, TSecond, TThird, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, Type.Tag), .. parameters], result, body);
		if (!Type.Prototype.TryRegister(new Tag(name), operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Tag))}", ~Position.Zero);
	}

	public void DeclareStatic(string name, Parameter[] parameters, Tag result, OperationConfigurator configurator)
	{
		Value SelfOperationWrapper(Value[] arguments, Module scope, Range<Position> range)
		{
			return configurator.Invoke(arguments[0], [.. arguments.AsSpan(1)], scope, range);
		}
		Operation operation = new DelegateOperation([new Parameter(Keywords.This, Tag.Type), .. parameters], result, SelfOperationWrapper);
		if (!Type.TryRegister(new Tag(name), operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Tag))}", ~Position.Zero);
	}
}
