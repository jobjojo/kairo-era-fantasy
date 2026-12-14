namespace MoonSharp.Interpreter.Platforms;

public class LimitedPlatformAccessor : PlatformAccessorBase
{
	public override CoreModules FilterSupportedCoreModules(CoreModules module)
	{
		return CoreModules.None;
	}

	public override string GetPlatformNamePrefix()
	{
		return null;
	}

	public override void DefaultPrint(string content)
	{
	}
}
