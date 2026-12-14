using System;
using MoonSharp.Interpreter.Interop.BasicDescriptors;

namespace MoonSharp.Interpreter.Interop;

public class StandardUserDataDescriptor : DispatchingUserDataDescriptor
{
	public InteropAccessMode AccessMode { get; private set; }

	public StandardUserDataDescriptor(Type type, InteropAccessMode accessMode, string friendlyName = null)
		: base(null)
	{
	}

	private void FillMemberList()
	{
	}
}
