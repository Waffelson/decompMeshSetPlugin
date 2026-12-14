using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using Frosty.Core;
using Frosty.Core.Controls;
using Frosty.Core.Windows;
using FrostySdk.Interfaces;
using FrostySdk.IO;
using FrostySdk.Managers;
using FrostySdk.Resources;
using MeshSetPlugin.Resources;

namespace MeshSetPlugin;

public class MeshAssetDefinition : AssetDefinition
{
	protected static ImageSource rigidMeshSource = new ImageSourceConverter().ConvertFromString("pack://application:,,,/MeshSetPlugin;component/Images/RigidMeshFileType.png") as ImageSource;

	protected static ImageSource skinnedMeshSource = new ImageSourceConverter().ConvertFromString("pack://application:,,,/MeshSetPlugin;component/Images/SkinnedMeshFileType.png") as ImageSource;

	protected static ImageSource compositeMeshSource = new ImageSourceConverter().ConvertFromString("pack://application:,,,/MeshSetPlugin;component/Images/CompositeMeshFileType.png") as ImageSource;

	public override void GetSupportedExportTypes(List<AssetExportType> exportTypes)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		exportTypes.Add(new AssetExportType("fbx", "Autodesk FBX"));
		exportTypes.Add(new AssetExportType("obj", "Wavefront OBJ"));
		((AssetDefinition)this).GetSupportedExportTypes(exportTypes);
	}

	public override FrostyAssetEditor GetEditor(ILogger logger)
	{
		return (FrostyAssetEditor)(object)new FrostyMeshSetEditor(logger);
	}

	public override bool Export(EbxAssetEntry entry, string path, string filterType)
	{
		if (!((AssetDefinition)this).Export(entry, path, filterType) && (filterType == "fbx" || filterType == "obj") && PreExport(entry, out var outSettings))
		{
			ExportInternal(entry, path, outSettings, filterType);
			PostExport(outSettings);
			return true;
		}
		return false;
	}

	private bool PreExport(EbxAssetEntry entry, out MeshExportSettings outSettings)
	{
		MeshExportSettings meshExportSettings = ((((AssetEntry)entry).Type == "SkinnedMeshAsset") ? new SkinnedMeshExportSettings() : new MeshExportSettings());
		string value = Config.Get<string>("MeshSetExportVersion", "FBX_2012", (ConfigScope)1, (string)null);
		string value2 = Config.Get<string>("MeshSetExportScale", "Centimeters", (ConfigScope)1, (string)null);
		bool flattenHierarchy = Config.Get<bool>("MeshSetExportFlattenHierarchy", false, (ConfigScope)1, (string)null);
		bool exportSingleLod = Config.Get<bool>("MeshSetExportExportSingleLod", false, (ConfigScope)1, (string)null);
		bool exportAdditionalMeshes = Config.Get<bool>("MeshSetExportExportAdditionalMeshes", false, (ConfigScope)1, (string)null);
		string skeletonAsset = Config.Get<string>("MeshSetExportSkeleton", "", (ConfigScope)1, (string)null);
		meshExportSettings.Version = (MeshExportVersion)Enum.Parse(typeof(MeshExportVersion), value);
		meshExportSettings.Scale = (MeshExportScale)Enum.Parse(typeof(MeshExportScale), value2);
		meshExportSettings.FlattenHierarchy = flattenHierarchy;
		meshExportSettings.ExportSingleLod = exportSingleLod;
		meshExportSettings.ExportAdditionalMeshes = exportAdditionalMeshes;
		if (meshExportSettings is SkinnedMeshExportSettings skinnedMeshExportSettings)
		{
			skinnedMeshExportSettings.SkeletonAsset = skeletonAsset;
		}
		outSettings = meshExportSettings;
		return FrostyImportExportBox.Show<MeshExportSettings>("Mesh Export Settings", (FrostyImportExportType)1, meshExportSettings) == MessageBoxResult.OK;
	}

	private void ExportInternal(EbxAssetEntry entry, string path, MeshExportSettings settings, string filterType)
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		EbxAsset ebx = App.AssetManager.GetEbx(entry, false);
		dynamic meshAsset = ebx.RootObject;
		ulong num = meshAsset.MeshSetResource;
		ResAssetEntry resEntry = App.AssetManager.GetResEntry(num);
		MeshSet meshSet = App.AssetManager.GetResAs<MeshSet>(resEntry, (ModifiedResource)null);
		string skeleton = "";
		if (meshSet.Type == MeshType.MeshType_Skinned)
		{
			skeleton = ((SkinnedMeshExportSettings)settings).SkeletonAsset;
		}
		FrostyTaskWindow.Show("Exporting MeshSet", "", (FrostyTaskCallback)((FrostyTaskWindow task) =>
		{
			FBXExporter fBXExporter = new FBXExporter(task);
			fBXExporter.ExportFBX(meshAsset, path, settings.Version.ToString().Replace("FBX_", ""), settings.Scale.ToString(), settings.FlattenHierarchy, settings.ExportSingleLod, skeleton, (filterType == "fbx") ? "binary" : "obj", meshSet);
		}), false, (FrostyTaskCancelCallback)null);
	}

	private void PostExport(MeshExportSettings settings)
	{
		Config.Add("MeshSetExportVersion", (object)settings.Version.ToString(), (ConfigScope)1, (string)null);
		Config.Add("MeshSetExportScale", (object)settings.Scale.ToString(), (ConfigScope)1, (string)null);
		Config.Add("MeshSetExportFlattenHierarchy", (object)settings.FlattenHierarchy, (ConfigScope)1, (string)null);
		Config.Add("MeshSetExportExportSingleLod", (object)settings.ExportSingleLod, (ConfigScope)1, (string)null);
		Config.Add("MeshSetExportExportAdditionalMeshes", (object)settings.ExportAdditionalMeshes, (ConfigScope)1, (string)null);
		if (settings is SkinnedMeshExportSettings skinnedMeshExportSettings)
		{
			Config.Add("MeshSetExportSkeleton", (object)skinnedMeshExportSettings.SkeletonAsset, (ConfigScope)1, (string)null);
		}
		Config.Save("");
	}
}
