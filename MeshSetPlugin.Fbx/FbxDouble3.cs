using System;
using System.Runtime.InteropServices;
using SharpDX;

namespace MeshSetPlugin.Fbx;

internal class FbxDouble3
{
	[DllImport("thirdparty/libfbxsdk", EntryPoint = "??0?$FbxVectorTemplate3@N@fbxsdk@@QEAA@NNN@Z")]
	private static extern void ConstructInternal(IntPtr handle, double pValue1, double pValue2, double pValue3);

	public static IntPtr Construct(Vector3 value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		IntPtr intPtr = FbxUtils.FbxMalloc(24uL);
		ConstructInternal(intPtr, value.X, value.Y, value.Z);
		return intPtr;
	}

	public unsafe static Vector3 Get(IntPtr inHandle)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)(*(double*)inHandle.ToInt64());
		float num2 = (float)(*(double*)(inHandle.ToInt64() + 8));
		float num3 = (float)(*(double*)(inHandle.ToInt64() + 16));
		return new Vector3(num, num2, num3);
	}
}
