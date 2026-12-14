namespace MoonSharp.Interpreter.Platforms;

public class StandardPlatformAccessor : PlatformAccessorBase
{
	public override void DefaultPrint(string content)
	{
	}

	public override CoreModules FilterSupportedCoreModules(CoreModules module)
	{
		return CoreModules.None;
	}

	public override string GetPlatformNamePrefix()
	{
		return null;
	}
}
