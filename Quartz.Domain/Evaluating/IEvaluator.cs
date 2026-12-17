using Quartz.Domain.Parsing;

namespace Quartz.Domain.Evaluating;

public interface IEvaluator<in TContext, out TReturn>
{
	public TReturn Evaluate(TContext context, ValueNode node);
	public TReturn Evaluate(TContext context, StringNode node);
	public TReturn Evaluate(TContext context, IdentifierNode node);
	public TReturn Evaluate(TContext context, TemplateNode node);
	public TReturn Evaluate(TContext context, TagNode node);
	public TReturn Evaluate(TContext context, DataNode node);
	public TReturn Evaluate(TContext context, AssignmentNode node);
	public TReturn Evaluate(TContext context, ArrayNode node);
	public TReturn Evaluate(TContext context, IndexNode node);
	public TReturn Evaluate(TContext context, InvocationNode node);
	public TReturn Evaluate(TContext context, FieldNode node);
	public TReturn Evaluate(TContext context, UnaryOperatorNode node);
	public TReturn Evaluate(TContext context, BinaryOperatorNode node);
	public TReturn Evaluate(TContext context, LogicalOperatorNode node);
	public TReturn Evaluate(TContext context, BlockNode node);
	public TReturn Evaluate(TContext context, IfStatementNode node);
	public TReturn Evaluate(TContext context, WhileStatementNode node);
	public TReturn Evaluate(TContext context, ForStatementNode node);
	public TReturn Evaluate(TContext context, BreakStatementNode node);
	public TReturn Evaluate(TContext context, ContinueStatementNode node);
	public TReturn Evaluate(TContext context, OperationNode node);
	public TReturn Evaluate(TContext context, ParameterNode node);
	public TReturn Evaluate(TContext context, ReturnNode node);
	public TReturn Evaluate(TContext context, ImportNode node);
	public TReturn Evaluate(TContext context, ModuleNode node);
	public TReturn Evaluate(TContext context, TypeNode node);
}
