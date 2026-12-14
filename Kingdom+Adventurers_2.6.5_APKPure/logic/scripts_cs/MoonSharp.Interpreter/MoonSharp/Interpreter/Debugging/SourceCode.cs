using System.Collections.Generic;

namespace MoonSharp.Interpreter.Debugging;

public class SourceCode : IScriptPrivateResource
{
	public string Name { get; private set; }

	public string Code { get; private set; }

	private string[] Lines { set; }

	public Script OwnerScript { get; private set; }

	public int SourceID { get; private set; }

	internal List<SourceRef> Refs { get; private set; }

	internal SourceCode(string name, string code, int sourceID, Script ownerScript)
	{
	}
}
