using System.Diagnostics;
using System.Text;

namespace Quartz.FunctionalTests.Fixtures;

public static class Command
{
	private static string Host { get; } = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet";
	private static string Program { get; } = Path.Combine(AppContext.BaseDirectory, "Quartz.Presentation.dll");

	public static Run Start(string[] arguments, string input, string folder)
	{
		ProcessStartInfo information = new(Host);
		information.ArgumentList.Add(Program);
		foreach (string argument in arguments) information.ArgumentList.Add(argument);
		information.WorkingDirectory = folder;
		information.RedirectStandardInput = true;
		information.RedirectStandardOutput = true;
		information.RedirectStandardError = true;
		information.UseShellExecute = false;
		using Process process = Process.Start(information) ?? throw new InvalidOperationException("Quartz did not start.");
		using MemoryStream output = new();
		using MemoryStream error = new();
		Task copying1 = process.StandardOutput.BaseStream.CopyToAsync(output);
		Task copying2 = process.StandardError.BaseStream.CopyToAsync(error);
		byte[] bytes = new UTF8Encoding(false).GetBytes(input);
		process.StandardInput.BaseStream.Write(bytes);
		process.StandardInput.Close();
		if (!process.WaitForExit(TimeSpan.FromMinutes(1)))
		{
			process.Kill(true);
			throw new TimeoutException("Quartz did not stop within a minute.");
		}
		Task.WaitAll(copying1, copying2);
		return new Run(process.ExitCode, output.ToArray(), Encoding.UTF8.GetString(error.ToArray()).ReplaceLineEndings("\n"));
	}

	public static Run Start(params string[] arguments)
	{
		return Start(arguments, string.Empty, Path.GetTempPath());
	}
}
