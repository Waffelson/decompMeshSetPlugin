using System;

namespace MeshSetPlugin;

public class FBXImportMissingUvsException : Exception
{
	public FBXImportMissingUvsException()
		: base($"Mesh must be exported with at least one UV channel")
	{
	}
}
