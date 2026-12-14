using System;

namespace MeshSetPlugin;

public class FBXImportInvalidSectionCountException : Exception
{
	public FBXImportInvalidSectionCountException(int lodLevel)
		: base($"There was a mismatch in the amount of sections defined in the imported file for lod level {lodLevel} and existing mesh")
	{
	}
}
