using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Class(string name, Scope location, string? @base) : Container(name, location)
{
	private bool HierarchyInitialized { get; set; } = false;
	private (int Depth, int[] Display) Hierarchy { get; set; } = (0, []);
	private Class? Parent { get; set; } = null;
	private Scope Statics { get; } = location.GetSubscope("static");
	private static int NextTypeId = 0;
	public int Id { get; } = Interlocked.Increment(ref NextTypeId);
	public int Depth => EnsureHierarchy().Depth;
	public int[] Display => EnsureHierarchy().Display;

	private (int Depth, int[] Display) EnsureHierarchy()
	{
		if (HierarchyInitialized) return Hierarchy;
		HierarchyInitialized = true;
		if (TryReadBase(out Class? @base))
		{
			int depth = @base.Depth + 1;
			int length = Math.Max(8, depth + 1);
			int[] display = new int[length];
			Array.Copy(@base.Display, display, @base.Display.Length);
			display[depth] = Id;
			return Hierarchy = (depth, display);
		}
		int[] @default = new int[8];
		@default[0] = Id;
		return Hierarchy = (0, @default);
	}

	private bool TryReadBase([NotNullWhen(true)] out Class? type)
	{
		type = Parent;
		if (type != null) return true;
		if (@base == null || !Location.TryReadClass(@base, out type)) return false;
		Parent = type;
		return true;
	}

	public bool TryReadOperator(string name, [NotNullWhen(true)] out Operator? @operator)
	{
		if (Location.TryReadOperator(name, out @operator, false)) return true;
		if (TryReadBase(out Class? baseClass)) return baseClass.TryReadOperator(name, out @operator);
		@operator = null;
		return false;
	}

	public bool TryRegisterOperation(string name, Operation operation)
	{
		if (!Location.TryReadOperator(name, out Operator? @operator, false))
		{
			@operator = new Operator(name, Location.GetSubscope(name));
			if (!Location.TryRegisterOperator(name, @operator)) return false;
		}
		return @operator.TryRegisterOperation(operation);
	}

	public bool TryReadOperation(string name, string[] parameters, [NotNullWhen(true)] out Operation? operation)
	{
		if (TryReadOperator(name, out Operator? @operator) && @operator.TryReadOperation(parameters, out operation)) return true;
		if (TryReadBase(out Class? baseClass)) return baseClass.TryReadOperation(name, parameters, out operation);
		operation = null;
		return false;
	}

	public bool TryRegisterStatic(string name, Operation operation)
	{
		return Statics.TryRegisterOverload(name, operation);
	}

	public bool TryReadStatic(string name, string[] parameters, [NotNullWhen(true)] out Operation? operation)
	{
		if (Statics.TryReadOperator(name, out Operator? @operator, false)) return @operator.TryReadOperation(parameters, out operation);
		operation = null;
		return false;
	}

	public bool TryRegisterVariable(string name, string tag, Value value, bool mutable)
	{
		return Location.TryRegisterVariable(name, tag, value, mutable);
	}

	public bool TryReadVariable(string name, [NotNullWhen(true)] out Variable? variable)
	{
		if (Location.TryReadVariable(name, out variable, false)) return true;
		if (TryReadBase(out Class? baseClass)) return baseClass.TryReadVariable(name, out variable);
		variable = null;
		return false;
	}
}
