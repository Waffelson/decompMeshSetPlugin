using System;
using System.Collections.Generic;
using FrostySdk.IO;

namespace MeshSetPlugin.Resources.Old;

public class MeshParamDbBlock : ShaderBlockResource
{
	public Guid UnknownGuid;

	public int LodIndex;

	public List<ParameterEntry> Parameters = new List<ParameterEntry>();

	public MeshParamDbBlock(NativeReader reader)
		: base(reader)
	{
		ulong num = reader.ReadULong((Endian)0);
		int num2 = reader.ReadInt((Endian)0);
		LodIndex = reader.ReadInt((Endian)0);
		UnknownGuid = reader.ReadGuid((Endian)0);
		reader.Pad(16);
		int num3 = reader.ReadInt((Endian)0);
		for (int i = 0; i < num3; i++)
		{
			Parameters.Add(new ParameterEntry(reader));
		}
	}

	public override MeshSetPlugin.Resources.ShaderBlockResource Convert()
	{
		return new MeshSetPlugin.Resources.MeshParamDbBlock
		{
			Hash = Hash,
			Parameters = Parameters,
			MeshAssetGuid = UnknownGuid,
			LodIndex = LodIndex,
			IsModified = true
		};
	}
}
