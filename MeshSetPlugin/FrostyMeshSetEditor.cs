using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Frosty.Controls;
using Frosty.Core;
using Frosty.Core.Controls;
using Frosty.Core.Screens;
using Frosty.Core.Viewport;
using Frosty.Core.Windows;
using Frosty.Hash;
using FrostySdk;
using FrostySdk.Ebx;
using FrostySdk.Interfaces;
using FrostySdk.IO;
using FrostySdk.Managers;
using FrostySdk.Resources;
using MeshSetPlugin.Render;
using MeshSetPlugin.Resources;
using MeshSetPlugin.Screens;
using SharpDX;

namespace MeshSetPlugin;

[TemplatePart(Name = "PART_LodComboBox", Type = typeof(ComboBox))]
[TemplatePart(Name = "PART_RenderModeComboBox", Type = typeof(ComboBox))]
[TemplatePart(Name = "PART_Renderer", Type = typeof(FrostyRenderImage))]
[TemplatePart(Name = "PART_DebugTextBox", Type = typeof(TextBox))]
[TemplatePart(Name = "PART_VariationsListBox", Type = typeof(ListBox))]
[TemplatePart(Name = "PART_Details", Type = typeof(FrostyPropertyGrid))]
[TemplatePart(Name = "PART_ExtractMaterialInfoButton", Type = typeof(Button))]
[TemplatePart(Name = "PART_VariationComboBox", Type = typeof(ComboBox))]
[TemplatePart(Name = "PART_PreviewSettings", Type = typeof(FrostyPropertyGrid))]
[TemplatePart(Name = "PART_MeshSettings", Type = typeof(FrostyPropertyGrid))]
[TemplatePart(Name = "PART_MeshTabContent", Type = typeof(FrostyDetachedTabControl))]
[TemplatePart(Name = "PART_MeshTabControl", Type = typeof(FrostyTabControl))]
[TemplatePart(Name = "PART_RenderDocButton", Type = typeof(Button))]
public class FrostyMeshSetEditor : FrostyAssetEditor
{
	public struct MeshSetElementItem
	{
		public string Name { get; set; }

		public int SectionIndex { get; set; }

		public int MaterialId { get; set; }

		public MeshSubsetCategoryFlags Categories { get; set; }
	}

	private const string PART_LodComboBox = "PART_LodComboBox";

	private const string PART_RenderModeComboBox = "PART_RenderModeComboBox";

	private const string PART_Renderer = "PART_Renderer";

	private const string PART_SectionListBox = "PART_SectionListBox";

	private const string PART_DebugTextBox = "PART_DebugTextBox";

	private const string PART_VariationsListBox = "PART_VariationsListBox";

	private const string PART_VariationComboBox = "PART_VariationComboBox";

	private const string PART_Details = "PART_Details";

	private const string PART_ExtractMaterialInfoButton = "PART_ExtractMaterialInfoButton";

	private const string PART_PreviewSettings = "PART_PreviewSettings";

	private const string PART_MeshSettings = "PART_MeshSettings";

	private const string PART_AssetPropertyGrid = "PART_AssetPropertyGrid";

	private const string PART_MeshTabControl = "PART_MeshTabControl";

	private const string PART_MeshTabContent = "PART_MeshTabContent";

	private const string PART_RenderDocButton = "PART_RenderDocButton";

	private ComboBox lodComboBox;

	private ComboBox renderModeComboBox;

	private MeshSet meshSet;

	private Guid meshGuid;

	private FrostyViewport viewport;

	private MultiMeshPreviewScreen screen = new MultiMeshPreviewScreen();

	private FrostyPropertyGrid pgDetails;

	private Button extractButton;

	private ComboBox variationsComboBox;

	private FrostyPropertyGrid pgPreviewSettings;

	private FrostyPropertyGrid pgAsset;

	private FrostyPropertyGrid pgMeshSettings;

	private FrostyDetachedTabControl meshTabContent;

	private FrostyTabControl meshTabControl;

	private Button renderDocButton;

	private bool firstTimeLoad = true;

	private static Dictionary<uint, EbxAssetEntry> objectVariationMapping;

	private MeshSetPreviewSettings previewSettings = new MeshSetPreviewSettings();

	private MeshSetMeshSettings meshSettings = new MeshSetMeshSettings();

	private List<MeshSetVariationDetails> variations;

	private int selectedPreviewIndex = 0;

	private int selectedVariationsIndex = 0;

	private List<ShaderBlockDepot> shaderBlockDepots = new List<ShaderBlockDepot>();

	static FrostyMeshSetEditor()
	{
		objectVariationMapping = new Dictionary<uint, EbxAssetEntry>();
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FrostyMeshSetEditor), new FrameworkPropertyMetadata(typeof(FrostyMeshSetEditor)));
	}

	public FrostyMeshSetEditor()
		: base((ILogger)null)
	{
	}

	public FrostyMeshSetEditor(ILogger inLogger)
		: base(inLogger)
	{
	}

	public override void OnApplyTemplate()
	{
		((FrameworkElement)this).OnApplyTemplate();
		((FrameworkElement)this).Loaded += FrostyMeshSetEditor_Loaded;
		extractButton = ((FrameworkElement)this).GetTemplateChild("PART_ExtractMaterialInfoButton") as Button;
		extractButton.Click += ExtractButton_Click;
		DependencyObject templateChild = ((FrameworkElement)this).GetTemplateChild("PART_Renderer");
		viewport = (FrostyViewport)(object)((templateChild is FrostyViewport) ? templateChild : null);
		lodComboBox = ((FrameworkElement)this).GetTemplateChild("PART_LodComboBox") as ComboBox;
		lodComboBox.SelectionChanged += LodComboBox_SelectionChanged;
		renderModeComboBox = ((FrameworkElement)this).GetTemplateChild("PART_RenderModeComboBox") as ComboBox;
		renderModeComboBox.SelectionChanged += RenderModeComboBox_SelectionChanged;
		DependencyObject templateChild2 = ((FrameworkElement)this).GetTemplateChild("PART_Details");
		pgDetails = (FrostyPropertyGrid)(object)((templateChild2 is FrostyPropertyGrid) ? templateChild2 : null);
		pgDetails.OnModified += PgDetails_OnModified;
		pgDetails.OnPreModified += PgDetails_OnPreModified;
		DependencyObject templateChild3 = ((FrameworkElement)this).GetTemplateChild("PART_PreviewSettings");
		pgPreviewSettings = (FrostyPropertyGrid)(object)((templateChild3 is FrostyPropertyGrid) ? templateChild3 : null);
		pgPreviewSettings.OnModified += PgPreviewSettings_OnModified;
		DependencyObject templateChild4 = ((FrameworkElement)this).GetTemplateChild("PART_MeshSettings");
		pgMeshSettings = (FrostyPropertyGrid)(object)((templateChild4 is FrostyPropertyGrid) ? templateChild4 : null);
		pgMeshSettings.OnPreModified += PgMeshSettings_OnPreModified;
		pgMeshSettings.OnModified += PgMeshSettings_OnModified;
		DependencyObject templateChild5 = ((FrameworkElement)this).GetTemplateChild("PART_AssetPropertyGrid");
		pgAsset = (FrostyPropertyGrid)(object)((templateChild5 is FrostyPropertyGrid) ? templateChild5 : null);
		pgAsset.OnModified += PgAsset_OnModified;
		variationsComboBox = ((FrameworkElement)this).GetTemplateChild("PART_VariationComboBox") as ComboBox;
		variationsComboBox.SelectionChanged += VariationsComboBox_SelectionChanged;
		DependencyObject templateChild6 = ((FrameworkElement)this).GetTemplateChild("PART_MeshTabContent");
		meshTabContent = (FrostyDetachedTabControl)(object)((templateChild6 is FrostyDetachedTabControl) ? templateChild6 : null);
		DependencyObject templateChild7 = ((FrameworkElement)this).GetTemplateChild("PART_MeshTabControl");
		meshTabControl = (FrostyTabControl)(object)((templateChild7 is FrostyTabControl) ? templateChild7 : null);
		meshTabContent.HeaderControl = (Control)(object)meshTabControl;
		renderDocButton = ((FrameworkElement)this).GetTemplateChild("PART_RenderDocButton") as Button;
		renderDocButton.Click += RenderDocButton_Click;
		viewport.Screen = (Screen)(object)screen;
	}

	private void PgMeshSettings_OnModified(object sender, ItemModifiedEventArgs e)
	{
		if (e.Item.Path.Contains("Sections"))
		{
			int arrayIndexFromPath = getArrayIndexFromPath("Lods", e.Item.Path);
			int arrayIndexFromPath2 = getArrayIndexFromPath("Sections", e.Item.Path);
			if (e.Item.Name == "Highlight")
			{
				screen.SetMeshSectionSelected(0, arrayIndexFromPath, arrayIndexFromPath2, (bool)e.NewValue);
			}
			else if (e.Item.Name == "Visible")
			{
				screen.SetMeshSectionVisible(0, arrayIndexFromPath, arrayIndexFromPath2, (bool)e.NewValue);
			}
		}
	}

	private void PgMeshSettings_OnPreModified(object sender, ItemPreModifiedEventArgs e)
	{
		if (e.Item.Path.EndsWith("Sections") || e.Item.Path.EndsWith("Lods"))
		{
			e.Ignore = true;
		}
	}

	private void PgAsset_OnModified(object sender, ItemModifiedEventArgs e)
	{
		//IL_0a9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aac: Invalid comparison between Unknown and I4
		//IL_0ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb1: Unknown result type (might be due to invalid IL or missing references)
		if (ProfilesLibrary.DataVersion != 20171117 || (!e.Item.Path.Contains("BoolParameters") && !e.Item.Path.Contains("VectorParameters") && !e.Item.Path.Contains("TextureParameters") && !e.Item.Path.Contains("ConditionalParameters")))
		{
			return;
		}
		dynamic rootObject = ((FrostyAssetEditor)this).RootObject;
		foreach (ShaderBlockDepot shaderBlockDepot in shaderBlockDepots)
		{
			for (int i = 0; i < meshSet.Lods.Count; i++)
			{
				MeshSetLod meshSetLod = meshSet.Lods[i];
				ShaderBlockEntry sectionEntry = shaderBlockDepot.GetSectionEntry(i);
				int num = 0;
				foreach (MeshSetSection section in meshSetLod.Sections)
				{
					dynamic val = rootObject.Materials[section.MaterialId].Internal;
					ShaderPersistentParamDbBlock textureParams = sectionEntry.GetTextureParams(num);
					ShaderPersistentParamDbBlock shaderPersistentParamDbBlock = sectionEntry.GetParams(num);
					num++;
					foreach (dynamic item in val.Shader.BoolParameters)
					{
						string name = item.ParameterName;
						bool flag = item.Value;
						shaderPersistentParamDbBlock.SetParameterValue(name, flag);
					}
					foreach (dynamic item2 in val.Shader.VectorParameters)
					{
						string name2 = item2.ParameterName;
						dynamic val2 = item2.Value;
						shaderPersistentParamDbBlock.SetParameterValue(name2, new float[4] { val2.x, val2.y, val2.z, val2.w });
					}
					foreach (dynamic item3 in val.Shader.ConditionalParameters)
					{
						string text = item3.Value;
						PointerRef val3 = item3.ConditionalAsset;
						if ((int)val3.Type == 2)
						{
							EbxAsset ebx = App.AssetManager.GetEbx(App.AssetManager.GetEbxEntry(val3.External.FileGuid), false);
							dynamic rootObject2 = ebx.RootObject;
							string name3 = rootObject2.ConditionName;
							byte b = (byte)rootObject2.Branches.IndexOf(text);
							shaderPersistentParamDbBlock.SetParameterValue(name3, b);
						}
					}
					foreach (dynamic item4 in val.Shader.TextureParameters)
					{
						string name4 = item4.ParameterName;
						PointerRef val4 = item4.Value;
						textureParams.SetParameterValue(name4, val4.External.ClassGuid);
					}
					textureParams.IsModified = true;
					shaderPersistentParamDbBlock.IsModified = true;
				}
			}
			ulong num2 = ((dynamic)((FrostyAssetEditor)this).RootObject).MeshSetResource;
			ResAssetEntry resEntry = App.AssetManager.GetResEntry(num2);
			App.AssetManager.ModifyRes(((Resource)shaderBlockDepot).ResourceId, (Resource)(object)shaderBlockDepot);
			((FrostyAssetEditor)this).AssetEntry.LinkAsset((AssetEntry)(object)resEntry);
		}
	}

	private void PgDetails_OnPreModified(object sender, ItemPreModifiedEventArgs e)
	{
		if (!e.Item.Path.Contains("Preview"))
		{
			e.Ignore = true;
		}
	}

	public override List<ToolbarItem> RegisterToolbarItems()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		return new List<ToolbarItem>
		{
			new ToolbarItem("Export", "Export MeshSet", "Images/Export.png", new RelayCommand((Action<object>)((object state) =>
			{
				ExportButton_Click(this, new RoutedEventArgs());
			}))),
			new ToolbarItem("Import", "Import MeshSet", "Images/Import.png", new RelayCommand((Action<object>)((object state) =>
			{
				ImportButton_Click(this, new RoutedEventArgs());
			})))
		};
	}

	private void RenderDocButton_Click(object sender, RoutedEventArgs e)
	{
		((object)screen).GetType().GetMethod("CaptureNextFrame", Type.EmptyTypes)?.Invoke(screen, null);
	}

	private int getArrayIndexFromPath(string arrayName, string path)
	{
		int num = path.IndexOf(arrayName + ".");
		if (num == -1)
		{
			return -1;
		}
		path = path.Substring(num + arrayName.Length + 1);
		path = path.Substring(0, path.IndexOf(']')).Trim('[', ']');
		return int.Parse(path);
	}

	private void PgPreviewSettings_OnModified(object sender, ItemModifiedEventArgs e)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0831: Unknown result type (might be due to invalid IL or missing references)
		//IL_0837: Invalid comparison between Unknown and I4
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a70: Expected Obj, but got Unknown
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_084f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b66: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Expected Obj, but got Unknown
		if (e.Item.Name.Contains("SunPosition"))
		{
			((DeferredRenderScreen2)screen).SunPosition = SharpDXUtils.FromVec3(previewSettings.SunPosition);
			return;
		}
		if (e.Item.Name.Contains("SunIntensity"))
		{
			((DeferredRenderScreen2)screen).SunIntensity = previewSettings.SunIntensity;
			return;
		}
		if (e.Item.Name.Contains("SunAngularRadius"))
		{
			((DeferredRenderScreen2)screen).SunAngularRadius = previewSettings.SunAngularRadius;
			return;
		}
		if (e.Item.Name.Contains("EV100"))
		{
			((DeferredRenderScreen2)screen).MinEV100 = previewSettings.MinEV100;
			((DeferredRenderScreen2)screen).MaxEV100 = previewSettings.MaxEV100;
			return;
		}
		if (e.Item.Path.Contains("Animation"))
		{
			screen.SetAnimation(LoadAnim(previewSettings.Animation));
			return;
		}
		if (e.Item.Name.Contains("iDepthBias") || e.Item.Name.Contains("fSlopeScaledDepthBias") || e.Item.Name.Contains("fDistanceBiasMin") || e.Item.Name.Contains("fDistanceBiasFactor") || e.Item.Name.Contains("fDistanceBiasThreshold") || e.Item.Name.Contains("fDistanceBiasPower"))
		{
			((DeferredRenderScreen2)screen).iDepthBias = previewSettings.iDepthBias;
			((DeferredRenderScreen2)screen).fSlopeScaledDepthBias = previewSettings.fSlopeScaledDepthBias;
			((DeferredRenderScreen2)screen).fDistanceBiasMin = previewSettings.fDistanceBiasMin;
			((DeferredRenderScreen2)screen).fDistanceBiasFactor = previewSettings.fDistanceBiasFactor;
			((DeferredRenderScreen2)screen).fDistanceBiasThreshold = previewSettings.fDistanceBiasThreshold;
			((DeferredRenderScreen2)screen).fDistanceBiasPower = previewSettings.fDistanceBiasPower;
			return;
		}
		if (e.Item.Name.Contains("CameraSpeedMultiplier"))
		{
			((DeferredRenderScreen2)screen).camera.SetMoveScaler((float)Math.Pow(previewSettings.CameraSpeedMultiplier, 5.0));
			return;
		}
		PointerRef val;
		if (e.Item.Name.Contains("ColorLookupTable"))
		{
			AssetManager assetManager = App.AssetManager;
			val = previewSettings.ColorLookupTable;
			EbxAssetEntry ebxEntry = assetManager.GetEbxEntry(val.External.FileGuid);
			screen.SetLookupTableTexture(ebxEntry);
			return;
		}
		if (e.Item.Path.Contains("PreviewLights"))
		{
			string path = e.Item.Path;
			int arrayIndexFromPath = getArrayIndexFromPath("PreviewLights", path);
			PreviewLightData previewLightData = null;
			if (e.OldValue == null)
			{
				previewLightData = e.NewValue as PreviewLightData;
			}
			else
			{
				if (e.NewValue == null)
				{
					previewLightData = e.OldValue as PreviewLightData;
					screen.RemoveLight(previewLightData.LightId);
					return;
				}
				if (e.NewValue is int num)
				{
					if (num == 0)
					{
						screen.ClearLights();
						return;
					}
				}
				else
				{
					if (arrayIndexFromPath == -1)
					{
						return;
					}
					previewLightData = previewSettings.PreviewLights[arrayIndexFromPath];
				}
			}
			Matrix transform = SharpDXUtils.FromLinearTransform(previewLightData.Transform);
			Vector3 color = SharpDXUtils.FromVec3(previewLightData.Color);
			if (previewLightData.LightId == -1)
			{
				previewLightData.LightId = screen.AddLight((LightRenderType)0, transform, color, previewLightData.Intensity, previewLightData.AttenuationRadius, previewLightData.SphereRadius);
			}
			else
			{
				screen.ModifyLight(previewLightData.LightId, transform, color, previewLightData.Intensity, previewLightData.AttenuationRadius, previewLightData.SphereRadius);
			}
			return;
		}
		if (e.Item.Name == "LightProbeTexture")
		{
			AssetManager assetManager2 = App.AssetManager;
			val = previewSettings.LightProbeTexture;
			EbxAssetEntry ebxEntry2 = assetManager2.GetEbxEntry(val.External.FileGuid);
			screen.SetDistantLightProbeTexture(ebxEntry2);
			return;
		}
		if (e.Item.Name == "LightProbeIntensity")
		{
			((DeferredRenderScreen2)screen).LightProbeIntensity = previewSettings.LightProbeIntensity;
			return;
		}
		if (e.Item.Name == "PreviewMeshes")
		{
			if (e.NewValue == null)
			{
				PreviewMeshData previewMeshData = e.OldValue as PreviewMeshData;
				if (previewMeshData.MeshId != -1)
				{
					screen.RemoveMesh(previewMeshData.MeshId);
				}
			}
			else if (e.NewValue is List<PreviewMeshData> { Count: 0 })
			{
				screen.ClearMeshes();
			}
			return;
		}
		string path2 = e.Item.Path;
		int arrayIndexFromPath2 = getArrayIndexFromPath("PreviewMeshes", path2);
		if (arrayIndexFromPath2 == -1)
		{
			return;
		}
		PreviewMeshData previewMeshData2 = previewSettings.PreviewMeshes[arrayIndexFromPath2];
		if (e.Item.Name == "Mesh")
		{
			if (previewMeshData2.MeshId != -1)
			{
				screen.RemoveMesh(previewMeshData2.MeshId);
			}
			val = previewMeshData2.Mesh;
			if ((int)val.Type > 0)
			{
				AssetManager assetManager3 = App.AssetManager;
				val = previewMeshData2.Mesh;
				EbxAssetEntry ebxEntry3 = assetManager3.GetEbxEntry(val.External.FileGuid);
				previewMeshData2.Asset = App.AssetManager.GetEbx(ebxEntry3, false);
				ulong num2 = ((dynamic)previewMeshData2.Asset.RootObject).MeshSetResource;
				MeshSet resAs = App.AssetManager.GetResAs<MeshSet>(App.AssetManager.GetResEntry(num2), (ModifiedResource)null);
				Matrix transform2 = SharpDXUtils.FromLinearTransform(previewMeshData2.Transform);
				previewMeshData2.MeshId = screen.AddMesh(resAs, new MeshMaterialCollection(previewMeshData2.Asset, previewMeshData2.Variation), transform2, LoadPose(((AssetEntry)ebxEntry3).Filename, previewMeshData2.Asset));
			}
		}
		else if (e.Item.Name == "Variation")
		{
			if (previewMeshData2.MeshId != -1)
			{
				screen.LoadMaterials(previewMeshData2.MeshId, new MeshMaterialCollection(previewMeshData2.Asset, previewMeshData2.Variation));
			}
		}
		else if (e.Item.Path.Contains("Transform") && previewMeshData2.MeshId != -1)
		{
			Matrix transform3 = SharpDXUtils.FromLinearTransform(previewMeshData2.Transform);
			screen.SetTransform(previewMeshData2.MeshId, transform3);
		}
	}

	private void VariationsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		selectedVariationsIndex = variationsComboBox.SelectedIndex;
		MeshSetVariationDetails meshSetVariationDetails = variations[selectedVariationsIndex];
		pgDetails.SetClass((object)meshSetVariationDetails);
	}

	private void ExtractButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		FrostySaveFileDialog sfd = new FrostySaveFileDialog("Save material info", "*.xml (XML Files)|*.xml", "MaterialInfo", "", true);
		if (!sfd.ShowDialog())
		{
			return;
		}
		MeshMaterialCollection materials = GetVariation(selectedPreviewIndex);
		FrostyTaskWindow.Show("Extracting Material Info", "", (FrostyTaskCallback)((FrostyTaskWindow task) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Invalid comparison between Unknown and I4
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			NativeWriter val = new NativeWriter((Stream)new FileStream(sfd.FileName, FileMode.Create), false, false);
			try
			{
				int index = 0;
				foreach (MeshMaterial item in materials)
				{
					MeshSetSection meshSetSection = meshSet.Lods[0].Sections.Find((MeshSetSection a) => a.MaterialId == index);
					if (meshSetSection != null)
					{
						EbxAssetEntry ebxEntry = App.AssetManager.GetEbxEntry(item.Shader.External.FileGuid);
						if (ebxEntry != null)
						{
							val.WriteLine("<!-- " + ((AssetEntry)ebxEntry).Name + " -->");
							val.WriteLine("<shader profile=\"" + ProfilesLibrary.ProfileName + "\">");
							val.WriteLine("\t<permutations>");
							val.WriteLine("\t\t<permutation>");
							val.WriteLine("\t\t\t<vertexshader>");
							val.WriteLine("\t\t\t\t<vertexlayout>");
							Element[] elements = meshSetSection.GeometryDeclDesc[0].Elements;
							foreach (Element val2 in elements)
							{
								if ((int)val2.Usage != 0)
								{
									string[] array = new string[5] { "\t\t\t\t\t<layoutelement usage=\"", null, null, null, null };
									VertexElementUsage usage = val2.Usage;
									array[1] = ((object)usage/*cast due to constrained. prefix*/).ToString();
									array[2] = "\" format=\"";
									VertexElementFormat format = val2.Format;
									array[3] = ((object)format/*cast due to constrained. prefix*/).ToString();
									array[4] = "\" ";
									string text = string.Concat(array);
									if (meshSetSection.GeometryDeclDesc[0].StreamCount > 1)
									{
										string text2 = text;
										byte streamIndex = val2.StreamIndex;
										text = text2 + "stream=\"" + streamIndex + "\"";
									}
									text += "/>";
									val.WriteLine(text);
								}
							}
							val.WriteLine("\t\t\t\t</vertexlayout>");
							val.WriteLine("\t\t\t</vertexshader>");
							val.WriteLine("\t\t\t<pixelshader>");
							val.WriteLine("\t\t\t\t<parameters>");
							foreach (dynamic boolParameter in item.BoolParameters)
							{
								string text3 = boolParameter.ParameterName;
								val.WriteLine("\t\t\t\t\t<parameter name=\"" + text3 + "\" type=\"Bool\"/>");
							}
							foreach (dynamic vectorParameter in item.VectorParameters)
							{
								string text4 = vectorParameter.ParameterName;
								val.WriteLine("\t\t\t\t\t<parameter name=\"" + text4 + "\" type=\"Float4\"/>");
							}
							val.WriteLine("\t\t\t\t</parameters>");
							val.WriteLine("\t\t\t\t<textures>");
							foreach (dynamic textureParameter in item.TextureParameters)
							{
								string text5 = textureParameter.ParameterName;
								val.WriteLine("\t\t\t\t\t<texture name=\"" + text5 + "\" type=\"<Replace>\"/>");
							}
							val.WriteLine("\t\t\t\t</textures>");
							val.WriteLine("\t\t\t</pixelshader>");
							val.WriteLine("\t\t</permutation>");
							val.WriteLine("\t</permutation>");
							val.WriteLine("</shader>");
						}
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}), false, (FrostyTaskCancelCallback)null);
	}

	private void PgDetails_OnModified(object sender, ItemModifiedEventArgs e)
	{
		if (pgDetails.SelectedClass is MeshSetVariationDetails { Preview: not false } meshSetVariationDetails)
		{
			screen.LoadMaterials(0, GetVariation(meshSetVariationDetails));
		}
	}

	protected override void InvokeOnAssetModified()
	{
		((FrostyAssetEditor)this).InvokeOnAssetModified();
		if (selectedPreviewIndex != -1)
		{
			screen.LoadMaterials(0, GetVariation(selectedPreviewIndex));
		}
	}

	private void RenderModeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (screen != null)
		{
			((DeferredRenderScreen2)screen).RenderMode = (DebugRenderMode)renderModeComboBox.SelectedIndex;
		}
	}

	private void FrostyMeshSetEditor_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Expected Obj, but got Unknown
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		if (firstTimeLoad)
		{
			ulong num = ((dynamic)((FrostyAssetEditor)this).RootObject).MeshSetResource;
			ResAssetEntry resEntry = App.AssetManager.GetResEntry(num);
			meshSet = App.AssetManager.GetResAs<MeshSet>(resEntry, (ModifiedResource)null);
			if (ProfilesLibrary.DataVersion == 20180807 || ProfilesLibrary.DataVersion == 20190729)
			{
				meshSet.TangentSpaceCompressionType = (TangentSpaceCompressionType)((dynamic)((FrostyAssetEditor)this).RootObject).TangentSpaceCompressionType;
			}
			meshGuid = App.AssetManager.GetEbxEntry(meshSet.FullName).Guid;
			if (!MeshVariationDb.IsLoaded)
			{
				FrostyTaskWindow.Show("Loading Variations", "", (FrostyTaskCallback)MeshVariationDb.LoadVariations, false, (FrostyTaskCancelCallback)null);
			}
			MeshVariationDb.LoadModifiedVariations();
			variations = LoadVariations();
			variations.Sort((MeshSetVariationDetails a, MeshSetVariationDetails b) => a.Name.Equals("Default") ? (-1) : (b.Name.Equals("Default") ? 1 : a.Name.CompareTo(b.Name)));
			UpdateMeshSettings();
			pgPreviewSettings.SetClass((object)previewSettings);
			screen.AddMesh(meshSet, GetVariation(selectedPreviewIndex), Matrix.Identity, LoadPose(((FrostyAssetEditor)this).AssetEntry.Filename, base.asset));
			if (ProfilesLibrary.DataVersion == 20171117)
			{
				string value = ((FrostyAssetEditor)this).AssetEntry.Name.ToLower();
				foreach (ResAssetEntry item in App.AssetManager.EnumerateRes(3639990959u, false, ""))
				{
					if (((AssetEntry)item).Name.StartsWith(value))
					{
						shaderBlockDepots.Add(App.AssetManager.GetResAs<ShaderBlockDepot>(item, (ModifiedResource)null));
					}
				}
				MeshSetVariationDetails meshSetVariationDetails = variations[0];
				int num2 = 0;
				dynamic rootObject = ((FrostyAssetEditor)this).RootObject;
				foreach (object item2 in rootObject.Materials)
				{
					PointerRef val = (PointerRef)(dynamic)item2;
					dynamic val2 = val.Internal;
					if (!((val2.Shader.TextureParameters.Count == 0) ? true : false))
					{
						continue;
					}
					MeshMaterial val3 = meshSetVariationDetails.MaterialCollection.Materials[num2++];
					foreach (dynamic textureParameter in val3.TextureParameters)
					{
						val2.Shader.TextureParameters.Add(textureParameter);
					}
				}
			}
			firstTimeLoad = false;
		}
		UpdateControls();
	}

	private void UpdateMeshSettings()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Invalid comparison between Unknown and I4
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Invalid comparison between Unknown and I4
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Invalid comparison between Unknown and I4
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Invalid comparison between Unknown and I4
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Invalid comparison between Unknown and I4
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Invalid comparison between Unknown and I4
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		meshSettings = new MeshSetMeshSettings();
		dynamic val = ((dynamic)((FrostyAssetEditor)this).RootObject).Materials;
		foreach (MeshSetLod lod in meshSet.Lods)
		{
			PreviewMeshLodData previewMeshLodData = new PreviewMeshLodData
			{
				Name = CString.op_Implicit(lod.ShortName)
			};
			foreach (MeshSetSection section in lod.Sections)
			{
				if (!lod.IsSectionRenderable(section) || section.PrimitiveCount == 0)
				{
					continue;
				}
				dynamic val2 = val[section.MaterialId].Internal;
				val2.__Id = section.Name;
				PreviewMeshSectionData previewMeshSectionData = new PreviewMeshSectionData();
				previewMeshSectionData.Visible = true;
				previewMeshSectionData.MaterialId = val[section.MaterialId];
				previewMeshSectionData.MaxBonesPerVertex = section.BonesPerVertex;
				PreviewMeshSectionData previewMeshSectionData2 = previewMeshSectionData;
				previewMeshLodData.Sections.Add(previewMeshSectionData2);
				Element[] elements = section.GeometryDeclDesc[0].Elements;
				foreach (Element val3 in elements)
				{
					if ((int)val3.Usage >= 33 && (int)val3.Usage <= 40)
					{
						previewMeshSectionData2.NumUVChannels++;
						continue;
					}
					if ((int)val3.Usage >= 30 && (int)val3.Usage <= 31)
					{
						previewMeshSectionData2.NumColorChannels++;
						continue;
					}
					VertexElementUsage usage = val3.Usage;
					VertexElementUsage val4 = usage;
					if ((int)val4 > 9 && (int)val4 != 52)
					{
						List<CString> additionalChannels = previewMeshSectionData2.AdditionalChannels;
						VertexElementUsage usage2 = val3.Usage;
						additionalChannels.Add(CString.op_Implicit(((object)usage2/*cast due to constrained. prefix*/).ToString()));
					}
				}
			}
			meshSettings.Lods.Add(previewMeshLodData);
		}
		pgMeshSettings.SetClass((object)meshSettings);
	}

	private MeshRenderAnim LoadAnim(string name)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		MeshRenderAnim meshRenderAnim = null;
		if (File.Exists(name))
		{
			NativeReader val = new NativeReader((Stream)new FileStream(name, FileMode.Open, FileAccess.Read));
			try
			{
				int inFrameCount = val.ReadInt((Endian)0);
				int num = val.ReadInt((Endian)0);
				meshRenderAnim = new MeshRenderAnim(inFrameCount);
				Dictionary<string, MeshRenderAnim.Bone> dictionary = new Dictionary<string, MeshRenderAnim.Bone>();
				for (int i = 0; i < num; i++)
				{
					int frameTime = val.ReadInt((Endian)0);
					int num2 = val.ReadInt((Endian)0);
					for (int j = 0; j < num2; j++)
					{
						string text = val.ReadNullTerminatedString().ToLower();
						int num3 = val.ReadInt((Endian)0);
						if (!dictionary.ContainsKey(text))
						{
							dictionary.Add(text, new MeshRenderAnim.Bone
							{
								NameHash = Fnv1.HashString(text)
							});
						}
						switch (num3)
						{
						case 14:
						{
							Quaternion value3 = new Quaternion
							{
								X = val.ReadFloat((Endian)0),
								Y = val.ReadFloat((Endian)0),
								Z = val.ReadFloat((Endian)0),
								W = val.ReadFloat((Endian)0)
							};
							dictionary[text].Rotations.Add(new MeshRenderAnim.Keyframe<Quaternion>
							{
								FrameTime = frameTime,
								Value = value3
							});
							break;
						}
						case 15:
							val.ReadFloat((Endian)0);
							break;
						case 2049856663:
						{
							Vector3 value2 = new Vector3
							{
								X = val.ReadFloat((Endian)0),
								Y = val.ReadFloat((Endian)0),
								Z = val.ReadFloat((Endian)0)
							};
							dictionary[text].Translations.Add(new MeshRenderAnim.Keyframe<Vector3>
							{
								FrameTime = frameTime,
								Value = value2
							});
							break;
						}
						case 2049856454:
						{
							Vector3 value = new Vector3
							{
								X = val.ReadFloat((Endian)0),
								Y = val.ReadFloat((Endian)0),
								Z = val.ReadFloat((Endian)0)
							};
							dictionary[text].Scales.Add(new MeshRenderAnim.Keyframe<Vector3>
							{
								FrameTime = frameTime,
								Value = value
							});
							break;
						}
						}
					}
				}
				meshRenderAnim.AddBones(dictionary.Values);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return meshRenderAnim;
	}

	private MeshRenderSkeleton LoadPose(string name, EbxAsset meshAsset)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_064f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0671: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0703: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		//IL_073c: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0906: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0911: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e65: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a83: Unknown result type (might be due to invalid IL or missing references)
		MeshRenderSkeleton meshRenderSkeleton = new MeshRenderSkeleton();
		Dictionary<string, Tuple<Vector3, Vector3, Quaternion>> dictionary = new Dictionary<string, Tuple<Vector3, Vector3, Quaternion>>();
		if (File.Exists("Faces/" + name + ".bin"))
		{
			string text = "";
			NativeReader val = new NativeReader((Stream)new FileStream("Faces/" + name + ".bin", FileMode.Open, FileAccess.Read));
			try
			{
				if (val.ReadByte() == 0)
				{
					text = val.ReadNullTerminatedString();
				}
				else
				{
					long position = val.Position;
					val.Position = position - 1;
				}
				while (val.Position < val.Length)
				{
					string key = val.ReadNullTerminatedString().ToLower();
					uint num = val.ReadUInt((Endian)0);
					Quaternion item = new Quaternion(0f, 0f, 0f, float.MaxValue);
					Vector3 item2 = new Vector3(float.MaxValue, 0f, 0f);
					Vector3 item3 = new Vector3(float.MaxValue, 0f, 0f);
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, new Tuple<Vector3, Vector3, Quaternion>(item3, item2, item));
					}
					switch (num)
					{
					case 14u:
						item.X = val.ReadFloat((Endian)0);
						item.Y = val.ReadFloat((Endian)0);
						item.Z = val.ReadFloat((Endian)0);
						item.W = val.ReadFloat((Endian)0);
						dictionary[key] = new Tuple<Vector3, Vector3, Quaternion>(dictionary[key].Item1, dictionary[key].Item2, item);
						break;
					case 2049856663u:
						item2.X = val.ReadFloat((Endian)0);
						item2.Y = val.ReadFloat((Endian)0);
						item2.Z = val.ReadFloat((Endian)0);
						dictionary[key] = new Tuple<Vector3, Vector3, Quaternion>(dictionary[key].Item1, item2, dictionary[key].Item3);
						break;
					case 2049856454u:
						item3.X = val.ReadFloat((Endian)0);
						item3.Y = val.ReadFloat((Endian)0);
						item3.Z = val.ReadFloat((Endian)0);
						dictionary[key] = new Tuple<Vector3, Vector3, Quaternion>(item3, dictionary[key].Item2, dictionary[key].Item3);
						break;
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (text == "")
			{
				switch (ProfilesLibrary.DataVersion)
				{
				case 20171117:
					text = "Characters/Rigs/Humanoids/Walrus_HumanMale";
					break;
				case 20180628:
					text = "Characters/skeletons/1P_MaleSoldier_FB";
					break;
				case 20151117:
					text = "Animations/Rigs/Humanoids/HumanMale";
					break;
				case 20160607:
					text = "Characters/Skeletons/Skeleton_Female";
					break;
				case 20170321:
					text = "Game/characters/_Skeletons/bHMF_skeleton";
					break;
				case 20161021:
					text = "Characters/skeletons/Character/3pAntSkeleton";
					break;
				case 20181207:
					text = "Animation/HMM/HMM_Skeleton";
					break;
				case 20141118:
					text = "DA3/Animation/Humanoid/Human/AdultMale/hm_skeleton";
					break;
				}
			}
			if (text != "")
			{
				EbxAssetEntry ebxEntry = App.AssetManager.GetEbxEntry(text);
				dynamic rootObject = App.AssetManager.GetEbx(ebxEntry, false).RootObject;
				dynamic val2 = rootObject.BoneNames;
				dynamic val3 = rootObject.ModelPose;
				dynamic val4 = rootObject.LocalPose;
				for (int i = 0; i < val2.Count; i++)
				{
					string text2 = val2[i];
					if (ProfilesLibrary.DataVersion == 20170321)
					{
						text2 = Murmur2.HashString64(text2, 322339uL).ToString("X16");
					}
					text2 = text2.ToLower();
					Matrix val5 = SharpDXUtils.FromLinearTransform(val4[i]);
					if (dictionary.ContainsKey(text2))
					{
						Vector3 val6 = Vector3.One;
						Vector3 val7 = val5.TranslationVector;
						Quaternion val8 = Quaternion.RotationMatrix(val5);
						Vector3 zero = Vector3.Zero;
						val5.Decompose(ref val6, ref val8, ref val7);
						zero = SharpDXUtils.ExtractEulerAngles(val5);
						if (dictionary[text2].Item1.X < float.MaxValue)
						{
							val6 = dictionary[text2].Item1;
						}
						if (dictionary[text2].Item2.X < float.MaxValue)
						{
							val7 = dictionary[text2].Item2;
						}
						if (dictionary[text2].Item3.W < float.MaxValue)
						{
							val8 = dictionary[text2].Item3;
						}
						val5 = Matrix.Scaling(val6) * Matrix.RotationQuaternion(val8) * Matrix.Translation(val7);
					}
					Matrix modelPose = SharpDXUtils.FromLinearTransform(val3[i]);
					modelPose.Invert();
					text2 = val2[i];
					text2 = text2.ToLower();
					meshRenderSkeleton.AddBone(new MeshRenderSkeleton.Bone
					{
						NameHash = Fnv1.HashString(text2),
						ModelPose = modelPose,
						LocalPose = val5,
						ParentBoneId = rootObject.Hierarchy[i]
					});
				}
				if ((ProfilesLibrary.DataVersion == 20171117 || ProfilesLibrary.DataVersion == 20201001) && TypeLibrary.IsSubClassOf(meshAsset.RootObject, "SkinnedMeshAsset"))
				{
					int num2 = 0;
					foreach (dynamic item4 in ((dynamic)meshAsset.RootObject).SkinnedProceduralAnimation.Bones)
					{
						Matrix modelPose2 = SharpDXUtils.FromLinearTransform(item4.LocalPose);
						Matrix localPose = SharpDXUtils.FromLinearTransform(item4.Pose);
						modelPose2.Invert();
						meshRenderSkeleton.AddBone(new MeshRenderSkeleton.Bone
						{
							NameHash = Fnv1.HashString("PROC_" + num2++),
							ModelPose = modelPose2,
							LocalPose = localPose,
							ParentBoneId = item4.ParentIndex,
							IsProcedural = true
						});
					}
					foreach (dynamic item5 in ((dynamic)meshAsset.RootObject).SkinnedProceduralAnimation.RootPoses)
					{
						int boneId = item5.Index;
						Matrix value = SharpDXUtils.FromLinearTransform(item5.LocalPose);
						value.Invert();
						meshRenderSkeleton.UpdateBone(boneId, value);
					}
					foreach (dynamic item6 in ((dynamic)meshAsset.RootObject).SkinnedProceduralAnimation.Expressions)
					{
						EbxAssetEntry val9 = App.AssetManager.GetEbxEntry(item6.Graph.External.FileGuid);
						if (((AssetEntry)val9).Filename == "RollBone")
						{
							int num3 = -1;
							int num4 = -1;
							int num5 = -1;
							Vector3 inValue = new Vector3(1f, 1f, 1f);
							float num6 = 0f;
							List<object> list = new List<object>();
							list.AddRange(item6.RuntimeParameters);
							dynamic val10 = list.Find((dynamic a) => a.NodeHash == 242850164);
							num3 = val10.IntValue;
							val10 = list.Find((dynamic a) => a.NodeHash == -1508053196);
							num4 = val10.IntValue;
							val10 = list.Find((dynamic a) => a.NodeHash == -72088988);
							num5 = val10.IntValue;
							val10 = list.Find((dynamic a) => a.NodeHash == -612073924);
							inValue.X = val10.FloatValue;
							val10 = list.Find((dynamic a) => a.NodeHash == -300227826);
							inValue.Y = val10.FloatValue;
							val10 = list.Find((dynamic a) => a.NodeHash == 1831777758);
							inValue.Z = val10.FloatValue;
							val10 = list.Find((dynamic a) => a.NodeHash == -382567928);
							num6 = val10.FloatValue;
							MeshRenderSkeleton.TestRollBoneExpression testRollBoneExpression = new MeshRenderSkeleton.TestRollBoneExpression(new MeshRenderSkeleton.ExpressionValue<Vector3>(inValue), new MeshRenderSkeleton.ExpressionValue<float>(num6), new MeshRenderSkeleton.BoneQueryExpressionValue(meshRenderSkeleton, num3), new MeshRenderSkeleton.BoneQueryExpressionValue(meshRenderSkeleton, num4), new MeshRenderSkeleton.BoneQueryExpressionValue(meshRenderSkeleton, num5));
							meshRenderSkeleton.AddExpression(meshRenderSkeleton.BoneCount + item6.BoneIndices[0], testRollBoneExpression);
						}
					}
				}
			}
		}
		return meshRenderSkeleton;
	}

	private void UpdateControls()
	{
		lodComboBox.Items.Clear();
		for (int i = 0; i < meshSet.Lods.Count; i++)
		{
			lodComboBox.Items.Add(i);
		}
		lodComboBox.SelectedIndex = 0;
		variationsComboBox.ItemsSource = variations;
		variationsComboBox.SelectedIndex = selectedVariationsIndex;
	}

	private MeshMaterialCollection GetVariation(int index)
	{
		if (index >= variations.Count)
		{
			return null;
		}
		return GetVariation(variations[index]);
	}

	private MeshMaterialCollection GetVariation(MeshSetVariationDetails variation)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		int num = -1;
		int num2 = 0;
		foreach (MeshSetVariationDetails variation2 in variations)
		{
			if (num2 == selectedPreviewIndex && variation2 != variation)
			{
				MeshSetVariationDetails meshSetVariationDetails = variation2 as MeshSetVariationDetails;
				meshSetVariationDetails.Preview = false;
			}
			if (variation2 == variation)
			{
				num = num2;
			}
			num2++;
		}
		selectedPreviewIndex = num;
		return new MeshMaterialCollection(base.asset, variation.Variation);
	}

	private List<MeshSetVariationDetails> LoadVariations()
	{
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Expected Obj, but got Unknown
		//IL_07f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Expected Obj, but got Unknown
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Expected Obj, but got Unknown
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Expected Obj, but got Unknown
		dynamic rootObject = ((FrostyAssetEditor)this).RootObject;
		AssetEntry assetEntry = ((FrostyAssetEditor)this).AssetEntry;
		MeshVariationDbEntry val = MeshVariationDb.GetVariations(((EbxAssetEntry)((assetEntry is EbxAssetEntry) ? assetEntry : null)).Guid);
		if (val != null)
		{
			if (objectVariationMapping.Count == 0)
			{
				foreach (EbxAssetEntry item in App.AssetManager.EnumerateEbx("ObjectVariation", false, false, true, ""))
				{
					objectVariationMapping.Add((uint)Fnv1.HashString(((AssetEntry)item).Name.ToLower()), item);
				}
			}
			List<MeshSetVariationDetails> list = new List<MeshSetVariationDetails>();
			List<MeshVariation> list2 = val.Variations.Values.ToList();
			list2.Sort((MeshVariation a, MeshVariation b) => a.AssetNameHash.CompareTo(b.AssetNameHash));
			foreach (MeshVariation item2 in list2)
			{
				MeshSetVariationDetails meshSetVariationDetails = new MeshSetVariationDetails
				{
					Name = "Default"
				};
				if (objectVariationMapping.ContainsKey(item2.AssetNameHash))
				{
					EbxAsset ebx = App.AssetManager.GetEbx(objectVariationMapping[item2.AssetNameHash], false);
					AssetClassGuid val2 = ((dynamic)ebx.RootObject).GetInstanceGuid();
					meshSetVariationDetails.Name = ((AssetEntry)objectVariationMapping[item2.AssetNameHash]).Filename;
					meshSetVariationDetails.Variation = new PointerRef(new EbxImportReference
					{
						FileGuid = objectVariationMapping[item2.AssetNameHash].Guid,
						ClassGuid = val2.ExportedGuid
					});
				}
				else if (item2.AssetNameHash != 0)
				{
					continue;
				}
				for (int num = 0; num < rootObject.Materials.Count; num++)
				{
					dynamic val3 = rootObject.Materials[num].Internal;
					AssetClassGuid val4 = val3.GetInstanceGuid();
					MeshVariationMaterial material = item2.GetMaterial(val4.ExportedGuid);
					if (material != null)
					{
						MeshSetMaterialDetails meshSetMaterialDetails = new MeshSetMaterialDetails();
						meshSetVariationDetails.MaterialCollection = new Container(new MeshMaterialCollection(base.asset, new PointerRef(material.MaterialVariationAssetGuid)));
					}
				}
				foreach (Tuple<EbxImportReference, int> dbLocation in item2.DbLocations)
				{
					meshSetVariationDetails.MeshVariationDbs.Add(new MeshSetVariationEntryDetails
					{
						VariationDb = new PointerRef(dbLocation.Item1),
						Index = dbLocation.Item2
					});
				}
				list.Add(meshSetVariationDetails);
				if (list.Count == 1)
				{
					meshSetVariationDetails.Preview = true;
				}
			}
			return list;
		}
		List<MeshSetVariationDetails> list3 = new List<MeshSetVariationDetails>();
		MeshSetVariationDetails meshSetVariationDetails2 = new MeshSetVariationDetails
		{
			Name = "Default"
		};
		for (int num2 = 0; num2 < rootObject.Materials.Count; num2++)
		{
			dynamic val5 = rootObject.Materials[num2].Internal;
			if (!((val5 == null) ? true : false))
			{
				MeshSetMaterialDetails meshSetMaterialDetails2 = new MeshSetMaterialDetails();
				meshSetVariationDetails2.MaterialCollection = new Container(new MeshMaterialCollection(base.asset, default(PointerRef)));
			}
		}
		list3.Add(meshSetVariationDetails2);
		meshSetVariationDetails2.Preview = true;
		return list3;
	}

	private void ExportButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected Obj, but got Unknown
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Expected Obj, but got Unknown
		viewport.SetPaused(true);
		MeshExportSettings settings = ((((FrostyAssetEditor)this).AssetEntry.Type == "SkinnedMeshAsset") ? new SkinnedMeshExportSettings() : new MeshExportSettings());
		string value = Config.Get<string>("MeshSetExportVersion", "FBX_2012", (ConfigScope)1, (string)null);
		string value2 = Config.Get<string>("MeshSetExportScale", "Centimeters", (ConfigScope)1, (string)null);
		bool flattenHierarchy = Config.Get<bool>("MeshSetExportFlattenHierarchy", false, (ConfigScope)1, (string)null);
		bool exportSingleLod = Config.Get<bool>("MeshSetExportExportSingleLod", false, (ConfigScope)1, (string)null);
		bool exportAdditionalMeshes = Config.Get<bool>("MeshSetExportExportAdditionalMeshes", false, (ConfigScope)1, (string)null);
		string skeleton = Config.Get<string>("MeshSetExportSkeleton", "", (ConfigScope)1, (string)null);
		settings.Version = (MeshExportVersion)Enum.Parse(typeof(MeshExportVersion), value);
		settings.Scale = (MeshExportScale)Enum.Parse(typeof(MeshExportScale), value2);
		settings.FlattenHierarchy = flattenHierarchy;
		settings.ExportSingleLod = exportSingleLod;
		settings.ExportAdditionalMeshes = exportAdditionalMeshes;
		if (settings is SkinnedMeshExportSettings skinnedMeshExportSettings)
		{
			skinnedMeshExportSettings.SkeletonAsset = skeleton;
		}
		if (FrostyImportExportBox.Show<MeshExportSettings>("Mesh Export Settings", (FrostyImportExportType)1, settings) == MessageBoxResult.OK)
		{
			string text = "*.fbx (FBX Binary File)|*.fbx|*.fbx (FBX ASCII File)|*.fbx";
			if (!(settings is SkinnedMeshExportSettings) || ((SkinnedMeshExportSettings)settings).SkeletonAsset == "")
			{
				text += "|*.obj (OBJ File)|*.obj";
			}
			FrostySaveFileDialog sfd = new FrostySaveFileDialog("Save MeshSet", text, "Mesh", ((FrostyAssetEditor)this).AssetEntry.Filename, true);
			if (sfd.ShowDialog())
			{
				if (meshSet.Type == MeshType.MeshType_Skinned)
				{
					skeleton = ((SkinnedMeshExportSettings)settings).SkeletonAsset;
				}
				EbxAssetEntry val = App.AssetManager.GetEbxEntry(((dynamic)((FrostyAssetEditor)this).RootObject).Name);
				List<MeshSet> meshSets = new List<MeshSet> { meshSet };
				if (settings.ExportAdditionalMeshes)
				{
					foreach (PreviewMeshData previewMesh in previewSettings.PreviewMeshes)
					{
						meshSets.Add(screen.GetMesh(previewMesh.MeshId));
					}
				}
				string[] fileTypes = new string[3] { "binary", "ascii", "obj" };
				FrostyTaskWindow.Show("Exporting MeshSet", "", (FrostyTaskCallback)((FrostyTaskWindow task) =>
				{
					FBXExporter fBXExporter = new FBXExporter(task);
					fBXExporter.ExportFBX(((FrostyAssetEditor)this).RootObject, sfd.FileName, settings.Version.ToString().Replace("FBX_", ""), settings.Scale.ToString(), settings.FlattenHierarchy, settings.ExportSingleLod, skeleton, fileTypes[sfd.FilterIndex - 1], meshSets.ToArray());
				}), false, (FrostyTaskCancelCallback)null);
				base.logger.Log("Exported {0} to {1}", new object[2]
				{
					((AssetEntry)val).Name,
					sfd.FileName
				});
				Config.Add("MeshSetExportVersion", (object)settings.Version.ToString(), (ConfigScope)1, (string)null);
				Config.Add("MeshSetExportScale", (object)settings.Scale.ToString(), (ConfigScope)1, (string)null);
				Config.Add("MeshSetExportFlattenHierarchy", (object)settings.FlattenHierarchy, (ConfigScope)1, (string)null);
				Config.Add("MeshSetExportExportSingleLod", (object)settings.ExportSingleLod, (ConfigScope)1, (string)null);
				Config.Add("MeshSetExportExportAdditionalMeshes", (object)settings.ExportAdditionalMeshes, (ConfigScope)1, (string)null);
				if (settings is SkinnedMeshExportSettings skinnedMeshExportSettings2)
				{
					Config.Add("MeshSetExportSkeleton", (object)skinnedMeshExportSettings2.SkeletonAsset, (ConfigScope)1, (string)null);
				}
				Config.Save("");
			}
		}
		viewport.SetPaused(false);
	}

	private void ImportButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		viewport.SetPaused(true);
		FrostyOpenFileDialog ofd = new FrostyOpenFileDialog("Import MeshSet", "*.fbx (FBX Files)|*.fbx", "Mesh");
		if (ofd.ShowDialog())
		{
			FrostyMeshImportSettings settings = null;
			bool flag = false;
			if (meshSet.Type == MeshType.MeshType_Skinned)
			{
				settings = new FrostyMeshImportSettings
				{
					SkeletonAsset = Config.Get<string>("MeshSetImportSkeleton", "", (ConfigScope)1, (string)null)
				};
				if (FrostyImportExportBox.Show<FrostyMeshImportSettings>("Import Skinned Mesh", (FrostyImportExportType)0, settings) == MessageBoxResult.OK)
				{
					flag = true;
					Config.Add("MeshSetImportSkeleton", (object)settings.SkeletonAsset, (ConfigScope)1, (string)null);
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				EbxAsset localAsset = base.asset;
				AssetEntry assetEntry = ((FrostyAssetEditor)this).AssetEntry;
				EbxAssetEntry localEntry = (EbxAssetEntry)(object)((assetEntry is EbxAssetEntry) ? assetEntry : null);
				FrostyTaskWindow.Show("Importing", "", (FrostyTaskCallback)((FrostyTaskWindow task) =>
				{
					try
					{
						FBXImporter fBXImporter = new FBXImporter(base.logger);
						fBXImporter.ImportFBX(ofd.FileName, meshSet, localAsset, localEntry, settings);
					}
					catch (Exception ex)
					{
						if (!((AssetEntry)localEntry).IsAdded)
						{
							App.AssetManager.RevertAsset((AssetEntry)(object)localEntry, false, true);
						}
						base.logger.LogError(ex.Message, Array.Empty<object>());
					}
				}), false, (FrostyTaskCancelCallback)null);
				screen.ClearMeshes(clearAll: true);
				screen.AddMesh(meshSet, GetVariation(selectedPreviewIndex), Matrix.Identity, LoadPose(((FrostyAssetEditor)this).AssetEntry.Filename, base.asset));
				UpdateMeshSettings();
				UpdateControls();
				((FrostyAssetEditor)this).InvokeOnAssetModified();
			}
		}
		viewport.SetPaused(false);
	}

	private void LodComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (lodComboBox.SelectedIndex != -1)
		{
			screen.CurrentLOD = lodComboBox.SelectedIndex;
		}
	}

	public override void Closed()
	{
		viewport.Shutdown();
	}
}
