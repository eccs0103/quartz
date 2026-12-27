namespace Quartz.Domain.Parsing;

public interface IVisitor<in TContext, out TReturn>
{
	public TReturn Visit(TContext context, ValueNode node);
	public TReturn Visit(TContext context, StringNode node);
	public TReturn Visit(TContext context, IdentifierNode node);
	public TReturn Visit(TContext context, TemplateNode node);
	public TReturn Visit(TContext context, TagNode node);
	public TReturn Visit(TContext context, DataNode node);
	public TReturn Visit(TContext context, AssignmentNode node);
	public TReturn Visit(TContext context, ArrayNode node);
	public TReturn Visit(TContext context, IndexNode node);
	public TReturn Visit(TContext context, InvocationNode node);
	public TReturn Visit(TContext context, FieldNode node);
	public TReturn Visit(TContext context, UnaryOperatorNode node);
	public TReturn Visit(TContext context, BinaryOperatorNode node);
	public TReturn Visit(TContext context, LogicalOperatorNode node);
	public TReturn Visit(TContext context, BlockNode node);
	public TReturn Visit(TContext context, IfStatementNode node);
	public TReturn Visit(TContext context, WhileStatementNode node);
	public TReturn Visit(TContext context, ForStatementNode node);
	public TReturn Visit(TContext context, BreakStatementNode node);
	public TReturn Visit(TContext context, ContinueStatementNode node);
	public TReturn Visit(TContext context, OperationNode node);
	public TReturn Visit(TContext context, ParameterNode node);
	public TReturn Visit(TContext context, ReturnStatementNode node);
	public TReturn Visit(TContext context, ThrowStatementNode node);
	public TReturn Visit(TContext context, ImportNode node);
	public TReturn Visit(TContext context, ModuleNode node);
	public TReturn Visit(TContext context, TypeNode node);
}
