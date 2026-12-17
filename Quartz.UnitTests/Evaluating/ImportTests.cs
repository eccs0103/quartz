using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class ImportTests
{
	[Fact]
	public void Import_System_GivesItsTypes()
	{
		Script.Run("from \"system\" use { Console, Random };\nDeveloper() { static main() Null { Console.write((-1).absolute()); Console.write(Random.shared().integer(0)); } }").ShouldPrint("1", "0");
	}

	[Fact]
	public void Import_Repeated_IsAllowed()
	{
		Script.Run("from \"system\" use { Console, Console };\nfrom \"system\" use { Console };\nDeveloper() { static main() Null Console.write(1); }").ShouldPrint("1");
	}

	[Fact]
	public void Import_Missing_TypeIsUnknown()
	{
		Script.Run("Developer() { static main() Null Console.write(1); }").ShouldFail("Variable 'Console' not found", 1, 34);
	}

	[Fact]
	public void Import_Iterator_IsBuiltInWithoutImport()
	{
		Script.Run("from \"system\" use { Console };\nDeveloper() { static main() Null Console.write(Random.shared().integer(0)); }").ShouldFail("Variable 'Random' not found", 2, 48);
	}

	[Theory]
	[InlineData("from \"nope\" use { Console };", "Module 'nope' not found", 6)]
	[InlineData("from \"@\" use { Number };", "Module '@' not found", 6)]
	[InlineData("from \"System\" use { Console };", "Module 'System' not found", 6)]
	[InlineData("from \"system\" use { Nope };", "Type 'Nope' not found", 21)]
	[InlineData("from \"system\" use { Iterator };", "Type 'Iterator' not found", 21)]
	[InlineData("from \"system\" use { Number };", "Type 'Number' not found", 21)]
	public void Import_Unknown_IsRefused(string code, string message, int column)
	{
		Script.Run($"{code}\nDeveloper() {{ static main() Null {{ }} }}").ShouldFail(message, 1, column);
	}

	[Fact]
	public void Import_EachProgramStartsEmpty()
	{
		Script.Run("from \"system\" use { Console };\nDeveloper() { static main() Null Console.write(1); }").ShouldPrint("1");
		Script.Run("Developer() { static main() Null Console.write(1); }").ShouldFail("Variable 'Console' not found", 1, 34);
	}

	[Fact]
	public void Import_TypeNamedLikeImport_IsRefused()
	{
		Script.Run("from \"system\" use { Console };\nConsole() { }\nDeveloper() { static main() Null { } }").ShouldFail("Symbol 'Console' is already declared", 2, 1);
	}
}
