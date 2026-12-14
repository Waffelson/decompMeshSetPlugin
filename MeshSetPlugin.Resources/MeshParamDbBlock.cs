using System;
using System.Collections.Generic;
using System.IO;
using Frosty.Hash;
using FrostySdk.IO;

namespace MeshSetPlugin.Resources;

public class MeshParamDbBlock : ShaderBlockResource
{
	public Guid MeshAssetGuid;

	public int LodIndex;

	public List<ParameterEntry> Parameters = new List<ParameterEntry>();

	public override void Read(NativeReader reader, List<ShaderBlockResource> shaderBlockEntries)
	{
		base.Read(reader, shaderBlockEntries);
		long position = reader.ReadLong((Endian)0);
		int num = reader.ReadInt((Endian)0);
		LodIndex = reader.ReadInt((Endian)0);
		MeshAssetGuid = reader.ReadGuid((Endian)0);
		reader.Position = position;
		int num2 = reader.ReadInt((Endian)0);
		for (int i = 0; i < num2; i++)
		{
			Parameters.Add(new ParameterEntry(reader));
		}
	}

	public object GetParameterValue(string name)
	{
		object result = null;
		uint num = (uint)Fnv1.HashString(name.ToLower());
		foreach (ParameterEntry parameter in Parameters)
		{
			if (parameter.NameHash == num)
			{
				result = parameter.GetValue();
				break;
			}
		}
		return result;
	}

	public void SetParameterValue(string name, object value)
	{
		uint num = (uint)Fnv1.HashString(name.ToLower());
		foreach (ParameterEntry parameter in Parameters)
		{
			if (parameter.NameHash == num)
			{
				parameter.SetValue(value);
				return;
			}
		}
		Parameters.Add(new ParameterEntry(name, value));
	}

	internal override void Save(NativeWriter writer, List<int> relocTable, out long startOffset)
	{
		long position = writer.Position;
		((BinaryWriter)(object)writer).Write(Parameters.Count);
		foreach (ParameterEntry parameter in Parameters)
		{
			((BinaryWriter)(object)writer).Write(parameter.ToBytes());
		}
		int value = (int)(writer.Position - position);
		writer.WritePadding((byte)8);
		base.Save(writer, relocTable, out startOffset);
		((BinaryWriter)(object)writer).Write(position);
		((BinaryWriter)(object)writer).Write(value);
		((BinaryWriter)(object)writer).Write(LodIndex);
		writer.Write(MeshAssetGuid);
	}
}
