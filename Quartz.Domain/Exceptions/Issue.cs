using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions;

public abstract class Issue(string message, Range<Position> range) : Exception
{
	public Range<Position> Range { get; } = range;
	public override string Message => $"{message} at {Range.Begin}";
}
