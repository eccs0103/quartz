namespace Quartz.Domain.Evaluating;

public record Signature(string Name, Tag[] Parameters, IScope Scope);
