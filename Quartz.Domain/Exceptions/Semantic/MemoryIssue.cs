using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Semantic;

public class MemoryIssue(Range<Position> range) : SemanticIssue("Not enough memory for the result", range);
