using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class ArrayTests
{
	private static Outcome Run(string statements)
	{
		return Script.RunMain($"numbers Array<Number> : [5, 1, 4, 2, 8];\nrepeated Array<Number> : [1, 2, 1, 2];\n{statements}");
	}

	private static Outcome Change(string statements)
	{
		return Script.RunMain($"numbers MutableArray<Number> : MutableArray<Number>.copy([5, 1, 4, 2, 8]);\n{statements}");
	}

	[Theory]
	[InlineData("[10, 20, 30]", "[10, 20, 30]")]
	[InlineData("[]", "[]")]
	[InlineData("[\"a\", 'b', true, null]", "[a, b, true, null]")]
	[InlineData("[[1, 2], [3]]", "[[1, 2], [3]]")]
	[InlineData("[1 + 1, \"{2}\"]", "[2, 2]")]
	public void Literal(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("numbers[0]", "5")]
	[InlineData("numbers[4]", "8")]
	[InlineData("numbers.length()", "5")]
	[InlineData("[].length()", "0")]
	[InlineData("[[1, 2], [3]][0][1]", "2")]
	public void Read(string expression, string expected)
	{
		Run($"Console.write({expression});").ShouldPrint(expected);
	}

	[Theory]
	[InlineData("numbers[5]", "Index 5 is out of range [0 - 5)")]
	[InlineData("numbers[-1]", "Index -1 is out of range [0 - 5)")]
	[InlineData("[][0]", "Index 0 is out of range [0 - 0)")]
	[InlineData("numbers[0.5]", "Index 0.5 is out of range [0 - 5)")]
	[InlineData("numbers[nan]", "Index nan is out of range [0 - 5)")]
	[InlineData("numbers[\"0\"]", "No overload for 'Array<Number>.[]' matches arguments (String)")]
	public void Read_Wrong_IsRefused(string expression, string message)
	{
		Run($"Console.write({expression});").ShouldFail(message);
	}

	[Fact]
	public void Write_ReplacesElement()
	{
		Change("numbers[1] : 99;\nConsole.write(numbers);").ShouldPrint("[5, 99, 4, 2, 8]");
	}

	[Fact]
	public void Write_NestedElement()
	{
		Script.RunMain("grid Array<MutableArray<Number>> : [MutableArray<Number>.copy([1, 2]), MutableArray<Number>.copy([3])];\ngrid[1][0] : 9;\nConsole.write(grid);").ShouldPrint("[[1, 2], [9]]");
	}

	[Fact]
	public void Write_ArrayOfAny_TakesAnything()
	{
		Script.RunMain("mixed MutableArray<Any> : MutableArray<Any>.copy([1, \"a\"]);\nmixed[0] : true;\nConsole.write(mixed);").ShouldPrint("[true, a]");
	}

	[Fact]
	public void Write_ReadOnlyArray_IsRefused()
	{
		Run("numbers[1] : 99;").ShouldFail("No overload for 'Array<Number>.[]' matches arguments (Number, Number)");
	}

	[Theory]
	[InlineData("numbers[5] : 1;", "Index 5 is out of range [0 - 5)")]
	[InlineData("numbers[-1] : 1;", "Index -1 is out of range [0 - 5)")]
	[InlineData("numbers[1.5] : 1;", "Index 1.5 is out of range [0 - 5)")]
	[InlineData("numbers[0] : \"a\";", "No overload for 'MutableArray<Number>.[]' matches arguments (Number, String)")]
	[InlineData("numbers[0] : null;", "No overload for 'MutableArray<Number>.[]' matches arguments (Number, Null)")]
	public void Write_Wrong_IsRefused(string code, string message)
	{
		Change(code).ShouldFail(message);
	}

	[Theory]
	[InlineData("numbers.contains(4)", "true")]
	[InlineData("numbers.contains(9)", "false")]
	[InlineData("[\"x\", \"y\"].contains(\"y\")", "true")]
	[InlineData("[1, nan].contains(nan)", "true")]
	[InlineData("[[3]].contains([3])", "false")]
	[InlineData("numbers.index_of(2)", "3")]
	[InlineData("numbers.index_of(9)", "null")]
	[InlineData("repeated.index_of(1, 1)", "2")]
	[InlineData("repeated.index_of(1, 3)", "null")]
	[InlineData("repeated.index_of(1, 4)", "null")]
	[InlineData("repeated.last_index_of(2)", "3")]
	[InlineData("repeated.last_index_of(9)", "null")]
	[InlineData("repeated.last_index_of(2, 2)", "1")]
	[InlineData("repeated.last_index_of(2, 0)", "null")]
	[InlineData("repeated.last_index_of(2, 3)", "3")]
	[InlineData("[\"x\", \"y\"].index_of(\"y\")", "1")]
	public void Search(string expression, string expected)
	{
		Run($"Console.write({expression});").ShouldPrint(expected);
	}

	[Theory]
	[InlineData("numbers.contains(\"a\")", "No overload for 'Array<Number>.contains' matches arguments (String)")]
	[InlineData("repeated.index_of(1, -1)", "Index -1 is out of range [0 - 5)")]
	[InlineData("repeated.index_of(1, 5)", "Index 5 is out of range [0 - 5)")]
	[InlineData("repeated.index_of(1, 0.5)", "Index 0.5 is out of range [0 - 5)")]
	[InlineData("repeated.last_index_of(1, -1)", "Index -1 is out of range [0 - 4)")]
	[InlineData("repeated.last_index_of(1, 4)", "Index 4 is out of range [0 - 4)")]
	[InlineData("[].last_index_of(1, 0)", "Index 0 is out of range [0 - 0)")]
	public void Search_Wrong_IsRefused(string expression, string message)
	{
		Run($"Console.write({expression});").ShouldFail(message);
	}

	[Theory]
	[InlineData("numbers.sort();", "[1, 2, 4, 5, 8]")]
	[InlineData("numbers.reverse();", "[8, 2, 4, 1, 5]")]
	[InlineData("numbers.swap(0, 4);", "[8, 1, 4, 2, 5]")]
	[InlineData("numbers.swap(2, 2);", "[5, 1, 4, 2, 8]")]
	[InlineData("numbers.fill(7);", "[7, 7, 7, 7, 7]")]
	[InlineData("numbers.fill(0, 2);", "[5, 1, 0, 0, 0]")]
	[InlineData("numbers.fill(0, 5);", "[5, 1, 4, 2, 8]")]
	[InlineData("numbers.fill(9, 0, 1);", "[9, 1, 4, 2, 8]")]
	[InlineData("numbers.fill(9, 2, 2);", "[5, 1, 4, 2, 8]")]
	public void Change_InPlace(string statement, string expected)
	{
		Change($"{statement}\nConsole.write(numbers);").ShouldPrint(expected);
	}

	[Theory]
	[InlineData("numbers.swap(0, 5);", "Index 5 is out of range [0 - 5)")]
	[InlineData("numbers.swap(-1, 0);", "Index -1 is out of range [0 - 5)")]
	[InlineData("numbers.swap(0, -1);", "Index -1 is out of range [0 - 5)")]
	[InlineData("numbers.swap(0.5, 0);", "Index 0.5 is out of range [0 - 5)")]
	[InlineData("numbers.swap(0, nan);", "Index nan is out of range [0 - 5)")]
	[InlineData("numbers.fill(0, -1);", "Index -1 is out of range [0 - 6)")]
	[InlineData("numbers.fill(0, 6);", "Index 6 is out of range [0 - 6)")]
	[InlineData("numbers.fill(0, 3, 2);", "Index 2 is out of range [3 - 6)")]
	[InlineData("numbers.fill(0, 0, 6);", "Index 6 is out of range [0 - 6)")]
	[InlineData("numbers.fill(0, 1.5);", "Index 1.5 is out of range [0 - 6)")]
	[InlineData("numbers.fill(\"a\");", "No overload for 'MutableArray<Number>.fill' matches arguments (String)")]
	public void Change_Wrong_IsRefused(string statement, string message)
	{
		Change(statement).ShouldFail(message);
	}

	[Theory]
	[InlineData("Character", "['c', 'a', 'b']", "[a, b, c]")]
	[InlineData("String", "[\"b\", \"\", \"a\"]", "[, a, b]")]
	[InlineData("String", "[\"b\", \"a\", \"b\", \"a\"]", "[a, a, b, b]")]
	[InlineData("Number", "[3, -1, nan, infinity, 0, -infinity, nan]", "[nan, nan, -infinity, -1, 0, 3, infinity]")]
	[InlineData("Number", "[0].slice(1)", "[]")]
	public void Sort_EachComparableType(string type, string values, string expected)
	{
		Script.RunMain($"letters MutableArray<{type}> : MutableArray<{type}>.copy({values});\nletters.sort();\nConsole.write(letters);").ShouldPrint(expected);
	}

	[Theory]
	[InlineData("Boolean", "[true, false]", "No overload for 'Boolean.[<]' matches arguments (Boolean)")]
	[InlineData("Any", "[1, \"a\"]", "No overload for 'Number.[<]' matches arguments (String)")]
	[InlineData("Type", "[Number, String]", "No overload for 'Number.[<]' matches arguments (Type)")]
	[InlineData("Array<Number>", "[[1], [2]]", "No overload for 'Array<Number>.[<]' matches arguments (Array<Number>)")]
	public void Sort_WithoutOrder_IsRefused(string type, string values, string message)
	{
		Script.RunMain($"values MutableArray<{type}> : MutableArray<{type}>.copy({values});\nvalues.sort();").ShouldFail(message);
	}

	[Theory]
	[InlineData("numbers.slice(1, 3)", "[1, 4]")]
	[InlineData("numbers.slice(3)", "[2, 8]")]
	[InlineData("numbers.slice(5)", "[]")]
	[InlineData("numbers.slice(2, 2)", "[]")]
	public void Copy_GivesNewArray(string expression, string expected)
	{
		Run($"Console.write({expression});\nConsole.write(numbers);").ShouldPrint(expected, "[5, 1, 4, 2, 8]");
	}

	[Theory]
	[InlineData("numbers.slice(-1)", "Index -1 is out of range [0 - 6)")]
	[InlineData("numbers.slice(6)", "Index 6 is out of range [0 - 6)")]
	[InlineData("numbers.slice(3, 1)", "Index 1 is out of range [3 - 6)")]
	[InlineData("numbers.slice(0, 1.5)", "Index 1.5 is out of range [0 - 6)")]
	[InlineData("numbers.resize(2, 0)", "No overload for 'Array<Number>.resize' matches arguments (Number, Number)")]
	public void Copy_Wrong_IsRefused(string expression, string message)
	{
		Run($"Console.write({expression});").ShouldFail(message);
	}

	[Theory]
	[InlineData("MutableArray<Number>.filled(3, 0)", "[0, 0, 0]")]
	[InlineData("MutableArray<Number>.filled(0, 0)", "[]")]
	[InlineData("MutableArray<String>.filled(2, \"a\")", "[a, a]")]
	public void Filled_BuildsArray(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Fact]
	public void Filled_CanChange()
	{
		Script.RunMain("values MutableArray<Number> : MutableArray<Number>.filled(3, 0);\nvalues[1] : 5;\nConsole.write(values);").ShouldPrint("[0, 5, 0]");
	}

	[Theory]
	[InlineData("MutableArray<Number>.filled(-1, 0)", "Length -1 is out of range [0 - 2147483647)")]
	[InlineData("MutableArray<Number>.filled(1.5, 0)", "Length 1.5 is out of range [0 - 2147483647)")]
	[InlineData("MutableArray<Number>.filled(2147483600, 0)", "Not enough memory for the result")]
	[InlineData("MutableArray<Number>.filled(2, \"a\")", "No overload for 'MutableArray<Number>.filled' matches arguments (Number, String)")]
	public void Filled_Wrong_IsRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message);
	}

	[Fact]
	public void Slice_IsCopy()
	{
		Change("part Array<Number> : numbers.slice(0, 2);\nnumbers[0] : 0;\nConsole.write(part[0]);").ShouldPrint("5");
	}

	[Fact]
	public void BubbleSort()
	{
		Script.Run("from \"environment\" use { Console };\nDeveloper() {\nstatic bubble_sort(values MutableArray<Number>) Null {\ncount Number : values.length();\nfor (index Number in Iterator.range(count)) {\nfor (index_2 Number in Iterator.range(index + 1, count)) {\nif (values[index] > values[index_2]) values.swap(index, index_2);\n}\n}\n}\nstatic main() Null {\nvalues MutableArray<Number> : MutableArray<Number>.copy([5, 1, 4, 2, 8, 0, -3, 7]);\nthis.bubble_sort(values);\nConsole.write(values);\n}\n}").ShouldPrint("[-3, 0, 1, 2, 4, 5, 7, 8]");
	}

	[Fact]
	public void MutableArray_OfScriptType_KeepsArrayOperations()
	{
		Script.Run("from \"environment\" use { Console };\nBox(size Number) {\n_size Number : size;\nstatic of(size Number) Box return this(size);\n}\nDeveloper() {\nstatic main() Null {\nboxes MutableArray<Box> : MutableArray<Box>.filled(3, Box.of(1));\nConsole.write(boxes.length());\nConsole.write(boxes.slice(1).length());\n}\n}").ShouldPrint("3", "2");
	}

	[Fact]
	public void Child_WithWrongLength_FailsAsQuartz()
	{
		Script.Run("Shelf() from Array<Number>([10, 20]) {\nstatic new() Shelf return this();\nlength() Number return 5;\n}\nDeveloper() {\nstatic main() Null {\nshelf Shelf : Shelf.new();\nshelf.last_index_of(10);\n}\n}").ShouldFail("Index 4 is out of range [0 - 2)");
	}
}
