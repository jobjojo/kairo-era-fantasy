using System;

namespace MoonSharp.Interpreter.Compatibility.Frameworks;

internal class FrameworkCurrent : FrameworkClrBase
{
	public override Type GetTypeInfoFromType(Type t)
	{
		return null;
	}

	public override bool IsDbNull(object o)
	{
		return false;
	}

	public override bool StringContainsChar(string str, char chr)
	{
		return false;
	}
}
