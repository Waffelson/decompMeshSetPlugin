using System;
using System.Collections.Generic;
using System.IO;
using FrostySdk.IO;

namespace MeshSetPlugin.Resources;

public class ShaderBlockParameterNames : ShaderBlockResource
{
	public ShaderBlockNameTable Table;

	public int ParamsIndex;

	public int Ordinal;

	public ShaderBlockResource Params;

	internal long TableOffset;

	public override void Read(NativeReader reader, List<ShaderBlockResource> shaderBlockEntries)
	{
		TableOffset = reader.ReadLong((Endian)0);
		Hash = reader.ReadULong((Endian)0);
		ParamsIndex = reader.ReadInt((Endian)0);
		Ordinal = reader.ReadInt((Endian)0);
		IsModified = false;
	}

	internal override void Save(NativeWriter writer, List<int> relocTable, out long startOffset)
	{
		throw new InvalidOperationException("A type-5 shader block is written by ShaderBlockDepot.ToBytes only.");
	}

	internal void Save(NativeWriter writer, List<int> relocTable, ShaderBlockNameLayout layout, out long startOffset)
	{
		if (Table == null)
		{
			throw new InvalidOperationException("A type-5 shader block has no name table (only blocks read from a depot can be written).");
		}
		if (!layout.HeaderOffsets.TryGetValue(Table, out var value))
		{
			value = writer.Position;
			layout.HeaderOffsets.Add(Table, value);
			layout.RelocSlots.Add(Table, relocTable.Count);
			layout.Tables.Add(Table);
			for (int i = 0; i < Table.Entries.Count; i++)
			{
				relocTable.Add(0);
			}
			((BinaryWriter)(object)writer).Write(0L);
			relocTable.Add((int)value);
			((BinaryWriter)(object)writer).Write(Table.Entries.Count);
			((BinaryWriter)(object)writer).Write(Table.Hash);
		}
		startOffset = writer.Position;
		((BinaryWriter)(object)writer).Write(value);
		relocTable.Add((int)startOffset);
		((BinaryWriter)(object)writer).Write(Hash);
		((BinaryWriter)(object)writer).Write(ParamsIndex);
		((BinaryWriter)(object)writer).Write(Ordinal);
	}
}
