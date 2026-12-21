using Quartz.Application.Evaluating;
using Quartz.Domain;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Flow;
using Quartz.Domain.Exceptions.Parsing;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Compiling;

internal class Compiler(Runtime runtime) : IVisitor<Frame, Typed>
{
	public Typed Visit(Frame frame, ValueNode node)
	{
		object value = node.Value ?? Value.Empty;
		return frame.Constant(Tag.Parse(node.Tag), value);
	}

	public Typed Visit(Frame frame, StringNode node)
	{
		return frame.Concatenate(node.Parts.Select(part => part.Accept(this, frame).Unwrap().Text(part.RangePosition)));
	}

	public Typed Visit(Frame frame, IdentifierNode node)
	{
		return frame.Read(node.Name, node.RangePosition);
	}

	public Typed Visit(Frame frame, TemplateNode node)
	{
		IdentifierNode nodeTarget = node.Target;
		if (!frame.Scope.TryReadTemplate(nodeTarget.Name, out Template? template)) return frame.Throw(new SymbolNotFoundIssue(nodeTarget.Name, Types.Template, nodeTarget.RangePosition));
		if (frame.Scope.TryReadVariable(node.Name, out Variable? variable))
		{
			if (variable.Value is Value<Class> type1) return frame.Constant(Tags.Type, type1.Content);
			return frame.Throw(new InvalidSymbolUsageIssue(node.Name, "Class", node.RangePosition));
		}
		Class[] generics = new Class[node.Generics.Length];
		for (int index = 0; index < generics.Length; index++)
		{
			Typed generic = node.Generics[index].Accept(this, frame);
			if (!generic.TryReadClass(out Class? argument)) return generic;
			generics[index] = argument;
		}
		Tag tag = new(nodeTarget.Name, [.. generics.Select(generic => generic.Tag)]);
		if (frame.Scope.TryReadClass(tag, out Class? type2)) return frame.Constant(Tags.Type, type2);
		Class type3 = template.Assemble(tag, generics, frame.Scope, node.RangePosition);
		return frame.Constant(Tags.Type, type3);
	}

	public Typed Visit(Frame frame, TagNode node)
	{
		IdentifierNode nodeTarget = node.Target;
		if (!(nodeTarget is TemplateNode) && !frame.IsVisible(nodeTarget.Name)) return frame.Throw(new SymbolNotFoundIssue(nodeTarget.Name, Types.Type, nodeTarget.RangePosition));
		Typed type = nodeTarget.Accept(this, frame);
		if (!type.TryReadClass(out Class? _)) return type.Fail(new TypeMismatchIssue(Types.Type, type.Type.Name, nodeTarget.RangePosition));
		return type;
	}

	public Typed Visit(Frame frame, DataNode node)
	{
		Typed type = node.Type.Accept(this, frame);
		if (!type.TryReadClass(out Class? tag)) return type;
		IdentifierNode nodeIdentifier = node.Identifier;
		if (node.Value == null && !tag.Tag.IsOptional()) return frame.Throw(new VariableNotInitializedIssue(nodeIdentifier.Name, nodeIdentifier.RangePosition));
		Typed value = frame.Constant(Tags.Null, Value.Empty);
		if (node.Value != null) value = node.Value.Accept(this, frame);
		Typed accepted = value.Expect(tag.Tag, node.Value?.RangePosition ?? nodeIdentifier.RangePosition);
		if (frame.IsDeclared(nodeIdentifier.Name)) return accepted.Fail(new SymbolAlreadyDeclaredIssue(nodeIdentifier.Name, nodeIdentifier.RangePosition));
		return frame.Define(nodeIdentifier.Name, tag, accepted);
	}

	public Typed Visit(Frame frame, AssignmentNode node)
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
		if (nodeTarget is FieldNode nodeField)
		{
			Local held = frame.Allocate(value.Type);
			Typed target = nodeField.Target.Accept(this, frame).Unwrap();
			return frame.Sequence([held.Initialize(value)], target.WriteMember(nodeField.Member, held.Read(frame), node.RangePosition));
		}
		return value.Fail(new AssignmentTargetIssue(nodeTarget.RangePosition));
	}

	public Typed Visit(Frame frame, ArrayNode node)
	{
		return frame.Array(node.Elements.Select(element => element.Accept(this, frame)));
	}

	public Typed Visit(Frame frame, IndexNode node)
	{
		Typed target = node.Target.Accept(this, frame);
		Typed index = node.Index.Accept(this, frame);
		return target.Call(new Site(Operators.Indexer, node.RangePosition), [index]);
	}

	public Typed Visit(Frame frame, InvocationNode node)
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
		if (node.Target is IdentifierNode nodeIdentifier)
		{
			if (!(nodeIdentifier is TemplateNode) && !frame.IsVisible(nodeIdentifier.Name)) return frame.Sequence(initializations, frame.Throw(new SymbolNotFoundIssue(nodeIdentifier.Name, Types.Type, nodeIdentifier.RangePosition)));
			Typed designator = nodeIdentifier.Accept(this, frame);
			if (!designator.TryReadClass(out Class? type)) return frame.Sequence(initializations, designator.Fail(new SymbolNotFoundIssue(nodeIdentifier.Name, Types.Type, nodeIdentifier.RangePosition)));
			return frame.Sequence(initializations, frame.Construct(type, arguments, node));
		}
		return frame.Sequence(initializations, frame.Throw(new NotCallableIssue($"{node.Target}", node.Target.RangePosition)));
	}

	public Typed Visit(Frame frame, FieldNode node)
	{
		Typed target = node.Target.Accept(this, frame).Unwrap();
		return target.Member(node.Member, node.Target.RangePosition);
	}

	public Typed Visit(Frame frame, UnaryOperatorNode node)
	{
		Typed target = node.Target.Accept(this, frame).Unwrap();
		return target.Call(new Site(Notation.Operator(node.Operator.Name), node.RangePosition, node.Operator.RangePosition), []);
	}

	public Typed Visit(Frame frame, BinaryOperatorNode node)
	{
		IdentifierNode nodeOperator = node.Operator;
		Typed left = node.Left.Accept(this, frame).Unwrap();
		Typed right = node.Right.Accept(this, frame).Unwrap();
		if (nodeOperator.Name == Operators.NotEqual)
		{
			Typed equality = left.Call(new Site(Notation.Operator(Operators.Equal), node.RangePosition), [right]);
			return equality.Call(new Site(Notation.Operator(Operators.Not), node.RangePosition), []);
		}
		string? strict = null;
		if (nodeOperator.Name == Operators.LessOrEqual) strict = Operators.Less;
		if (nodeOperator.Name == Operators.GreaterOrEqual) strict = Operators.Greater;
		if (strict != null) return left.Order(strict, right, node.RangePosition);
		return left.Call(new Site(Notation.Operator(nodeOperator.Name), node.RangePosition, nodeOperator.RangePosition), [right]);
	}

	public Typed Visit(Frame frame, LogicalOperatorNode node)
	{
		Typed left = node.Left.Accept(this, frame).Unwrap();
		Typed right = node.Right.Accept(this, frame).Unwrap();
		return left.Decide(node, right);
	}

	public Typed Visit(Frame frame, BlockNode node)
	{
		Frame block = frame.GetSubframe();
		return block.Block(node.Statements.Select(statement => statement.Accept(this, block)));
	}

	public Typed Visit(Frame frame, IfStatementNode node)
	{
		Typed condition = node.Condition.Accept(this, frame).Expect(Tags.Boolean, node.Condition.RangePosition);
		Typed then = node.Then.Accept(this, frame);
		Typed otherwise = frame.Empty();
		if (node.Else != null) otherwise = node.Else.Accept(this, frame);
		return condition.Branch(then, otherwise);
	}

	public Typed Visit(Frame frame, WhileStatementNode node)
	{
		Loop loop = frame.GetLoop();
		Typed condition = node.Condition.Accept(this, loop).Expect(Tags.Boolean, node.Condition.RangePosition);
		Typed body = node.Body.Accept(this, loop.GetSubframe());
		return loop.Repeat(condition, body);
	}

	public Typed Visit(Frame frame, ForStatementNode node)
	{
		Typed type = node.Type.Accept(this, frame);
		if (!type.TryReadClass(out Class? tag)) return type;
		Typed generator = node.Collection.Accept(this, frame).Spread(node.RangePosition);
		Local held = frame.Allocate(generator.Type);
		Loop loop = frame.GetLoop();
		Typed next = held.Read(loop).Call(new Site("next", node.RangePosition), []).Expect(Tags.Boolean, node.RangePosition);
		Typed current = held.Read(loop).Call(new Site("current", node.RangePosition), []).Expect(tag.Tag, node.Collection.RangePosition);
		Frame iteration = loop.GetSubframe();
		Local variable = iteration.Declare(node.Identifier.Name, tag, false);
		Typed body = node.Body.Accept(this, iteration);
		return frame.Block([held.Initialize(generator), loop.Repeat(next, iteration.Block([variable.Initialize(current), body]))]);
	}

	public Typed Visit(Frame frame, BreakStatementNode node)
	{
		if (!frame.TryReadLoop(out Loop? loop)) return frame.Throw(new BreakSignal(node.RangePosition));
		return loop.Leave();
	}

	public Typed Visit(Frame frame, ContinueStatementNode node)
	{
		if (!frame.TryReadLoop(out Loop? loop)) return frame.Throw(new ContinueSignal(node.RangePosition));
		return loop.Skip();
	}

	public Typed Visit(Frame frame, OperationNode node)
	{
		if (!frame.TryReadBody(out Body? context)) throw new InvalidOperationException("Operation outside a type.");
		Class type = context.Owner;
		IdentifierNode nodeIdentifier = node.Identifier;
		HashSet<string> names = [];
		foreach (ParameterNode parameter in node.Parameters)
		{
			if (!names.Add(parameter.Identifier.Name)) throw new SymbolAlreadyDeclaredIssue(parameter.Identifier.Name, parameter.Identifier.RangePosition);
		}
		Parameter[] parameters = [.. node.Parameters.Select(parameter => new Parameter(parameter.Identifier.Name, parameter.Type.Accept(this, frame).ReadClass().Tag))];
		string signature = $"{nodeIdentifier.Name}{Notation.Parameters(parameters.Select(parameter => parameter.Type))}";
		Class result = node.Result.Accept(this, frame).ReadClass();
		Scope scope = frame.Scope;
		bool isStatic = !(frame is Constructor);
		if (isStatic)
		{
			scope = scope.GetSubscope(nodeIdentifier.Name);
			scope.TryRegisterClass(Keywords.This, type);
		}
		else parameters = [new Parameter(Keywords.This, type.Tag), .. parameters];
		Lazy<OperationContent> content = new(() => new Body(scope, type).Compile(parameters, body => node.Body.Accept(this, body)));
		ScriptOperation operation = new(parameters, result.Tag, content, $"{type.Name}.{nodeIdentifier.Name}");
		bool registered = isStatic ? type.TryRegisterStatic(nodeIdentifier.Name, operation) : type.TryRegisterOperation(nodeIdentifier.Name, operation);
		if (!registered) throw new SymbolAlreadyDeclaredIssue(signature, nodeIdentifier.RangePosition);
		return frame.Empty();
	}

	public Typed Visit(Frame frame, ParameterNode node)
	{
		return frame.Empty();
	}

	public Typed Visit(Frame frame, ReturnNode node)
	{
		Typed value = frame.Constant(Tags.Null, Value.Empty);
		if (node.Value != null) value = node.Value.Accept(this, frame);
		return frame.Return(value);
	}

	public Typed Visit(Frame frame, ThrowNode node)
	{
		Typed error = node.Value.Accept(this, frame).Expect(Tags.Error, node.Value.RangePosition);
		Typed message = error.Call(new Site("message", node.Value.RangePosition), []).Expect(Tags.String, node.Value.RangePosition);
		return error.Raise(message, node.RangePosition);
	}

	public Typed Visit(Frame frame, ImportNode node)
	{
		ValueNode source = node.Source;
		if (!(source.Value is string name)) throw new SymbolNotFoundIssue($"{source}", "Module", source.RangePosition);
		if (!runtime.TryReadModule(name, out Module? module)) throw new SymbolNotFoundIssue(name, "Module", source.RangePosition);
		foreach (IdentifierNode member in node.Members)
		{
			if (!module.TryReadClass(Tag.Parse(member.Name), out Class? type, false)) throw new SymbolNotFoundIssue(member.Name, Types.Type, member.RangePosition);
			if (frame.Scope.TryReadClass(Tag.Parse(member.Name), out Class? known, false) && known == type) continue;
			if (!frame.Scope.TryRegisterClass(member.Name, type)) throw new SymbolAlreadyDeclaredIssue(member.Name, member.RangePosition);
		}
		return frame.Empty();
	}

	public Typed Visit(Frame frame, ModuleNode node)
	{
		foreach (ImportNode import in node.Imports) import.Accept(this, frame);
		Module module = new(Types.Workspace, frame.Scope);
		foreach (TypeNode nodeType in node.Types)
		{
			IdentifierNode nodeIdentifier = nodeType.Identifier;
			Tag @base = Tags.Any;
			if (nodeType.Base?.Target is IdentifierNode designator) @base = Tag.Parse(designator.Name);
			if (nodeIdentifier is TemplateNode nodeTemplate)
			{
				if (!module.TryRegisterTemplate(nodeTemplate.Target.Name, [.. nodeTemplate.Generics.Select(generic => generic.Name)], @base, (type, scope) => nodeType.Accept(this, new Body(scope, type)))) throw new SymbolAlreadyDeclaredIssue(nodeTemplate.Target.Name, nodeIdentifier.RangePosition);
				continue;
			}
			if (!module.TryRegisterClass(nodeIdentifier.Name, @base, out Class? _)) throw new SymbolAlreadyDeclaredIssue(nodeIdentifier.Name, nodeIdentifier.RangePosition);
		}
		foreach (TypeNode nodeType in node.Types)
		{
			IdentifierNode nodeIdentifier = nodeType.Identifier;
			if (nodeIdentifier is TemplateNode) continue;
			if (!frame.Scope.TryReadClass(Tag.Parse(nodeIdentifier.Name), out Class? type, false)) throw new SymbolNotFoundIssue(nodeIdentifier.Name, Types.Type, nodeIdentifier.RangePosition);
			nodeType.Accept(this, new Body(frame.Scope, type));
		}
		return frame.Empty();
	}

	public Typed Visit(Frame frame, TypeNode node)
	{
		if (!frame.TryReadBody(out Body? context)) throw new InvalidOperationException("Type outside a module.");
		Class type = context.Owner;
		foreach (DataNode data in node.Instances.OfType<DataNode>())
		{
			if (!type.TryRegisterData(data.Identifier.Name)) throw new SymbolAlreadyDeclaredIssue(data.Identifier.Name, data.Identifier.RangePosition);
		}
		HashSet<string> names = [];
		foreach (ParameterNode parameter in node.Parameters)
		{
			if (!names.Add(parameter.Identifier.Name)) throw new SymbolAlreadyDeclaredIssue(parameter.Identifier.Name, parameter.Identifier.RangePosition);
		}
		Parameter[] parameters = [.. node.Parameters.Select(parameter => new Parameter(parameter.Identifier.Name, parameter.Type.Accept(this, frame).ReadClass().Tag))];
		Constructor constructor = new(frame.Scope, type);
		Lazy<OperationContent> content = new(() => constructor.Compile(parameters, body => constructor.Build(node.Base?.Accept(this, body), node.Instances.OfType<DataNode>().Select(data => data.Accept(this, body)))));
		type.Constructor.TryRegisterOperation(new ScriptOperation(parameters, type.Tag, content, type.Name));
		foreach (OperationNode operation in node.Instances.OfType<OperationNode>()) operation.Accept(this, constructor);
		foreach (OperationNode operation in node.Statics.OfType<OperationNode>()) operation.Accept(this, frame);
		foreach (DataNode data in node.Statics.OfType<DataNode>())
		{
			IdentifierNode nodeIdentifier = data.Identifier;
			Class tag = data.Type.Accept(this, frame).ReadClass();
			if (!type.TryRegisterStatic(nodeIdentifier.Name, tag.Tag)) throw new SymbolAlreadyDeclaredIssue(nodeIdentifier.Name, nodeIdentifier.RangePosition);
			if (data.Value == null)
			{
				if (!tag.Tag.IsOptional()) throw new VariableNotInitializedIssue(nodeIdentifier.Name, nodeIdentifier.RangePosition);
				continue;
			}
			Scope scope = frame.Scope.GetSubscope(nodeIdentifier.Name);
			scope.TryRegisterClass(Keywords.This, type);
			AssignmentNode assignment = new(new FieldNode(new IdentifierNode(Keywords.This, nodeIdentifier.RangePosition), nodeIdentifier, nodeIdentifier.RangePosition), data.Value, data.RangePosition);
			new Body(scope, type).Compile([], body => assignment.Accept(this, body)).Invoke([], scope, data.RangePosition);
		}
		return frame.Empty();
	}
}
