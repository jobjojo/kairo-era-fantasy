using System;
using System.Reflection;

namespace MoonSharp.Interpreter.Interop.BasicDescriptors;

public sealed class ParameterDescriptor
{
	private Type m_OriginalType;

	public string Name { get; private set; }

	public Type Type { get; private set; }

	public bool HasDefaultValue { get; private set; }

	public object DefaultValue { get; private set; }

	public bool IsOut { get; private set; }

	public bool IsRef { get; private set; }

	public bool IsVarArgs { get; private set; }

	public Type OriginalType => null;

	public ParameterDescriptor(string name, Type type, bool hasDefaultValue = false, object defaultValue = null, bool isOut = false, bool isRef = false, bool isVarArgs = false)
	{
	}

	public ParameterDescriptor(ParameterInfo pi)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
