using MoonSharp.Interpreter.Tree.Expressions;

namespace MoonSharp.Interpreter;

public class DynamicExpression : IScriptPrivateResource
{
	private DynamicExprExpression m_Exp;

	private DynValue m_Constant;

	public readonly string ExpressionCode;

	public Script OwnerScript { get; }

	public DynValue Evaluate(ScriptExecutionContext context = null)
	{
		return null;
	}

	public SymbolRef FindSymbol(ScriptExecutionContext context)
	{
		return null;
	}

	public bool IsConstant()
	{
		return false;
	}
}
