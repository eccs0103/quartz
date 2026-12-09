using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Semantic;

public class EndOfInputIssue(Range<Position> range) : SemanticIssue("No input left to read", range);
