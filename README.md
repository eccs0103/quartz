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

Each example shows one part of the language; the last one is a whole program. `quartz --header` lists every built-in type and operation.

### 1. Hello, world!
Running a program: it starts at `Developer.main()`.
```quartz
from "environment" use { Console };

Developer() {
	static main() Null {
		Console.write("Hello, world!");
	}
}
```

### 2. Data
Keeping values. Data never changes its type, and only a `Nullable` one may be empty.
```quartz
from "environment" use { Console };

Developer() {
	static main() Null {
		product String : "Coffee";
		in_stock Boolean : true;
		price Number : 4.5;
		price : 5;
		discount Nullable<Number>;

		Console.write(product); // Coffee
		Console.write(in_stock); // true
		Console.write(price); // 5
		Console.write(discount); // null
	}
}
```

### 3. Texts
Putting data into a text with `{}`; `\{` writes a real brace.
```quartz
from "environment" use { Console };

Developer() {
	static main() Null {
		name String : "Ada";
		unread Number : 3;
		Console.write("Hello {name}, you have {unread} new messages"); // Hello Ada, you have 3 new messages
	}
}
```

### 4. Conditions
Choosing what to run.
```quartz
from "environment" use { Console };

Developer() {
	static main() Null {
		temperature Number : 25;
		if (temperature > 30) Console.write("It's a hot day!");
		else if (temperature > 20) Console.write("It's a pleasant day."); // It's a pleasant day.
		else Console.write("It's a cool day.");
	}
}
```

### 5. Loops
Repeating: `while` a condition holds, or `for` each value of a sequence.
```quartz
from "environment" use { Console };

Developer() {
	static main() Null {
		savings Number : 100;
		years Number : 0;
		while (savings < 200) {
			savings : savings * 1.1;
			years : years + 1;
		}
		Console.write(years); // 8

		for (day Number in Iterator.range(1, 4)) {
			Console.write("Day {day}"); // Day 1, Day 2, Day 3
		}
	}
}
```

### 6. Operations
Naming a piece of work to use it again. `this` calls an operation of the same type.
```quartz
from "environment" use { Console };

Developer() {
	static to_fahrenheit(celsius Number) Number {
		return celsius * 9 / 5 + 32;
	}

	static main() Null {
		Console.write(this.to_fahrenheit(25)); // 77
		Console.write(this.to_fahrenheit(100)); // 212
	}
}
```

### 7. Arrays
Keeping values in order. An `Array` is read-only; a `MutableArray` can change its elements.
```quartz
from "environment" use { Console };

Developer() {
	static main() Null {
		days Array<String> : ["Monday", "Tuesday", "Wednesday"];
		Console.write(days[0]); // Monday

		hours MutableArray<Number> : MutableArray<Number>.copy([8, 8, 6]);
		hours[2] : 7;
		Console.write(hours); // [8, 8, 7]
	}
}
```

### 8. Types
Keeping data together with its operations. The data is private; a `static` builder makes the value.
```quartz
from "environment" use { Console };

Account(balance Number) {
	_balance Number : balance;

	static new(balance Number) Account return this(balance);

	balance() Number return this._balance;

	deposit(amount Number) Null {
		this._balance : this._balance + amount;
	}
}

Developer() {
	static main() Null {
		account Account : Account.new(100);
		account.deposit(50);
		Console.write(account.balance()); // 150
	}
}
```

### 9. Child types
Extending any type, built-in ones included. A child keeps the operations of its parent and can replace them.
```quartz
from "environment" use { Console };

Price(value Number) from Number(value) {
	static new(value Number) Price return this(value);

	to_string() String {
		return "${this.to_string(2)}";
	}
}

Developer() {
	static main() Null {
		price Price : Price.new(4.5);
		Console.write(price); // $4.50
		Console.write(price * 2); // 9
	}
}
```

### 10. Template types
Writing a type once for any content.
```quartz
from "environment" use { Console };

Change<C>(before C, after C) {
	_before C : before;
	_after C : after;

	static new(before C, after C) Change<C> return this(before, after);

	describe() String {
		return "{this._before} -> {this._after}";
	}
}

Developer() {
	static main() Null {
		Console.write(Change<Number>.new(4.5, 5).describe()); // 4.5 -> 5
		Console.write(Change<String>.new("draft", "published").describe()); // draft -> published
	}
}
```

### 11. Errors
Stopping a script that cannot go on.
```quartz
Developer() {
	static discount(price Number, percent Number) Number {
		if (percent > 100) throw Error.new("A discount of {percent}% is too big");
		return price - price * percent / 100;
	}

	static main() Null {
		this.discount(20, 150); // Error: A discount of 150% is too big
	}
}
```

### 12. Leaderboard
A whole program: a game collects its players in a `List`, sorts them with a bubble sort and prints their places.
```quartz
from "environment" use { Console };
from "containers" use { List };

Player(name String, score Number) {
	_name String : name;
	_score Number : score;

	static new(name String, score Number) Player return this(name, score);

	is_ahead_of(other Player) Boolean {
		return this._score > other._score;
	}

	to_string() String {
		return "{this._name}: {this._score}";
	}
}

Leaderboard() {
	_players List<Player> : List<Player>.new();

	static new() Leaderboard return this();

	add(player Player) Null {
		this._players.add(player);
	}

	sort() Null {
		for (index_1 Number in Iterator.range(this._players.length())) {
			for (index_2 Number in Iterator.range(index_1 + 1, this._players.length())) {
				player_1 Player : this._players.get(index_1);
				player_2 Player : this._players.get(index_2);
				if (!player_2.is_ahead_of(player_1)) continue;
				this._players.set(index_1, player_2);
				this._players.set(index_2, player_1);
			}
		}
	}

	print() Null {
		for (index Number in Iterator.range(this._players.length())) {
			Console.write("{index + 1}. {this._players.get(index)}");
		}
	}
}

Developer() {
	static main() Null {
		leaderboard Leaderboard : Leaderboard.new();
		leaderboard.add(Player.new("Ada", 70));
		leaderboard.add(Player.new("Linus", 95));
		leaderboard.add(Player.new("Grace", 85));

		leaderboard.sort();
		leaderboard.print();
		// 1. Linus: 95
		// 2. Grace: 85
		// 3. Ada: 70
	}
}
```
