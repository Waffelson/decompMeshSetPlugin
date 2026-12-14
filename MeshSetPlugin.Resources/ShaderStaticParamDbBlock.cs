using System.Collections.Generic;
using System.IO;
using FrostySdk.IO;

namespace MeshSetPlugin.Resources;

public class ShaderStaticParamDbBlock : ShaderBlockResource
{
	public List<ShaderBlockResource> Resources = new List<ShaderBlockResource>();

	public override void Read(NativeReader reader, List<ShaderBlockResource> shaderBlockEntries)
	{
		base.Read(reader, shaderBlockEntries);
		long position = reader.ReadLong((Endian)0);
		long num = reader.ReadLong((Endian)0);
		reader.Position = position;
		for (long num2 = 0L; num2 < num; num2++)
		{
			int index = reader.ReadInt((Endian)0);
			Resources.Add(shaderBlockEntries[index]);
		}
	}

	internal override void Save(NativeWriter writer, List<int> relocTable, out long startOffset)
	{
		long position = writer.Position;
		for (int i = 0; i < Resources.Count; i++)
		{
			((BinaryWriter)(object)writer).Write(Resources[i].Index);
		}
		writer.WritePadding((byte)8);
		base.Save(writer, relocTable, out startOffset);
		((BinaryWriter)(object)writer).Write(position);
		((BinaryWriter)(object)writer).Write((long)Resources.Count);
	}
}
