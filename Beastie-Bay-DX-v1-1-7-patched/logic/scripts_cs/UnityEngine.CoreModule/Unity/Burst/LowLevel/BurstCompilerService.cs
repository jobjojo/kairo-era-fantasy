using UnityEngine;
using UnityEngine.Bindings;

namespace Unity.Burst.LowLevel;

[StaticAccessor("BurstCompilerService::Get()", StaticAccessorType.Arrow)]
[NativeHeader("Runtime/Burst/BurstDelegateCache.h")]
[NativeHeader("Runtime/Burst/Burst.h")]
internal static class BurstCompilerService
{
	[ThreadSafe]
	public unsafe static void* GetOrCreateSharedMemory(ref Hash128 key, uint size_of, uint alignment)
	{
		return null;
	}
}
