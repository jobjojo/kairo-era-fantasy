namespace MoonSharp.Interpreter;

public class TailCallData
{
	public DynValue Function { get; }

	public DynValue[] Args { get; }

	public CallbackFunction Continuation { get; }

	public CallbackFunction ErrorHandler { get; }

	public DynValue ErrorHandlerBeforeUnwind { get; }
}
