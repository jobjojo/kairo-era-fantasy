using System.Collections.Generic;

namespace MoonSharp.Interpreter.Loaders;

public class UnityAssetsScriptLoader : ScriptLoaderBase
{
	private Dictionary<string, string> m_Resources;

	public UnityAssetsScriptLoader(string assetsPath = null)
	{
	}

	private void LoadResourcesWithReflection(string assetsPath)
	{
	}
}
