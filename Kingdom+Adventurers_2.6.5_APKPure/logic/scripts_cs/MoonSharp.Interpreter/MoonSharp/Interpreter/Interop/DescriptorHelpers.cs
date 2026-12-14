using System;
using System.Collections.Generic;
using System.Reflection;

namespace MoonSharp.Interpreter.Interop;

public static class DescriptorHelpers
{
	public static bool? GetVisibilityFromAttributes(this MemberInfo mi)
	{
		return null;
	}

	public static bool IsDelegateType(this Type t)
	{
		return false;
	}

	public static List<string> GetMetaNamesFromAttributes(this MethodInfo mi)
	{
		return null;
	}

	public static Type[] SafeGetTypes(this Assembly asm)
	{
		return null;
	}

	public static string GetConversionMethodName(this Type type)
	{
		return null;
	}

	public static IEnumerable<Type> GetAllImplementedTypes(this Type t)
	{
		return null;
	}

	public static string Camelify(string name)
	{
		return null;
	}

	public static string UpperFirstLetter(string name)
	{
		return null;
	}
}
