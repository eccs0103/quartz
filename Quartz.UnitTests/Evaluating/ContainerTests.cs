using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class ContainerTests
{
	private static Outcome Run(string body)
	{
		return Script.Run($"from \"environment\" use {{ Console }}; from \"containers\" use {{ Pair, List, Set, Map, Stack, Queue, LinkedList, LinkedNode }};\nDeveloper() {{ static main() Null {{\n{body}\n}} }}");
	}

	[Fact]
	public void Pair_KeepsKeyAndValue()
	{
		Run("pair Pair<String, Number> : Pair<String, Number>.new(\"age\", 30);\nConsole.write(pair.key());\nConsole.write(pair.value());").ShouldPrint("age", "30");
	}

	[Fact]
	public void List_GrowsAndKeepsOrder()
	{
		Run("list List<Number> : List<Number>.new();\nfor (index Number in Iterator.range(10)) list.add(index * 2);\nConsole.write(list.length());\nConsole.write(list.get(9));\nlist.set(0, 7);\nConsole.write(list.get(0));").ShouldPrint("10", "18", "7");
	}

	[Fact]
	public void List_RemoveShiftsTheRest()
	{
		Run("list List<String> : List<String>.new();\nlist.add(\"a\");\nlist.add(\"b\");\nlist.add(\"c\");\nConsole.write(list.remove(1));\nfor (item String in list.values()) Console.write(item);\nConsole.write(list.contains(\"b\"));").ShouldPrint("b", "a", "c", "false");
	}

	[Theory]
	[InlineData("list.get(1)", "Index 1 is out of range [0 - 1)")]
	[InlineData("list.get(-1)", "Index -1 is out of range [0 - 1)")]
	[InlineData("list.get(0.5)", "Index 0.5 is out of range [0 - 1)")]
	[InlineData("list.set(3, 1)", "Index 3 is out of range [0 - 1)")]
	[InlineData("list.remove(1)", "Index 1 is out of range [0 - 1)")]
	public void List_WrongIndex_IsRefused(string call, string message)
	{
		Run($"list List<Number> : List<Number>.new();\nlist.add(5);\n{call};").ShouldFail(message);
	}

	[Fact]
	public void Set_KeepsEachValueOnce()
	{
		Run("set Set<Number> : Set<Number>.new();\nConsole.write(set.add(1));\nConsole.write(set.add(1));\nConsole.write(set.add(2));\nConsole.write(set.length());\nConsole.write(set.remove(1));\nConsole.write(set.remove(1));\nConsole.write(set.contains(2));").ShouldPrint("true", "false", "true", "2", "true", "false", "true");
	}

	[Fact]
	public void Map_SetReplacesValueOfKey()
	{
		Run("map Map<String, Number> : Map<String, Number>.new();\nmap.set(\"x\", 1);\nmap.set(\"y\", 2);\nmap.set(\"x\", 3);\nConsole.write(map.get(\"x\"));\nConsole.write(map.get(\"z\"));\nConsole.write(map.length());\nConsole.write(map.contains(\"y\"));\nConsole.write(map.remove(\"y\"));\nConsole.write(map.contains(\"y\"));\nfor (entry Pair<String, Number> in map.entries()) Console.write(entry.key());").ShouldPrint("3", "null", "2", "true", "true", "false", "x");
	}

	[Fact]
	public void Map_ManyKeys_KeepsEach()
	{
		Run("map Map<Number, Number> : Map<Number, Number>.new();\nfor (key Number in Iterator.range(100)) map.set(key, key * 2);\nfor (key Number in Iterator.range(50)) map.remove(key * 2);\nsum Number : 0;\nfor (entry Pair<Number, Number> in map.entries()) sum : sum + entry.value();\nConsole.write(map.length());\nConsole.write(sum);\nConsole.write(map.get(99));\nConsole.write(map.get(98));").ShouldPrint("50", "5000", "198", "null");
	}

	[Fact]
	public void Set_ManyValues_KeepsEach()
	{
		Run("set Set<String> : Set<String>.new();\nfor (key Number in Iterator.range(100)) set.add(\"k{key}\");\nfor (key Number in Iterator.range(50)) set.remove(\"k{key * 2}\");\nConsole.write(set.length());\nConsole.write(set.contains(\"k99\"));\nConsole.write(set.contains(\"k98\"));").ShouldPrint("50", "true", "false");
	}

	[Theory]
	[InlineData("")]
	[InlineData("hash() Number return this._x; ")]
	public void Set_OwnEquality_FindsEqualValue(string hash)
	{
		Script.Run($"from \"environment\" use {{ Console }};\nfrom \"containers\" use {{ Set }};\nPoint(x Number) {{ _x Number : x; static new(x Number) Point return this(x); x() Number return this._x; {hash}is_equal(other Point) Boolean return this._x = other.x(); }}\nDeveloper() {{ static main() Null {{\nset Set<Point> : Set<Point>.new();\nfor (x Number in Iterator.range(20)) set.add(Point.new(x));\nfound Number : 0;\nfor (x Number in Iterator.range(20)) if (set.contains(Point.new(x))) found : found + 1;\nConsole.write(found);\n}} }}").ShouldPrint("20");
	}

	[Fact]
	public void Stack_GivesLastFirst()
	{
		Run("stack Stack<Number> : Stack<Number>.new();\nConsole.write(stack.peek());\nstack.push(1);\nstack.push(2);\nConsole.write(stack.peek());\nConsole.write(stack.pop());\nConsole.write(stack.pop());\nConsole.write(stack.length());").ShouldPrint("null", "2", "2", "1", "0");
	}

	[Fact]
	public void Stack_EmptyPop_IsRefused()
	{
		Run("Stack<Number>.new().pop();").ShouldFail("Stack is empty");
	}

	[Fact]
	public void Queue_GivesFirstFirst()
	{
		Run("queue Queue<Number> : Queue<Number>.new();\nqueue.enqueue(1);\nqueue.enqueue(2);\nConsole.write(queue.peek());\nConsole.write(queue.dequeue());\nConsole.write(queue.dequeue());\nConsole.write(queue.peek());").ShouldPrint("1", "1", "2", "null");
	}

	[Fact]
	public void Queue_GrowsWhileGoingRound_KeepsOrder()
	{
		Run("queue Queue<Number> : Queue<Number>.new();\nfor (index Number in Iterator.range(4)) queue.enqueue(index);\nqueue.dequeue();\nqueue.dequeue();\nfor (index Number in Iterator.range(4, 10)) queue.enqueue(index);\nwhile (queue.length() > 0) Console.write(queue.dequeue());").ShouldPrint("2", "3", "4", "5", "6", "7", "8", "9");
	}

	[Fact]
	public void Queue_EmptyDequeue_IsRefused()
	{
		Run("Queue<Number>.new().dequeue();").ShouldFail("Queue is empty");
	}

	[Fact]
	public void LinkedList_AddsFirstAndWalks()
	{
		Run("linked LinkedList<Number> : LinkedList<Number>.new();\nlinked.add_first(1);\nlinked.add_first(2);\nlinked.add_first(3);\nConsole.write(linked.remove_first());\nfor (item Number in linked.values()) Console.write(item);\nConsole.write(linked.length());\nConsole.write(linked.first().content());").ShouldPrint("3", "2", "1", "2", "2");
	}

	[Fact]
	public void LinkedList_EmptyRemove_IsRefused()
	{
		Run("LinkedList<Number>.new().remove_first();").ShouldFail("LinkedList is empty");
	}

	[Fact]
	public void Containers_HoldTheirContentType()
	{
		Run("list List<Number> : List<Number>.new();\nlist.add(\"a\");").ShouldFail("No overload for 'List<Number>.add' matches arguments (String)");
	}

	[Fact]
	public void List_HoldsTheScriptsOwnType()
	{
		const string imports = "from \"environment\" use { Console };\nfrom \"containers\" use { List };\n";
		Script.Run($"{imports}Item(size Number) {{\n_size Number : size;\nstatic new(size Number) Item return this(size);\nsize() Number return this._size;\n}}\nDeveloper() {{ static main() Null {{ list List<Item> : List<Item>.new(); list.add(Item.new(2)); Console.write(list.get(0).size()); }} }}").ShouldPrint("2");
		Script.Run($"{imports}Item(text String) {{\n_text String : text;\nstatic new(text String) Item return this(text);\ntext() String return this._text;\n}}\nDeveloper() {{ static main() Null {{ list List<Item> : List<Item>.new(); list.add(Item.new(\"one\")); Console.write(list.get(0).text()); }} }}").ShouldPrint("one");
	}

	[Fact]
	public void List_ScriptsOwnWalk_DoesNotReplaceItsWalk()
	{
		Script.Run("from \"environment\" use { Console };\nfrom \"containers\" use { List };\nWalk<C>(value C) {\nstatic new(value C) Walk<C> return this(value);\nnext() Boolean return false;\n}\nDeveloper() { static main() Null { list List<Number> : List<Number>.new(); list.add(5); for (item Number in list.values()) Console.write(item); } }").ShouldPrint("5");
	}

	[Fact]
	public void LinkedList_ScriptsOwnNode_IsAnotherType()
	{
		Script.Run("from \"environment\" use { Console };\nfrom \"containers\" use { LinkedList, List };\nLinkedNode<C>() { static new() LinkedNode<C> return this(); hello() String return \"mine\"; }\nDeveloper() { static main() Null {\nlist LinkedList<Number> : LinkedList<Number>.new(); list.add_first(5);\nmine LinkedNode<Number> : list.first();\n} }").ShouldFail("Expected type 'LinkedNode<Number>', but got 'LinkedNode<Number> from \"containers\"'", 6, 27);
	}

	[Fact]
	public void List_OfScriptsOwnNode_HoldsIt()
	{
		Script.Run("from \"environment\" use { Console };\nfrom \"containers\" use { LinkedList, List };\nLinkedNode<C>() { static new() LinkedNode<C> return this(); hello() String return \"mine\"; }\nDeveloper() { static main() Null {\nnodes List<LinkedNode<Number>> : List<LinkedNode<Number>>.new(); nodes.add(LinkedNode<Number>.new()); Console.write(nodes.get(0).hello());\n} }").ShouldPrint("mine");
	}

	[Fact]
	public void Array_OfAnotherTypeWithTheSameName_IsRefused()
	{
		Script.Run("from \"environment\" use { Console };\nfrom \"containers\" use { LinkedList, List };\nLinkedNode<C>() { static new() LinkedNode<C> return this(); hello() String return \"mine\"; }\nDeveloper() { static main() Null {\nlist LinkedList<Number> : LinkedList<Number>.new(); list.add_first(5);\nnodes Array<LinkedNode<Number>> : [list.first()];\n} }").ShouldFail("Expected type 'Array<LinkedNode<Number>>', but got 'Array<LinkedNode<Number> from \"containers\">'", 6, 35);
	}
}
