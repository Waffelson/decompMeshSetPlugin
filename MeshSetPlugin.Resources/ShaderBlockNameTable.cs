using System.Collections.Generic;
using System.IO;
using System.Text;
using FrostySdk.IO;

namespace MeshSetPlugin.Resources;

public class ShaderBlockNameTable
{
	public List<ShaderBlockNameEntry> Entries = new List<ShaderBlockNameEntry>();

	public uint Hash;

	internal static ShaderBlockNameTable Read(NativeReader reader, long offset)
	{
		reader.Position = offset;
		long num = reader.ReadLong((Endian)0);
		int num2 = reader.ReadInt((Endian)0);
		ShaderBlockNameTable shaderBlockNameTable = new ShaderBlockNameTable
		{
			Hash = reader.ReadUInt((Endian)0)
		};
		for (int i = 0; i < num2; i++)
		{
			reader.Position = num + 16 * i;
			long position = reader.ReadLong((Endian)0);
			long flags = reader.ReadLong((Endian)0);
			reader.Position = position;
			shaderBlockNameTable.Entries.Add(new ShaderBlockNameEntry
			{
				Name = ReadCString(reader),
				Flags = flags
			});
		}
		return shaderBlockNameTable;
	}

	private static string ReadCString(NativeReader reader)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (byte b = reader.ReadByte(); b != 0; b = reader.ReadByte())
		{
			stringBuilder.Append((char)b);
		}
		return stringBuilder.ToString();
	}

	internal static void WriteCString(NativeWriter writer, string value)
	{
		foreach (char c in value)
		{
			((BinaryWriter)(object)writer).Write((byte)c);
		}
		((BinaryWriter)(object)writer).Write((byte)0);
	}
}
