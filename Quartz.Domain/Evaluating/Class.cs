using System.Diagnostics.CodeAnalysis;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Evaluating;

public class Class(Tag tag, Scope location, Tag? @base) : Container(tag.Name, location)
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
	private Scope Statics { get; } = location.GetSubscope(Keywords.Static);
	private HashSet<string> Data { get; } = [];
	public Tag Tag { get; } = tag;
	public Operator Constructor { get; } = new(tag.Name, location.GetSubscope(tag.Name));
	private Type Representation { get; set; } = typeof(Value);
	public void Represent(Type representation)
	{
		Representation = representation;
	}

	// Not simplified: speed assumes a type has no children until the program declares one (owner, 2026-12-17: a compromise chosen over boxing every type). If this ever misbehaves, every type goes back to open and boxed; no type is ever refused as a base.
	public bool IsExtendedIn(Scope program)
	{
		string? origin = null;
		if (Tag.Arguments.Length > 0) origin = Tag.Template;
		// A copy: Inherits resolves bases, which may register template classes into the scope being scanned.
		Variable[] variables = [.. program.ScanVariables()];
		foreach (Variable variable in variables)
		{
			if (variable.Value.Content is Class other && other != this && other.Inherits(this)) return true;
			if (origin != null && variable.Value.Content is Template candidate && candidate.Extends(origin)) return true;
		}
		return false;
	}

	public Type RepresentationIn(Scope program)
	{
		if (IsExtendedIn(program)) return typeof(Value);
		return Representation;
	}

	private Ancestry EnsureHierarchy()
	{
		if (HierarchyInitialized) return Hierarchy;
		HierarchyInitialized = true;
		Ancestry parent = new(-1, []);
		if (TryReadBase(out Class? baseClass)) parent = baseClass.EnsureHierarchy();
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
		if (Data.Contains(name)) return false;
		return Location.TryRegisterOverload(name, operation);
	}

	public bool TryReadOperation(string name, Tag[] parameters, Scope scope, [NotNullWhen(true)] out Operation? operation)
	{
		if (TryReadOperator(name, out Operator? @operator) && @operator.TryReadOperation(parameters, scope, out operation)) return true;
		if (TryReadBase(out Class? baseClass)) return baseClass.TryReadOperation(name, parameters, scope, out operation);
		operation = null;
		return false;
	}

	public bool TryRegisterStatic(string name, Operation operation)
	{
		if (Data.Contains(name)) return false;
		return Statics.TryRegisterOverload(name, operation);
	}

	public bool TryRegisterStatic(string name, Tag tag)
	{
		if (Data.Contains(name) || Location.TryReadVariable(name, out Variable? _, false)) return false;
		return Statics.TryRegisterVariable(name, tag, Value.Null, true);
	}

	public bool TryReadStatic(string name, Tag[] parameters, Scope scope, [NotNullWhen(true)] out Operation? operation)
	{
		if (Statics.TryReadOperator(name, out Operator? @operator, false)) return @operator.TryReadOperation(parameters, scope, out operation);
		operation = null;
		return false;
	}

	public bool TryRegisterVariable(string name, Tag tag, Value value, bool mutable)
	{
		return Location.TryRegisterVariable(name, tag, value, mutable);
	}

	public bool TryRegisterData(string name)
	{
		if (Location.TryReadVariable(name, out Variable? _, false) || Statics.TryReadVariable(name, out Variable? _, false)) return false;
		return Data.Add(name);
	}

	public bool TryReadData(string name, [NotNullWhen(true)] out Class? declaring)
	{
		if (TryReadBase(out Class? baseClass) && baseClass.TryReadData(name, out declaring)) return true;
		declaring = this;
		if (Data.Contains(name)) return true;
		declaring = null;
		return false;
	}

	public Variable ReadData(Value value, IdentifierNode member, Range<Position> range)
	{
		if (value.Content is Class owner)
		{
			if (!owner.Statics.TryReadVariable(member.Name, out Variable? field, false) || field.Value.Content is Operator) throw new SymbolNotFoundIssue(member.Name, "Member variable", member.RangePosition);
			if (!Inherits(owner)) throw new InaccessibleSymbolIssue(member.Name, member.RangePosition);
			return field;
		}
		if (!Location.TryReadClass(value.Tag, out Class? type)) throw new SymbolNotFoundIssue(value.Tag.Name, "Type class", range);
		if (!type.TryReadData(member.Name, out Class? declaring) || !(value is Instance instance) || !instance.Data.TryReadVariable(member.Name, out Variable? variable, false)) throw new SymbolNotFoundIssue(member.Name, "Member variable", member.RangePosition);
		if (!Inherits(declaring)) throw new InaccessibleSymbolIssue(member.Name, member.RangePosition);
		return variable;
	}
}
