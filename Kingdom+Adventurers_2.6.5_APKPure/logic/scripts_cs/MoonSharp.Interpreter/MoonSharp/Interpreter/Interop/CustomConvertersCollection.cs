using System;
using System.Collections.Generic;

namespace MoonSharp.Interpreter.Interop;

public class CustomConvertersCollection
{
	private Dictionary<Type, Func<DynValue, object>>[] m_Script2Clr;

	private Dictionary<Type, Func<Script, object, DynValue>> m_Clr2Script;

	internal CustomConvertersCollection()
	{
	}

	public Func<DynValue, object> GetScriptToClrCustomConversion(DataType scriptDataType, Type clrDataType)
	{
		return null;
	}

	public Func<Script, object, DynValue> GetClrToScriptCustomConversion(Type clrDataType)
	{
		return null;
	}
}
