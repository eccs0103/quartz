using Quartz.Domain.Evaluating;
using Quartz.Domain.Parsing;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Semantic;

public class SymbolAlreadyDeclaredIssue(string name, Range<Position> range) : SemanticIssue($"Symbol '{name}' is already declared", range)
{
	public string Name { get; } = name;

	public static void Ensure(IEnumerable<IdentifierNode> declared)
	{
		HashSet<string> names = [];
		foreach (IdentifierNode node in declared)
		{
			if (!names.Add(node.Name)) throw new SymbolAlreadyDeclaredIssue(node.Name, node.Range);
		}
	}

	public static void Ensure(Class type, IEnumerable<IdentifierNode> declared)
	{
		if (type.Base == null) return;
		foreach (IdentifierNode node in declared)
		{
			if (type.Base.Prototype.TryRead(node.Name, out Variable? _)) throw new SymbolAlreadyDeclaredIssue(node.Name, node.Range);
		}
	}
}
