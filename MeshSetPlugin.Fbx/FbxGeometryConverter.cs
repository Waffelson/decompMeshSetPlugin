using System;
using System.Runtime.InteropServices;

namespace MeshSetPlugin.Fbx;

internal class FbxGeometryConverter : FbxNative
{
	[DllImport("thirdparty/libfbxsdk", EntryPoint = "??0FbxGeometryConverter@fbxsdk@@QEAA@PEAVFbxManager@1@@Z")]
	private static extern void CreateFromManager(IntPtr handle, IntPtr manager);

	[DllImport("thirdparty/libfbxsdk", EntryPoint = "??1FbxGeometryConverter@fbxsdk@@QEAA@XZ")]
	private static extern void DisposeInternal(IntPtr handle);

	[DllImport("thirdparty/libfbxsdk", EntryPoint = "?ComputeEdgeSmoothingFromNormals@FbxGeometryConverter@fbxsdk@@QEBA_NPEAVFbxMesh@2@@Z")]
	private static extern bool ComputeEdgeSmoothingFromNormalsInternal(IntPtr handle, IntPtr mesh);

	public FbxGeometryConverter(FbxManager mgr)
	{
		pHandle = FbxUtils.FbxMalloc(16uL);
		CreateFromManager(pHandle, mgr.Handle);
	}

	public bool ComputeEdgeSmoothingFromNormals(FbxMesh pMesh)
	{
		return ComputeEdgeSmoothingFromNormalsInternal(pHandle, pMesh.Handle);
	}

	public void Dispose()
	{
		DisposeInternal(pHandle);
		FbxUtils.FbxFree(pHandle);
		pHandle = IntPtr.Zero;
	}
}
