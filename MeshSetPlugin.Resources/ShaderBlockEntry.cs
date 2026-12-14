using System;
using System.Collections.Generic;
using System.IO;
using Frosty.Hash;
using FrostySdk.IO;

namespace MeshSetPlugin.Resources;

public class ShaderBlockEntry : ShaderStaticParamDbBlock
{
	public override void Read(NativeReader reader, List<ShaderBlockResource> shaderBlockEntries)
	{
		base.Read(reader, shaderBlockEntries);
	}

	public MeshParamDbBlock GetMeshParams(int sectionIndex)
	{
		ShaderStaticParamDbBlock section = GetSection(sectionIndex);
		if (section == null)
		{
			return null;
		}
		return section.Resources[0] as MeshParamDbBlock;
	}

	public ShaderPersistentParamDbBlock GetTextureParams(int sectionIndex)
	{
		return ((GetSection(sectionIndex)?.Resources[1] is ShaderStaticParamDbBlock shaderStaticParamDbBlock) ? shaderStaticParamDbBlock.Resources[1] : null) as ShaderPersistentParamDbBlock;
	}

	public ShaderPersistentParamDbBlock GetParams(int sectionIndex)
	{
		return ((GetSection(sectionIndex)?.Resources[1] is ShaderStaticParamDbBlock shaderStaticParamDbBlock) ? shaderStaticParamDbBlock.Resources[0] : null) as ShaderPersistentParamDbBlock;
	}

	private ShaderStaticParamDbBlock GetSection(int sectionIndex)
	{
		if (sectionIndex >= Resources.Count)
		{
			return null;
		}
		return Resources[sectionIndex] as ShaderStaticParamDbBlock;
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
