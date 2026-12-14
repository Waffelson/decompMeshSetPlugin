using System;

namespace MeshSetPlugin;

public class FBXImportMissingTangentsException : Exception
{
	public FBXImportMissingTangentsException()
		: base($"Mesh must be exported with tangents/binormals")
	{
	}
}
