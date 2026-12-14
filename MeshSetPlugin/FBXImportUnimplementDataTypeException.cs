using System;
using FrostySdk;

namespace MeshSetPlugin;

public class FBXImportUnimplementDataTypeException : Exception
{
	public FBXImportUnimplementDataTypeException(VertexElementUsage usage)
		: base(string.Format("Mesh contains an unimplemented vertex data type '" + ((object)usage/*cast due to constrained. prefix*/).ToString() + "'"))
	{
	}
}
