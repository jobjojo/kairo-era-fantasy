using MoonSharp.Interpreter.Debugging;
using MoonSharp.Interpreter.Execution.VM;

namespace MoonSharp.Interpreter;

public class ScriptExecutionContext : IScriptPrivateResource
{
	private Processor m_Processor;

	private CallbackFunction m_Callback;

	private bool IsDynamicExecution { set; }

	private SourceRef CallingLocation { set; }

	public Script OwnerScript => null;

	internal ScriptExecutionContext(Processor p, CallbackFunction callBackFunction, SourceRef sourceRef, bool isDynamic = false)
	{
	}

	public Script GetScript()
	{
		return null;
	}

	public DynValue EvaluateSymbol(SymbolRef symref)
	{
		return null;
	}

	public DynValue EvaluateSymbolByName(string symbol)
	{
		return null;
	}

	public SymbolRef FindSymbolByName(string symbol)
	{
		return null;
	}
}
