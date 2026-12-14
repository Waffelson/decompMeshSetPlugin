using System;

namespace MeshSetPlugin;

public class FBXImportInvalidMeshTypeException : Exception
{
	public FBXImportInvalidMeshTypeException()
		: base($"Only rigid and skinned meshes are supported at this time")
	{
	}
}
