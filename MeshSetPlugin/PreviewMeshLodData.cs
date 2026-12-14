using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FrostySdk.Attributes;
using FrostySdk.Ebx;

namespace MeshSetPlugin;

[DisplayName("LodData")]
[EbxClassMeta(/*Could not decode attribute arguments.*/)]
public class PreviewMeshLodData
{
	[IsReadOnly]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public CString Name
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
	public List<PreviewMeshSectionData> Sections { get; set; } = new List<PreviewMeshSectionData>();
}
