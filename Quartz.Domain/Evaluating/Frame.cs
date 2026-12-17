using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using Quartz.Domain.Exceptions;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Evaluating;

public class Frame(Scope scope, Frame? parent)
{
	private Dictionary<string, Local> Locals { get; } = [];
	protected List<ParameterExpression> Slots { get; } = parent?.Slots ?? [];
	private Frame? Parent { get; } = parent;
	public Scope Scope { get; } = scope;
	public Class Any => ReadClass(Types.Any);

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

	public Class ReadClass(string tag)
	{
		if (Scope.TryReadClass(tag, out Class? type)) return type;
		if (!Mangler.IsNullable(tag, out string? inner) || !Scope.TryReadTemplate(Types.Nullable, out Template? template)) throw new InvalidOperationException($"Class '{tag}' is not registered.");
		Class nullable = template.Assemble(tag, [ReadClass(inner)], ~Position.Zero);
		Scope.TryRegisterClass(tag, nullable);
		return nullable;
	}

	public bool IsExact(Class type)
	{
		return !Mangler.IsNullable(type.Name, out string? _) && !type.IsExtendedIn(Scope);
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
		ParameterExpression slot = Expression.Variable(type.RepresentationIn(Scope));
		Slots.Add(slot);
		return new Local(slot, type);
	}

	public Local Declare(string name, Class type, bool mutable)
	{
		ParameterExpression slot = Expression.Variable(type.RepresentationIn(Scope), name);
		Slots.Add(slot);
		Local local = new ReadOnlyLocal(slot, type, name);
		if (mutable) local = new Local(slot, type);
		Locals.Add(name, local);
		return local;
	}

	public Typed Read(string name, Range<Position> range)
	{
		if (TryReadLocal(name, out Local? local)) return local.Read(this);
		if (!Scope.TryReadVariable(name, out Variable? variable)) return Throw(new SymbolNotFoundIssue(name, "Variable", range));
		return variable.Read(this);
	}

	public Typed Write(string name, Typed value, Range<Position> range)
	{
		if (TryReadLocal(name, out Local? local)) return local.Write(value, range);
		if (!Scope.TryReadVariable(name, out Variable? variable)) return value.Fail(new SymbolNotFoundIssue(name, "Variable", range));
		return variable.Write(value, range);
	}

	public Typed Construct(IdentifierNode identifier, Typed[] arguments, Range<Position> range)
	{
		if (!Scope.TryReadClass(identifier.Name, out Class? type)) return Throw(new SymbolNotFoundIssue(identifier.Name, Types.Type, identifier.RangePosition));
		if (!TryReadBody(out Body? body) || !body.Owner.Inherits(type)) return Throw(new InaccessibleSymbolIssue(identifier.Name, identifier.RangePosition));
		Operator @operator = type.Constructor;
		if (arguments.Any(argument => !IsExact(argument.Type)))
		{
			Typed callee = new(Expression.Constant(Value.Function(@operator), typeof(Value)), ReadClass(Types.Function), this);
			return callee.Dispatch(new OperatorBinder(new Site(identifier.Name, range, identifier.RangePosition), Scope), arguments);
		}
		string[] tags = [.. arguments.Select(argument => argument.Type.Name)];
		if (!@operator.TryReadOperation(tags, out Operation? operation)) return Throw(new NoMatchingOverloadIssue(identifier.Name, tags, identifier.RangePosition));
		return operation.Compile(arguments, this, range);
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

	public Typed Constant(string tag, object value)
	{
		Class type = ReadClass(tag);
		if (type.RepresentationIn(Scope) == value.GetType()) return new Typed(Expression.Constant(value), type, this);
		if (value is Class content) return new Typed(Expression.Constant(Value.Type(content), typeof(Value)), type, this);
		return new Typed(Expression.Constant(Value.From(tag, value)), type, this);
	}

	public Typed Concatenate(IEnumerable<Typed> parts)
	{
		Expression texts = Expression.NewArrayInit(typeof(string), parts.Select(part => part.Represent(typeof(string))));
		return new Typed(Expression.Call(new Func<string[], string>(string.Concat).Method, texts), ReadClass(Types.String), this);
	}

	public Typed Array(IEnumerable<Typed> elements)
	{
		Expression values = Expression.NewArrayInit(typeof(Value), elements.Select(element => element.Box()));
		return new Typed(Expression.Call(new Func<Value[], Value>(Value.Array).Method, values), Any, this);
	}

	public Typed Wrap(Expression value, string tag)
	{
		Class type = ReadClass(tag);
		return new Typed(new Typed(value, Any, this).Represent(type.RepresentationIn(Scope)), type, this);
	}

	public Typed Statement(Expression content)
	{
		return new Typed(content, ReadClass(Types.Null), this);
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
