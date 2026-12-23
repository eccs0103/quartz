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

internal record Typed(Expression Content, Class Type, Frame Frame)
{
	private static Expression<Func<Value, bool>> Truth { get; } = value => value.Tag.Name == Types.Boolean && value.Unbox<bool>();

	private bool IsExact => Frame.IsExact(Type);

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
		return new Typed(Expression.Call(Box(), new Func<Value>(Value.Null.Unwrap).Method), Frame.Any, Frame);
	}

	public Typed Unless(Expression decided, Typed otherwise)
	{
		if (Type == otherwise.Type && IsExact) return new Typed(Expression.Condition(decided, Content, otherwise.Content), Type, Frame);
		return new Typed(Expression.Condition(decided, Box(), otherwise.Box()), Frame.Any, Frame);
	}

	public Typed Fail(Issue issue)
	{
		return new Failure(issue, this);
	}

	public Typed Raise(Typed message, Range<Position> range)
	{
		Expression type = Expression.Constant(Type.Name);
		if (!IsExact) type = Expression.Property(Expression.Property(Box(), nameof(Value.Tag)), nameof(Tag.Name));
		return Frame.Statement(Expression.Call(new Action<string, string, Range<Position>>(ThrownIssue.Raise).Method, type, message.Represent(typeof(string)), Expression.Constant(range)));
	}

	public Typed Expect(Tag tag, Range<Position> range)
	{
		Class target = Frame.ReadClass(tag);
		if (IsExact && !tag.Accepts(Type.Tag, Frame.Scope)) return new Typed(Fail(new TypeMismatchIssue(tag.Describe(Frame.Scope), Type.Tag.Describe(Frame.Scope), range)).Represent(target.RepresentationIn(Frame.Scope)), target, Frame);
		if (IsExact) return new Typed(Represent(target.RepresentationIn(Frame.Scope)), target, Frame);
		Expression checking = Expression.Call(Box(), new Func<Tag, Scope, Range<Position>, Value>(Value.Null.Expect).Method, Expression.Constant(tag), Expression.Constant(Frame.Scope), Expression.Constant(range));
		return Frame.Wrap(checking, tag);
	}

	public Typed Text(Range<Position> range)
	{
		if (Type.Name == Types.String) return this;
		return Call(new Site("to_string", range), []);
	}

	public Typed Call(Site site, Typed[] arguments)
	{
		if (!IsExact || arguments.Any(argument => !argument.IsExact)) return Dispatch(new OperationBinder(site, Frame.Scope), arguments);
		Tag[] tags = [Type.Tag, .. arguments.Select(argument => argument.Type.Tag)];
		string owner = Type.Name;
		if (TryReadClass(out Class? type)) owner = type.Name;
		if (!Type.Prototype.TryRead(new Signature(site.Name, tags, Frame.Scope), out Operation? operation)) return Frame.Block([this, .. arguments]).Fail(site.Refuse(owner, [.. tags.Skip(1)], Frame.Scope));
		return Frame.Call(operation, [this, .. arguments], site.Range);
	}

	public Typed CallStatic(Site site, Typed[] arguments)
	{
		if (!TryReadClass(out Class? owner)) return Call(site, arguments);
		if (arguments.Any(argument => !argument.IsExact)) return Dispatch(new OperationBinder(site, Frame.Scope), arguments);
		Tag[] tags = [.. arguments.Select(argument => argument.Type.Tag)];
		if (!owner.TryRead(new Signature(site.Name, tags, Frame.Scope), out Operation? operation)) return Call(site, arguments);
		return Frame.Call(operation, arguments, site.Range);
	}

	public Typed Member(IdentifierNode member, Range<Position> range)
	{
		if (!Frame.TryReadBody(out Body? body)) throw new InvalidOperationException("Member outside an operation.");
		Expression variable = Expression.Call(Expression.Constant(body.Type), new Func<Value, IdentifierNode, Range<Position>, Variable>(body.Type.ReadData).Method, Box(), Expression.Constant(member), Expression.Constant(range));
		return new Typed(Expression.Property(variable, nameof(Variable.Value)), Frame.Any, Frame);
	}

	public Typed WriteMember(IdentifierNode member, Typed value, Range<Position> range)
	{
		if (!Frame.TryReadBody(out Body? body)) throw new InvalidOperationException("Member outside an operation.");
		Expression variable = Expression.Call(Expression.Constant(body.Type), new Func<Value, IdentifierNode, Range<Position>, Variable>(body.Type.ReadData).Method, Box(), Expression.Constant(member), Expression.Constant(range));
		// Not uniform: no Variable instance exists while compiling, and C# has no open-instance method group (17 of 18 sites use a delegate's .Method).
		Expression assignment = Expression.Call(variable, nameof(Variable.Assign), [], value.Box(), Expression.Constant(Frame.Scope), Expression.Constant(range));
		return Frame.Statement(assignment);
	}

	public Typed Order(string strict, Typed right, Range<Position> range)
	{
		Local held1 = Frame.Allocate(Type);
		Local held2 = Frame.Allocate(right.Type);
		Typed left = held1.Read(Frame);
		Typed other = held2.Read(Frame);
		Typed order = left.Call(new Site(Notation.Operator(strict), range), [other]);
		Local held3 = Frame.Allocate(order.Type);
		Typed result = held3.Read(Frame);
		Typed equality = left.Call(new Site(Notation.Operator(Operators.Equal), range), [other]);
		Typed decision = result.Unless(result.IsTrue(), result.Call(new Site(Notation.Operator(Keywords.Or), range), [equality]));
		Expression content = Expression.Block(held1.Initialize(this).Content, held2.Initialize(right).Content, held3.Initialize(order).Content, decision.Content);
		return decision with { Content = content };
	}

	public Typed Decide(LogicalOperatorNode node, Typed right)
	{
		Local held = Frame.Allocate(Type);
		Typed left = held.Read(Frame);
		Expression decided = Expression.Call(Expression.Constant(node), new Func<Value, bool>(node.IsDecidedBy).Method, left.Box());
		Typed combined = left.Call(new Site(Notation.Operator(node.Operator.Name), node.RangePosition, node.Operator.RangePosition), [right]);
		Typed decision = left.Unless(decided, combined);
		return decision with { Content = Expression.Block(held.Initialize(this).Content, decision.Content) };
	}

	public Typed Branch(Typed then, Typed otherwise)
	{
		return Frame.Statement(Expression.IfThenElse(IsTrue(), then.Content, otherwise.Content));
	}

	public Typed Spread(Range<Position> range)
	{
		Site site = new(Notation.Operator(Operators.Spread), range);
		if (!IsExact) return Dispatch(new SpreadBinder(site, Frame.Scope), []);
		if (!Type.Prototype.TryRead(new Signature(site.Name, [Type.Tag], Frame.Scope), out Operation? operation)) return this;
		return Frame.Call(operation, [this], site.Range);
	}

	public Typed Dispatch(OperationBinder binder, Typed[] arguments)
	{
		Expression call = Expression.Dynamic(binder, typeof(Value), [Box(), .. arguments.Select(argument => argument.Box())]);
		return new Typed(call, Frame.Any, Frame);
	}
}
