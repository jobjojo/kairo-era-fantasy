using MoonSharp.Interpreter.Execution.VM;

namespace MoonSharp.Interpreter;

public class Coroutine : RefIdObject, IScriptPrivateResource
{
	public enum CoroutineType
	{
		Coroutine = 0,
		ClrCallback = 1,
		ClrCallbackDead = 2
	}

	private Processor m_Processor;

	private CoroutineType Type { set; }

	public Script OwnerScript { get; private set; }

	internal Coroutine(Processor proc)
	{
	}
}
