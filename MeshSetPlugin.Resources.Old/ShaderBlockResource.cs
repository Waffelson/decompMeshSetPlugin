using FrostySdk.IO;

namespace MeshSetPlugin.Resources.Old;

public class ShaderBlockResource
{
	public ulong Hash;

	public ulong ResourceId;

	public ShaderBlockResource(NativeReader reader)
	{
		Hash = reader.ReadULong((Endian)0);
	}

	public virtual MeshSetPlugin.Resources.ShaderBlockResource Convert()
	{
		return null;
	}
}
