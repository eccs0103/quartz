using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class ImportTests
{
	[Fact]
	public void Import_System_GivesItsTypes()
	{
		Script.Run("from \"system\" use { Console, Random };\nmain() Null { Console.write((-1).absolute()); Console.write(Random.shared().integer(0)); }").ShouldPrint("1", "0");
	}

	[Fact]
	public void Import_Repeated_IsAllowed()
	{
		Script.Run("from \"system\" use { Console, Console };\nfrom \"system\" use { Console };\nmain() Null Console.write(1);").ShouldPrint("1");
	}

	[Fact]
	public void Import_Missing_TypeIsUnknown()
	{
		Script.Run("main() Null Console.write(1);").ShouldFail("Variable 'Console' not found", 1, 13);
	}

	[Fact]
	public void Import_Iterator_IsBuiltInWithoutImport()
	{
		Script.Run("from \"system\" use { Console };\nmain() Null Console.write(Random.shared().integer(0));").ShouldFail("Variable 'Random' not found", 2, 27);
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
		Script.Run($"{code}\nmain() Null {{ }}").ShouldFail(message, 1, column);
	}

	[Fact]
	public void Import_EachProgramStartsEmpty()
	{
		Script.Run("from \"system\" use { Console };\nmain() Null Console.write(1);").ShouldPrint("1");
		Script.Run("main() Null Console.write(1);").ShouldFail("Variable 'Console' not found", 1, 13);
	}

	[Fact]
	public void Import_DataNamedLikeImport_IsRefused()
	{
		Script.Run("from \"system\" use { Console };\nConsole Number : 1;\nmain() Null { }").ShouldFail("Symbol 'Console' is already declared", 2, 1);
	}
}
