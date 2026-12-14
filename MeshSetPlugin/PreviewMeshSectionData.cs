using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FrostySdk.Attributes;
using FrostySdk.Ebx;

namespace MeshSetPlugin;

[DisplayName("SectionData")]
[EbxClassMeta(/*Could not decode attribute arguments.*/)]
public class PreviewMeshSectionData
{
	[IsReadOnly]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public PointerRef MaterialId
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

	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public bool Highlight { get; set; }

	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public bool Visible { get; set; }

	[IsReadOnly]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public int MaxBonesPerVertex { get; set; }

	[IsReadOnly]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public int NumUVChannels { get; set; }

	[IsReadOnly]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public int NumColorChannels { get; set; }

	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public List<CString> AdditionalChannels { get; set; } = new List<CString>();
}
