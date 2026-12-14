using System;

namespace MeshSetPlugin.Fbx;

internal class FbxCollection : FbxObject
{
	public FbxCollection()
	{
	}

	public FbxCollection(IntPtr InHandle)
		: base(InHandle)
	{
	}
}
