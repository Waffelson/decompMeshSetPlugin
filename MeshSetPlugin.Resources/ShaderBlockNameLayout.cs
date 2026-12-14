using System.Collections.Generic;
using System.IO;
using FrostySdk.IO;

namespace MeshSetPlugin.Resources;

internal class ShaderBlockNameLayout
{
	public readonly List<ShaderBlockNameTable> Tables = new List<ShaderBlockNameTable>();

	public readonly Dictionary<ShaderBlockNameTable, long> HeaderOffsets = new Dictionary<ShaderBlockNameTable, long>();

	public readonly Dictionary<ShaderBlockNameTable, int> RelocSlots = new Dictionary<ShaderBlockNameTable, int>();

	public void WriteTables(NativeWriter writer, List<int> relocTable)
	{
		if (Tables.Count == 0)
		{
			return;
		}
		writer.WritePadding((byte)16);
		List<long[]> list = new List<long[]>();
		foreach (ShaderBlockNameTable table in Tables)
		{
			long[] array = new long[table.Entries.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = writer.Position;
				ShaderBlockNameTable.WriteCString(writer, table.Entries[i].Name);
			}
			list.Add(array);
		}
		writer.WritePadding((byte)16);
		for (int j = 0; j < Tables.Count; j++)
		{
			ShaderBlockNameTable shaderBlockNameTable = Tables[j];
			long position = writer.Position;
			int num = RelocSlots[shaderBlockNameTable];
			for (int k = 0; k < shaderBlockNameTable.Entries.Count; k++)
			{
				relocTable[num + k] = (int)writer.Position;
				((BinaryWriter)(object)writer).Write(list[j][k]);
				((BinaryWriter)(object)writer).Write(shaderBlockNameTable.Entries[k].Flags);
			}
			long position2 = writer.Position;
			writer.Position = HeaderOffsets[shaderBlockNameTable];
			((BinaryWriter)(object)writer).Write(position);
			writer.Position = position2;
		}
	}
}
