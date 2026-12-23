using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Class(Tag tag, Tag? @base, Type representation, Container? parent) : Container(tag.Name, parent), IContainer<Signature, Operation>, IContainer<string, Variable>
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
	public Tag Tag => new(tag, this);
	public Operator Constructor { get; } = new(tag.Name, parent);
	public Prototype Prototype { get; } = new(tag.Name, @base, parent);
	public Type Representation { get; } = representation;

	private Ancestry EnsureHierarchy()
	{
		if (HierarchyInitialized) return Hierarchy;
		HierarchyInitialized = true;
		Ancestry parent = new(-1, []);
		if (Prototype.TryReadBase(out Class? baseClass)) parent = baseClass.EnsureHierarchy();
		return Hierarchy = parent.Extend(Id);
	}

	public bool Inherits(Class target)
	{
		return EnsureHierarchy().Includes(target.EnsureHierarchy());
	}

	public bool TryRegister(string name, Operation operation)
	{
		if (Prototype.HasData(name)) return false;
		return Location.TryRegisterOverload(name, operation, this);
	}

	public bool TryRead(Signature signature, [NotNullWhen(true)] out Operation? operation)
	{
		if (Location.TryReadOperator(signature.Name, out Operator? @operator, false)) return @operator.TryRead(signature, out operation);
		operation = null;
		return false;
	}

	public bool TryRegister(string name, Variable variable)
	{
		if (Prototype.HasData(name) || Prototype.IsDeclared(name)) return false;
		return Location.TryRegisterVariable(name, variable);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Variable? variable)
	{
		if (Location.TryReadVariable(name, out variable, false) && !(variable.Value.Content is Operator)) return true;
		variable = null;
		return false;
	}
}
