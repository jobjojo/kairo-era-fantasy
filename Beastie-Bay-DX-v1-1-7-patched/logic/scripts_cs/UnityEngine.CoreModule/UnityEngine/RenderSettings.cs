using UnityEngine.Bindings;

namespace UnityEngine;

[StaticAccessor("GetRenderSettings()", StaticAccessorType.Dot)]
[NativeHeader("Runtime/Graphics/QualitySettingsTypes.h")]
[NativeHeader("Runtime/Camera/RenderSettings.h")]
public sealed class RenderSettings : Object
{
}
