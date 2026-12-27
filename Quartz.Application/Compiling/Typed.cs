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

internal record Typed(Expression Content, Class Type, Emitter Emitter)
{
	private static Expression<Func<Value, bool>> Truth { get; } = value => value.Tag.Name == Types.Boolean && value.Unbox<bool>();

	private bool IsExact => Emitter.IsExact(Type);

	public bool TryReadClass([NotNullWhen(true)] out Class? type)
	{
		type = null;
		if (!(Content is ConstantExpression constant) || !(constant.Value is Value<Class> value)) return false;
		type = value.Content;
		return true;
	}

	public virtual Class ReadClass()
	{
		if (TryReadClass(out Class? type)) return type;
		throw new InvalidOperationException($"Type expected, got {Type.Name}.");
	}

	public Expression Box()
	{
		if (Content.Type == typeof(double)) return Expression.Call(new Func<double, Value>(Value.Number).Method, Content);
		if (Content.Type == typeof(bool)) return Expression.Call(new Func<bool, Value>(Value.Boolean).Method, Content);
		if (Content.Type == typeof(char)) return Expression.Call(new Func<char, Value>(Value.Character).Method, Content);
		if (Content.Type == typeof(string)) return Expression.Call(new Func<string, Value>(Value.String).Method, Content);
		return Content;
	}

	public Expression Represent(System.Type representation)
	{
		if (Content.Type == representation) return Content;
		if (representation == typeof(Value)) return Box();
		return Expression.Call(Box(), new Func<object>(Value.Null.Unbox<object>).Method.GetGenericMethodDefinition().MakeGenericMethod(representation));
	}

	public Expression IsTrue()
	{
		if (Content.Type == typeof(bool)) return Content;
		return Expression.Invoke(Truth, Box());
	}

	public Typed Unwrap()
	{
		if (IsExact) return this;
		return new Typed(Expression.Call(Box(), new Func<Value>(Value.Null.Unwrap).Method), Emitter.Any, Emitter);
	}

	public Typed Hold(Func<Typed, Typed> use)
	{
		ParameterExpression slot = Expression.Variable(Emitter.Represent(Type));
		Typed last = use.Invoke(new Typed(slot, Type, Emitter));
		return last with { Content = Expression.Block([slot], Expression.Assign(slot, Represent(slot.Type)), last.Content) };
	}

	public Typed Unless(Expression decided, Typed otherwise)
	{
		if (Type == otherwise.Type && IsExact) return new Typed(Expression.Condition(decided, Content, otherwise.Content), Type, Emitter);
		return new Typed(Expression.Condition(decided, Box(), otherwise.Box()), Emitter.Any, Emitter);
	}

	public Typed Fail(Issue issue)
	{
		return new Failure(issue, this);
	}

	public Typed Raise(Typed message, Range<Position> range)
	{
		Expression type = Expression.Constant(Type.Name);
		if (!IsExact) type = Expression.Property(Expression.Property(Box(), nameof(Value.Tag)), nameof(Tag.Name));
		return Emitter.Statement(Expression.Call(new Action<string, string, Range<Position>>(ThrownIssue.Raise).Method, type, message.Represent(typeof(string)), Expression.Constant(range)));
	}

	public Typed Expect(Tag tag, Range<Position> range)
	{
		Class target = Emitter.ReadClass(tag);
		if (IsExact && !tag.Accepts(Type.Tag, Emitter.Scope)) return new Typed(Fail(new TypeMismatchIssue(tag.Describe(Emitter.Scope), Type.Tag.Describe(Emitter.Scope), range)).Represent(Emitter.Represent(target)), target, Emitter);
		if (IsExact) return new Typed(Represent(Emitter.Represent(target)), target, Emitter);
		Expression checking = Expression.Call(Box(), new Func<Tag, Module, Range<Position>, Value>(Value.Null.Expect).Method, Expression.Constant(tag), Expression.Constant(Emitter.Scope), Expression.Constant(range));
		return Emitter.Wrap(checking, tag);
	}

	public Typed Text(Range<Position> range)
	{
		if (Type.Name == Types.String) return this;
		return Call(new Site("to_string", range), []);
	}

	public Typed Call(Site site, Typed[] arguments)
	{
		if (!IsExact || arguments.Any(argument => !argument.IsExact)) return Dispatch(new OperationBinder(site, Emitter.Scope), arguments);
		Tag[] tags = [Type.Tag, .. arguments.Select(argument => argument.Type.Tag)];
		string owner = Type.Name;
		if (TryReadClass(out Class? type)) owner = type.Name;
		if (!Type.Prototype.TryRead(new Tag(site.Name, tags), out Operation? operation)) return Emitter.Block([this, .. arguments]).Fail(site.Refuse(owner, [.. tags.Skip(1)], Emitter.Scope));
		return Emitter.Call(operation, [this, .. arguments], site.Range);
	}

	public Typed CallStatic(Site site, Typed[] arguments)
	{
		if (!TryReadClass(out Class? owner)) return Call(site, arguments);
		if (arguments.Any(argument => !argument.IsExact)) return Dispatch(new OperationBinder(site, Emitter.Scope), arguments);
		Tag[] tags = [.. arguments.Select(argument => argument.Type.Tag)];
		if (!owner.TryRead(new Tag(site.Name, tags), out Operation? operation)) return Call(site, arguments);
		return Emitter.Call(operation, arguments, site.Range);
	}

	public Typed ReadMember(IdentifierNode member, Class context)
	{
		Expression variable = Expression.Call(Box(), new Func<IdentifierNode, Class, Variable>(Value.Null.ReadData).Method, Expression.Constant(member), Expression.Constant(context));
		return new Typed(Expression.Property(variable, nameof(Variable.Value)), Emitter.Any, Emitter);
	}

	public Typed WriteMember(IdentifierNode member, Class context, Typed value, Range<Position> range)
	{
		Expression variable = Expression.Call(Box(), new Func<IdentifierNode, Class, Variable>(Value.Null.ReadData).Method, Expression.Constant(member), Expression.Constant(context));
		// Not uniform: no Variable instance exists while compiling, and C# has no open-instance method group (17 of 18 sites use a delegate's .Method).
		Expression assignment = Expression.Call(variable, nameof(Variable.Assign), [], value.Box(), Expression.Constant(Emitter.Scope), Expression.Constant(range));
		return Emitter.Statement(assignment);
	}

	public Typed Order(string strict, Typed right, Range<Position> range)
	{
		return Hold(first => right.Hold(second => first.Call(new Site(Notation.Operator(strict), range), [second]).Hold((order) =>
		{
			Typed equality = first.Call(new Site(Notation.Operator(Operators.Equal), range), [second]);
			return order.Unless(order.IsTrue(), order.Call(new Site(Notation.Operator(Keywords.Or), range), [equality]));
		})));
	}

	public Typed Decide(LogicalOperatorNode node, Typed right)
	{
		return Hold((left) =>
		{
			Expression decided = Expression.Call(Expression.Constant(node), new Func<Value, bool>(node.IsDecidedBy).Method, left.Box());
			return left.Unless(decided, left.Call(new Site(Notation.Operator(node.Operator.Name), node.Range, node.Operator.Range), [right]));
		});
	}

	public Typed Branch(Typed then, Typed otherwise)
	{
		return Emitter.Statement(Expression.IfThenElse(IsTrue(), then.Content, otherwise.Content));
	}

	public Typed Spread(Range<Position> range)
	{
		Site site = new(Notation.Operator(Operators.Spread), range);
		if (!IsExact) return Dispatch(new SpreadBinder(site, Emitter.Scope), []);
		if (!Type.Prototype.TryRead(new Tag(site.Name, [Type.Tag]), out Operation? operation)) return this;
		return Emitter.Call(operation, [this], site.Range);
	}

	public Typed Dispatch(OperationBinder binder, Typed[] arguments)
	{
		Expression call = Expression.Dynamic(binder, typeof(Value), [Box(), .. arguments.Select(argument => argument.Box())]);
		return new Typed(call, Emitter.Any, Emitter);
	}
}
