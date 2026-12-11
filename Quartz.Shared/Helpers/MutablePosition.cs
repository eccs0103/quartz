namespace Quartz.Shared.Helpers;

public class MutablePosition(uint column, uint line) : Position(column, line)
{
	public MutablePosition(Position position) : this(position.Column, position.Line)
	{
	}

	public new uint Column { get; set; } = column;
	public new uint Line { get; set; } = line;
	private bool Returned { get; set; } = false;

	public override string ToString()
	{
		return $"line {Line + 1} column {Column + 1}";
	}

	private MutablePosition IncrementColumn()
	{
		Column++;
		return this;
	}

	private MutablePosition IncrementLine()
	{
		Line++;
		Column = 0;
		return this;
	}

	public MutablePosition Increment(in char symbol)
	{
		bool joined = symbol == '\n' && Returned;
		Returned = symbol == '\r';
		if (joined) return this;
		if (symbol == '\n' || symbol == '\r') return IncrementLine();
		return IncrementColumn();
	}

	public MutablePosition Increment(ReadOnlySpan<char> text)
	{
		foreach (char symbol in text) Increment(symbol);
		return this;
	}

	public Position ToImmutable()
	{
		return new(Column, Line);
	}
}
