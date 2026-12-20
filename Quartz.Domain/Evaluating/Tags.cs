using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Evaluating;

public static class Tags
{
	public static Tag Any { get; } = new(Types.Any);
	public static Tag Null { get; } = new(Types.Null);
	public static Tag Boolean { get; } = new(Types.Boolean);
	public static Tag Number { get; } = new(Types.Number);
	public static Tag Character { get; } = new(Types.Character);
	public static Tag String { get; } = new(Types.String);
	public static Tag Function { get; } = new(Types.Function);
	public static Tag Type { get; } = new(Types.Type);
	public static Tag Template { get; } = new(Types.Template);
	public static Tag Error { get; } = new(Types.Error);
	public static Tag Random { get; } = new(Types.Random);
}
