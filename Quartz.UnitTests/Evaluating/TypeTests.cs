using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class TypeTests
{
	private const string Imports = "from \"system\" use { Console };\n";
	private const string Counter = "Counter(count Number) {\nstatic start(count Number) Counter return this(count);\n_count Number : count;\ncount() Number return this._count;\nincrease() Null this._count : this._count + 1;\n}\n";

	[Fact]
	public void Builder_MakesValue()
	{
		Script.Run($"{Imports}{Counter}Developer() {{\nstatic main() Null {{ counter Counter : Counter.start(3); counter.increase(); Console.write(counter.count()); }}\n}}").ShouldPrint("4");
	}

	[Fact]
	public void Values_KeepTheirOwnData()
	{
		Script.Run($"{Imports}{Counter}Developer() {{\nstatic main() Null {{ first Counter : Counter.start(1); second Counter : Counter.start(5); first.increase(); Console.write(first.count()); Console.write(second.count()); }}\n}}").ShouldPrint("2", "5");
	}

	[Fact]
	public void Type_UsedAboveItsDeclaration_Works()
	{
		Script.Run($"{Imports}Developer() {{\nstatic main() Null Console.write(Counter.start(7).count());\n}}\n{Counter}").ShouldPrint("7");
	}

	[Fact]
	public void Constructor_OutsideType_IsRefused()
	{
		Script.Run($"{Imports}{Counter}Developer() {{\nstatic main() Null Counter(3);\n}}").ShouldFail("Symbol 'Counter' is not accessible", 9, 20);
	}

	[Fact]
	public void Data_OutsideType_IsRefused()
	{
		Script.Run($"{Imports}{Counter}Developer() {{\nstatic main() Null Console.write(Counter.start(1)._count);\n}}").ShouldFail("Symbol '_count' is not accessible", 9, 51);
	}

	[Fact]
	public void DataWrite_OutsideType_IsRefused()
	{
		Script.Run($"{Imports}{Counter}Developer() {{\nstatic main() Null Counter.start(1)._count : 5;\n}}").ShouldFail("Symbol '_count' is not accessible", 9, 37);
	}

	[Fact]
	public void DataWrite_WrongType_IsRefused()
	{
		Script.Run($"{Imports}Box() {{\nstatic make() Box return this();\nvalue Number : 1;\nbreak_it() Null this.value : \"a\";\n}}\nDeveloper() {{\nstatic main() Null Box.make().break_it();\n}}").ShouldFail("Expected type 'Number', but got 'String'", 5, 17);
	}

	[Fact]
	public void This_InStatic_IsTheType()
	{
		Script.Run($"{Imports}Pair() {{\nstatic make() Pair return this();\nstatic twice() Pair return this.make();\nname() String return \"pair\";\n}}\nDeveloper() {{\nstatic main() Null Console.write(Pair.twice().name());\n}}").ShouldPrint("pair");
	}

	[Fact]
	public void Data_WithoutValue_MustBeOptional()
	{
		Script.Run($"{Imports}Box() {{\nstatic make() Box return this();\nvalue Number;\n}}\nDeveloper() {{\nstatic main() Null Box.make();\n}}").ShouldFail("Variable 'value' must be initialized", 4, 1);
	}

	[Fact]
	public void Data_Optional_StartsNull()
	{
		Script.Run($"{Imports}Box() {{\nstatic make() Box return this();\nvalue Number?;\nread() Number? return this.value;\n}}\nDeveloper() {{\nstatic main() Null Console.write(Box.make().read());\n}}").ShouldPrint("null");
	}

	[Fact]
	public void Child_GivesParentItsValues()
	{
		Script.Run($"{Imports}{Counter}BigCounter(size Number) from Counter(size * 10) {{\nstatic start(size Number) BigCounter return this(size);\ndoubled() Number return this._count * 2;\n}}\nDeveloper() {{\nstatic main() Null {{ counter BigCounter : BigCounter.start(2); counter.increase(); Console.write(counter.count()); Console.write(counter.doubled()); }}\n}}").ShouldPrint("21", "42");
	}

	[Fact]
	public void Child_DataNamedLikeParentData_IsRefused()
	{
		Script.Run($"{Imports}{Counter}BigCounter(size Number) from Counter(size) {{\nstatic start(size Number) BigCounter return this(size);\n_count Number : size;\n}}\nDeveloper() {{\nstatic main() Null BigCounter.start(1);\n}}").ShouldFail("Symbol '_count' is already declared", 10, 1);
	}

	[Fact]
	public void Parent_CannotBuildChild()
	{
		Script.Run($"{Imports}Parent() {{\nstatic child() Child return Child();\n}}\nChild() from Parent() {{ }}\nDeveloper() {{\nstatic main() Null Parent.child();\n}}").ShouldFail("Symbol 'Child' is not accessible", 3, 29);
	}

	[Fact]
	public void Child_ReplacesOperation_ThroughParentValue()
	{
		Script.Run($"{Imports}{Counter}Loud(count Number) from Counter(count) {{\nstatic start(count Number) Loud return this(count);\ncount() Number return 100;\n}}\nDeveloper() {{\nstatic main() Null {{ counter Counter : Loud.start(1); Console.write(counter.count()); }}\n}}").ShouldPrint("100");
	}

	[Fact]
	public void Child_OfBuiltInType_ReplacesOperation()
	{
		Script.Run($"{Imports}Integer(value Number) from Number(value) {{\nstatic of(value Number) Integer return this(value);\nto_string() String return \"integer\";\n}}\nDeveloper() {{\nstatic main() Null {{ number Number : Integer.of(3); Console.write(number.to_string()); }}\n}}").ShouldPrint("integer");
	}

	[Fact]
	public void Child_OfBuiltInType_UsesParentOperations()
	{
		Script.Run($"{Imports}Meters(value Number) from Number(value) {{\nstatic of(value Number) Meters return this(value);\n}}\nDeveloper() {{\nstatic main() Null {{ length Meters : Meters.of(5); Console.write(length + 1); Console.write(1 + length); Console.write(length.clamp(0, 3)); }}\n}}").ShouldPrint("6", "6", "3");
	}

	[Fact]
	public void Type_DeclaredTwice_IsRefused()
	{
		Script.Run("Box() { }\nBox() { }\nDeveloper() { static main() Null { } }").ShouldFail("Symbol 'Box' is already declared", 2, 1);
	}
}
