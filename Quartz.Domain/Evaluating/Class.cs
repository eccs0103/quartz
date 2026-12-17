using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Class(string name, Scope location, string? @base) : Container(name, location)
{
	// Not simplified: constant-time subtype test (display table); a parent walk is O(depth): 10 vs 158 ns per check at depth 32.
	private record struct Ancestry(int Depth, int[] Display)
	{
		public Ancestry Extend(int id)
		{
			int depth = Depth + 1;
			int length = Math.Max(8, depth + 1);
			int[] display = new int[length];
			Array.Copy(Display, display, Display.Length);
			display[depth] = id;
			return new(depth, display);
		}

		public bool Includes(Ancestry other)
		{
			return Depth >= other.Depth && Display[other.Depth] == other.Display[other.Depth];
		}
	}

	private static int NextTypeId = 0;
	private int Id { get; } = Interlocked.Increment(ref NextTypeId);
	private bool HierarchyInitialized { get; set; } = false;
	private Ancestry Hierarchy { get; set; } = new(0, []);
	private Class? Parent { get; set; } = null;
	private Scope Statics { get; } = location.GetSubscope("static");
	public Type Representation { get; private set; } = typeof(Value);
	public bool IsSealed { get; private set; } = false;

	public void Seal()
	{
		IsSealed = true;
	}

	public void Represent(Type representation)
	{
		Representation = representation;
		Seal();
	}

	private Ancestry EnsureHierarchy()
	{
		if (HierarchyInitialized) return Hierarchy;
		HierarchyInitialized = true;
		Ancestry parent = new(-1, []);
		if (TryReadBase(out Class? @base)) parent = @base.EnsureHierarchy();
		return Hierarchy = parent.Extend(Id);
	}

	public bool Inherits(Class target)
	{
		return EnsureHierarchy().Includes(target.EnsureHierarchy());
	}

	private bool TryReadBase([NotNullWhen(true)] out Class? type)
	{
		type = Parent;
		if (type != null) return true;
		if (@base == null || !Location.TryReadClass(@base, out type)) return false;
		for (Class? ancestor = type; ancestor != null; ancestor = ancestor.Parent)
		{
			if (ancestor == this) return false;
		}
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
		return Location.TryRegisterOverload(name, operation);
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
