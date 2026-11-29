using Quartz.Domain.Exceptions;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Evaluating;

public class Interruption(Issue signal) : Value(Types.Null, Empty)
{
	public Issue Signal { get; } = signal;
}
