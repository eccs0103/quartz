using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Flow;
using Quartz.Domain.Exceptions.Parsing;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

internal class Compiler(Runtime runtime) : IEvaluator<Frame, Typed>
{
	public Typed Evaluate(Frame frame, ValueNode node)
	{
		object value = node.Value ?? Value.Empty;
		return frame.Constant(node.Tag, value);
	}

	public Typed Evaluate(Frame frame, StringNode node)
	{
		return frame.Concatenate(node.Parts.Select(part => part.Accept(this, frame).Unwrap().Text(part.RangePosition)));
	}

	public Typed Evaluate(Frame frame, IdentifierNode node)
	{
		return frame.Read(node.Name, node.RangePosition);
	}

	public Typed Evaluate(Frame frame, TemplateNode node)
	{
		IdentifierNode nodeTarget = node.Target;
		if (!frame.Scope.TryReadTemplate(nodeTarget.Name, out Template? template)) return frame.Throw(new SymbolNotFoundIssue(nodeTarget.Name, Types.Template, nodeTarget.RangePosition));
		if (frame.Scope.TryReadVariable(node.Name, out Variable? variable))
		{
			if (variable.Value is Value<Class> type) return frame.Constant(Types.Type, type.Content);
			return frame.Throw(new InvalidSymbolUsageIssue(node.Name, "Class", node.RangePosition));
		}
		Class[] generics = new Class[node.Generics.Length];
		for (int index = 0; index < generics.Length; index++)
		{
			Typed generic = node.Generics[index].Accept(this, frame);
			if (!generic.TryReadClass(out Class? argument)) return generic;
			generics[index] = argument;
		}
		Class type2 = template.Assemble(node.Name, generics, node.RangePosition);
		if (!frame.Scope.TryRegisterClass(node.Name, type2)) return frame.Throw(new SymbolAlreadyDeclaredIssue(node.Name, node.RangePosition));
		return frame.Constant(Types.Type, type2);
	}

	public Typed Evaluate(Frame frame, TypeNode node)
	{
		IdentifierNode nodeTarget = node.Target;
		if (!(nodeTarget is TemplateNode) && !frame.IsVisible(nodeTarget.Name)) return frame.Throw(new SymbolNotFoundIssue(nodeTarget.Name, Types.Type, nodeTarget.RangePosition));
		Typed type = nodeTarget.Accept(this, frame);
		if (!type.TryReadClass(out Class? _)) return type.Fail(new TypeMismatchIssue(Types.Type, type.Type.Name, nodeTarget.RangePosition));
		return type;
	}

	public Typed Evaluate(Frame frame, DeclarationNode node)
	{
		Typed type = node.Type.Accept(this, frame);
		if (!type.TryReadClass(out Class? tag)) return type;
		IdentifierNode nodeIdentifier = node.Identifier;
		if (node.Value == null && !TypeHelper.IsOptional(tag.Name)) return frame.Throw(new VariableNotInitializedIssue(nodeIdentifier.Name, nodeIdentifier.RangePosition));
		Typed value = frame.Constant(Types.Null, Value.Empty);
		if (node.Value != null) value = node.Value.Accept(this, frame);
		Typed accepted = value.Expect(tag.Name, node.Value?.RangePosition ?? nodeIdentifier.RangePosition);
		if (frame.IsDeclared(nodeIdentifier.Name)) return accepted.Fail(new SymbolAlreadyDeclaredIssue(nodeIdentifier.Name, nodeIdentifier.RangePosition));
		return frame.Define(nodeIdentifier.Name, tag, accepted);
	}

	public Typed Evaluate(Frame frame, AssignmentNode node)
	{
		Typed value = node.Value.Accept(this, frame);
		Node nodeTarget = node.Target;
		if (nodeTarget is IdentifierNode nodeIdentifier) return frame.Write(nodeIdentifier.Name, value, nodeIdentifier.RangePosition);
		if (nodeTarget is IndexNode nodeIndex)
		{
			Local held = frame.Allocate(value.Type);
			Typed target = nodeIndex.Target.Accept(this, frame);
			Typed index = nodeIndex.Index.Accept(this, frame);
			return frame.Sequence([held.Initialize(value)], target.Call(new Site(Operators.Indexer, node.RangePosition), [index, held.Read(frame)]));
		}
		return value.Fail(new AssignmentTargetIssue(nodeTarget.RangePosition));
	}

	public Typed Evaluate(Frame frame, ArrayNode node)
	{
		return frame.Array(node.Elements.Select(element => element.Accept(this, frame)));
	}

	public Typed Evaluate(Frame frame, IndexNode node)
	{
		Typed target = node.Target.Accept(this, frame);
		Typed index = node.Index.Accept(this, frame);
		return target.Call(new Site(Operators.Indexer, node.RangePosition), [index]);
	}

	public Typed Evaluate(Frame frame, InvocationNode node)
	{
		Typed[] values = [.. node.Arguments.Select(argument => argument.Accept(this, frame).Unwrap())];
		Local[] held = [.. values.Select(value => frame.Allocate(value.Type))];
		IEnumerable<Typed> initializations = held.Zip(values, (local, value) => local.Initialize(value));
		Typed[] arguments = [.. held.Select(local => local.Read(frame))];
		if (node.Target is FieldNode nodeField)
		{
			Typed target = nodeField.Target.Accept(this, frame).Unwrap();
			return frame.Sequence(initializations, target.CallStatic(new Site(nodeField.Member.Name, node.RangePosition), arguments));
		}
		if (node.Target is IdentifierNode nodeIdentifier) return frame.Sequence(initializations, frame.CallOperator(nodeIdentifier, arguments, node.RangePosition));
		return frame.Sequence(initializations, frame.Throw(new NotCallableIssue($"{node.Target}", node.Target.RangePosition)));
	}

	public Typed Evaluate(Frame frame, FieldNode node)
	{
		Typed target = node.Target.Accept(this, frame).Unwrap();
		return target.Member(node.Member, node.Target.RangePosition);
	}

	public Typed Evaluate(Frame frame, UnaryOperatorNode node)
	{
		Typed target = node.Target.Accept(this, frame).Unwrap();
		return target.Call(new Site($"[{node.Operator.Name}]", node.RangePosition, node.Operator.RangePosition), []);
	}

	public Typed Evaluate(Frame frame, BinaryOperatorNode node)
	{
		IdentifierNode nodeOperator = node.Operator;
		Typed left = node.Left.Accept(this, frame).Unwrap();
		Typed right = node.Right.Accept(this, frame).Unwrap();
		if (nodeOperator.Name == Operators.NotEqual)
		{
			Typed equality = left.Call(new Site($"[{Operators.Equal}]", node.RangePosition), [right]);
			return equality.Call(new Site($"[{Operators.Not}]", node.RangePosition), []);
		}
		string? strict = null;
		if (nodeOperator.Name == Operators.LessOrEqual) strict = Operators.Less;
		if (nodeOperator.Name == Operators.GreaterOrEqual) strict = Operators.Greater;
		if (strict != null) return left.Order(strict, right, node.RangePosition);
		return left.Call(new Site($"[{nodeOperator.Name}]", node.RangePosition, nodeOperator.RangePosition), [right]);
	}

	public Typed Evaluate(Frame frame, LogicalOperatorNode node)
	{
		Typed left = node.Left.Accept(this, frame).Unwrap();
		Typed right = node.Right.Accept(this, frame).Unwrap();
		return left.Decide(node, right);
	}

	public Typed Evaluate(Frame frame, BlockNode node)
	{
		Frame block = frame.GetSubframe();
		return block.Block(node.Statements.Select(statement => statement.Accept(this, block)));
	}

	public Typed Evaluate(Frame frame, IfStatementNode node)
	{
		Typed condition = node.Condition.Accept(this, frame).Expect(Types.Boolean, node.Condition.RangePosition);
		Typed then = node.Then.Accept(this, frame);
		Typed otherwise = frame.Empty();
		if (node.Else != null) otherwise = node.Else.Accept(this, frame);
		return condition.Branch(then, otherwise);
	}

	public Typed Evaluate(Frame frame, WhileStatementNode node)
	{
		Loop loop = frame.GetLoop();
		Typed condition = node.Condition.Accept(this, loop).Expect(Types.Boolean, node.Condition.RangePosition);
		Typed body = node.Body.Accept(this, loop.GetSubframe());
		return loop.Repeat(condition, body);
	}

	public Typed Evaluate(Frame frame, ForStatementNode node)
	{
		Typed type = node.Type.Accept(this, frame);
		if (!type.TryReadClass(out Class? tag)) return type;
		Typed generator = node.Collection.Accept(this, frame).Spread(node.RangePosition);
		Local held = frame.Allocate(generator.Type);
		Loop loop = frame.GetLoop();
		Typed next = held.Read(loop).Call(new Site("next", node.RangePosition), []).Expect(Types.Boolean, node.RangePosition);
		Typed current = held.Read(loop).Call(new Site("current", node.RangePosition), []).Expect(tag.Name, node.Collection.RangePosition);
		Frame iteration = loop.GetSubframe();
		Local variable = iteration.Declare(node.Identifier.Name, tag, false);
		Typed body = node.Body.Accept(this, iteration);
		return frame.Block([held.Initialize(generator), loop.Repeat(next, iteration.Block([variable.Initialize(current), body]))]);
	}

	public Typed Evaluate(Frame frame, BreakStatementNode node)
	{
		if (!frame.TryReadLoop(out Loop? loop)) return frame.Throw(new BreakSignal(node.RangePosition));
		return loop.Leave();
	}

	public Typed Evaluate(Frame frame, ContinueStatementNode node)
	{
		if (!frame.TryReadLoop(out Loop? loop)) return frame.Throw(new ContinueSignal(node.RangePosition));
		return loop.Skip();
	}

	public Typed Evaluate(Frame frame, FunctionNode node)
	{
		IdentifierNode nodeIdentifier = node.Identifier;
		HashSet<string> names = [];
		foreach (ParameterNode parameter in node.Parameters)
		{
			if (!names.Add(parameter.Identifier.Name)) throw new SymbolAlreadyDeclaredIssue(parameter.Identifier.Name, parameter.Identifier.RangePosition);
		}
		Parameter[] parameters = [.. node.Parameters.Select(parameter => new Parameter(parameter.Identifier.Name, parameter.Type.Accept(this, frame).ReadClass().Name))];
		Class result = node.Result.Accept(this, frame).ReadClass();
		Lazy<OperationContent> content = new(() => new Body(frame.Scope).Compile(parameters, body => node.Body.Accept(this, body)));
		ScriptOperation operation = new(parameters, result.Name, content);
		if (!frame.Scope.TryRegisterOverload(nodeIdentifier.Name, operation)) throw new SymbolAlreadyDeclaredIssue($"{nodeIdentifier.Name}{operation.Name}", nodeIdentifier.RangePosition);
		return frame.Empty();
	}

	public Typed Evaluate(Frame frame, ParameterNode node)
	{
		return frame.Empty();
	}

	public Typed Evaluate(Frame frame, ReturnNode node)
	{
		Typed value = frame.Constant(Types.Null, Value.Empty);
		if (node.Value != null) value = node.Value.Accept(this, frame);
		return frame.Return(value);
	}

	public Typed Evaluate(Frame frame, ImportNode node)
	{
		ValueNode source = node.Source;
		if (!(source.Value is string name)) throw new SymbolNotFoundIssue($"{source}", "Module", source.RangePosition);
		if (!runtime.TryReadModule(name, out Module? module)) throw new SymbolNotFoundIssue(name, "Module", source.RangePosition);
		foreach (IdentifierNode member in node.Members)
		{
			if (!module.TryReadClass(member.Name, out Class? type, false)) throw new SymbolNotFoundIssue(member.Name, Types.Type, member.RangePosition);
			if (frame.Scope.TryReadClass(member.Name, out Class? known, false) && known == type) continue;
			if (!frame.Scope.TryRegisterClass(member.Name, type)) throw new SymbolAlreadyDeclaredIssue(member.Name, member.RangePosition);
		}
		return frame.Empty();
	}
}
