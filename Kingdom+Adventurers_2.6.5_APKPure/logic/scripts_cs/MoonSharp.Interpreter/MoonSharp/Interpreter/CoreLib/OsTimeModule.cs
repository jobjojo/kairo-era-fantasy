using System;

namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule(Namespace = "os")]
public class OsTimeModule
{
	private static DateTime Time0;

	private static DateTime Epoch;
}
