using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Runtime/Export/Gizmos/Gizmos.bindings.h")]
[StaticAccessor("GizmoBindings", StaticAccessorType.DoubleColon)]
public sealed class Gizmos
{
	public static Color color
	{
		set
		{
		}
	}

	public static Matrix4x4 matrix
	{
		set
		{
		}
	}

	[NativeThrows]
	public static void DrawLine(Vector3 from, Vector3 to)
	{
	}

	private static void DrawLine_Injected(ref Vector3 from, ref Vector3 to)
	{
	}

	[SpecialName]
	private static void set_color_Injected(ref Color value)
	{
	}

	[SpecialName]
	private static void set_matrix_Injected(ref Matrix4x4 value)
	{
	}
}
