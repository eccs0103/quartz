using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using Quartz.Domain;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Compiling;

internal class Frame(Module scope, Frame? parent) : Container<string, Local>(scope.Name, new Lazy<Layer<string, Local>?>(parent?.Items)), IRegistry<string, Local>
{
	protected Frame? Parent { get; } = parent;
	public Module Scope { get; } = scope;
	public Emitter Emitter { get; } = parent?.Emitter ?? new(scope);

	public bool TryRegister(string name, Local local)
	{
		return Items.TryRegister(name, local);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Local? local)
	{
		return Items.TryRead(name, out local);
	}

	public Frame GetSubframe()
	{
		return new Frame(Scope, this);
	}

	public Loop GetLoop()
	{
		return new Loop(this);
	}

	public virtual bool TryReadLoop([NotNullWhen(true)] out Loop? loop)
	{
		loop = null;
		return Parent != null && Parent.TryReadLoop(out loop);
	}

	public virtual bool TryReadBody([NotNullWhen(true)] out Body? body)
	{
		body = null;
		return Parent != null && Parent.TryReadBody(out body);
	}

	public bool IsVisible(string name)
	{
		return TryRead(name, out Local? _) || Scope.TryRead(new Tag(name), out Class? _) || Scope.TryRead(name, out Template? _);
	}

	public virtual bool IsDeclared(string name)
	{
		return TryRead(name, out Local? local) && Items.Contains(local);
	}

	public Local Declare(string name, Class type, bool mutable)
	{
		ParameterExpression slot = Expression.Variable(Emitter.Represent(type), name);
		Local local = new ReadOnlyLocal(slot, type, name);
		if (mutable) local = new Local(slot, type);
		TryRegister(name, local);
		return local;
	}

	public void Declare(string name, Value value)
	{
		TryRegister(name, new ReadOnlyLocal(Expression.Constant(value, typeof(Value)), Emitter.ReadClass(value.Tag), name));
	}

	public Typed Read(string name, Range<Position> range)
	{
		if (TryRead(name, out Local? local)) return local.Read(Emitter);
		if (Scope.TryRead(new Tag(name), out Class? type)) return Emitter.Wrap(Expression.Constant(Value.Type(type), typeof(Value)), Tag.Type);
		if (Scope.TryRead(name, out Template? template)) return Emitter.Wrap(Expression.Constant(Value.Template(template), typeof(Value)), Tag.Template);
		return Emitter.Throw(new SymbolNotFoundIssue(name, "Symbol", range));
	}

	public Typed Write(string name, Typed value, Range<Position> range)
	{
		if (TryRead(name, out Local? local)) return local.Write(value, range);
		if (IsVisible(name)) return value.Fail(new ImmutableAssignmentIssue(name, range));
		return value.Fail(new SymbolNotFoundIssue(name, "Symbol", range));
	}

	public Typed Construct(Class type, Typed[] arguments, InvocationNode node)
	{
		string name = $"{node.Target}";
		Range<Position> position = node.Target.Range;
		Range<Position> range = node.Range;
		if (!TryReadBody(out Body? body) || !body.Type.Inherits(type)) return Emitter.Throw(new InaccessibleSymbolIssue(name, position));
		Operator @operator = type.Constructor;
		if (arguments.Any(argument => !Emitter.IsExact(argument.Type)))
		{
			Typed callee = new(Expression.Constant(Value.Function(@operator), typeof(Value)), Emitter.ReadClass(Tag.Function), Emitter);
			return callee.Dispatch(new OperatorBinder(new Site(name, range, position), Scope), arguments);
		}
		Tag[] tags = [.. arguments.Select(argument => argument.Type.Tag)];
		if (!@operator.TryRead(new Tag(@operator.Name, tags), out Operation? operation)) return Emitter.Block(arguments).Fail(new NoMatchingOverloadIssue(name, [.. tags.Select(tag => tag.Describe(Scope))], position));
		return Emitter.Call(operation, arguments, range);
	}

	public virtual Typed Define(string name, Class type, Typed value)
	{
		Local variable = Declare(name, type, true);
		return variable.Initialize(value);
	}

	public Typed Enclose(IEnumerable<Typed> statements)
	{
		Typed block = Emitter.Block(statements);
		return Emitter.Statement(Expression.Block(Items.Select(local => local.Slot).OfType<ParameterExpression>(), block.Content));
	}

	public Typed Return(Typed value)
	{
		if (!TryReadBody(out Body? body)) throw new InvalidOperationException("Return outside an operation.");
		return body.Leave(value);
	}
}
