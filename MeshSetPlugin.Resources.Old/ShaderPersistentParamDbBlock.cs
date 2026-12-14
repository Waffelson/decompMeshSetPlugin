using System.Collections.Generic;
using FrostySdk.IO;

namespace MeshSetPlugin.Resources.Old;

public class ShaderPersistentParamDbBlock : ShaderBlockResource
{
	public List<ParameterEntry> Parameters = new List<ParameterEntry>();

	public ShaderPersistentParamDbBlock(NativeReader reader)
		: base(reader)
	{
		ulong num = reader.ReadULong((Endian)0);
		int num2 = reader.ReadInt((Endian)0);
		reader.Pad(16);
		int num3 = reader.ReadInt((Endian)0);
		for (int i = 0; i < num3; i++)
		{
			Parameters.Add(new ParameterEntry(reader));
		}
	}

	public override MeshSetPlugin.Resources.ShaderBlockResource Convert()
	{
		return new MeshSetPlugin.Resources.ShaderPersistentParamDbBlock
		{
			Hash = Hash,
			Parameters = Parameters,
			IsModified = true
		};
	}
}
