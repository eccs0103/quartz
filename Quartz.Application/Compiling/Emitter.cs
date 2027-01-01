using System.Linq.Expressions;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Compiling;

internal class Emitter(Module scope)
{
	public Module Scope { get; } = scope;
	public Class Any => ReadClass(Tag.Any);

	public Class ReadClass(Tag tag)
	{
		if (!Scope.TryRead(tag, out Class? type)) throw new InvalidOperationException($"Class '{tag}' is not registered.");
		return type;
	}

	public bool IsExact(Class type)
	{
		return !type.Tag.TryReadInner(out Tag? _) && !Scope.IsExtended(type);
	}

	public Type Represent(Class type)
	{
		if (Scope.IsExtended(type)) return typeof(Value);
		return type.Representation;
	}

	public Typed Call(Site site, Typed[] values)
	{
		if (values.All(value => value.IsKnown)) return site.Resolve(values, this);
		return new Typed(Expression.Dynamic(new SiteBinder(site, Scope), typeof(Value), values.Select(value => value.Box())), Any, this);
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
		return new Typed(Expression.Block(content, Expression.Constant(Value.Null, typeof(Value))), ReadClass(Tag.Null), this);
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
}
