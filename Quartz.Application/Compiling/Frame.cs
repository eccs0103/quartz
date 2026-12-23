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

internal class Frame(Scope scope, Frame? parent)
{
	private Dictionary<string, Local> Locals { get; } = [];
	protected List<ParameterExpression> Slots { get; } = parent?.Slots ?? [];
	private Frame? Parent { get; } = parent;
	public Scope Scope { get; } = scope;
	public Class Any => ReadClass(Tag.Any);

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

	public Class ReadClass(Tag tag)
	{
		if (!Scope.TryReadClass(tag, out Class? type)) throw new InvalidOperationException($"Class '{tag}' is not registered.");
		return type;
	}

	public bool IsExact(Class type)
	{
		return !type.Tag.TryReadInner(out Tag? _) && !IsExtended(type);
	}

	// Not simplified: speed assumes a type has no children until the program declares one (owner, 2026-12-17: a compromise chosen over boxing every type). If this ever misbehaves, every type goes back to open and boxed; no type is ever refused as a base.
	public bool IsExtended(Class type)
	{
		foreach (Variable variable in Scope.ScanVariables())
		{
			if (variable.Value.Content is Class other && other != type && other.Inherits(type)) return true;
			if (variable.Value.Content is Template template && template.Base?.Symbol == type.Tag.Symbol) return true;
		}
		return false;
	}

	public Type Represent(Class type)
	{
		if (IsExtended(type)) return typeof(Value);
		return type.Representation;
	}

	public bool IsVisible(string name)
	{
		return TryReadLocal(name, out Local? _) || Scope.TryReadVariable(name, out Variable? _);
	}

	public virtual bool IsDeclared(string name)
	{
		return Locals.ContainsKey(name);
	}

	public Local Allocate(Class type)
	{
		ParameterExpression slot = Expression.Variable(Represent(type));
		Slots.Add(slot);
		return new Local(slot, type);
	}

	public Local Declare(string name, Class type, bool mutable)
	{
		ParameterExpression slot = Expression.Variable(Represent(type), name);
		Slots.Add(slot);
		Local local = new ReadOnlyLocal(slot, type, name);
		if (mutable) local = new Local(slot, type);
		Locals.Add(name, local);
		return local;
	}

	public void Declare(string name, Value value)
	{
		Locals.Add(name, new ReadOnlyLocal(Expression.Constant(value, typeof(Value)), ReadClass(value.Tag), name));
	}

	public Typed Read(string name, Range<Position> range)
	{
		if (TryReadLocal(name, out Local? local)) return local.Read(this);
		if (!Scope.TryReadVariable(name, out Variable? variable)) return Throw(new SymbolNotFoundIssue(name, "Variable", range));
		if (!variable.Mutable) return Wrap(Expression.Constant(variable.Value, typeof(Value)), variable.Value.Tag);
		return Wrap(Expression.Property(Expression.Constant(variable), nameof(Variable.Value)), variable.Tag);
	}

	public Typed Write(string name, Typed value, Range<Position> range)
	{
		if (TryReadLocal(name, out Local? local)) return local.Write(value, range);
		if (!Scope.TryReadVariable(name, out Variable? variable)) return value.Fail(new SymbolNotFoundIssue(name, "Variable", range));
		Expression assignment = Expression.Call(Expression.Constant(variable), new Action<Value, Scope, Range<Position>>(variable.Assign).Method, value.Box(), Expression.Constant(value.Frame.Scope), Expression.Constant(range));
		return value.Frame.Statement(assignment);
	}

	public Typed Construct(Class type, Typed[] arguments, InvocationNode node)
	{
		string name = $"{node.Target}";
		Range<Position> position = node.Target.RangePosition;
		Range<Position> range = node.RangePosition;
		if (!TryReadBody(out Body? body) || !body.Type.Inherits(type)) return Throw(new InaccessibleSymbolIssue(name, position));
		Operator @operator = type.Constructor;
		if (arguments.Any(argument => !IsExact(argument.Type)))
		{
			Typed callee = new(Expression.Constant(Value.Function(@operator), typeof(Value)), ReadClass(Tag.Function), this);
			return callee.Dispatch(new OperatorBinder(new Site(name, range, position), Scope), arguments);
		}
		Tag[] tags = [.. arguments.Select(argument => argument.Type.Tag)];
		if (!@operator.TryRead(new Signature(@operator.Name, tags, Scope), out Operation? operation)) return Throw(new NoMatchingOverloadIssue(name, [.. tags.Select(tag => tag.Describe(Scope))], position));
		return Call(operation, arguments, range);
	}

	public Typed Call(Operation operation, Typed[] arguments, Range<Position> range)
	{
		if (!(operation is NativeOperation native))
		{
			Expression values1 = Expression.NewArrayInit(typeof(Value), arguments.Select(argument => argument.Box()));
			Expression call1 = Expression.Call(Expression.Constant(operation), new OperationContent(operation.Invoke).Method, values1, Expression.Constant(Scope), Expression.Constant(range));
			return Wrap(call1, operation.Result);
		}
		IEnumerable<Expression> values2 = native.Body.Parameters.Zip(arguments, (parameter, argument) => argument.Represent(parameter.Type));
		if (native.Body.Parameters.Count > arguments.Length) values2 = values2.Append(Expression.Constant(range));
		Expression call2 = Expression.Invoke(native.Body, values2);
		if (call2.Type.IsValueType) return Wrap(call2, operation.Result);
		// A built-in asked for one oversized block (a huge repeat, pad or filled array); nothing else was allocated, so running on is safe.
		Expression memory = Expression.Throw(Expression.Constant(new MemoryIssue(range)), call2.Type);
		return Wrap(Expression.TryCatch(call2, Expression.Catch(typeof(OutOfMemoryException), memory)), operation.Result);
	}

	public virtual Typed Define(string name, Class type, Typed value)
	{
		Local variable = Declare(name, type, true);
		return variable.Initialize(value);
	}

	public Typed Sequence(IEnumerable<Typed> before, Typed last)
	{
		return last with { Content = Expression.Block([.. before.Select(item => item.Content), last.Content]) };
	}

	public Typed Constant(Tag tag, object value)
	{
		Class type = ReadClass(tag);
		if (Represent(type) == value.GetType()) return new Typed(Expression.Constant(value), type, this);
		if (value is Class content) return new Typed(Expression.Constant(Value.Type(content), typeof(Value)), type, this);
		return new Typed(Expression.Constant(Value.From(tag, value)), type, this);
	}

	public Typed Concatenate(IEnumerable<Typed> parts)
	{
		Expression texts = Expression.NewArrayInit(typeof(string), parts.Select(part => part.Represent(typeof(string))));
		return new Typed(Expression.Call(new Func<string[], string>(string.Concat).Method, texts), ReadClass(Tag.String), this);
	}

	public Typed Array(IEnumerable<Typed> elements)
	{
		Expression values = Expression.NewArrayInit(typeof(Value), elements.Select(element => element.Box()));
		return new Typed(Expression.Call(new Func<Value[], Value>(Value.Array).Method, values), Any, this);
	}

	public Typed Wrap(Expression value, Tag tag)
	{
		Class type = ReadClass(tag);
		return new Typed(new Typed(value, Any, this).Represent(Represent(type)), type, this);
	}

	public Typed Statement(Expression content)
	{
		return new Typed(content, ReadClass(Tag.Null), this);
	}

	public Typed Empty()
	{
		return Statement(Expression.Empty());
	}

	public Typed Block(IEnumerable<Typed> statements)
	{
		return Statement(Expression.Block([.. statements.Select(statement => statement.Content), Expression.Empty()]));
	}

	public Typed Throw(Issue issue)
	{
		return new Failure(issue, Empty());
	}

	public Typed Return(Typed value)
	{
		if (!TryReadBody(out Body? body)) throw new InvalidOperationException("Return outside an operation.");
		return body.Leave(value);
	}

	private bool TryReadLocal(string name, [NotNullWhen(true)] out Local? local)
	{
		if (Locals.TryGetValue(name, out local)) return true;
		return Parent != null && Parent.TryReadLocal(name, out local);
	}
}
