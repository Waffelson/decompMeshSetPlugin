using System.Runtime.CompilerServices;
using FrostySdk.Attributes;
using FrostySdk.Ebx;

namespace MeshSetPlugin;

[EbxClassMeta(/*Could not decode attribute arguments.*/)]
public class MeshSetVariationEntryDetails
{
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public PointerRef VariationDb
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

	public int Index { get; set; }
}
