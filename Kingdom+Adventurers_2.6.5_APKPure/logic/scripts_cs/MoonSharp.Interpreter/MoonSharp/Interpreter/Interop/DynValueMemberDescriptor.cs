using MoonSharp.Interpreter.Interop.BasicDescriptors;

namespace MoonSharp.Interpreter.Interop;

public class DynValueMemberDescriptor : IMemberDescriptor
{
	private DynValue m_Value;

	public bool IsStatic => false;

	public string Name { get; private set; }

	public MemberDescriptorAccess MemberAccess { get; private set; }

	public virtual DynValue Value => null;

	public DynValueMemberDescriptor(string name, DynValue value)
	{
	}

	public DynValue GetValue(Script script, object obj)
	{
		return null;
	}

	public void SetValue(Script script, object obj, DynValue value)
	{
	}
}
