using System.Linq.Expressions;
using Quartz.Domain;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

internal delegate Value OperationConfigurator(Value @this, Value[] arguments, Module scope, Range<Position> range);

internal class MemberBuilder<T>(T owner, Tag self)
	where T : IRegistry<Tag, Operation>, IRegistry<string, Variable>
{
	public void DeclareData(string name, Tag tag, Value value)
	{
		if (!owner.TryRegister(name, new Variable(name, tag, value, true))) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
	}

	public void DeclareOperation(string name, Parameter[] parameters, Tag result, OperationConfigurator configurator)
	{
		Operation operation = new DelegateOperation([new Parameter(Keywords.This, self), .. parameters], result, (arguments, scope, range) => configurator.Invoke(arguments[0], [.. arguments.AsSpan(1)], scope, range));
		if (!owner.TryRegister(new Tag(name), operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Tag))}", ~Position.Zero);
	}

	public void DeclareOperation<TThis, TResult>(string name, Parameter[] parameters, Tag result, Expression<Func<TThis, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, self), .. parameters], result, body);
		if (!owner.TryRegister(new Tag(name), operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Tag))}", ~Position.Zero);
	}

	public void DeclareOperation<TThis, TFirst, TResult>(string name, Parameter[] parameters, Tag result, Expression<Func<TThis, TFirst, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, self), .. parameters], result, body);
		if (!owner.TryRegister(new Tag(name), operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Tag))}", ~Position.Zero);
	}

	public void DeclareOperation<TThis, TFirst, TSecond, TResult>(string name, Parameter[] parameters, Tag result, Expression<Func<TThis, TFirst, TSecond, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, self), .. parameters], result, body);
		if (!owner.TryRegister(new Tag(name), operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Tag))}", ~Position.Zero);
	}

	public void DeclareOperation<TThis, TFirst, TSecond, TThird, TResult>(string name, Parameter[] parameters, Tag result, Expression<Func<TThis, TFirst, TSecond, TThird, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, self), .. parameters], result, body);
		if (!owner.TryRegister(new Tag(name), operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Tag))}", ~Position.Zero);
	}

	public void DeclareOperation<TThis, TFirst, TSecond, TThird, TFourth, TResult>(string name, Parameter[] parameters, Tag result, Expression<Func<TThis, TFirst, TSecond, TThird, TFourth, TResult>> body)
	{
		Operation operation = new NativeOperation([new Parameter(Keywords.This, self), .. parameters], result, body);
		if (!owner.TryRegister(new Tag(name), operation)) throw new SymbolAlreadyDeclaredIssue($"{name}{Notation.Parameters(parameters.Select(parameter => parameter.Tag))}", ~Position.Zero);
	}
}
