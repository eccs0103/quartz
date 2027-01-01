using System.Text.RegularExpressions;
using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class TypeTests
{
	private const string Imports = "from \"environment\" use { Console };\n";
	private const string Counter = "Counter(count Number) {\nstatic start(count Number) Counter return this(count);\n_count Number : count;\ncount() Number return this._count;\nincrease() Null return this._count : this._count + 1;\n}\n";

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
		Script.Run($"{Imports}Developer() {{\nstatic main() Null return Console.write(Counter.start(7).count());\n}}\n{Counter}").ShouldPrint("7");
	}

	[Fact]
	public void Constructor_OutsideType_IsRefused()
	{
		Script.Run($"{Imports}{Counter}Developer() {{\nstatic main() Null return Counter(3);\n}}").ShouldFail("Symbol 'Counter' is not accessible", 9, 27);
	}

	[Fact]
	public void Data_OutsideType_IsRefused()
	{
		Script.Run($"{Imports}{Counter}Developer() {{\nstatic main() Null return Console.write(Counter.start(1)._count);\n}}").ShouldFail("Symbol '_count' is not accessible", 9, 58);
	}

	[Fact]
	public void DataWrite_OutsideType_IsRefused()
	{
		Script.Run($"{Imports}{Counter}Developer() {{\nstatic main() Null return Counter.start(1)._count : 5;\n}}").ShouldFail("Symbol '_count' is not accessible", 9, 44);
	}

	[Fact]
	public void DataWrite_WrongType_IsRefused()
	{
		Script.Run($"{Imports}Box() {{\nstatic make() Box return this();\nvalue Number : 1;\nbreak_it() Null return this.value : \"a\";\n}}\nDeveloper() {{\nstatic main() Null return Box.make().break_it();\n}}").ShouldFail("Expected type 'Number', but got 'String'", 5, 24);
	}

	[Fact]
	public void This_InStatic_IsTheType()
	{
		Script.Run($"{Imports}Pair() {{\nstatic make() Pair return this();\nstatic twice() Pair return this.make();\nname() String return \"pair\";\n}}\nDeveloper() {{\nstatic main() Null return Console.write(Pair.twice().name());\n}}").ShouldPrint("pair");
	}

	[Fact]
	public void Data_WithoutValue_MustBeOptional()
	{
		Script.Run($"{Imports}Box() {{\nstatic make() Box return this();\nvalue Number;\n}}\nDeveloper() {{\nstatic main() Null return Box.make();\n}}").ShouldFail("Data 'value' must be initialized", 4, 1);
	}

	[Fact]
	public void Data_Optional_StartsNull()
	{
		Script.Run($"{Imports}Box() {{\nstatic make() Box return this();\nvalue Number?;\nread() Number? return this.value;\n}}\nDeveloper() {{\nstatic main() Null return Console.write(Box.make().read());\n}}").ShouldPrint("null");
	}

	[Fact]
	public void Child_GivesParentItsValues()
	{
		Script.Run($"{Imports}{Counter}BigCounter(size Number) from Counter(size * 10) {{\nstatic start(size Number) BigCounter return this(size);\ndoubled() Number return this._count * 2;\n}}\nDeveloper() {{\nstatic main() Null {{ counter BigCounter : BigCounter.start(2); counter.increase(); Console.write(counter.count()); Console.write(counter.doubled()); }}\n}}").ShouldPrint("21", "42");
	}

	[Fact]
	public void Child_DataNamedLikeParentData_IsRefused()
	{
		Script.Run($"{Imports}{Counter}BigCounter(size Number) from Counter(size) {{\nstatic start(size Number) BigCounter return this(size);\n_count Number : size;\n}}\nDeveloper() {{\nstatic main() Null return BigCounter.start(1);\n}}").ShouldFail("Symbol '_count' is already declared", 10, 1);
	}
	[Fact]
	public void Child_DataNamedLikeParentData_IsRefusedWhenNeverBuilt()
	{
		Script.Run($"{Imports}{Counter}BigCounter(size Number) from Counter(size) {{\nstatic start(size Number) BigCounter return this(size);\n_count Number : size;\n}}\nDeveloper() {{\nstatic main() Null {{ }}\n}}").ShouldFail("Symbol '_count' is already declared", 10, 1);
	}

	[Theory]
	[InlineData("A() from Missing() { }", "Type 'Missing' not found")]
	[InlineData("Box<C>() { }\nA() from Box() { }", "Expected type 'Type', but got 'Template'")]
	[InlineData("Box<C>() { }\nA() from Box<Number, Number>() { }", "'Box' expects 1 argument(s), but got 2")]
	[InlineData("A() { count Number; }", "Data 'count' must be initialized")]
	public void Type_WrongDeclaration_IsRefusedWhenNeverUsed(string types, string message)
	{
		Script.Run($"{types}\nDeveloper() {{\nstatic main() Null {{ }}\n}}").ShouldFail(message);
	}

	[Fact]
	public void Child_AsGeneric_KeepsItsOperations()
	{
		Script.Run($"{Imports}from \"containers\" use {{ List }};\nPage(value Number) from Number(value) {{\nstatic new(value Number) Page return this(value);\nis_integer() Boolean return false;\n}}\nDeveloper() {{\nstatic main() Null {{\nlist List<Page> : List<Page>.new();\nlist.add(Page.new(5));\nConsole.write(list.get(Page.new(0)));\n}}\n}}").ShouldFail("Index 0 is out of range [0 - 1)");
	}

	[Theory]
	[InlineData("list List<Number> : List<Number>.new();\nlist.add(Meters.new(3));\nConsole.write(list.get(0));")]
	[InlineData("stack Stack<Number> : Stack<Number>.new();\nstack.push(Meters.new(3));\nConsole.write(stack.pop());")]
	public void Child_InsideBuiltInTemplate_KeepsItsOperations(string statements)
	{
		Script.Run($"{Imports}from \"containers\" use {{ List, Stack }};\nMeters(value Number) from Number(value) {{\nstatic new(value Number) Meters return this(value);\nto_string() String return \"meters\";\n}}\nDeveloper() {{\nstatic main() Null {{\n{statements}\n}}\n}}").ShouldPrint("meters");
	}

	[Fact]
	public void Parent_CannotBuildChild()
	{
		Script.Run($"{Imports}Parent() {{\nstatic child() Child return Child();\n}}\nChild() from Parent() {{ }}\nDeveloper() {{\nstatic main() Null return Parent.child();\n}}").ShouldFail("Symbol 'Child' is not accessible", 3, 29);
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

	[Theory]
	[InlineData("Console.write(Foo.name());")]
	[InlineData("item Type : Foo;\nConsole.write(item.name());")]
	[InlineData("item Any : Foo;\nConsole.write(item.name());")]
	public void StaticOperation_OfTypeValue_IsFoundForEveryDeclaration(string code)
	{
		Script.Run($"{Imports}Foo() {{\nstatic name() String return \"static name\";\n}}\nDeveloper() {{\nstatic main() Null {{\n{code}\n}}\n}}").ShouldPrint("static name");
	}

	[Theory]
	[InlineData("Circle.to_string()")]
	[InlineData("\"{Circle}\"")]
	[InlineData("Circle")]
	public void Text_OfTypeValue_IsItsStaticText(string expression)
	{
		Script.Run($"{Imports}Circle() {{\nstatic to_string() String return \"a round shape\";\nto_string() String return \"one circle\";\n}}\nDeveloper() {{\nstatic main() Null {{\nConsole.write({expression});\n}}\n}}").ShouldPrint("a round shape");
	}

	[Theory]
	[InlineData("Error")]
	[InlineData("Any")]
	[InlineData("Nullable<Error>")]
	public void Error_StaysAnErrorForEveryDeclaration(string declared)
	{
		Script.Run($"{Imports}Developer() {{\nstatic main() Null {{\nitem {declared} : Error.new(\"boom\");\nlist Array<Error> : [Error.new(\"boom\")];\nConsole.write(item);\nConsole.write(item.message());\nConsole.write(list[0].message());\n}}\n}}").ShouldPrint("boom", "boom", "boom");
	}

	// Native may never stand in the way of a language feature. When a new feature turns this red, fix how a call finds its operation; if that cannot be done, the operations it breaks become boxed.
	[Theory]
	[InlineData("Number", "7", "true")]
	[InlineData("Number", "7", "false")]
	[InlineData("Boolean", "true", "true")]
	[InlineData("Character", "'a'", "true")]
	[InlineData("Character", "'a'", "false")]
	[InlineData("String", "\"ab\"", "true")]
	[InlineData("String", "\"ab\"", "false")]
	public void Child_OfBuiltInType_ReplacesEveryOperation(string type, string value, string answer)
	{
		Dictionary<string, string> samples = new() { { "Number", "1" }, { "Character", "'b'" }, { "String", "\"b\"" } };
		Dictionary<string, string> answers = new() { { "Number", "555" }, { "Character", "'Z'" }, { "String", "\"child\"" }, { "Boolean", answer }, { "Nullable<Number>", "555" }, { "Array<String>", "[\"child\"]" } };
		string header = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Evaluating", "Headers", "global.header.qrz")).ReplaceLineEndings("\n");
		string members = Regex.Match(header, $@"^{type}\(.*\{{\n((?:\t.*\n)+)\}}", RegexOptions.Multiline).Groups[1].Value;
		List<string> operations = [];
		List<string> calls = [];
		List<string> expected = [];
		foreach (Match match in Regex.Matches(members, @"^\t(\w+)\((.*)\) (\S+);$", RegexOptions.Multiline))
		{
			string name = match.Groups[1].Value;
			string result = match.Groups[3].Value;
			IEnumerable<string> arguments = Regex.Matches(match.Groups[2].Value, @"\w+ (\w+)").Select(parameter => samples[parameter.Groups[1].Value]);
			operations.Add($"{name}({match.Groups[2].Value}) {result} return {answers[result]};");
			calls.Add($"Console.write(item.{name}({string.Join(", ", arguments)}));");
			expected.Add(answers[result].Replace("\"", "").Trim('\''));
		}
		Assert.NotEmpty(expected);
		Script.Run($"{Imports}Child(value {type}) from {type}(value) {{\nstatic new(value {type}) Child return this(value);\n{string.Join("\n", operations)}\n}}\nDeveloper() {{\nstatic main() Null {{\nitem {type} : Child.new({value});\n{string.Join("\n", calls)}\n}}\n}}").ShouldPrint([.. expected]);
	}

	[Fact]
	public void Child_OfBuiltInType_UsesParentOperations()
	{
		Script.Run($"{Imports}Meters(value Number) from Number(value) {{\nstatic of(value Number) Meters return this(value);\n}}\nDeveloper() {{\nstatic main() Null {{ length Meters : Meters.of(5); Console.write(length + 1); Console.write(1 + length); Console.write(length.clamp(0, 3)); }}\n}}").ShouldPrint("6", "6", "3");
	}

	[Fact]
	public void Child_OfToolType_CanBeBuilt()
	{
		Script.Run("from \"environment\" use { Console };\nScreen() from Console() {\nstatic new() Screen return this();\nto_string() String return \"screen\";\n}\nDeveloper() {\nstatic main() Null {\nConsole.write(Screen.new());\n}\n}").ShouldPrint("screen");
	}

	[Theory]
	[InlineData("_x Foo : 1;", 12)]
	[InlineData("static _x Foo : 1;", 19)]
	public void Data_OfUnknownType_FailsBeforeRunning(string data, int column)
	{
		Script.Run($"{Imports}Box() {{ {data} }}\nDeveloper() {{\nstatic main() Null return Console.write(1);\n}}").ShouldFail("Type 'Foo' not found", 2, column);
	}

	[Fact]
	public void Type_DeclaredTwice_IsRefused()
	{
		Script.Run("Box() { }\nBox() { }\nDeveloper() { static main() Null { } }").ShouldFail("Symbol 'Box' is already declared", 2, 1);
	}

	[Fact]
	public void Template_NamesItself_Runs()
	{
		Script.Run($"{Imports}Node<C>(content C, next Nullable<Node<C>>) {{\n_content C : content;\n_next Nullable<Node<C>> : next;\nstatic of(content C) Node<C> return this(content, null);\nstatic of(content C, next Node<C>) Node<C> return this(content, next);\ncontent() C return this._content;\nnext() Nullable<Node<C>> return this._next;\n}}\nDeveloper() {{\nstatic main() Null {{ current Nullable<Node<Number>> : Node<Number>.of(1, Node<Number>.of(2, Node<Number>.of(3))); while (current != null) {{ Console.write(current.content()); current : current.next(); }} words Node<String> : Node<String>.of(\"a\"); Console.write(words.content()); }}\n}}").ShouldPrint("1", "2", "3", "a");
	}

	[Fact]
	public void Template_TwoGenerics_SwapsOrder()
	{
		Script.Run($"{Imports}Pair<F, S>(first F, second S) {{\n_first F : first;\n_second S : second;\nstatic of(first F, second S) Pair<F, S> return this(first, second);\nfirst() F return this._first;\nswap() Pair<S, F> return Pair<S, F>.of(this._second, this._first);\n}}\nDeveloper() {{\nstatic main() Null {{ pair Pair<String, Number> : Pair<String, Number>.of(\"age\", 30); swapped Pair<Number, String> : pair.swap(); Console.write(\"{{pair.first()}} {{swapped.first()}}\"); }}\n}}").ShouldPrint("age 30");
	}

	[Fact]
	public void Template_ExtendsTemplate_PassesItsGeneric()
	{
		Script.Run($"{Imports}Box<C>(content C) {{\n_content C : content;\ncontent() C return this._content;\n}}\nLabeled<C>(label String, content C) from Box<C>(content) {{\n_label String : label;\nstatic of(label String, content C) Labeled<C> return this(label, content);\nlabel() String return this._label;\n}}\nDeveloper() {{\nstatic main() Null {{ price Labeled<Number> : Labeled<Number>.of(\"price\", 25); box Box<Number> : price; Console.write(\"{{price.label()}} {{box.content()}}\"); }}\n}}").ShouldPrint("price 25");
	}

	[Fact]
	public void Template_WrongContent_IsRefused()
	{
		Script.Run("Node<C>(content C) {\n_content C : content;\nstatic of(content C) Node<C> return this(content);\n}\nDeveloper() {\nstatic main() Null { numbers Node<Number> : Node<Number>.of(\"a\"); }\n}").ShouldFail("No overload for 'Node<Number>.of' matches arguments (String)", 6, 45);
	}

	[Fact]
	public void Template_WrongArgumentCount_IsRefused()
	{
		Script.Run("Box<C>(content C) { }\nDeveloper() {\nstatic main() Null { box Box<Number, String> : null; }\n}").ShouldFail("'Box' expects 1 argument(s), but got 2", 3, 26);
	}

	[Fact]
	public void StaticData_KeepsOneValuePerType()
	{
		Script.Run($"{Imports}Counter(count Number) {{\nstatic _made Number : 0;\nstatic _shared Counter : this(100);\n_count Number : count;\nstatic new(count Number) Counter {{ this._made : this._made + 1; return this(count); }}\nstatic shared() Counter return this._shared;\nstatic made() Number return this._made;\ncount() Number return this._count;\n}}\nDeveloper() {{\nstatic main() Null {{ Counter.new(1); Counter.new(2); Console.write(Counter.made()); Console.write(Counter.shared().count()); Console.write(Counter.shared() = Counter.shared()); }}\n}}").ShouldPrint("2", "100", "true");
	}

	[Fact]
	public void StaticData_OutsideType_IsRefused()
	{
		Script.Run("Box() {\nstatic _size Number : 1;\n}\nDeveloper() {\nstatic main() Null return Box._size;\n}").ShouldFail("Symbol '_size' is not accessible", 5, 31);
	}

	[Fact]
	public void StaticData_WithoutValue_MustBeOptional()
	{
		Script.Run("Box() {\nstatic _size Number;\n}\nDeveloper() { static main() Null { } }").ShouldFail("Data '_size' must be initialized", 2, 8);
	}

	[Fact]
	public void StaticData_SameNameAsOperation_IsRefused()
	{
		Script.Run("Box() {\nsize() Number return 1;\nstatic size Number : 1;\n}\nDeveloper() { static main() Null { } }").ShouldFail("Symbol 'size' is already declared", 3, 8);
	}

	[Fact]
	public void StaticAndInstanceOperation_SameName_EachAnswersItsOwn()
	{
		Script.Run($"{Imports}Box() {{\nstatic make() Box return this();\nstatic describe() String return \"type\";\ndescribe() String return \"instance\";\n}}\nDeveloper() {{\nstatic main() Null {{ Console.write(Box.describe()); Console.write(Box.make().describe()); }}\n}}").ShouldPrint("type", "instance");
	}

	[Fact]
	public void StaticOperation_BareName_IsNotFound()
	{
		Script.Run($"{Imports}Box() {{\nstatic size() Number return 1;\nstatic show() Null return Console.write(size);\n}}\nDeveloper() {{\nstatic main() Null return Box.show();\n}}").ShouldFail("Symbol 'size' not found", 4, 41);
	}

	[Fact]
	public void InstanceData_SameNameAsStaticOperation_IsRefused()
	{
		Script.Run("Box() {\nsize Number : 1;\nstatic size() Number return 1;\n}\nDeveloper() { static main() Null { } }").ShouldFail("Symbol 'size()' is already declared", 3, 8);
	}

	[Theory]
	[InlineData("First() from Second() { }\nSecond() from First() { }", "First")]
	[InlineData("First() from First() { }", "First")]
	public void Type_FromItself_IsRefused(string types, string name)
	{
		Script.Run($"{types}\nDeveloper() {{\nstatic main() Null {{ }}\n}}").ShouldFail($"Type '{name}' comes from itself", 1, 1);
	}

	[Fact]
	public void Generic_Repeated_IsRefused()
	{
		Script.Run("Box<C, C>() { }\nDeveloper() {\nstatic main() Null { }\n}").ShouldFail("Symbol 'C' is already declared", 1, 8);
	}

	[Fact]
	public void Operation_SameNameAsGeneric_IsRefused()
	{
		Script.Run("Box<C>(content C) {\nstatic of(content C) Box<C> return this(content);\nC() String return \"operation\";\n}\nDeveloper() {\nstatic main() Null return Box<Number>.of(7);\n}").ShouldFail("Symbol 'C()' is already declared", 3, 1);
	}
}
