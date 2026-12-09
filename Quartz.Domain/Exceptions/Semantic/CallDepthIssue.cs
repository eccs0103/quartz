using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Semantic;

public class CallDepthIssue(Range<Position> range) : SemanticIssue("Call stack is too deep", range);
