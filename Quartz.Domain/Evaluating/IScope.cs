using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public interface IScope
{
	string Source { get; }

	bool TryRead(Tag tag, [NotNullWhen(true)] out Class? type);

	bool TryRead(string name, [NotNullWhen(true)] out Template? template);

	IEnumerable<Variable> ScanVisible();
}
