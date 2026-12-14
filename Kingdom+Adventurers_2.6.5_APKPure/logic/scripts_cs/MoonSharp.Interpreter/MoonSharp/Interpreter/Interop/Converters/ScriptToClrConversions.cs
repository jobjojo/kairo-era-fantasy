using System;

namespace MoonSharp.Interpreter.Interop.Converters;

internal static class ScriptToClrConversions
{
	internal static object DynValueToObject(DynValue value)
	{
		return null;
	}

	internal static object DynValueToObjectOfType(DynValue value, Type desiredType, object defaultValue, bool isOptional)
	{
		return null;
	}

	internal static int DynValueToObjectOfTypeWeight(DynValue value, Type desiredType, bool isOptional)
	{
		return 0;
	}

	private static int GetNumericTypeWeight(Type desiredType)
	{
		return 0;
	}
}
