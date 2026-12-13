using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class DeclarationTests
{
	[Theory]
	[InlineData("Number", "42", "42")]
	[InlineData("String", "\"text\"", "text")]
	[InlineData("Character", "'c'", "c")]
	[InlineData("Boolean", "true", "true")]
	[InlineData("Null", "null", "null")]
	[InlineData("Any", "1", "1")]
	[InlineData("Any", "null", "null")]
	[InlineData("Number?", "5", "5")]
	[InlineData("Number?", "null", "null")]
	[InlineData("Nullable<Number>", "5", "5")]
	[InlineData("Array<Number>", "[1, 2]", "[1, 2]")]
	[InlineData("Array<Any>", "[1, \"a\"]", "[1, a]")]
	[InlineData("Array<Array<Number>>", "[[1], [2, 3]]", "[[1], [2, 3]]")]
	[InlineData("ImmutableArray<Character>", "\"ab\"", "ab")]
	[InlineData("ImmutableArray<Number>", "[1, 2]", "[1, 2]")]
	[InlineData("Sequence<Number>", "Iterator.range(0)", "[instance Sequence<Number>]")]
	[InlineData("Type", "Number", "Number")]
	[InlineData("Template", "Array", "Array")]
	public void Declare_CompatibleValue_Holds(string type, string value, string printed)
	{
		Script.RunMain($"x {type} : {value};\nConsole.write(x);").ShouldPrint(printed);
	}

	[Theory]
	[InlineData("Number?")]
	[InlineData("String?")]
	[InlineData("Nullable<Boolean>")]
	[InlineData("Array<Number>?")]
	[InlineData("Null")]
	public void Declare_OptionalWithoutValue_IsNull(string type)
	{
		Script.RunMain($"x {type};\nConsole.write(x);").ShouldPrint("null");
	}

	[Theory]
	[InlineData("Number")]
	[InlineData("Any")]
	[InlineData("Array<Number?>")]
	public void Declare_RequiredWithoutValue_IsRefused(string type)
	{
		Script.RunMain($"value {type};").ShouldFail("Variable 'value' must be initialized", 3, 1);
	}

	[Theory]
	[InlineData("Number", "\"a\"", "Expected type 'Number', but got 'String'")]
	[InlineData("String", "'a'", "Expected type 'String', but got 'Character'")]
	[InlineData("Character", "\"a\"", "Expected type 'Character', but got 'String'")]
	[InlineData("Number", "null", "Expected type 'Number', but got 'Null'")]
	[InlineData("Null", "1", "Expected type 'Null', but got 'Number'")]
	[InlineData("Number?", "true", "Expected type 'Nullable<Number>', but got 'Boolean'")]
	[InlineData("Array<Number>", "[\"a\"]", "Expected type 'Array<Number>', but got 'Array<String>'")]
	[InlineData("Array<Number>", "[1, \"a\"]", "Expected type 'Array<Number>', but got 'Array<Any>'")]
	[InlineData("Array<Number>", "[]", "Expected type 'Array<Number>', but got 'Array<Any>'")]
	[InlineData("Array<Any>", "[1, 2]", "Expected type 'Array<Any>', but got 'Array<Number>'")]
	[InlineData("String", "['a']", "Expected type 'String', but got 'Array<Character>'")]
	[InlineData("Sequence<Number>", "[1]", "Expected type 'Sequence<Number>', but got 'Array<Number>'")]
	[InlineData("Type", "Array", "Expected type 'Type', but got 'Template'")]
	public void Declare_IncompatibleValue_IsRefused(string type, string value, string message)
	{
		Script.RunMain($"x {type} : {value};").ShouldFail(message, 3, 6 + type.Length);
	}

	[Fact]
	public void Declare_Twice_IsRefused()
	{
		Script.RunMain("x Number : 1;\nx Number : 2;").ShouldFail("Symbol 'x' is already declared", 4, 1);
	}

	[Fact]
	public void Declare_SameNameInInnerBlock_Shadows()
	{
		Script.RunMain("x Number : 1;\n{ x String : \"inner\"; Console.write(x); }\nConsole.write(x);").ShouldPrint("inner", "1");
	}

	[Fact]
	public void Declare_InBlock_IsGoneAfterIt()
	{
		Script.RunMain("{ inner Number : 1; }\nConsole.write(inner);").ShouldFail("Variable 'inner' not found", 4, 15);
	}

	[Fact]
	public void Declare_AfterBlockWithSameName_IsNew()
	{
		Script.RunMain("{ x Number : 1; }\nx String : \"outer\";\nConsole.write(x);").ShouldPrint("outer");
	}

	[Theory]
	[InlineData("x Foo : 1;", "Type 'Foo' not found", 3)]
	[InlineData("x Array<Foo> : [];", "Type 'Foo' not found", 9)]
	[InlineData("x Foo? : null;", "Type 'Foo' not found", 3)]
	[InlineData("x Array<Character> : \"ab\";", "Expected type 'Array<Character>', but got 'String'", 22)]
	[InlineData("x Number<String> : 1;", "Template 'Number' not found", 3)]
	[InlineData("x Nullable<Number, String>;", "'Nullable' expects 1 argument(s), but got 2", 3)]
	[InlineData("x Array : [1];", "Expected type 'Type', but got 'Template'", 3)]
	[InlineData("y Number : 1; x y : 2;", "Expected type 'Type', but got 'Number'", 17)]
	[InlineData("y Number : 1; x Array<y> : [1];", "Expected type 'Type', but got 'Number'", 23)]
	public void Declare_UnknownOrWrongType_IsRefused(string code, string message, int column)
	{
		Script.RunMain(code).ShouldFail(message, 3, column);
	}

	[Theory]
	[InlineData("Number", "1", "2")]
	[InlineData("Number?", "1", "null")]
	[InlineData("Number?", "null", "3")]
	[InlineData("Any", "1", "\"a\"")]
	[InlineData("Any", "1", "null")]
	public void Assign_CompatibleValue_Replaces(string type, string first, string second)
	{
		Script.RunMain($"x {type} : {first};\nx : {second};\nConsole.write(x);").ShouldPrint(second.Trim('"'));
	}

	[Fact]
	public void Assign_IncompatibleValue_IsRefused()
	{
		Script.RunMain("x Number : 10;\nx : \"string\";").ShouldFail("Expected type 'Number', but got 'String'", 4, 1);
	}

	[Fact]
	public void Assign_Undeclared_IsRefused()
	{
		Script.RunMain("x : 1;").ShouldFail("Variable 'x' not found", 3, 1);
	}

	[Fact]
	public void Assign_ToOuterVariableFromBlock_ChangesIt()
	{
		Script.RunMain("x Number : 1;\n{ x : 2; }\nConsole.write(x);").ShouldPrint("2");
	}

	[Theory]
	[InlineData("Number : 5;", "Number")]
	[InlineData("Console : 5;", "Console")]
	[InlineData("Array : 5;", "Array")]
	[InlineData("Iterator : 5;", "Iterator")]
	public void Assign_ToBuiltIn_IsRefused(string code, string name)
	{
		Script.RunMain(code).ShouldFail($"Cannot assign to immutable target '{name}'", 3, 1);
	}

	[Theory]
	[InlineData("10 : 20;")]
	[InlineData("Console.write : 1;")]
		public void Assign_ToNonVariable_IsRefused(string code)
	{
		Script.RunMain(code).ShouldFail("Assignment target must be a variable or an element", 3, 1);
	}

	[Fact]
	public void Assign_ToExpressionInBrackets_IsRefusedAtItsInside()
	{
		Script.RunMain("(1 + 2) : 3;").ShouldFail("Assignment target must be a variable or an element", 3, 2);
	}

	[Fact]
	public void Assign_SharesArray()
	{
		Script.RunMain("first Array<Number> : [1, 2];\nsecond Array<Number> : first;\nsecond[0] : 9;\nConsole.write(first);").ShouldPrint("[9, 2]");
	}

	[Fact]
	public void Declare_TopLevelData_IsVisibleInOperations()
	{
		Script.Run("from \"system\" use { Console };\ncounter Number : 1;\nmain() Null { counter : counter + 1; Console.write(counter); }").ShouldPrint("2");
	}

	[Fact]
	public void Declare_TopLevelDataRunsInOrder()
	{
		Script.Run("value Number : helper();\nhelper() Number { return 3; }\nmain() Null { }").ShouldFail("Operator 'helper' not found", 1, 16);
	}

	[Fact]
	public void Declare_DataBelowMain_IsReady()
	{
		Script.Run("from \"system\" use { Console };\nmain() Null { Console.write(value); }\nvalue Number : 3;").ShouldPrint("3");
	}
}
