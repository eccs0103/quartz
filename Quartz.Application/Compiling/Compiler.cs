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
		return frame.Concatenate(node.Parts.Select(part => part.Accept(this, frame).Unwrap().Text(part.Range)));
	}

	public Typed Visit(Frame frame, IdentifierNode node)
	{
		return frame.Read(node.Name, node.Range);
	}

	public Typed Visit(Frame frame, TemplateNode node)
	{
		IdentifierNode nodeTarget = node.Target;
		if (!frame.Scope.TryRead(nodeTarget.Name, out Template? template)) return frame.Throw(new SymbolNotFoundIssue(nodeTarget.Name, Types.Template, nodeTarget.Range));
		Class[] arguments = new Class[node.Generics.Length];
		for (int index = 0; index < arguments.Length; index++)
		{
			Typed generic = node.Generics[index].Accept(this, frame);
			if (!generic.TryReadClass(out Class? argument)) return generic;
			arguments[index] = argument;
		}
		Tag tag = new(nodeTarget.Name, [.. arguments.Select(argument => argument.Tag)]);
		if (frame.Scope.TryRead(tag, out Class? type1)) return frame.Constant(Tag.Type, type1);
		Class type2 = template.Assemble(tag, arguments, node.Range);
		return frame.Constant(Tag.Type, type2);
	}

	public Typed Visit(Frame frame, TagNode node)
	{
		IdentifierNode nodeTarget = node.Target;
		if (!(nodeTarget is TemplateNode) && !frame.IsVisible(nodeTarget.Name)) return frame.Throw(new SymbolNotFoundIssue(nodeTarget.Name, Types.Type, nodeTarget.Range));
		Typed type = nodeTarget.Accept(this, frame);
		if (!type.TryReadClass(out Class? _)) return type.Fail(new TypeMismatchIssue(Types.Type, type.Type.Name, nodeTarget.Range));
		return type;
	}

	public Typed Visit(Frame frame, DataNode node)
	{
		Typed tag = node.Tag.Accept(this, frame);
		if (!tag.TryReadClass(out Class? type)) return tag;
		IdentifierNode nodeIdentifier = node.Identifier;
		if (node.Value == null && !type.Tag.IsOptional()) return frame.Throw(new VariableNotInitializedIssue(nodeIdentifier.Name, nodeIdentifier.Range));
		Typed value = frame.Constant(Tag.Null, Value.Empty);
		if (node.Value != null) value = node.Value.Accept(this, frame);
		Typed accepted = value.Expect(type.Tag, node.Value?.Range ?? nodeIdentifier.Range);
		if (frame.IsDeclared(nodeIdentifier.Name)) return accepted.Fail(new SymbolAlreadyDeclaredIssue(nodeIdentifier.Name, nodeIdentifier.Range));
		return frame.Define(nodeIdentifier.Name, type, accepted);
	}

	public Typed Visit(Frame frame, AssignmentNode node)
	{
		Typed value = node.Value.Accept(this, frame);
		Node nodeTarget = node.Target;
		if (nodeTarget is IdentifierNode nodeIdentifier) return frame.Write(nodeIdentifier.Name, value, nodeIdentifier.Range);
		if (nodeTarget is IndexNode nodeIndex)
		{
			Local held = frame.Allocate(value.Type);
			Typed target = nodeIndex.Target.Accept(this, frame);
			Typed index = nodeIndex.Index.Accept(this, frame);
			return frame.Sequence([held.Initialize(value)], target.Call(new Site(Operators.Indexer, node.Range), [index, held.Read(frame)]));
		}
		if (nodeTarget is FieldNode nodeField)
		{
			Local held = frame.Allocate(value.Type);
			Typed target = nodeField.Target.Accept(this, frame).Unwrap();
			return frame.Sequence([held.Initialize(value)], target.WriteMember(nodeField.Member, held.Read(frame), node.Range));
		}
		return value.Fail(new AssignmentTargetIssue(nodeTarget.Range));
	}

	public Typed Visit(Frame frame, ArrayNode node)
	{
		return frame.Array(node.Elements.Select(element => element.Accept(this, frame)));
	}

	public Typed Visit(Frame frame, IndexNode node)
	{
		Typed target = node.Target.Accept(this, frame);
		Typed index = node.Index.Accept(this, frame);
		return target.Call(new Site(Operators.Indexer, node.Range), [index]);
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
			return frame.Sequence(initializations, target.CallStatic(new Site(nodeField.Member.Name, node.Range), arguments));
		}
		if (node.Target is IdentifierNode nodeIdentifier)
		{
			if (!(nodeIdentifier is TemplateNode) && !frame.IsVisible(nodeIdentifier.Name)) return frame.Sequence(initializations, frame.Throw(new SymbolNotFoundIssue(nodeIdentifier.Name, Types.Type, nodeIdentifier.Range)));
			Typed designator = nodeIdentifier.Accept(this, frame);
			if (!designator.TryReadClass(out Class? type)) return frame.Sequence(initializations, designator.Fail(new SymbolNotFoundIssue(nodeIdentifier.Name, Types.Type, nodeIdentifier.Range)));
			return frame.Sequence(initializations, frame.Construct(type, arguments, node));
		}
		return frame.Sequence(initializations, frame.Throw(new NotCallableIssue($"{node.Target}", node.Target.Range)));
	}

	public Typed Visit(Frame frame, FieldNode node)
	{
		Typed target = node.Target.Accept(this, frame).Unwrap();
		return target.Member(node.Member);
	}

	public Typed Visit(Frame frame, UnaryOperatorNode node)
	{
		Typed target = node.Target.Accept(this, frame).Unwrap();
		return target.Call(new Site(Notation.Operator(node.Operator.Name), node.Range, node.Operator.Range), []);
	}

	public Typed Visit(Frame frame, BinaryOperatorNode node)
	{
		IdentifierNode nodeOperator = node.Operator;
		Typed left = node.Left.Accept(this, frame).Unwrap();
		Typed right = node.Right.Accept(this, frame).Unwrap();
		if (nodeOperator.Name == Operators.NotEqual)
		{
			Typed equality = left.Call(new Site(Notation.Operator(Operators.Equal), node.Range), [right]);
			return equality.Call(new Site(Notation.Operator(Operators.Not), node.Range), []);
		}
		string? strict = null;
		if (nodeOperator.Name == Operators.LessOrEqual) strict = Operators.Less;
		if (nodeOperator.Name == Operators.GreaterOrEqual) strict = Operators.Greater;
		if (strict != null) return left.Order(strict, right, node.Range);
		return left.Call(new Site(Notation.Operator(nodeOperator.Name), node.Range, nodeOperator.Range), [right]);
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
		Typed condition = node.Condition.Accept(this, frame).Expect(Tag.Boolean, node.Condition.Range);
		Typed then = node.Then.Accept(this, frame);
		Typed otherwise = frame.Empty();
		if (node.Else != null) otherwise = node.Else.Accept(this, frame);
		return condition.Branch(then, otherwise);
	}

	public Typed Visit(Frame frame, WhileStatementNode node)
	{
		Loop loop = frame.GetLoop();
		Typed condition = node.Condition.Accept(this, loop).Expect(Tag.Boolean, node.Condition.Range);
		Typed body = node.Body.Accept(this, loop.GetSubframe());
		return loop.Repeat(condition, body);
	}

	public Typed Visit(Frame frame, ForStatementNode node)
	{
		Typed tag = node.Tag.Accept(this, frame);
		if (!tag.TryReadClass(out Class? type)) return tag;
		Typed generator = node.Collection.Accept(this, frame).Spread(node.Range);
		Local held = frame.Allocate(generator.Type);
		Loop loop = frame.GetLoop();
		Typed next = held.Read(loop).Call(new Site("next", node.Range), []).Expect(Tag.Boolean, node.Range);
		Typed current = held.Read(loop).Call(new Site("current", node.Range), []).Expect(type.Tag, node.Collection.Range);
		Frame iteration = loop.GetSubframe();
		Local variable = iteration.Declare(node.Identifier.Name, type, false);
		Typed body = node.Body.Accept(this, iteration);
		return frame.Block([held.Initialize(generator), loop.Repeat(next, iteration.Block([variable.Initialize(current), body]))]);
	}

	public Typed Visit(Frame frame, BreakStatementNode node)
	{
		if (!frame.TryReadLoop(out Loop? loop)) return frame.Throw(new BreakSignal(node.Range));
		return loop.Leave();
	}

	public Typed Visit(Frame frame, ContinueStatementNode node)
	{
		if (!frame.TryReadLoop(out Loop? loop)) return frame.Throw(new ContinueSignal(node.Range));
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
			if (!names.Add(parameter.Identifier.Name)) throw new SymbolAlreadyDeclaredIssue(parameter.Identifier.Name, parameter.Identifier.Range);
		}
		Parameter[] parameters = [.. node.Parameters.Select(parameter => new Parameter(parameter.Identifier.Name, parameter.Tag.Accept(this, frame).ReadClass().Tag))];
		string signature = $"{nodeIdentifier.Name}{Notation.Parameters(parameters.Select(parameter => parameter.Tag))}";
		Class result = node.Result.Accept(this, frame).ReadClass();
		bool isStatic = !(frame is Constructor);
		if (!isStatic) parameters = [new Parameter(Keywords.This, type.Tag), .. parameters];
		Func<OperationContent> content = () =>
		{
			Body body = new(frame.Scope, type);
			if (isStatic) body.Declare(Keywords.This, Value.Type(type));
			return body.Compile(parameters, statements => node.Body.Accept(this, statements));
		};
		ScriptOperation operation = new(parameters, result.Tag, content, module.Name, $"{type.Name}.{nodeIdentifier.Name}");
		bool registered = isStatic ? type.TryRegister(new Tag(nodeIdentifier.Name), operation) : type.Prototype.TryRegister(new Tag(nodeIdentifier.Name), operation);
		bool isGeneric = !isStatic && frame.Scope != module && frame.Scope.Any(generic => generic.Name == nodeIdentifier.Name);
		if (isGeneric || !registered) throw new SymbolAlreadyDeclaredIssue(signature, nodeIdentifier.Range);
		return frame.Empty();
	}

	public Typed Visit(Frame frame, ParameterNode node)
	{
		return frame.Empty();
	}

	public Typed Visit(Frame frame, ReturnStatementNode node)
	{
		Typed value = frame.Constant(Tag.Null, Value.Empty);
		if (node.Value != null) value = node.Value.Accept(this, frame);
		return frame.Return(value);
	}

	public Typed Visit(Frame frame, ThrowStatementNode node)
	{
		Typed error = node.Value.Accept(this, frame).Expect(Tag.Error, node.Value.Range);
		Typed message = error.Call(new Site("message", node.Value.Range), []).Expect(Tag.String, node.Value.Range);
		return error.Raise(message, node.Range);
	}

	public Typed Visit(Frame frame, ImportNode node)
	{
		ValueNode source = node.Source;
		if (!(source.Value is string name)) throw new SymbolNotFoundIssue($"{source}", "Module", source.Range);
		if (!runtime.TryReadModule(name, out Module? origin)) throw new SymbolNotFoundIssue(name, "Module", source.Range);
		module.TryRegister($"{Modules.Mark}{name}", origin);
		foreach (IdentifierNode member in node.Members)
		{
			if (origin.All(variable => variable.Name != member.Name)) throw new SymbolNotFoundIssue(member.Name, Types.Type, member.Range);
			if (origin.TryRead(member.Name, out Template? template))
			{
				if (module.TryRead(member.Name, out Template? known1) && known1 == template) continue;
				if (!module.TryRegister(member.Name, template)) throw new SymbolAlreadyDeclaredIssue(member.Name, member.Range);
				continue;
			}
			if (!origin.TryRead(new Tag(member.Name), out Class? type)) throw new SymbolNotFoundIssue(member.Name, Types.Type, member.Range);
			if (module.TryRead(new Tag(member.Name), out Class? known2) && known2 == type) continue;
			if (!module.TryRegister(new Tag(member.Name), type)) throw new SymbolAlreadyDeclaredIssue(member.Name, member.Range);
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
				HashSet<string> generics = [];
				foreach (IdentifierNode generic in nodeTemplate.Generics)
				{
					if (!generics.Add(generic.Name)) throw new SymbolAlreadyDeclaredIssue(generic.Name, generic.Range);
				}
				Template template = new(nodeTemplate.Target.Name, [.. generics], @base, typeof(Value), (scope, type, _) => nodeType.Accept(this, new Body(scope, type)), module);
				if (frame.IsVisible(template.Name) || !module.TryRegister(template.Name, template)) throw new SymbolAlreadyDeclaredIssue(nodeTemplate.Target.Name, nodeIdentifier.Range);
				continue;
			}
			if (frame.IsVisible(nodeIdentifier.Name) || !module.TryRegister(new Tag(nodeIdentifier.Name), new Class(new Tag(nodeIdentifier.Name), @base, typeof(Value), module))) throw new SymbolAlreadyDeclaredIssue(nodeIdentifier.Name, nodeIdentifier.Range);
		}
		foreach (TypeNode nodeType in node.Types)
		{
			if (module.TryRead(new Tag(nodeType.Identifier.Name), out Class? type)) CircularBaseIssue.Ensure(type, nodeType.Identifier.Range);
		}
		foreach (TypeNode nodeType in node.Types)
		{
			IdentifierNode nodeIdentifier = nodeType.Identifier;
			if (nodeIdentifier is TemplateNode) continue;
			if (!module.TryRead(new Tag(nodeIdentifier.Name), out Class? type)) throw new SymbolNotFoundIssue(nodeIdentifier.Name, Types.Type, nodeIdentifier.Range);
			nodeType.Accept(this, new Body(module, type));
		}
		return frame.Empty();
	}

	public Typed Visit(Frame frame, TypeNode node)
	{
		if (!frame.TryReadBody(out Body? context)) throw new InvalidOperationException("Type outside a module.");
		Class type = context.Type;
		CircularBaseIssue.Ensure(type, node.Identifier.Range);
		foreach (DataNode data in node.Instances.OfType<DataNode>())
		{
			if (!type.Prototype.TryRegister(data.Identifier.Name, new Variable(data.Identifier.Name, Tag.Parse($"{data.Tag}"), Value.Null, true))) throw new SymbolAlreadyDeclaredIssue(data.Identifier.Name, data.Identifier.Range);
		}
		HashSet<string> names = [];
		foreach (ParameterNode parameter in node.Parameters)
		{
			if (!names.Add(parameter.Identifier.Name)) throw new SymbolAlreadyDeclaredIssue(parameter.Identifier.Name, parameter.Identifier.Range);
		}
		Parameter[] parameters = [.. node.Parameters.Select(parameter => new Parameter(parameter.Identifier.Name, parameter.Tag.Accept(this, frame).ReadClass().Tag))];
		Constructor constructor = new(frame.Scope, type);
		Func<OperationContent> content = () => constructor.Compile(parameters, body => constructor.Build(node.Base?.Accept(this, body), node.Instances.OfType<DataNode>().Select(data => data.Accept(this, body))));
		ScriptOperation creation = new(parameters, type.Tag, content, module.Name, type.Name);
		type.Constructor.TryRegister(new Tag(creation.Name), creation);
		foreach (OperationNode operation in node.Instances.OfType<OperationNode>()) operation.Accept(this, constructor);
		foreach (OperationNode operation in node.Statics.OfType<OperationNode>())
		{
			IdentifierNode nodeIdentifier = operation.Identifier;
			if (node.Instances.OfType<DataNode>().Any(data => data.Identifier.Name == nodeIdentifier.Name)) throw new SymbolAlreadyDeclaredIssue($"{nodeIdentifier.Name}{Notation.Parameters(operation.Parameters.Select(parameter => parameter.Tag))}", nodeIdentifier.Range);
			operation.Accept(this, frame);
		}
		foreach (DataNode data in node.Statics.OfType<DataNode>())
		{
			IdentifierNode nodeIdentifier = data.Identifier;
			Class type2 = data.Tag.Accept(this, frame).ReadClass();
			if (type.Prototype.Any(member => member.Name == nodeIdentifier.Name) || !type.TryRegister(nodeIdentifier.Name, new Variable(nodeIdentifier.Name, type2.Tag, Value.Null, true))) throw new SymbolAlreadyDeclaredIssue(nodeIdentifier.Name, nodeIdentifier.Range);
			if (data.Value == null)
			{
				if (!type2.Tag.IsOptional()) throw new VariableNotInitializedIssue(nodeIdentifier.Name, nodeIdentifier.Range);
				continue;
			}
			Body initializer = new(frame.Scope, type);
			initializer.Declare(Keywords.This, Value.Type(type));
			AssignmentNode assignment = new(new FieldNode(new IdentifierNode(Keywords.This, nodeIdentifier.Range), nodeIdentifier, nodeIdentifier.Range), data.Value, data.Range);
			initializer.Compile([], body => assignment.Accept(this, body)).Invoke([], frame.Scope, data.Range);
		}
		return frame.Empty();
	}
}
