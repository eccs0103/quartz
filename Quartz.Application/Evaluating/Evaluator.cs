using System.Runtime.CompilerServices;
using System.Text;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Flow;
using Quartz.Domain.Exceptions.Parsing;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

internal class Evaluator : IEvaluator<Value>
{
	private Class ReadType(Scope location, IdentifierNode node)
	{
		if (!(node is TemplateNode) && !location.TryReadVariable(node.Name, out Variable? _)) throw new SymbolNotFoundIssue(node.Name, Types.Type, node.RangePosition);
		Value value = node.Accept(this, location);
		if (value.Content is Class type) return type;
		throw new TypeMismatchIssue(Types.Type, value.Tag, node.RangePosition);
	}

	public Value Evaluate(Scope location, ValueNode node)
	{
		object value = node.Value ?? Value.Empty;
		switch (value)
		{
		case double number: return new Value<double>(node.Tag, number);
		case bool boolean: return new Value<bool>(node.Tag, boolean);
		case char character: return new Value<char>(node.Tag, character);
		case string text: return new Value<string>(node.Tag, text);
		default: return new Value<object>(node.Tag, value);
		}
	}

	public Value Evaluate(Scope location, StringNode node)
	{
		StringBuilder builder = new();
		foreach (Node part in node.Parts)
		{
			Value value = TypeHelper.Unwrap(part.Accept(this, location));
			if (value.Tag != Types.String) value = value.RunOperation("to_string", [], location, part.RangePosition);
			builder.Append(value.As<string>().Content);
		}
		return new Value<string>(Types.String, builder.ToString());
	}

	public Value Evaluate(Scope location, IdentifierNode node)
	{
		if (location.TryReadVariable(node.Name, out Variable? variable)) return variable.Value;
		throw new SymbolNotFoundIssue(node.Name, "Variable", node.RangePosition);
	}

	public Value Evaluate(Scope location, TemplateNode node)
	{
		IdentifierNode nodeTarget = node.Target;
		if (!location.TryReadTemplate(nodeTarget.Name, out Template? template)) throw new SymbolNotFoundIssue(nodeTarget.Name, Types.Template, nodeTarget.RangePosition);
		IEnumerable<Class> generics = node.Generics.Select((nodeGeneric) =>
		{
			Value value = nodeGeneric.Accept(this, location);
			if (value.Tag != Types.Type || value.Content is not Class type) throw new TypeMismatchIssue(Types.Type, value.Tag, nodeGeneric.RangePosition);
			return type;
		});
		if (location.TryReadVariable(node.Name, out Variable? variable))
		{
			if (variable.Value is Value<Class> type) return type;
			throw new InvalidSymbolUsageIssue(node.Name, "Class", node.RangePosition);
		}
		Class type2 = template.Assemble(node.Name, generics, node.RangePosition);
		if (!location.TryRegisterClass(node.Name, type2)) throw new SymbolAlreadyDeclaredIssue(node.Name, node.RangePosition);
		return new Value<Class>(Types.Type, type2);
	}

	public Value Evaluate(Scope location, DeclarationNode node)
	{
		string typeName = ReadType(location, node.Type).Name;
		IdentifierNode nodeIdentifier = node.Identifier;
		if (node.Value == null && !TypeHelper.IsOptional(typeName)) throw new VariableNotInitializedIssue(nodeIdentifier.Name, nodeIdentifier.RangePosition);
		Value value = node.Value?.Accept(this, location) ?? Value.Null;
		if (!TypeHelper.IsCompatible(typeName, value.Tag, location)) throw new TypeMismatchIssue(typeName, value.Tag, node.Value?.RangePosition ?? nodeIdentifier.RangePosition);
		if (!location.TryRegisterVariable(nodeIdentifier.Name, typeName, value, true)) throw new SymbolAlreadyDeclaredIssue(nodeIdentifier.Name, nodeIdentifier.RangePosition);
		return Value.Null;
	}

	public Value Evaluate(Scope location, AssignmentNode node)
	{
		Value value = node.Value.Accept(this, location);
		Node nodeTarget = node.Target;
		if (nodeTarget is IdentifierNode nodeIdentifier)
		{
			if (!location.TryReadVariable(nodeIdentifier.Name, out Variable? variable)) throw new SymbolNotFoundIssue(nodeIdentifier.Name, "Variable", nodeIdentifier.RangePosition);
			variable.Assign(value, location, nodeIdentifier.RangePosition);
			return Value.Null;
		}
		if (nodeTarget is IndexNode nodeIndex)
		{
			Value target = nodeIndex.Target.Accept(this, location);
			Value index = nodeIndex.Index.Accept(this, location);
			return target.RunOperation("[]", [index, value], location, node.RangePosition);
		}
		throw new AssignmentTargetIssue(nodeTarget.RangePosition);
	}

	public Value Evaluate(Scope location, ArrayNode node)
	{
		Value[] elements = node.Elements.Select(element => element.Accept(this, location)).ToArray();
		string tag = elements.Length > 0 ? elements[0].Tag : Types.Any;
		if (elements.Any(element => element.Tag != tag)) tag = Types.Any;
		return new Value<Value[]>(Mangler.Generics(Types.Array, [tag]), elements);
	}

	public Value Evaluate(Scope location, IndexNode node)
	{
		Value target = node.Target.Accept(this, location);
		Value index = node.Index.Accept(this, location);
		return target.RunOperation("[]", [index], location, node.RangePosition);
	}

	public Value Evaluate(Scope location, InvocationNode node)
	{
		Value[] arguments = [.. node.Arguments.Select(argument => TypeHelper.Unwrap(argument.Accept(this, location)))];
		if (node.Target is FieldNode nodeField)
		{
			Value target = TypeHelper.Unwrap(nodeField.Target.Accept(this, location));
			if (target.Content is Class owner && owner.TryReadStatic(nodeField.Member.Name, arguments.Select(argument => argument.Tag), out Operation? member)) return member.Invoke(arguments, location, node.RangePosition);
			return target.RunOperation(nodeField.Member.Name, arguments, location, node.RangePosition);
		}
		if (node.Target is IdentifierNode nodeIdentifier)
		{
			if (location.TryReadOperator(nodeIdentifier.Name, out Operator? @operator))
			{
				if (!@operator.TryReadOperation(arguments.Select(result => result.Tag), out Operation? operation)) throw new NoMatchingOverloadIssue(nodeIdentifier.Name, arguments.Select(a => a.Tag), nodeIdentifier.RangePosition);
				return operation.Invoke(arguments, location, node.RangePosition);
			}
			throw new SymbolNotFoundIssue(nodeIdentifier.Name, "Operator", nodeIdentifier.RangePosition);
		}
		throw new NotCallableIssue(node.Target.ToString()!, node.Target.RangePosition);
	}

	public Value Evaluate(Scope location, FieldNode node)
	{
		Value target = TypeHelper.Unwrap(node.Target.Accept(this, location));
		if (!location.TryReadClass(target.Tag, out Class? type)) throw new SymbolNotFoundIssue(target.Tag, "Type class", node.Target.RangePosition);
		if (!type.TryReadVariable(node.Member.Name, out Variable? variable) || variable.Value.Content is Container) throw new SymbolNotFoundIssue(node.Member.Name, "Member variable", node.Member.RangePosition);
		return variable.Value;
	}

	public Value Evaluate(Scope location, UnaryOperatorNode node)
	{
		Node nodeTarget = node.Target;
		IdentifierNode nodeOperator = node.Operator;
		Value target = TypeHelper.Unwrap(nodeTarget.Accept(this, location));
		if (!location.TryReadClass(target.Tag, out Class? type)) throw new SymbolNotFoundIssue(target.Tag, "Type class", nodeTarget.RangePosition);
		if (!type.TryReadOperation($"[{nodeOperator.Name}]", [target.Tag], out Operation? operation)) throw new NoMatchingOverloadIssue($"[{nodeOperator.Name}]", [target.Tag], nodeOperator.RangePosition);
		return operation.Invoke([target], location, node.RangePosition);
	}

	public Value Evaluate(Scope location, BinaryOperatorNode node)
	{
		IdentifierNode nodeOperator = node.Operator;
		Value left = TypeHelper.Unwrap(node.Left.Accept(this, location));
		Value right = TypeHelper.Unwrap(node.Right.Accept(this, location));
		if (nodeOperator.Name == Operators.NotEqual)
		{
			Value equality = left.RunOperation($"[{Operators.Equal}]", [right], location, node.RangePosition);
			return equality.RunOperation($"[{Operators.Not}]", [], location, node.RangePosition);
		}
		string? strict = null;
		if (nodeOperator.Name == Operators.LessOrEqual) strict = Operators.Less;
		if (nodeOperator.Name == Operators.GreaterOrEqual) strict = Operators.Greater;
		if (strict != null)
		{
			Value order = left.RunOperation($"[{strict}]", [right], location, node.RangePosition);
			if (order.Tag == Types.Boolean && order.As<bool>().Content) return order;
			Value equality = left.RunOperation($"[{Operators.Equal}]", [right], location, node.RangePosition);
			return order.RunOperation($"[{Keywords.Or}]", [equality], location, node.RangePosition);
		}
		if (!location.TryReadClass(left.Tag, out Class? type)) throw new SymbolNotFoundIssue(left.Tag, "Type class", node.Left.RangePosition);
		if (!type.TryReadOperation($"[{nodeOperator.Name}]", [left.Tag, right.Tag], out Operation? operation)) throw new NoMatchingOverloadIssue($"[{nodeOperator.Name}]", [left.Tag, right.Tag], nodeOperator.RangePosition);
		return operation.Invoke([left, right], location, node.RangePosition);
	}

	public Value Evaluate(Scope location, LogicalOperatorNode node)
	{
		IdentifierNode nodeOperator = node.Operator;
		Value left = TypeHelper.Unwrap(node.Left.Accept(this, location));
		if (node.IsDecidedBy(left)) return left;
		Value right = TypeHelper.Unwrap(node.Right.Accept(this, location));
		if (!location.TryReadClass(left.Tag, out Class? type)) throw new SymbolNotFoundIssue(left.Tag, "Type class", node.Left.RangePosition);
		if (!type.TryReadOperation($"[{node.Symbol}]", [left.Tag, right.Tag], out Operation? operation)) throw new NoMatchingOverloadIssue($"[{node.Symbol}]", [left.Tag, right.Tag], nodeOperator.RangePosition);
		return operation.Invoke([left, right], location, node.RangePosition);
	}

	public Value Evaluate(Scope location, BlockNode node)
	{
		Scope scope = location.GetSubscope("Block");
		foreach (Node statement in node.Statements)
		{
			Value result = statement.Accept(this, scope);
			if (result is Interruption) return result;
		}
		return Value.Null;
	}

	public Value Evaluate(Scope location, IfStatementNode node)
	{
		Value condition = node.Condition.Accept(this, location);
		if (condition.Tag != Types.Boolean) throw new TypeMismatchIssue(Types.Boolean, condition.Tag, node.Condition.RangePosition);
		Node? nodeBranch = condition.As<bool>().Content ? node.Then : node.Else;
		Value? result = nodeBranch?.Accept(this, location);
		if (result is Interruption) return result;
		return Value.Null;
	}

	public Value Evaluate(Scope location, WhileStatementNode node)
	{
		while (true)
		{
			Value condition = node.Condition.Accept(this, location);
			if (condition.Tag != Types.Boolean) throw new TypeMismatchIssue(Types.Boolean, condition.Tag, node.Condition.RangePosition);
			if (!condition.As<bool>().Content) break;
			Scope scope = location.GetSubscope("While");
			if (node.Body.Accept(this, scope) is Interruption interruption)
			{
				if (interruption.Signal is BreakSignal) break;
				if (interruption.Signal is ReturnSignal) return interruption;
			}
		}
		return Value.Null;
	}

	public Value Evaluate(Scope location, ForStatementNode node)
	{
		string typeName = ReadType(location, node.Type).Name;
		Value generator = node.Collection.Accept(this, location);
		if (location.TryReadClass(generator.Tag, out Class? type) && type.TryReadOperation($"[{Operators.Spread}]", [generator.Tag], out Operation? operation))
			generator = operation.Invoke([generator], location, node.RangePosition);

		while (true)
		{
			Value hasNext = generator.RunOperation("next", [], location, node.RangePosition);
			if (hasNext.Tag != Types.Boolean) throw new TypeMismatchIssue(Types.Boolean, hasNext.Tag, node.RangePosition);
			if (!hasNext.As<bool>().Content) break;
			Value current = generator.RunOperation("current", [], location, node.RangePosition);
			if (!TypeHelper.IsCompatible(typeName, current.Tag, location)) throw new TypeMismatchIssue(typeName, current.Tag, node.Collection.RangePosition);
			Scope scope = location.GetSubscope("ForIn");
			scope.TryRegisterVariable(node.Identifier.Name, typeName, current, false);
			if (node.Body.Accept(this, scope) is Interruption interruption)
			{
				if (interruption.Signal is BreakSignal) break;
				if (interruption.Signal is ReturnSignal) return interruption;
			}
		}
		return Value.Null;
	}

	public Value Evaluate(Scope location, BreakStatementNode node)
	{
		return new Interruption(new BreakSignal(node.RangePosition));
	}

	public Value Evaluate(Scope location, ContinueStatementNode node)
	{
		return new Interruption(new ContinueSignal(node.RangePosition));
	}

	public Value Evaluate(Scope location, FunctionNode node)
	{
		IdentifierNode nodeIdentifier = node.Identifier;
		HashSet<string> names = [];
		foreach (ParameterNode parameter in node.Parameters)
		{
			if (!names.Add(parameter.Identifier.Name)) throw new SymbolAlreadyDeclaredIssue(parameter.Identifier.Name, parameter.Identifier.RangePosition);
		}
		Parameter[] parameters = [.. node.Parameters.Select(parameter => new Parameter(parameter.Identifier.Name, ReadType(location, parameter.Type).Name))];
		Operation operation = new(parameters, ReadType(location, node.Result).Name, (arguments, caller, range) =>
		{
			if (!RuntimeHelpers.TryEnsureSufficientExecutionStack()) throw new CallDepthIssue(range);
			Scope scope = location.GetSubscope("Call");
			foreach ((Parameter parameter, Value argument) in parameters.Zip(arguments))
			{
				scope.TryRegisterVariable(parameter.Name, parameter.Type, argument);
			}
			if (node.Body.Accept(this, scope) is Interruption interruption)
			{
				if (interruption.Signal is ReturnSignal signal) return signal.Value;
				throw interruption.Signal;
			}
			return Value.Null;
		});
		if (!location.TryRegisterOverload(nodeIdentifier.Name, operation)) throw new SymbolAlreadyDeclaredIssue($"{nodeIdentifier.Name}{operation.Name}", nodeIdentifier.RangePosition);
		return Value.Null;
	}

	public Value Evaluate(Scope location, ParameterNode node)
	{
		return Value.Null;
	}

	public Value Evaluate(Scope location, ReturnNode node)
	{
		Value value = node.Value?.Accept(this, location) ?? Value.Null;
		return new Interruption(new ReturnSignal(node.RangePosition, value));
	}

	public Value Evaluate(Scope location, ImportNode node)
	{
		ValueNode source = node.Source;
		string name = source.Accept(this, location).As<string>().Content;
		if (!RuntimeBuilder.TryReadModule(name, out Module? module)) throw new SymbolNotFoundIssue(name, "Module", source.RangePosition);
		foreach (IdentifierNode member in node.Members)
		{
			if (!module.TryReadClass(member.Name, out Class? type, false)) throw new SymbolNotFoundIssue(member.Name, Types.Type, member.RangePosition);
			if (location.TryReadClass(member.Name, out Class? known, false) && known == type) continue;
			if (!location.TryRegisterClass(member.Name, type)) throw new SymbolAlreadyDeclaredIssue(member.Name, member.RangePosition);
		}
		return Value.Null;
	}
}
