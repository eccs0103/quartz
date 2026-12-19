using System.Net;
using System.Net.Sockets;
using System.Text;
using Quartz.Shared.Helpers;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests.Helpers;

public sealed class SourceTests
{
	private static string[] ReadPrograms(string input)
	{
		TextReader reader = Console.In;
		Console.SetIn(new StringReader(input));
		try
		{
			return [.. Source.ReadPrograms().Select(program => program.ReplaceLineEndings("\n"))];
		}
		finally
		{
			Console.SetIn(reader);
		}
	}

	[Fact]
	public void ReadPrograms_EmptyLineEndsProgram()
	{
		ReadPrograms("a\nb\n\nc\n\n").ShouldBe(["a\nb\n", "c\n"]);
	}

	[Fact]
	public void ReadPrograms_BlankLinesBeforeProgram_AreSkipped()
	{
		ReadPrograms("\n  \n\t\na\n\n").ShouldBe(["a\n"]);
	}

	[Fact]
	public void ReadPrograms_EndOfInputWithoutEmptyLine_RunsLastProgram()
	{
		ReadPrograms("a\n\nb").ShouldBe(["a\n", "b\n"]);
	}

	[Fact]
	public void ReadPrograms_WhitespaceOnlyLine_EndsProgram()
	{
		ReadPrograms("a\n   \nb\n").ShouldBe(["a\n", "b\n"]);
	}

	[Fact]
	public void ReadPrograms_NoInput_GivesNothing()
	{
		ReadPrograms(string.Empty).ShouldBeEmpty();
	}

	[Fact]
	public void Fetch_File_ReadsIt()
	{
		string path = Path.GetTempFileName();
		try
		{
			File.WriteAllText(path, "main() Null { }");

			Source.Fetch(path).ShouldBe("main() Null { }");
		}
		finally
		{
			File.Delete(path);
		}
	}

	[Fact]
	public void Fetch_MissingFile_Throws()
	{
		Should.Throw<FileNotFoundException>(() => Source.Fetch(Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.qrz")));
	}

	[Fact]
	public void Fetch_SecureWebAddress_GoesToTheWeb()
	{
		Should.Throw<HttpRequestException>(() => Source.Fetch("https://localhost:1/script.qrz"));
	}

	[Fact]
	public async Task Fetch_WebAddress_DownloadsIt()
	{
		TcpListener probe = new(IPAddress.Loopback, 0);
		probe.Start();
		if (!(probe.LocalEndpoint is IPEndPoint endpoint)) throw new InvalidOperationException("IP endpoint expected.");
		int port = endpoint.Port;
		probe.Stop();
		using HttpListener listener = new();
		listener.Prefixes.Add($"http://localhost:{port}/");
		listener.Start();
		Task serving = Task.Run(async () =>
		{
			HttpListenerContext context = await listener.GetContextAsync();
			byte[] body = Encoding.UTF8.GetBytes("main() Null { }");
			await context.Response.OutputStream.WriteAsync(body);
			context.Response.Close();
		});

		string code = Source.Fetch($"http://localhost:{port}/script.qrz");

		await serving;
		code.ShouldBe("main() Null { }");
	}
}
