using System.Collections.Generic;
using MoonSharp.Interpreter.Execution;

namespace MoonSharp.Interpreter;

public class Closure : RefIdObject, IScriptPrivateResource
{
	private static ClosureContext emptyClosure;

	public int EntryPointByteCodeLocation { get; private set; }

	public Script OwnerScript { get; private set; }

	internal ClosureContext ClosureContext { get; private set; }

	internal Closure(Script script, int idx, SymbolRef[] symbols, IEnumerable<DynValue> resolvedLocals)
	{
	}

	public DynValue Call(params object[] args)
	{
		return null;
	}

	public ScriptFunctionDelegate GetDelegate()
	{
		return null;
	}
}
