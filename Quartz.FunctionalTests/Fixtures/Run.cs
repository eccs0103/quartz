using System.Text;

namespace Quartz.FunctionalTests.Fixtures;

public record Run(int Exit, byte[] Bytes, string Error)
{
	public string Output => Encoding.UTF8.GetString(Bytes).ReplaceLineEndings("\n");
}
