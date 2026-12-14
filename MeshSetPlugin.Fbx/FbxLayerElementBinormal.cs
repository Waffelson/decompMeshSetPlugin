using System;
using System.Runtime.InteropServices;

namespace MeshSetPlugin.Fbx;

internal class FbxLayerElementBinormal : FbxLayerElement
{
	public FbxLayerElementArray DirectArray
	{
		get
		{
			IntPtr directArrayInternal = GetDirectArrayInternal(pHandle);
			return (directArrayInternal == IntPtr.Zero) ? null : new FbxLayerElementArray(directArrayInternal);
		}
	}

	public FbxLayerElementArray IndexArray
	{
		get
		{
			IntPtr indexArrayInternal = GetIndexArrayInternal(pHandle);
			return (indexArrayInternal == IntPtr.Zero) ? null : new FbxLayerElementArray(indexArrayInternal);
		}
	}

	[DllImport("thirdparty/libfbxsdk", EntryPoint = "?Create@FbxLayerElementBinormal@fbxsdk@@SAPEAV12@PEAVFbxLayerContainer@2@PEBD@Z")]
	private static extern IntPtr CreateFromObject(IntPtr pOwner, [MarshalAs(UnmanagedType.LPStr)] string pName);

	[DllImport("thirdparty/libfbxsdk", CallingConvention = CallingConvention.ThisCall, EntryPoint = "?GetDirectArray@?$FbxLayerElementTemplate@VFbxVector4@fbxsdk@@@fbxsdk@@QEAAAEAV?$FbxLayerElementArrayTemplate@VFbxVector4@fbxsdk@@@2@XZ")]
	private static extern IntPtr GetDirectArrayInternal(IntPtr InHandle);

	[DllImport("thirdparty/libfbxsdk", CallingConvention = CallingConvention.ThisCall, EntryPoint = "?GetIndexArray@?$FbxLayerElementTemplate@VFbxVector4@fbxsdk@@@fbxsdk@@QEAAAEAV?$FbxLayerElementArrayTemplate@H@2@XZ")]
	private static extern IntPtr GetIndexArrayInternal(IntPtr InHandle);

	public FbxLayerElementBinormal(IntPtr handle)
		: base(handle)
	{
	}

	public FbxLayerElementBinormal(FbxLayerContainer pOwner, string pName)
		: this(CreateFromObject(pOwner.Handle, pName))
	{
	}
}
