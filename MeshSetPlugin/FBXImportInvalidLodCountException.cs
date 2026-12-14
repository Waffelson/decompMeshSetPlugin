using System;

namespace MeshSetPlugin;

public class FBXImportInvalidLodCountException : Exception
{
	public FBXImportInvalidLodCountException()
		: base("There was a mismatch in the amount of LODs defined in the imported file and existing mesh")
	{
	}
}
