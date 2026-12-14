using Frosty.Core.Controls.Editors;
using FrostySdk;
using FrostySdk.Attributes;

namespace MeshSetPlugin;

[EbxClassMeta(/*Could not decode attribute arguments.*/)]
public class PreviewLightData
{
	public int LightId = -1;

	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public dynamic Color { get; set; }

	[Editor(typeof(FrostySliderEditor))]
	[SliderMinMax(0f, 200000f, 10f, 100f, true)]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public float Intensity { get; set; } = 1000f;

	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public dynamic Transform { get; set; }

	[Editor(typeof(FrostySliderEditor))]
	[SliderMinMax(0f, 1000f, 1f, 10f, true)]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public float AttenuationRadius { get; set; } = 1f;

	[Editor(typeof(FrostySliderEditor))]
	[SliderMinMax(0f, 100f, 0.1f, 1f, true)]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public float SphereRadius { get; set; } = 0f;

	public PreviewLightData()
	{
		Color = TypeLibrary.CreateObject("Vec3");
		Color.x = 1f;
		Color.y = 1f;
		Color.z = 1f;
		Transform = TypeLibrary.CreateObject("LinearTransform");
	}
}
