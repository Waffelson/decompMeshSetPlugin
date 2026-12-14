using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Frosty.Core.Controls.Editors;
using FrostySdk;
using FrostySdk.Attributes;
using FrostySdk.Ebx;

namespace MeshSetPlugin;

[DisplayName("Preview Settings")]
[EbxClassMeta(/*Could not decode attribute arguments.*/)]
public class MeshSetPreviewSettings
{
	[Category("Lights")]
	[DisplayName("Sun Position")]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public dynamic SunPosition { get; set; }

	[Category("Lights")]
	[DisplayName("Sun Intensity")]
	[Editor(typeof(FrostySliderEditor))]
	[SliderMinMax(0f, 2000000f, 100f, 1000f, true)]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public float SunIntensity { get; set; } = 1000f;

	[Category("Lights")]
	[DisplayName("Sun Angular Radius")]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public float SunAngularRadius { get; set; } = 0.029f;

	[Category("Lights")]
	[DisplayName("Additional Lights")]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public List<PreviewLightData> PreviewLights { get; set; } = new List<PreviewLightData>();

	[Category("Meshes")]
	[DisplayName("Additional Meshes")]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public List<PreviewMeshData> PreviewMeshes { get; set; } = new List<PreviewMeshData>();

	[Category("Scene")]
	[DisplayName("Light Probe Texture")]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public PointerRef LightProbeTexture
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[Category("Scene")]
	[DisplayName("Light Probe Intensity")]
	[Editor(typeof(FrostySliderEditor))]
	[SliderMinMax(0f, 1000f, 0.01f, 0.1f, true)]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public float LightProbeIntensity { get; set; } = 1f;

	[Category("Scene")]
	[DisplayName("Color Lookup Table")]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public PointerRef ColorLookupTable
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[Category("Camera")]
	[DisplayName("Speed Multiplier")]
	[Editor(typeof(FrostySliderEditor))]
	[SliderMinMax(1f, 8f, 1f, 1f, true)]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public float CameraSpeedMultiplier { get; set; } = 1f;

	[Category("Camera (Developer)")]
	[Editor(typeof(FrostySliderEditor))]
	[SliderMinMax(-10f, 20f, 1f, 2f, true)]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public float MinEV100 { get; set; } = 8f;

	[Category("Camera")]
	[Editor(typeof(FrostySliderEditor))]
	[SliderMinMax(-10f, 20f, 1f, 2f, true)]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public float MaxEV100 { get; set; } = 20f;

	[Category("Meshes (Developer)")]
	[Editor(typeof(FrostyImagePathEditor))]
	[Extension("dat", "Anim Files")]
	public string Animation { get; set; } = "";

	[Category("Shadows (Developer)")]
	public int iDepthBias { get; set; } = 100;

	[Category("Shadows")]
	public float fSlopeScaledDepthBias { get; set; } = 5f;

	[Category("Shadows")]
	[Editor(typeof(FrostySliderEditor))]
	[SliderMinMax(0f, 1f, 1E-07f, 1E-06f, false)]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public float fDistanceBiasMin { get; set; } = 1E-08f;

	[Category("Shadows")]
	[Editor(typeof(FrostySliderEditor))]
	[SliderMinMax(0f, 1f, 1E-07f, 1E-06f, false)]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public float fDistanceBiasFactor { get; set; } = 1E-08f;

	[Category("Shadows")]
	[Editor(typeof(FrostySliderEditor))]
	[SliderMinMax(0f, 1000000f, 1f, 10f, false)]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public float fDistanceBiasThreshold { get; set; } = 700f;

	[Category("Shadows")]
	[Editor(typeof(FrostySliderEditor))]
	[SliderMinMax(0f, 30000f, 0.1f, 1f, false)]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public float fDistanceBiasPower { get; set; } = 0.3f;

	public MeshSetPreviewSettings()
	{
		SunPosition = TypeLibrary.CreateObject("Vec3");
		SunPosition.x = 10f;
		SunPosition.y = 20f;
		SunPosition.z = 20f;
	}
}
