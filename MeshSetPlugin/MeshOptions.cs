using System.Collections.Generic;
using Frosty.Controls;
using Frosty.Core;
using Frosty.Core.Misc;
using FrostySdk.Attributes;
using MeshSetPlugin.Editors;
using SharpDX;
using SharpDX.DXGI;

namespace MeshSetPlugin;

[DisplayName("Mesh Options")]
public class MeshOptions : OptionsExtension
{
	[Category("Rendering")]
	[DisplayName("Display Adapter")]
	[Description("Selects which display adapter to use in the rendering viewport.")]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	[Editor(typeof(FrostyDisplayAdapterEditor))]
	public CustomComboData<string, string> DisplayAdapter { get; set; }

	[Category("Rendering")]
	[DisplayName("Shadows Enabled")]
	[Description("Enables shadows for the mesh.")]
	public bool RenderShadowsEnabled { get; set; } = true;

	[Category("Rendering")]
	[DisplayName("Shadow Resolution")]
	[Description("Shadow resolution for the mesh.")]
	[DependsOn("RenderShadowsEnabled")]
	public int RenderShadowResolution { get; set; } = 2048;

	[Category("Rendering")]
	[DisplayName("HBAO Enabled")]
	[Description("Enables HBAO for the mesh.")]
	public bool RenderHBAOEnabled { get; set; } = true;

	[Category("Rendering")]
	[DisplayName("TXAA Enabled")]
	[Description("Enables TXAA for the mesh.")]
	public bool RenderTXAAEnabled { get; set; } = true;

	[Category("Viewer")]
	[DisplayName("Show Grid")]
	[Description("Determines whether or not the grid will be shown by default.")]
	public bool ShowGrid { get; set; }

	[Category("Viewer")]
	[DisplayName("Show Ground")]
	[Description("Determines whether or not the ground will be shown by default.")]
	public bool ShowFloor { get; set; }

	[Category("Export/Import")]
	[DisplayName("Export Skeleton")]
	[Description("Determines the default skeleton selected when exporting meshes.")]
	[Editor(typeof(FrostySkeletonEditor))]
	public string ExportSkeletonAsset { get; set; }

	[Category("Export/Import")]
	[DisplayName("Import Skeleton")]
	[Description("Determines the default skeleton selected when importing meshes.")]
	[Editor(typeof(FrostySkeletonEditor))]
	public string ImportSkeletonAsset { get; set; }

	public override void Load()
	{
		ShowGrid = Config.Get<bool>("MeshSetViewerShowGrid", true, (ConfigScope)0, (string)null);
		ShowFloor = Config.Get<bool>("MeshSetViewerShowFloor", true, (ConfigScope)0, (string)null);
		ExportSkeletonAsset = Config.Get<string>("MeshSetExportSkeleton", "", (ConfigScope)1, (string)null);
		ImportSkeletonAsset = Config.Get<string>("MeshSetImportSkeleton", "", (ConfigScope)1, (string)null);
		List<string> displayAdapters = GetDisplayAdapters();
		DisplayAdapter = new CustomComboData<string, string>(displayAdapters, displayAdapters)
		{
			SelectedIndex = Config.Get<int>("RenderAdapterIndex", 0, (ConfigScope)0, (string)null)
		};
		RenderShadowsEnabled = Config.Get<bool>("RenderShadowsEnabled", true, (ConfigScope)0, (string)null);
		RenderShadowResolution = Config.Get<int>("RenderShadowRes", 2048, (ConfigScope)0, (string)null);
		RenderHBAOEnabled = Config.Get<bool>("RenderHBAOEnabled", true, (ConfigScope)0, (string)null);
		RenderTXAAEnabled = Config.Get<bool>("RenderTXAAEnabled", true, (ConfigScope)0, (string)null);
	}

	public override void Save()
	{
		Config.Add("MeshSetViewerShowGrid", (object)ShowGrid, (ConfigScope)0, (string)null);
		Config.Add("MeshSetViewerShowFloor", (object)ShowFloor, (ConfigScope)0, (string)null);
		Config.Add("MeshSetExportSkeleton", (object)ExportSkeletonAsset, (ConfigScope)1, (string)null);
		Config.Add("MeshSetImportSkeleton", (object)ImportSkeletonAsset, (ConfigScope)1, (string)null);
		Config.Add("RenderAdapterIndex", (object)DisplayAdapter.SelectedIndex, (ConfigScope)0, (string)null);
		Config.Add("RenderShadowsEnabled", (object)RenderShadowsEnabled, (ConfigScope)0, (string)null);
		Config.Add("RenderShadowRes", (object)RenderShadowResolution, (ConfigScope)0, (string)null);
		Config.Add("RenderHBAOEnabled", (object)RenderHBAOEnabled, (ConfigScope)0, (string)null);
		Config.Add("RenderTXAAEnabled", (object)RenderTXAAEnabled, (ConfigScope)0, (string)null);
		Config.Save("");
	}

	public override bool Validate()
	{
		if (RenderShadowResolution > 4096)
		{
			FrostyMessageBox.Show("Shadow resolution exceeds maximum allowed size of 4096", "Frosty Editor");
			return false;
		}
		if (RenderShadowResolution == 0 || (RenderShadowResolution & (RenderShadowResolution - 1)) != 0)
		{
			FrostyMessageBox.Show("Shadow resolution must be power of 2", "Frosty Editor");
			return false;
		}
		return true;
	}

	private static List<string> GetDisplayAdapters()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		Factory val = (Factory)new Factory1();
		Adapter[] adapters = val.Adapters;
		foreach (Adapter val2 in adapters)
		{
			list.Add(val2.Description.Description);
		}
		((DisposeBase)val).Dispose();
		return list;
	}
}
