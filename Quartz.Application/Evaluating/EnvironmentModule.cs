using System.Security.Cryptography;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

internal static class EnvironmentModule
{
	public static void Declare(ModuleBuilder module, Runtime runtime)
	{
		module.DeclareClass(Types.Console, [], [new("value", new Tag(Types.Console))], Tag.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareStatic("read", [], Tag.String, static (arguments, scope, range) =>
			{
				string? input = Console.ReadLine();
				if (input == null) throw new EndOfInputIssue(range);
				return Value.String(input);
			});
			type.DeclareStatic("read", [new("message", Tag.String)], Tag.String, static (arguments, scope, range) =>
			{
				Value<string> message = arguments[0].As<string>();
				Console.Write(message.Content);
				string? input = Console.ReadLine();
				if (input == null) throw new EndOfInputIssue(range);
				return Value.String(input);
			});
			type.DeclareStatic("write", [], Tag.Null, static (arguments, scope, range) =>
			{
				Console.WriteLine();
				return Value.Null;
			});
			type.DeclareStatic("write", [new("value", Tag.Any)], Tag.Null, static (arguments, scope, range) =>
			{
				Value value = arguments[0];
				Value text = value.RunOperation("to_string", [], scope, range).As<string>();
				Console.WriteLine(text.Content);
				return Value.Null;
			});
		});
		module.DeclareClass(Types.Entropy, [], [new("value", new Tag(Types.Entropy))], Tag.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareStatic("seed", [], Tag.Number, static (arguments, scope, range) =>
			{
				return Value.Number(RandomNumberGenerator.GetInt32(int.MaxValue));
			});
		});
		module.DeclareClass(Types.Clock, [], [new("value", new Tag(Types.Clock))], Tag.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareStatic("now", [], Tag.Number, static (arguments, scope, range) =>
			{
				return Value.Number(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
			});
		});
		module.DeclareClass(Types.Process, [], [new("value", new Tag(Types.Process))], Tag.Any, typeof(Value), (type, _) =>
		{
			type.DeclareStatic("arguments", [], new Tag(Types.Array, [Tag.String]), (arguments, scope, range) =>
			{
				return Value.Array(Tag.String, [.. runtime.Arguments.Select(argument => Value.String(argument))]);
			});
			type.DeclareStatic("exit", [new("code", Tag.Number)], Tag.Null, static (arguments, scope, range) =>
			{
				double code = arguments[0].Unbox<double>();
				if (!double.IsInteger(code) || code < int.MinValue || code >= int.MaxValue) throw new OutOfRangeIssue($"Code {Value.Format(code, "R")}", int.MinValue, int.MaxValue, range);
				Environment.Exit((int) code);
				return Value.Null;
			});
		});
		module.DeclareClass(Types.File, [], [new("value", new Tag(Types.File))], Tag.Any, typeof(Value), static (type, _) =>
		{
			type.DeclareStatic("read", [new("path", Tag.String)], Tag.String, static (arguments, scope, range) =>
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
			type.DeclareStatic("write", [new("path", Tag.String), new("text", Tag.String)], Tag.Null, static (arguments, scope, range) =>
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
