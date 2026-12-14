using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Frosty.Core.Controls.Editors;
using Frosty.Core.Viewport;
using FrostySdk.Attributes;
using FrostySdk.Ebx;

namespace MeshSetPlugin;

[DisplayName("Material Variation")]
[Description("This class shows all the resources that are present on a single variation of the current mesh. This includes the materials, material parameters, textures from both the material itself and any mesh variation databases. It also shows in which mesh variation databases this variation can be found.")]
[EbxClassMeta(/*Could not decode attribute arguments.*/)]
public class MeshSetVariationDetails
{
	[IsHidden]
	public string Name { get; set; }

	[Editor(typeof(FrostyAutoDisableBooleanEditor))]
	[EbxFieldMeta(0, 0u, typeof(object), false, 0)]
	public bool Preview { get; set; }

	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public PointerRef Variation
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

	[EbxFieldMeta(2, 0u, typeof(object), false, 0)]
	public Container MaterialCollection { get; set; }

	[EbxFieldMeta(2, 0u, typeof(object), true, 0)]
	public List<MeshSetVariationEntryDetails> MeshVariationDbs { get; set; } = new List<MeshSetVariationEntryDetails>();
}
