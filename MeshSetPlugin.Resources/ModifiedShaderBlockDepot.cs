using System.Collections.Generic;
using System.IO;
using FrostySdk.IO;
using FrostySdk.Resources;

namespace MeshSetPlugin.Resources;

public class ModifiedShaderBlockDepot : ModifiedResource
{
	private List<ulong> hashes = new List<ulong>();

	private List<ShaderBlockResource> resources = new List<ShaderBlockResource>();

	public void Merge(ModifiedShaderBlockDepot newMsbd)
	{
		for (int i = 0; i < hashes.Count; i++)
		{
			if (newMsbd.ContainsHash(hashes[i]))
			{
				resources[i] = newMsbd.GetResource(hashes[i]);
			}
		}
		for (int j = 0; j < newMsbd.hashes.Count; j++)
		{
			if (!ContainsHash(newMsbd.hashes[j]))
			{
				AddResource(newMsbd.hashes[j], newMsbd.resources[j]);
			}
		}
	}

	internal bool ContainsHash(ulong hash)
	{
		return hashes.Contains(hash);
	}

	internal ShaderBlockResource GetResource(ulong hash)
	{
		return resources[hashes.IndexOf(hash)];
	}

	internal void AddResource(ulong hash, ShaderBlockResource resource)
	{
		int num = hashes.IndexOf(hash);
		if (num == -1)
		{
			hashes.Add(hash);
			resources.Add(null);
			num = resources.Count - 1;
		}
		resources[num] = resource;
	}

	public override void SaveInternal(NativeWriter writer)
	{
		((ModifiedResource)this).SaveInternal(writer);
		((BinaryWriter)(object)writer).Write(hashes.Count);
		writer.WritePadding((byte)16);
		for (int i = 0; i < hashes.Count; i++)
		{
			((BinaryWriter)(object)writer).Write(0L);
			((BinaryWriter)(object)writer).Write(0L);
		}
		List<long> list = new List<long>();
		List<int> relocTable = new List<int>();
		for (int j = 0; j < hashes.Count; j++)
		{
			resources[j].Save(writer, relocTable, out var startOffset);
			list.Add(startOffset);
		}
		writer.Position = 16L;
		for (int k = 0; k < hashes.Count; k++)
		{
			((BinaryWriter)(object)writer).Write(list[k]);
			if (resources[k] is ShaderBlockEntry)
			{
				((BinaryWriter)(object)writer).Write(0L);
			}
			else if (resources[k] is ShaderPersistentParamDbBlock)
			{
				((BinaryWriter)(object)writer).Write(1L);
			}
			else if (resources[k] is ShaderStaticParamDbBlock)
			{
				((BinaryWriter)(object)writer).Write(2L);
			}
			else if (resources[k] is MeshParamDbBlock)
			{
				((BinaryWriter)(object)writer).Write(3L);
			}
			else if (resources[k] is ShaderBlockMeshVariationEntry)
			{
				((BinaryWriter)(object)writer).Write(4L);
			}
		}
	}

	public override void ReadInternal(NativeReader reader)
	{
		int num = reader.ReadInt((Endian)0);
		reader.Pad(16);
		List<long> list = new List<long>();
		for (int i = 0; i < num; i++)
		{
			list.Add(reader.ReadLong((Endian)0));
			long num2 = reader.ReadLong((Endian)0);
			ShaderBlockResource item = null;
			long num3 = num2;
			long num4 = num3;
			if ((ulong)num4 <= 4uL)
			{
				switch ((int)num4)
				{
				case 0:
					item = new ShaderBlockEntry();
					break;
				case 1:
					item = new ShaderPersistentParamDbBlock();
					break;
				case 2:
					item = new ShaderStaticParamDbBlock();
					break;
				case 3:
					item = new MeshParamDbBlock();
					break;
				case 4:
					item = new ShaderBlockMeshVariationEntry();
					break;
				}
			}
			resources.Add(item);
		}
		for (int j = 0; j < resources.Count; j++)
		{
			reader.Position = list[j];
			resources[j].Read(reader, null);
			hashes.Add(resources[j].Hash);
		}
	}
}
