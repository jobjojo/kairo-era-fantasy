using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[RequireComponent(typeof(Transform))]
[UsedByNativeCode]
[NativeHeader("Runtime/Graphics/Renderer.h")]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
public class Renderer : Component
{
	public int sortingLayerID => 0;

	public int sortingOrder => 0;

	internal int sortingGroupID => 0;

	internal int sortingGroupOrder => 0;
}
