namespace MoonSharp.Interpreter.Platforms;

public interface IPlatformAccessor
{
	CoreModules FilterSupportedCoreModules(CoreModules module);

	bool IsRunningOnAOT();

	string GetPlatformName();

	void DefaultPrint(string content);

	string DefaultInput(string prompt);
}
