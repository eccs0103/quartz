using System.Reflection;
using System.Text;

namespace Quartz.Shared.Helpers;

public static class Source
{
	public static IEnumerable<string> ReadPrograms()
	{
		StringBuilder program = new();
		while (true)
		{
			string? line = Console.ReadLine();
			if (line == null) break;
			if (!string.IsNullOrWhiteSpace(line))
			{
				program.AppendLine(line);
				continue;
			}
			if (program.Length == 0) continue;
			yield return program.ToString();
			program.Clear();
		}
		if (program.Length > 0) yield return program.ToString();
	}

	public static string Fetch(string address)
	{
		if (Uri.TryCreate(address, UriKind.Absolute, out Uri? uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)) return ExternalFetch(uri);
		return File.ReadAllText(address);
	}

	public static string Fetch(Assembly assembly, string name)
	{
		using Stream stream = assembly.GetManifestResourceStream(name) ?? throw new FileNotFoundException($"'{name}' is not embedded.");
		using StreamReader reader = new(stream);
		return reader.ReadToEnd();
	}

	private static string ExternalFetch(Uri address)
	{
		using HttpClient client = new();
		return client.GetStringAsync(address).GetAwaiter().GetResult();
	}
}
