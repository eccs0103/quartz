using Quartz.Application.Evaluating;
using Quartz.Domain;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Flow;
using Quartz.Domain.Exceptions.Parsing;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Compiling;

internal class Compiler(Runtime runtime, Module module) : IVisitor<Frame, Typed>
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
		if (!frame.Scope.TryRead(nodeTarget.Name, out Template? template)) return frame.Throw(new SymbolNotFoundIssue(nodeTarget.Name, Types.Template, nodeTarget.RangePosition));
		Class[] generics = new Class[node.Generics.Length];
		for (int index = 0; index < generics.Length; index++)
		{
			Typed generic = node.Generics[index].Accept(this, frame);
			if (!generic.TryReadClass(out Class? argument)) return generic;
			generics[index] = argument;
		}
		Tag tag = new(nodeTarget.Name, [.. generics.Select(generic => generic.Tag)]);
		if (frame.Scope.TryRead(tag, out Class? type1)) return frame.Constant(Tag.Type, type1);
		Class type2 = template.Assemble(tag, generics, node.RangePosition);
		return frame.Constant(Tag.Type, type2);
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
		Typed value = frame.Constant(Tag.Null, Value.Empty);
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
		return target.Member(node.Member);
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
		Typed condition = node.Condition.Accept(this, frame).Expect(Tag.Boolean, node.Condition.RangePosition);
		Typed then = node.Then.Accept(this, frame);
		Typed otherwise = frame.Empty();
		if (node.Else != null) otherwise = node.Else.Accept(this, frame);
		return condition.Branch(then, otherwise);
	}

	public Typed Visit(Frame frame, WhileStatementNode node)
	{
		Loop loop = frame.GetLoop();
		Typed condition = node.Condition.Accept(this, loop).Expect(Tag.Boolean, node.Condition.RangePosition);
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
		Typed next = held.Read(loop).Call(new Site("next", node.RangePosition), []).Expect(Tag.Boolean, node.RangePosition);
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
		Class type = context.Type;
		IdentifierNode nodeIdentifier = node.Identifier;
		HashSet<string> names = [];
		foreach (ParameterNode parameter in node.Parameters)
		{
			if (!names.Add(parameter.Identifier.Name)) throw new SymbolAlreadyDeclaredIssue(parameter.Identifier.Name, parameter.Identifier.RangePosition);
		}
		Parameter[] parameters = [.. node.Parameters.Select(parameter => new Parameter(parameter.Identifier.Name, parameter.Type.Accept(this, frame).ReadClass().Tag))];
		string signature = $"{nodeIdentifier.Name}{Notation.Parameters(parameters.Select(parameter => parameter.Type))}";
		Class result = node.Result.Accept(this, frame).ReadClass();
		bool isStatic = !(frame is Constructor);
		if (!isStatic) parameters = [new Parameter(Keywords.This, type.Tag), .. parameters];
		Lazy<OperationContent> content = new(() =>
		{
			Body body = new(frame.Scope, type);
			if (isStatic) body.Declare(Keywords.This, Value.Type(type));
			return body.Compile(parameters, statements => node.Body.Accept(this, statements));
		});
		ScriptOperation operation = new(parameters, result.Tag, content, new Origin(module.Name, $"{type.Name}.{nodeIdentifier.Name}"));
		bool registered = isStatic ? type.TryRegister(nodeIdentifier.Name, operation) : type.Prototype.TryRegister(nodeIdentifier.Name, operation);
		bool isGeneric = !isStatic && frame.Scope is Substitution generics && generics.ScanVariables().Any(generic => generic.Name == nodeIdentifier.Name);
		if (isGeneric || !registered) throw new SymbolAlreadyDeclaredIssue(signature, nodeIdentifier.RangePosition);
		return frame.Empty();
	}

	public Typed Visit(Frame frame, ParameterNode node)
	{
		return frame.Empty();
	}

	public Typed Visit(Frame frame, ReturnNode node)
	{
		Typed value = frame.Constant(Tag.Null, Value.Empty);
		if (node.Value != null) value = node.Value.Accept(this, frame);
		return frame.Return(value);
	}

	public Typed Visit(Frame frame, ThrowNode node)
	{
		Typed error = node.Value.Accept(this, frame).Expect(Tag.Error, node.Value.RangePosition);
		Typed message = error.Call(new Site("message", node.Value.RangePosition), []).Expect(Tag.String, node.Value.RangePosition);
		return error.Raise(message, node.RangePosition);
	}

	public Typed Visit(Frame frame, ImportNode node)
	{
		ValueNode source = node.Source;
		if (!(source.Value is string name)) throw new SymbolNotFoundIssue($"{source}", "Module", source.RangePosition);
		if (!runtime.TryReadModule(name, out Module? origin)) throw new SymbolNotFoundIssue(name, "Module", source.RangePosition);
		module.TryRegister($"{Modules.Mark}{name}", origin);
		foreach (IdentifierNode member in node.Members)
		{
			if (origin.ScanVariables().All(variable => variable.Name != member.Name)) throw new SymbolNotFoundIssue(member.Name, Types.Type, member.RangePosition);
			if (origin.TryRead(member.Name, out Template? template))
			{
				if (module.TryRead(member.Name, out Template? known1) && known1 == template) continue;
				if (!module.TryRegister(member.Name, template)) throw new SymbolAlreadyDeclaredIssue(member.Name, member.RangePosition);
				continue;
			}
			if (!origin.TryRead(new Tag(member.Name), out Class? type)) throw new SymbolNotFoundIssue(member.Name, Types.Type, member.RangePosition);
			if (module.TryRead(new Tag(member.Name), out Class? known2) && known2 == type) continue;
			if (!module.TryRegister(member.Name, type)) throw new SymbolAlreadyDeclaredIssue(member.Name, member.RangePosition);
		}
		return frame.Empty();
	}

	public Typed Visit(Frame frame, ModuleNode node)
	{
		foreach (ImportNode import in node.Imports) import.Accept(this, frame);
		foreach (TypeNode nodeType in node.Types)
		{
			IdentifierNode nodeIdentifier = nodeType.Identifier;
			Tag @base = Tag.Any;
			if (nodeType.Base?.Target is IdentifierNode designator) @base = Tag.Parse(designator.Name);
			if (nodeIdentifier is TemplateNode nodeTemplate)
			{
				Template template = new(nodeTemplate.Target.Name, @base, typeof(Value), (scope, type, _) => nodeType.Accept(this, new Body(scope, type)), module);
				foreach (IdentifierNode generic in nodeTemplate.Generics)
				{
					if (!template.TryRegister(generic.Name, new Variable(generic.Name, Tag.Type, Value.Null, false))) throw new SymbolAlreadyDeclaredIssue(generic.Name, generic.RangePosition);
				}
				if (frame.IsVisible(template.Name) || !module.TryRegister(template.Name, template)) throw new SymbolAlreadyDeclaredIssue(nodeTemplate.Target.Name, nodeIdentifier.RangePosition);
				continue;
			}
			if (frame.IsVisible(nodeIdentifier.Name) || !module.TryRegister(nodeIdentifier.Name, new Class(new Tag(nodeIdentifier.Name), @base, typeof(Value), module))) throw new SymbolAlreadyDeclaredIssue(nodeIdentifier.Name, nodeIdentifier.RangePosition);
		}
		foreach (TypeNode nodeType in node.Types)
		{
			if (module.TryRead(new Tag(nodeType.Identifier.Name), out Class? type)) CircularBaseIssue.Ensure(type, nodeType.Identifier.RangePosition);
		}
		foreach (TypeNode nodeType in node.Types)
		{
			IdentifierNode nodeIdentifier = nodeType.Identifier;
			if (nodeIdentifier is TemplateNode) continue;
			if (!module.TryRead(new Tag(nodeIdentifier.Name), out Class? type)) throw new SymbolNotFoundIssue(nodeIdentifier.Name, Types.Type, nodeIdentifier.RangePosition);
			nodeType.Accept(this, new Body(module, type));
		}
		return frame.Empty();
	}

	public Typed Visit(Frame frame, TypeNode node)
	{
		if (!frame.TryReadBody(out Body? context)) throw new InvalidOperationException("Type outside a module.");
		Class type = context.Type;
		CircularBaseIssue.Ensure(type, node.Identifier.RangePosition);
		foreach (DataNode data in node.Instances.OfType<DataNode>())
		{
			if (!type.Prototype.TryRegister(data.Identifier.Name, new Variable(data.Identifier.Name, Tag.Parse($"{data.Type}"), Value.Null, true))) throw new SymbolAlreadyDeclaredIssue(data.Identifier.Name, data.Identifier.RangePosition);
		}
		HashSet<string> names = [];
		foreach (ParameterNode parameter in node.Parameters)
		{
			if (!names.Add(parameter.Identifier.Name)) throw new SymbolAlreadyDeclaredIssue(parameter.Identifier.Name, parameter.Identifier.RangePosition);
		}
		Parameter[] parameters = [.. node.Parameters.Select(parameter => new Parameter(parameter.Identifier.Name, parameter.Type.Accept(this, frame).ReadClass().Tag))];
		Constructor constructor = new(frame.Scope, type);
		Lazy<OperationContent> content = new(() => constructor.Compile(parameters, body => constructor.Build(node.Base?.Accept(this, body), node.Instances.OfType<DataNode>().Select(data => data.Accept(this, body)))));
		ScriptOperation creation = new(parameters, type.Tag, content, new Origin(module.Name, type.Name));
		type.Constructor.TryRegister(creation.Name, creation);
		foreach (OperationNode operation in node.Instances.OfType<OperationNode>()) operation.Accept(this, constructor);
		foreach (OperationNode operation in node.Statics.OfType<OperationNode>())
		{
			IdentifierNode nodeIdentifier = operation.Identifier;
			if (node.Instances.OfType<DataNode>().Any(data => data.Identifier.Name == nodeIdentifier.Name)) throw new SymbolAlreadyDeclaredIssue($"{nodeIdentifier.Name}{Notation.Parameters(operation.Parameters.Select(parameter => parameter.Type))}", nodeIdentifier.RangePosition);
			operation.Accept(this, frame);
		}
		foreach (DataNode data in node.Statics.OfType<DataNode>())
		{
			IdentifierNode nodeIdentifier = data.Identifier;
			Class tag = data.Type.Accept(this, frame).ReadClass();
			if (type.Prototype.ScanVariables().Any(member => member.Name == nodeIdentifier.Name) || !type.TryRegister(nodeIdentifier.Name, new Variable(nodeIdentifier.Name, tag.Tag, Value.Null, true))) throw new SymbolAlreadyDeclaredIssue(nodeIdentifier.Name, nodeIdentifier.RangePosition);
			if (data.Value == null)
			{
				if (!tag.Tag.IsOptional()) throw new VariableNotInitializedIssue(nodeIdentifier.Name, nodeIdentifier.RangePosition);
				continue;
			}
			Body initializer = new(frame.Scope, type);
			initializer.Declare(Keywords.This, Value.Type(type));
			AssignmentNode assignment = new(new FieldNode(new IdentifierNode(Keywords.This, nodeIdentifier.RangePosition), nodeIdentifier, nodeIdentifier.RangePosition), data.Value, data.RangePosition);
			initializer.Compile([], body => assignment.Accept(this, body)).Invoke([], frame.Scope, data.RangePosition);
		}
		return frame.Empty();
	}
}
