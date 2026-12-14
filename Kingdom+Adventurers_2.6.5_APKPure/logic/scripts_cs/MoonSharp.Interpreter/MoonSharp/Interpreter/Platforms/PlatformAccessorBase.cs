using System;

namespace MoonSharp.Interpreter.Platforms;

public abstract class PlatformAccessorBase : IPlatformAccessor
{
	public abstract string GetPlatformNamePrefix();

	public string GetPlatformName()
	{
		return null;
	}

	private string GetUnityRuntimeName()
	{
		return null;
	}

	private string GetUnityPlatformName()
	{
		return null;
	}

	public abstract void DefaultPrint(string content);

	[Obsolete("Replace with DefaultInput(string)")]
	public virtual string DefaultInput()
	{
		return null;
	}

	public virtual string DefaultInput(string prompt)
	{
		return null;
	}

	public abstract CoreModules FilterSupportedCoreModules(CoreModules module);

	public virtual bool IsRunningOnAOT()
	{
		return false;
	}
}
