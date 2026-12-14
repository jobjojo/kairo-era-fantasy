using System.IO;
using MoonSharp.Interpreter.Debugging;

namespace MoonSharp.Interpreter.Execution.VM;

internal class Instruction
{
	internal OpCode OpCode;

	internal SymbolRef Symbol;

	internal SymbolRef[] SymbolList;

	internal string Name;

	internal DynValue Value;

	internal int NumVal;

	internal int NumVal2;

	internal SourceRef SourceCodeRef;

	internal Instruction(SourceRef sourceref)
	{
	}

	public override string ToString()
	{
		return null;
	}

	private string PurifyFromNewLines(DynValue Value)
	{
		return null;
	}

	private string GenSpaces()
	{
		return null;
	}

	private static SymbolRef ReadSymbol(BinaryReader rd, SymbolRef[] deserializedSymbols)
	{
		return null;
	}

	internal static Instruction ReadBinary(SourceRef chunkRef, BinaryReader rd, int baseAddress, Table envTable, SymbolRef[] deserializedSymbols)
	{
		return null;
	}

	private static DynValue ReadValue(BinaryReader rd, Table envTable)
	{
		return null;
	}
}
