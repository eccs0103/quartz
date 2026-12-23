using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Semantic;

public class CircularBaseIssue(string name, Range<Position> range) : SemanticIssue($"Type '{name}' comes from itself", range)
{
	public string Name { get; } = name;

	public static void Ensure(Class type, Range<Position> range)
	{
		HashSet<Class> ancestors = [];
		for (Class? ancestor = type; ancestor != null; ancestor = ancestor.Base)
		{
			if (!ancestors.Add(ancestor)) throw new CircularBaseIssue(ancestor.Name, range);
		}
	}
}
