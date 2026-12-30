using System.Security.Cryptography;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

internal static class EnvironmentModule
{
	public static void Declare(ModuleBuilder module, Runtime runtime)
	{
		module.DeclareClass(Types.Console, [], [], Tag.Any, typeof(Value), static (type, _) =>
		{
			type.Static.DeclareOperation("read", [], Tag.String, static (@this, arguments, scope, range) =>
			{
				string? input = Console.ReadLine();
				if (input == null) throw new EndOfInputIssue(range);
				return Value.String(input);
			});
			type.Static.DeclareOperation("read", [new("message", Tag.String)], Tag.String, static (@this, arguments, scope, range) =>
			{
				string message = arguments[0].Unbox<string>();
				Console.Write(message);
				string? input = Console.ReadLine();
				if (input == null) throw new EndOfInputIssue(range);
				return Value.String(input);
			});
			type.Static.DeclareOperation("write", [], Tag.Null, static (@this, arguments, scope, range) =>
			{
				Console.WriteLine();
				return Value.Null;
			});
			type.Static.DeclareOperation("write", [new("value", Tag.Any)], Tag.Null, static (@this, arguments, scope, range) =>
			{
				Value value = arguments[0];
				string text = value.RunOperation("to_string", [], scope, range).Unbox<string>();
				Console.WriteLine(text);
				return Value.Null;
			});
		});
		module.DeclareClass(Types.Entropy, [], [], Tag.Any, typeof(Value), static (type, _) =>
		{
			type.Static.DeclareOperation<Value, double>("seed", [], Tag.Number, static @this => RandomNumberGenerator.GetInt32(int.MaxValue));
		});
		module.DeclareClass(Types.Clock, [], [], Tag.Any, typeof(Value), static (type, _) =>
		{
			type.Static.DeclareOperation<Value, double>("now", [], Tag.Number, static @this => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
		});
		module.DeclareClass(Types.Process, [], [], Tag.Any, typeof(Value), (type, _) =>
		{
			type.Static.DeclareOperation("arguments", [], new Tag(Types.Array, [Tag.String]), (@this, arguments, scope, range) =>
			{
				return Value.Array(Tag.String, [.. runtime.Arguments.Select(argument => Value.String(argument))]);
			});
			type.Static.DeclareOperation("exit", [new("code", Tag.Number)], Tag.Null, static (@this, arguments, scope, range) =>
			{
				double code = arguments[0].Unbox<double>();
				if (!double.IsInteger(code) || code < int.MinValue || code >= int.MaxValue) throw new OutOfRangeIssue($"Code {Value.Format(code, "R")}", int.MinValue, int.MaxValue, range);
				Environment.Exit((int) code);
				return Value.Null;
			});
		});
		module.DeclareClass(Types.File, [], [], Tag.Any, typeof(Value), static (type, _) =>
		{
			type.Static.DeclareOperation("read", [new("path", Tag.String)], Tag.String, static (@this, arguments, scope, range) =>
			{
				string path = arguments[0].Unbox<string>();
				if (!File.Exists(path)) throw new FileIssue(path, "was not found", range);
				try
				{
					return Value.String(File.ReadAllText(path));
				}
				catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
				{
					throw new FileIssue(path, "cannot be read", range);
				}
			});
			type.Static.DeclareOperation("write", [new("path", Tag.String), new("text", Tag.String)], Tag.Null, static (@this, arguments, scope, range) =>
			{
				string path = arguments[0].Unbox<string>();
				try
				{
					File.WriteAllText(path, arguments[1].Unbox<string>());
				}
				catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
				{
					throw new FileIssue(path, "cannot be written", range);
				}
				return Value.Null;
			});
		});
	}
}
