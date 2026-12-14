using System.Runtime.CompilerServices;
using FrostySdk;
using FrostySdk.Attributes;
using FrostySdk.Ebx;
using FrostySdk.IO;

namespace MeshSetPlugin;

[EbxClassMeta(/*Could not decode attribute arguments.*/)]
public class PreviewMeshData
{
	public int MeshId = -1;

	public EbxAsset Asset;

	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public PointerRef Mesh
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

	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public dynamic Transform { get; set; }

	public PreviewMeshData()
	{
		Transform = TypeLibrary.CreateObject("LinearTransform");
	}
}
