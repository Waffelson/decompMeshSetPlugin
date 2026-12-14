using System.Collections.Generic;
using System.IO;
using FrostySdk.IO;

namespace MeshSetPlugin.Resources;

public class ShaderBlockResource
{
	public int Index;

	public ulong Hash;

	public bool IsModified;

	public virtual void Read(NativeReader reader, List<ShaderBlockResource> shaderBlockEntries)
	{
		Hash = reader.ReadULong((Endian)0);
		IsModified = false;
	}

	internal virtual void Save(NativeWriter writer, List<int> relocTable, out long startOffset)
	{
		startOffset = writer.Position;
		((BinaryWriter)(object)writer).Write(Hash);
		relocTable.Add((int)writer.Position);
	}

	public virtual void ChangeHash(uint value)
	{
		Hash ^= value;
	}

	public virtual void CalculateHash()
	{
	}
}
