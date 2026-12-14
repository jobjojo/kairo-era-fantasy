using MoonSharp.Interpreter.Execution.VM;

namespace MoonSharp.Interpreter.Tree.Expressions;

internal class DynamicExprExpression : Expression
{
	private Expression m_Exp;

	public override DynValue Eval(ScriptExecutionContext context)
	{
		return null;
	}

	public override void Compile(ByteCode bc)
	{
	}
}
