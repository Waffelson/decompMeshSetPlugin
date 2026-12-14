using System.Collections.Generic;
using System.IO;
using Frosty.Core.IO;
using Frosty.Core.Mod;
using FrostySdk;
using FrostySdk.IO;
using FrostySdk.Managers;
using FrostySdk.Resources;
using MeshSetPlugin.Resources;

namespace MeshSetPlugin.Handlers;

public class ShaderBlockDepotCustomActionHandler : ICustomActionHandler, IModCustomActionHandler
{
	private class ShaderBlockDepotResource : EditorModResource
	{
		private uint resType;

		private ulong resRid;

		private byte[] resMeta;

		public static uint Hash => 2314150405u;

		public override ModResourceType Type => (ModResourceType)2;

		public ShaderBlockDepotResource(ResAssetEntry entry, Manifest manifest)
			: base((AssetEntry)(object)entry)
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			object dataObject = ((AssetEntry)entry).ModifiedEntry.DataObject;
			ModifiedResource val = (ModifiedResource)((dataObject is ModifiedResource) ? dataObject : null);
			byte[] array = val.Save();
			((BaseModResource)this).name = ((AssetEntry)entry).Name.ToLower();
			((BaseModResource)this).sha1 = Utils.GenerateSha1(array);
			((BaseModResource)this).resourceIndex = manifest.Add(((BaseModResource)this).sha1, array);
			((BaseModResource)this).size = array.Length;
			((BaseModResource)this).handlerHash = (int)Hash;
			resType = entry.ResType;
			resRid = entry.ResRid;
			resMeta = ((((AssetEntry)entry).ModifiedEntry.ResMeta != null) ? ((AssetEntry)entry).ModifiedEntry.ResMeta : entry.ResMeta);
		}

		public override void Write(NativeWriter writer)
		{
			((EditorModResource)this).Write(writer);
			((BinaryWriter)(object)writer).Write(resType);
			((BinaryWriter)(object)writer).Write(resRid);
			((BinaryWriter)(object)writer).Write(resMeta.Length);
			((BinaryWriter)(object)writer).Write(resMeta);
		}
	}

	public HandlerUsage Usage => (HandlerUsage)1;

	public void SaveToMod(FrostyModWriter writer, AssetEntry entry)
	{
		writer.AddResource((BaseModResource)(object)new ShaderBlockDepotResource((ResAssetEntry)(object)((entry is ResAssetEntry) ? entry : null), writer.ResourceManifest));
	}

	public object Load(object existing, byte[] newData)
	{
		ModifiedShaderBlockDepot modifiedShaderBlockDepot = (ModifiedShaderBlockDepot)(object)ModifiedResource.Read(newData);
		ModifiedShaderBlockDepot modifiedShaderBlockDepot2 = (ModifiedShaderBlockDepot)existing;
		if (modifiedShaderBlockDepot2 == null)
		{
			return modifiedShaderBlockDepot;
		}
		modifiedShaderBlockDepot2.Merge(modifiedShaderBlockDepot);
		return modifiedShaderBlockDepot2;
	}

	public void Modify(AssetEntry origEntry, AssetManager am, RuntimeResources runtimeResources, object data, out byte[] outData)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		ModifiedShaderBlockDepot modifiedShaderBlockDepot = data as ModifiedShaderBlockDepot;
		ShaderBlockDepot resAs = am.GetResAs<ShaderBlockDepot>(am.GetResEntry(origEntry.Name), (ModifiedResource)(object)modifiedShaderBlockDepot);
		byte[] array = resAs.ToBytes();
		outData = Utils.CompressFile(array, (Texture)null, (ResourceType)(-1), (CompressionType)0, 0u);
		ResAssetEntry val = (ResAssetEntry)(object)((origEntry is ResAssetEntry) ? origEntry : null);
		((AssetEntry)val).Sha1 = Utils.GenerateSha1(outData);
		((AssetEntry)val).OriginalSize = array.Length;
		((AssetEntry)val).Size = outData.Length;
		val.ResMeta = ((Resource)resAs).ResourceMeta;
	}

	public IEnumerable<string> GetResourceActions(string name, byte[] data)
	{
		return new List<string>();
	}
}
