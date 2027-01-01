using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class ImportTests
{
	[Fact]
	public void Import_Modules_GiveTheirTypes()
	{
		Script.Run("from \"environment\" use { Console };\nfrom \"generators\" use { Random };\nDeveloper() { static main() Null { Console.write((-1).absolute()); Console.write(Random.shared().integer(0)); } }").ShouldPrint("1", "0");
	}

	[Fact]
	public void Import_TemplateType_GivesIt()
	{
		Script.Run("from \"environment\" use { Console };\nfrom \"containers\" use { List };\nDeveloper() { static main() Null { values List<Number> : List<Number>.new(); values.add(4); Console.write(values.get(0)); } }").ShouldPrint("4");
	}

	[Fact]
	public void Import_Repeated_IsAllowed()
	{
		Script.Run("from \"environment\" use { Console, Console };\nfrom \"environment\" use { Console };\nDeveloper() { static main() Null return Console.write(1); }").ShouldPrint("1");
	}

	[Fact]
	public void Import_Missing_TypeIsUnknown()
	{
		Script.Run("Developer() { static main() Null return Console.write(1); }").ShouldFail("Symbol 'Console' not found", 1, 41);
	}

	[Fact]
	public void Import_Random_IsNotBuiltIn()
	{
		Script.Run("from \"environment\" use { Console };\nDeveloper() { static main() Null return Console.write(Random.shared().integer(0)); }").ShouldFail("Symbol 'Random' not found", 2, 55);
	}

	[Theory]
	[InlineData("from \"nope\" use { Console };", "Module 'nope' not found", 6)]
	[InlineData("from \"@\" use { Number };", "Module '@' not found", 6)]
	[InlineData("from \"system\" use { Console };", "Module 'system' not found", 6)]
	[InlineData("from \"Environment\" use { Console };", "Module 'Environment' not found", 6)]
	[InlineData("from \"environment\" use { Nope };", "Type 'Nope' not found", 26)]
	[InlineData("from \"environment\" use { Iterator };", "Type 'Iterator' not found", 26)]
	[InlineData("from \"environment\" use { Number };", "Type 'Number' not found", 26)]
	public void Import_Unknown_IsRefused(string code, string message, int column)
	{
		Script.Run($"{code}\nDeveloper() {{ static main() Null {{ }} }}").ShouldFail(message, 1, column);
	}

	[Fact]
	public void Import_EachProgramStartsEmpty()
	{
		Script.Run("from \"environment\" use { Console };\nDeveloper() { static main() Null return Console.write(1); }").ShouldPrint("1");
		Script.Run("Developer() { static main() Null return Console.write(1); }").ShouldFail("Symbol 'Console' not found", 1, 41);
	}

	[Fact]
	public void Import_TypeNamedLikeImport_IsRefused()
	{
		Script.Run("from \"environment\" use { Console };\nConsole() { }\nDeveloper() { static main() Null { } }").ShouldFail("Symbol 'Console' is already declared", 2, 1);
	}

	[Theory]
	[InlineData("Number()")]
	[InlineData("Array<C>()")]
	public void Type_NamedLikeCoreType_IsRefused(string declaration)
	{
		string name = declaration.Split('<', '(')[0];
		Script.Run($"{declaration} {{ }}\nDeveloper() {{ static main() Null {{ }} }}").ShouldFail($"Symbol '{name}' is already declared", 1, 1);
	}

	[Fact]
	public void Type_NamedLikeTypeNotImported_IsAllowed()
	{
		Script.Run("from \"environment\" use { Console };\nfrom \"generators\" use { Permutation };\nRandom() { static new() Random return this(); }\nDeveloper() { static main() Null {\nConsole.write(Random.new());\n} }").ShouldPrint("[instance Random]");
	}
}
