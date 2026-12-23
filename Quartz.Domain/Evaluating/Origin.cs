using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Evaluating;

public record Origin(string Module, string Operation)
{
	public string Describe(string script)
	{
		if (Module == Modules.Workspace) return $"{script}, {Operation}";
		return $"{Module}.qrz, {Operation}";
	}
}
