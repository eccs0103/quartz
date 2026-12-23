using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Exceptions;

public abstract class Issue(string message, Range<Position> range) : Exception
{
	public Range<Position> Range { get; } = range;
	private Range<Position> Place { get; set; } = range;
	private List<Call> Calls { get; } = [];
	public virtual string Type => Types.Error;
	public override string Message => $"{message} at {Range.Begin}";

	public bool Leave(Origin origin, Range<Position> call)
	{
		Calls.Add(new Call(origin, Place));
		Place = call;
		return false;
	}

	public string Describe(string script)
	{
		List<string> lines = [$"{Type}: {message}"];
		if (Calls.Count == 0) lines.Add($"    at {script} ({Place.Begin})");
		int index = 0;
		while (index < Calls.Count)
		{
			int count = 1;
			while (index + count < Calls.Count && Calls[index + count] == Calls[index]) count++;
			lines.Add(Calls[index].Describe(script));
			if (count == 2) lines.Add("    [previous line repeated 1 more time]");
			if (count > 2) lines.Add($"    [previous line repeated {count - 1} more times]");
			index += count;
		}
		return string.Join(Environment.NewLine, lines);
	}

	private record Call(Origin Origin, Range<Position> Range)
	{
		public string Describe(string script)
		{
			return $"    at {Origin.Describe(script)} ({Range.Begin})";
		}
	}
}
