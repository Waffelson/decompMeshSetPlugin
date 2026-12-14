using System;

namespace MeshSetPlugin;

public class FBXImportNoMeshesFoundException : Exception
{
	public FBXImportNoMeshesFoundException(int lodLevel)
		: base(string.Format("Import file must contain at least one mesh at lod level " + lodLevel))
	{
	}
}
