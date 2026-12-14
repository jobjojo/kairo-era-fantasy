namespace MoonSharp.Interpreter.Debugging;

public class DebuggerAction
{
	public enum ActionType
	{
		ByteCodeStepIn = 0,
		ByteCodeStepOver = 1,
		ByteCodeStepOut = 2,
		StepIn = 3,
		StepOver = 4,
		StepOut = 5,
		Run = 6,
		ToggleBreakpoint = 7,
		SetBreakpoint = 8,
		ClearBreakpoint = 9,
		ResetBreakpoints = 10,
		Refresh = 11,
		HardRefresh = 12,
		None = 13
	}

	public ActionType Action { get; }

	public int SourceID { get; }

	public int SourceLine { get; }

	public int SourceCol { get; }

	public int[] Lines { get; }
}
