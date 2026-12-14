using System;
using System.Collections.Generic;
using System.IO;
using FrostySdk.IO;
using FrostySdk.Managers;
using FrostySdk.Resources;

namespace MeshSetPlugin.Resources;

public class ShaderBlockDepot : Resource
{
	private List<ShaderBlockEntry> sbEntries = new List<ShaderBlockEntry>();

	private List<ShaderBlockResource> sbResources = new List<ShaderBlockResource>();

	public int ResourceCount => sbResources.Count;

	public int Count => sbEntries.Count;

	public ShaderBlockDepot()
	{
	}

	public ShaderBlockDepot(byte[] inMeta)
	{
		base.resMeta = inMeta;
	}

	public override void Read(NativeReader reader, AssetManager am, ResAssetEntry entry, ModifiedResource modifiedData)
	{
		((Resource)this).Read(reader, am, entry, modifiedData);
		ModifiedShaderBlockDepot modifiedShaderBlockDepot = modifiedData as ModifiedShaderBlockDepot;
		int num = BitConverter.ToInt32(base.resMeta, 12);
		List<long> list = new List<long>();
		ShaderBlockResource shaderBlockResource;
		for (int i = 0; i < num; sbResources.Add(shaderBlockResource), i++)
		{
			list.Add(reader.ReadLong((Endian)0));
			long num2 = reader.ReadLong((Endian)0);
			shaderBlockResource = null;
			long num3 = num2;
			long num4 = num3;
			if ((ulong)num4 <= 5uL)
			{
				switch ((int)num4)
				{
				case 0:
					shaderBlockResource = new ShaderBlockEntry();
					sbEntries.Add(shaderBlockResource as ShaderBlockEntry);
					continue;
				case 1:
					shaderBlockResource = new ShaderPersistentParamDbBlock();
					continue;
				case 2:
					shaderBlockResource = new ShaderStaticParamDbBlock();
					continue;
				case 3:
					shaderBlockResource = new MeshParamDbBlock();
					continue;
				case 4:
					shaderBlockResource = new ShaderBlockMeshVariationEntry();
					continue;
				case 5:
					shaderBlockResource = new ShaderBlockParameterNames();
					continue;
				}
			}
			throw new InvalidDataException($"ShaderBlockDepot: unknown shader block type {num2} (block {i} of {num})");
		}
		for (int j = 0; j < list.Count; j++)
		{
			reader.Position = list[j];
			sbResources[j].Read(reader, sbResources);
			if (modifiedShaderBlockDepot != null && !(sbResources[j] is ShaderBlockParameterNames) && modifiedShaderBlockDepot.ContainsHash(sbResources[j].Hash))
			{
				sbResources[j] = modifiedShaderBlockDepot.GetResource(sbResources[j].Hash);
			}
			sbResources[j].Index = j;
		}
		Dictionary<long, ShaderBlockNameTable> dictionary = new Dictionary<long, ShaderBlockNameTable>();
		foreach (ShaderBlockResource sbResource in sbResources)
		{
			if (sbResource is ShaderBlockParameterNames shaderBlockParameterNames)
			{
				if (!dictionary.TryGetValue(shaderBlockParameterNames.TableOffset, out var value))
				{
					value = ShaderBlockNameTable.Read(reader, shaderBlockParameterNames.TableOffset);
					dictionary.Add(shaderBlockParameterNames.TableOffset, value);
				}
				shaderBlockParameterNames.Table = value;
				shaderBlockParameterNames.Params = ((shaderBlockParameterNames.ParamsIndex >= 0 && shaderBlockParameterNames.ParamsIndex < sbResources.Count) ? sbResources[shaderBlockParameterNames.ParamsIndex] : null);
			}
		}
	}

	public override byte[] SaveBytes()
	{
		return ToBytes();
	}

	public override ModifiedResource SaveModifiedResource()
	{
		ModifiedShaderBlockDepot modifiedShaderBlockDepot = new ModifiedShaderBlockDepot();
		foreach (ShaderBlockResource sbResource in sbResources)
		{
			if (sbResource.IsModified && !(sbResource is ShaderBlockParameterNames))
			{
				modifiedShaderBlockDepot.AddResource(sbResource.Hash, sbResource);
			}
		}
		return (ModifiedResource)(object)modifiedShaderBlockDepot;
	}

	public ShaderBlockResource GetResource(int index)
	{
		if (index >= sbResources.Count)
		{
			return null;
		}
		return sbResources[index];
	}

	public bool ReplaceResource(ShaderBlockResource newResource)
	{
		for (int i = 0; i < sbResources.Count; i++)
		{
			if (sbResources[i].Hash == newResource.Hash && !(sbResources[i] is ShaderBlockParameterNames))
			{
				newResource.Index = sbResources[i].Index;
				sbResources[i] = newResource;
				return true;
			}
		}
		return false;
	}

	public ShaderBlockEntry GetSectionEntry(int lodIndex)
	{
		if (lodIndex >= sbEntries.Count)
		{
			return null;
		}
		return sbEntries[lodIndex];
	}

	public unsafe byte[] ToBytes()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		NativeWriter val = new NativeWriter((Stream)new MemoryStream(), false, false);
		try
		{
			for (int i = 0; i < sbResources.Count; i++)
			{
				((BinaryWriter)(object)val).Write(0L);
				((BinaryWriter)(object)val).Write(0L);
			}
			List<long> list = new List<long>();
			List<int> list2 = new List<int>();
			ShaderBlockNameLayout shaderBlockNameLayout = new ShaderBlockNameLayout();
			for (int j = 0; j < sbResources.Count; j++)
			{
				long startOffset;
				if (sbResources[j] is ShaderBlockParameterNames shaderBlockParameterNames)
				{
					shaderBlockParameterNames.Save(val, list2, shaderBlockNameLayout, out startOffset);
				}
				else
				{
					sbResources[j].Save(val, list2, out startOffset);
				}
				list.Add(startOffset);
				list2.Add(j * 16);
			}
			shaderBlockNameLayout.WriteTables(val, list2);
			val.WritePadding((byte)16);
			val.Position = 0L;
			for (int k = 0; k < list.Count; k++)
			{
				((BinaryWriter)(object)val).Write(list[k]);
				if (sbResources[k] is ShaderBlockEntry)
				{
					((BinaryWriter)(object)val).Write(0L);
				}
				else if (sbResources[k] is ShaderPersistentParamDbBlock)
				{
					((BinaryWriter)(object)val).Write(1L);
				}
				else if (sbResources[k] is ShaderStaticParamDbBlock)
				{
					((BinaryWriter)(object)val).Write(2L);
				}
				else if (sbResources[k] is MeshParamDbBlock)
				{
					((BinaryWriter)(object)val).Write(3L);
				}
				else if (sbResources[k] is ShaderBlockMeshVariationEntry)
				{
					((BinaryWriter)(object)val).Write(4L);
				}
				else if (sbResources[k] is ShaderBlockParameterNames)
				{
					((BinaryWriter)(object)val).Write(5L);
				}
			}
			fixed (byte* ptr = &base.resMeta[0])
			{
				if (*(ushort*)ptr != 10)
				{
					throw new Exception("version number");
				}
				if (((ushort*)ptr)[1] != 23302)
				{
					throw new Exception("unk");
				}
				((int*)ptr)[1] = (int)val.Length;
				((int*)ptr)[2] = list2.Count * 4;
				((int*)ptr)[3] = sbResources.Count;
			}
			val.Position = val.Length;
			for (int l = 0; l < list2.Count; l++)
			{
				((BinaryWriter)(object)val).Write(list2[l]);
			}
			return val.ToByteArray();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
