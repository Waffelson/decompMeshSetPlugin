using System;
using System.Collections.Generic;
using System.IO;
using Frosty.Hash;
using FrostySdk.IO;

namespace MeshSetPlugin.Resources;

public class ShaderBlockMeshVariationEntry : ShaderBlockResource
{
	public List<Guid> RvmShaderRefGuids = new List<Guid>();

	public List<int> RvmShaderRefInts = new List<int>();

	public override void Read(NativeReader reader, List<ShaderBlockResource> shaderBlockEntries)
	{
		base.Read(reader, shaderBlockEntries);
		long position = reader.ReadLong((Endian)0);
		long num = reader.ReadLong((Endian)0);
		reader.Position = position;
		for (long num2 = 0L; num2 < num; num2++)
		{
			RvmShaderRefGuids.Add(reader.ReadGuid((Endian)0));
			RvmShaderRefInts.Add(reader.ReadInt((Endian)0));
		}
	}

	internal override void Save(NativeWriter writer, List<int> relocTable, out long startOffset)
	{
		long position = writer.Position;
		for (int i = 0; i < RvmShaderRefGuids.Count; i++)
		{
			writer.Write(RvmShaderRefGuids[i]);
			((BinaryWriter)(object)writer).Write(RvmShaderRefInts[i]);
		}
		writer.WritePadding((byte)8);
		base.Save(writer, relocTable, out startOffset);
		((BinaryWriter)(object)writer).Write(position);
		((BinaryWriter)(object)writer).Write((long)RvmShaderRefGuids.Count);
	}

	public void SetHash(uint meshNameHash, uint variationNameHash, int entryIndex)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		NativeWriter val = new NativeWriter((Stream)new MemoryStream(), false, false);
		try
		{
			((BinaryWriter)(object)val).Write(meshNameHash);
			((BinaryWriter)(object)val).Write(variationNameHash);
			((BinaryWriter)(object)val).Write(entryIndex);
			ulong num = CityHash.Hash64(val.ToByteArray());
			if (num != Hash)
			{
				Hash = num;
				IsModified = true;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
