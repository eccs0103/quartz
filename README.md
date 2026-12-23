# Quartz

A simplified, custom-built programming language.

*The project is under active development; new releases may contain changes that are not fully backward compatible. Upgrading to newer versions is possible, but it is done at the user's own risk and responsibility regarding compatibility.*

[Change log](./CHANGELOG.md) | [Grammar](./grammar.ebnf)

## Running

`quartz` works like an operation with three overloads; any other call names them and stops.

| Command                         | What it does                                                                            |
| ------------------------------- | --------------------------------------------------------------------------------------- |
| `quartz`                        | opens the prompt: type a program, then an empty line runs it and its `Developer.main()` |
| `quartz --path script.qrz`      | runs `Developer.main()` of a script on disk                                             |
| `quartz --path script.qrz a b`  | the same, and `Process.arguments()` gives the script `[a, b]`                           |
| `quartz --path https://…/x.qrz` | runs `Developer.main()` of a script from the web                                        |
| `quartz --header`               | writes the signatures of every module into the current folder                           |

## Examples

Here are some concise examples demonstrating the core features of the Quartz language.

### 1. Hello, world!
The most basic program to print a message to the console.
```quartz
from "environment" use { Console };

Developer() {
	static main() Null {
		Console.write("Hello, world!");
	}
}
```

### 2. Variables and types
Declaring variables of different types, including nullable types that can hold `null`.
```quartz
from "environment" use { Console };

Developer() {
	static main() Null {
		// Basic types with initial values
		message String : "Hello from a variable";
		answer Number : 42;
		is_active Boolean : true;

		Console.write(message);

		// Nullable type
		version Nullable<Number>;
		Console.write(version); // null
		version : 1.1;
		Console.write(version); // 1.1
	}
}
```

### 3. Data inside texts
Any data written in `{}` inside a text becomes part of it; `\{` writes a real brace.
```quartz
from "environment" use { Console };

Developer() {
	static main() Null {
		first_name String : "John";
		last_name String : "Doe";
		full_name String : "{first_name} {last_name}";

		Console.write("Full name: {full_name}"); // Full name: John Doe
		Console.write("{first_name} has {full_name.length()} characters"); // John has 8 characters
	}
}
```

### 4. Control flow
Executing code based on conditions.
```quartz
from "environment" use { Console };

Developer() {
	static main() Null {
		temperature Number : 25;
		if (temperature > 30) {
			Console.write("It's a hot day!");
		} else if (temperature > 20) {
			Console.write("It's a pleasant day.");
		} else {
			Console.write("It's a cool day.");
		}
	}
}
```

### 5. Loops
Repeating a block of code and iterating over a sequence.
```quartz
from "environment" use { Console };

Developer() {
	static main() Null {
		// While loop
		counter Number : 1;
		while (counter <= 5) {
			Console.write(counter);
			counter : counter + 1;
		}

		// For loop
		sum Number : 0;
		for (i Number in Iterator.range(1, 11)) {
			sum : sum + i;
		}
		Console.write("Sum of 1 to 10 is: {sum}"); // 55
	}
}
```

### 6. Operations & return values
Defining reusable blocks of code. Operations live in types, take parameters and return values; a `static` one belongs to its type, and inside it `this` is that type.
```quartz
from "environment" use { Console };

Developer() {
	// Example of an operation returning a value
	static add(a Number, b Number) Number {
		return a + b;
	}

	// Example of an operation returning nothing
	static greet(name String) Null {
		Console.write("Hello, {name}!");
	}

	static main() Null {
		this.greet("Alice");
		result Number : this.add(5, 3);
		Console.write("5 + 3 = {result}"); // 8
	}
}
```

### 7. Arrays
Working with ordered collections of data.
```quartz
from "environment" use { Console };

Developer() {
	static main() Null {
		// Create an array that can change
		numbers MutableArray<Number> : MutableArray<Number>.copy([10, 20, 30, 40, 50]);

		// Access an element by its zero-based index
		Console.write("Element at index 2: {numbers[2]}"); // 30

		// Modify an element
		numbers[2] : 35;
		Console.write("New element at index 2: {numbers[2]}"); // 35
	}
}
```

### 8. Bubble sort
A classic programming task demonstrating loops, conditionals, and a custom function to sort arrays.
```quartz
from "environment" use { Console };

Developer() {
	static swap(array MutableArray<Number>, index_1 Number, index_2 Number) Null {
		temporary Number : array[index_1];
		array[index_1]: array[index_2];
		array[index_2]: temporary;
	}

	static bubble_sort(array MutableArray<Number>) Null {
		for (index_1 Number in Iterator.range(0, array.length())) {
			for (index_2 Number in Iterator.range(index_1 + 1, array.length())) {
				if (array[index_1] > array[index_2]) this.swap(array, index_1, index_2);
			}
		}
	}

	static main() Null {
		array MutableArray<Number> : MutableArray<Number>.copy([8, 15, 32, 4, 0, -5]);
		Console.write(array);
		this.bubble_sort(array);
		Console.write(array);
	}
}
```

### 9. Standard library
Math on numbers, a shared `Random`, and everyday operations on texts and arrays. An operation is called on the value it acts on. A search that finds nothing gives `null`.
```quartz
from "environment" use { Console };
from "generators" use { Random };

Developer() {
	static main() Null {
		parts Array<String> : "Ada, Linus, Grace".split(", ");
		Console.write(String.join(" | ", parts).to_upper()); // ADA | LINUS | GRACE

		numbers MutableArray<Number> : MutableArray<Number>.copy([8, 15, 32, 4, 0, -5]);
		numbers.sort();
		Console.write(numbers); // [-5, 0, 4, 8, 15, 32]
		Console.write(numbers[2].maximum(7)); // 7
		Console.write(numbers.index_of(32)); // 5
		Console.write(numbers.index_of(7)); // null

		Console.write(2.square_root().to_string(3)); // 1.414
		Console.write(0 / 0 = nan); // true
		Console.write(Random.shared().integer(1, 6)); // 1 to 6
	}
}
```
