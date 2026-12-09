using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Semantic;

public class NoCurrentValueIssue(Range<Position> range) : SemanticIssue("Sequence has no current value: call next() first", range);
