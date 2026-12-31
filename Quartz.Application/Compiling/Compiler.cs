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
		return frame.Emitter.Constant(Tag.Parse(node.Tag), value);
	}

	public Typed Visit(Frame frame, StringNode node)
	{
		return frame.Emitter.Concatenate(node.Parts.Select(part => part.Accept(this, frame).Text(part.Range)));
	}

	public Typed Visit(Frame frame, IdentifierNode node)
	{
		return frame.Read(node.Name, node.Range);
	}

	public Typed Visit(Frame frame, TemplateNode node)
	{
		IdentifierNode nodeTarget = node.Target;
		if (!frame.Scope.TryRead(nodeTarget.Name, out Template? template)) return frame.Emitter.Throw(new SymbolNotFoundIssue(nodeTarget.Name, Types.Template, nodeTarget.Range));
		Class[] arguments = new Class[node.Generics.Length];
		for (int index = 0; index < arguments.Length; index++)
		{
			Typed generic = node.Generics[index].Accept(this, frame);
			if (!generic.TryReadClass(out Class? argument)) return generic;
			arguments[index] = argument;
		}
		Tag tag = new(nodeTarget.Name, [.. arguments.Select(argument => argument.Tag)]);
		if (frame.Scope.TryRead(tag, out Class? type1)) return frame.Emitter.Constant(Tag.Type, type1);
		Class type2 = template.Assemble(tag, arguments, node.Range);
		return frame.Emitter.Constant(Tag.Type, type2);
	}

	public Typed Visit(Frame frame, TagNode node)
	{
		IdentifierNode nodeTarget = node.Target;
		if (!(nodeTarget is TemplateNode) && !frame.IsVisible(nodeTarget.Name)) return frame.Emitter.Throw(new SymbolNotFoundIssue(nodeTarget.Name, Types.Type, nodeTarget.Range));
		Typed type = nodeTarget.Accept(this, frame);
		if (!type.TryReadClass(out Class? _)) return type.Fail(new TypeMismatchIssue(Types.Type, type.Type.Name, nodeTarget.Range));
		return type;
	}

	public Typed Visit(Frame frame, DataNode node)
	{
		Typed tag = node.Tag.Accept(this, frame);
		if (!tag.TryReadClass(out Class? type)) return tag;
		IdentifierNode nodeIdentifier = node.Identifier;
		if (node.Value == null && !type.Tag.IsOptional()) return frame.Emitter.Throw(new DataNotInitializedIssue(nodeIdentifier.Name, nodeIdentifier.Range));
		Typed value = frame.Emitter.Constant(Tag.Null, Value.Empty);
		if (node.Value != null) value = node.Value.Accept(this, frame);
		Typed accepted = value.Expect(type.Tag, node.Value?.Range ?? nodeIdentifier.Range);
		if (frame.IsDeclared(nodeIdentifier.Name)) return accepted.Fail(new SymbolAlreadyDeclaredIssue(nodeIdentifier.Name, nodeIdentifier.Range));
		return frame.Define(nodeIdentifier.Name, type, accepted);
	}

	public Typed Visit(Frame frame, AssignmentNode node)
	{
		Node nodeTarget = node.Target;
		if (nodeTarget is IdentifierNode nodeIdentifier) return frame.Write(nodeIdentifier.Name, node.Value.Accept(this, frame), nodeIdentifier.Range);
		if (nodeTarget is IndexNode nodeIndex)
		{
			Typed target = nodeIndex.Target.Accept(this, frame);
			Typed index = nodeIndex.Index.Accept(this, frame);
			return target.Call(new Site(Operators.Indexer, node.Range), [index, node.Value.Accept(this, frame)]);
		}
		if (nodeTarget is FieldNode nodeField)
		{
			if (!frame.TryReadBody(out Body? body)) throw new InvalidOperationException("Member outside an operation.");
			Typed target = nodeField.Target.Accept(this, frame);
			return target.WriteMember(nodeField.Member, body.Type, node.Value.Accept(this, frame), node.Range);
		}
		return frame.Emitter.Throw(new AssignmentTargetIssue(nodeTarget.Range));
	}

	public Typed Visit(Frame frame, ArrayNode node)
	{
		return frame.Emitter.Array(node.Elements.Select(element => element.Accept(this, frame)));
	}

	public Typed Visit(Frame frame, IndexNode node)
	{
		Typed target = node.Target.Accept(this, frame);
		Typed index = node.Index.Accept(this, frame);
		return target.Call(new Site(Operators.Indexer, node.Range), [index]);
	}

	public Typed Visit(Frame frame, InvocationNode node)
	{
		Typed[] arguments = [.. node.Arguments.Select(argument => argument.Accept(this, frame))];
		if (node.Target is FieldNode nodeField)
		{
			Typed target = nodeField.Target.Accept(this, frame);
			return target.Call(new Site(nodeField.Member.Name, node.Range), arguments);
		}
		if (node.Target is IdentifierNode nodeIdentifier)
		{
			if (!(nodeIdentifier is TemplateNode) && !frame.IsVisible(nodeIdentifier.Name)) return frame.Emitter.Throw(new SymbolNotFoundIssue(nodeIdentifier.Name, Types.Type, nodeIdentifier.Range));
			Typed designator = nodeIdentifier.Accept(this, frame);
			if (!designator.TryReadClass(out Class? type)) return designator.Fail(new SymbolNotFoundIssue(nodeIdentifier.Name, Types.Type, nodeIdentifier.Range));
			return frame.Construct(type, arguments, node);
		}
		return frame.Emitter.Throw(new NotCallableIssue($"{node.Target}", node.Target.Range));
	}

	public Typed Visit(Frame frame, FieldNode node)
	{
		if (!frame.TryReadBody(out Body? body)) throw new InvalidOperationException("Member outside an operation.");
		Typed target = node.Target.Accept(this, frame);
		return target.ReadMember(node.Member, body.Type);
	}

	public Typed Visit(Frame frame, UnaryOperatorNode node)
	{
		Typed target = node.Target.Accept(this, frame);
		return target.Call(new Site(Notation.Operator(node.Operator.Name), node.Range, node.Operator.Range), []);
	}

	public Typed Visit(Frame frame, BinaryOperatorNode node)
	{
		IdentifierNode nodeOperator = node.Operator;
		Typed left = node.Left.Accept(this, frame);
		Typed right = node.Right.Accept(this, frame);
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
		Typed left = node.Left.Accept(this, frame);
		Typed right = node.Right.Accept(this, frame);
		return left.Decide(node, right);
	}

	public Typed Visit(Frame frame, BlockNode node)
	{
		Frame block = frame.GetSubframe();
		return block.Enclose(node.Statements.Select(statement => statement.Accept(this, block)));
	}

	public Typed Visit(Frame frame, IfStatementNode node)
	{
		Typed condition = node.Condition.Accept(this, frame).Expect(Tag.Boolean, node.Condition.Range);
		Frame then = frame.GetSubframe();
		Frame otherwise = frame.GetSubframe();
		return condition.Branch(then.Enclose([node.Then.Accept(this, then)]), otherwise.Enclose([node.Else?.Accept(this, otherwise) ?? frame.Emitter.Empty()]));
	}

	public Typed Visit(Frame frame, WhileStatementNode node)
	{
		Loop loop = frame.GetLoop();
		Typed condition = node.Condition.Accept(this, loop).Expect(Tag.Boolean, node.Condition.Range);
		Frame iteration = loop.GetSubframe();
		return loop.Repeat(condition, iteration.Enclose([node.Body.Accept(this, iteration)]));
	}

	public Typed Visit(Frame frame, ForStatementNode node)
	{
		Typed tag = node.Tag.Accept(this, frame);
		if (!tag.TryReadClass(out Class? type)) return tag;
		Typed generator = node.Collection.Accept(this, frame).Call(new SpreadSite(node.Range), []);
		return generator.Hold((held) =>
		{
			Loop loop = frame.GetLoop();
			Typed next = held.Call(new Site("next", node.Range), []).Expect(Tag.Boolean, node.Range);
			Typed current = held.Call(new Site("current", node.Range), []).Expect(type.Tag, node.Collection.Range);
			Frame iteration = loop.GetSubframe();
			Local variable = iteration.Declare(node.Identifier.Name, type, false);
			Frame body = iteration.GetSubframe();
			return loop.Repeat(next, iteration.Enclose([variable.Initialize(current), body.Enclose([node.Body.Accept(this, body)])]));
		});
	}

	public Typed Visit(Frame frame, BreakStatementNode node)
	{
		if (!frame.TryReadLoop(out Loop? loop)) return frame.Emitter.Throw(new BreakSignal(node.Range));
		return loop.Leave();
	}

	public Typed Visit(Frame frame, ContinueStatementNode node)
	{
		if (!frame.TryReadLoop(out Loop? loop)) return frame.Emitter.Throw(new ContinueSignal(node.Range));
		return loop.Skip();
	}

	public Typed Visit(Frame frame, OperationNode node)
	{
		if (!frame.TryReadBody(out Body? context)) throw new InvalidOperationException("Operation outside a type.");
		Class type = context.Type;
		IdentifierNode nodeIdentifier = node.Identifier;
		SymbolAlreadyDeclaredIssue.Ensure(node.Parameters.Select(parameter => parameter.Identifier));
		Parameter[] parameters = [.. node.Parameters.Select(parameter => new Parameter(parameter.Identifier.Name, parameter.Tag.Accept(this, frame).ReadClass().Tag))];
		string signature = $"{nodeIdentifier.Name}{Notation.Parameters(parameters.Select(parameter => parameter.Tag))}";
		Class result = node.Result.Accept(this, frame).ReadClass();
		bool isStatic = !(frame is Constructor);
		parameters = [new Parameter(Keywords.This, isStatic ? Tag.Type : type.Tag), .. parameters];
		Func<OperationContent> content = () => new Body(frame.Scope, type, result.Tag).Compile(parameters, (body) =>
		{
			Frame statements = body.GetSubframe();
			// Known while compiling, so this() and this.data of a static operation are found before it runs.
			if (isStatic) statements.Declare(Keywords.This, Value.Type(type));
			return statements.Enclose([node.Body.Accept(this, statements), statements.Return(statements.Emitter.Constant(Tag.Null, Value.Empty), node.Result.Range)]);
		});
		ScriptOperation operation = new(parameters, result.Tag, content, module.Name, $"{type.Name}.{nodeIdentifier.Name}");
		bool registered = isStatic ? type.TryRegister(new Tag(nodeIdentifier.Name), operation) : type.Prototype.TryRegister(new Tag(nodeIdentifier.Name), operation);
		bool isGeneric = !isStatic && frame.Scope != module && frame.Scope.Any(generic => generic.Name == nodeIdentifier.Name);
		if (isGeneric || !registered) throw new SymbolAlreadyDeclaredIssue(signature, nodeIdentifier.Range);
		return frame.Emitter.Empty();
	}

	public Typed Visit(Frame frame, ParameterNode node)
	{
		return frame.Emitter.Empty();
	}

	public Typed Visit(Frame frame, ReturnStatementNode node)
	{
		Typed value = frame.Emitter.Constant(Tag.Null, Value.Empty);
		if (node.Value != null) value = node.Value.Accept(this, frame);
		return frame.Return(value, node.Value?.Range ?? node.Range);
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
		if (!(source.Value is string name)) throw new SymbolNotFoundIssue($"{source}", Types.Module, source.Range);
		if (!runtime.TryRead(name, out Lazy<Module>? entry)) throw new SymbolNotFoundIssue(name, Types.Module, source.Range);
		Module origin = entry.Value;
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
		return frame.Emitter.Empty();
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
				SymbolAlreadyDeclaredIssue.Ensure(nodeTemplate.Generics);
				Template template = new(nodeTemplate.Target.Name, [.. nodeTemplate.Generics.Select(generic => generic.Name)], @base, typeof(Value), (scope, type, _) => nodeType.Accept(this, new Body(scope, type, type.Tag)), module);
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
			nodeType.Accept(this, new Body(module, type, type.Tag));
		}
		foreach (TypeNode nodeType in node.Types)
		{
			if (module.TryRead(new Tag(nodeType.Identifier.Name), out Class? type)) SymbolAlreadyDeclaredIssue.Ensure(type, nodeType.Instances.OfType<DataNode>().Select(data => data.Identifier));
		}
		return frame.Emitter.Empty();
	}

	public Typed Visit(Frame frame, TypeNode node)
	{
		if (!frame.TryReadBody(out Body? context)) throw new InvalidOperationException("Type outside a module.");
		Class type = context.Type;
		CircularBaseIssue.Ensure(type, node.Identifier.Range);
		if (node.Base?.Target is IdentifierNode designator) new TagNode(designator, designator.Range).Accept(this, frame).ReadClass();
		foreach (DataNode data in node.Instances.OfType<DataNode>())
		{
			Class type2 = data.Tag.Accept(this, frame).ReadClass();
			if (data.Value == null && !type2.Tag.IsOptional()) throw new DataNotInitializedIssue(data.Identifier.Name, data.Identifier.Range);
			if (!type.Prototype.TryRegister(data.Identifier.Name, new Variable(data.Identifier.Name, type2.Tag, Value.Null, true))) throw new SymbolAlreadyDeclaredIssue(data.Identifier.Name, data.Identifier.Range);
		}
		SymbolAlreadyDeclaredIssue.Ensure(node.Parameters.Select(parameter => parameter.Identifier));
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
			Initializer initializer = new(frame.Scope, type);
			initializer.Declare(Keywords.This, Value.Type(type));
			initializer.Compile([], body => data.Accept(this, body)).Invoke([], frame.Scope, data.Range);
		}
		return frame.Emitter.Empty();
	}
}
