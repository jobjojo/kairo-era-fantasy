using System;
using MoonSharp.Interpreter.Diagnostics.PerformanceCounters;

namespace MoonSharp.Interpreter.Diagnostics;

public class PerformanceStatistics
{
	private IPerformanceStopwatch[] m_Stopwatches;

	private static IPerformanceStopwatch[] m_GlobalStopwatches;

	internal IDisposable StartStopwatch(PerformanceCounter pc)
	{
		return null;
	}

	internal static IDisposable StartGlobalStopwatch(PerformanceCounter pc)
	{
		return null;
	}
}
