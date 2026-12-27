namespace Quartz.Domain;

public static class Definitions
{
	public static class Keywords
	{
		public const string True = "true";
		public const string False = "false";
		public const string Null = "null";
		public const string NotANumber = "nan";
		public const string Infinity = "infinity";
		public const string And = "and";
		public const string Or = "or";
		public const string If = "if";
		public const string Else = "else";
		public const string While = "while";
		public const string For = "for";
		public const string In = "in";
		public const string Continue = "continue";
		public const string Break = "break";
		public const string Return = "return";
		public const string Throw = "throw";
		public const string From = "from";
		public const string Use = "use";
		public const string Static = "static";
		public const string This = "this";

		public static string[] All { get; } = [True, False, Null, NotANumber, Infinity, And, Or, If, Else, While, For, In, Continue, Break, Return, Throw, From, Use, Static, This];
	}

	public static class Types
	{
		public const string Any = "Any";
		public const string Null = "Null";
		public const string Nullable = "Nullable";
		public const string Boolean = "Boolean";
		public const string Number = "Number";
		public const string Character = "Character";
		public const string String = "String";
		public const string Sequence = "Sequence";
		public const string Array = "Array";
		public const string MutableArray = "MutableArray";
		public const string Function = "Function";
		public const string Type = "Type";
		public const string Module = "Module";
		public const string Template = "Template";
		public const string Iterator = "Iterator";
		public const string Error = "Error";
		public const string Console = "Console";
		public const string Entropy = "Entropy";
		public const string Clock = "Clock";
		public const string Process = "Process";
		public const string File = "File";
		public const string Developer = "Developer";
	}

	public static class Modules
	{
		public const string Mark = "@";
		public const string Global = $"{Mark}global";
		public const string Workspace = $"{Mark}workspace";
		public const string Environment = "environment";
		public const string Generators = "generators";
		public const string Containers = "containers";
	}

	public static class Headers
	{
		public const string Global = "global";
		public const string Extension = ".header.qrz";
	}

	public static class Operators
	{
		public const string Equal = "=";
		public const string NotEqual = "!=";
		public const string Greater = ">";
		public const string Less = "<";
		public const string GreaterOrEqual = ">=";
		public const string LessOrEqual = "<=";
		public const string Plus = "+";
		public const string Minus = "-";
		public const string Multiply = "*";
		public const string Divide = "/";
		public const string Modulo = "%";
		public const string Colon = ":";
		public const string Question = "?";
		public const string Not = "!";
		public const string Dot = ".";
		public const string Indexer = "[]";
		public const string Spread = "...";
	}

	public static class Brackets
	{
		public const string OpenParenthesis = "(";
		public const string CloseParenthesis = ")";
		public const string OpenBrace = "{";
		public const string CloseBrace = "}";
		public const string OpenAngle = "<";
		public const string CloseAngle = ">";
		public const string OpenBracket = "[";
		public const string CloseBracket = "]";
		public const string Quote = "\"";
		public const string Apostrophe = "'";
		public const string Backslash = "\\";
	}

	public static class Separators
	{
		public const string Semicolon = ";";
		public const string Comma = ",";
	}
}
