using System.Collections.Generic;
using FrostySdk.Attributes;

namespace MeshSetPlugin;

[DisplayName("Mesh Settings")]
[EbxClassMeta(/*Could not decode attribute arguments.*/)]
public class MeshSetMeshSettings
{
	[Category("Mesh")]
	[EbxFieldMeta(/*Could not decode attribute arguments.*/)]
	public List<PreviewMeshLodData> Lods { get; set; } = new List<PreviewMeshLodData>();
}
