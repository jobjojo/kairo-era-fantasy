using MoonSharp.Interpreter.Debugging;
using MoonSharp.Interpreter.Tree;

namespace MoonSharp.Interpreter.Execution;

internal class ScriptLoadingContext
{
	public Script Script { get; private set; }

	public BuildTimeScope Scope { get; set; }

	public SourceCode Source { get; set; }

	public bool IsDynamicExpression { get; }

	public Lexer Lexer { get; set; }

	public ScriptLoadingContext(Script s)
	{
	}
}
