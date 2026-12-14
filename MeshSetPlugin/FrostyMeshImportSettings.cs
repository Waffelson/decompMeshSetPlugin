using FrostySdk.Attributes;
using MeshSetPlugin.Editors;

namespace MeshSetPlugin;

public class FrostyMeshImportSettings
{
	[DisplayName("Skeleton")]
	[Editor(typeof(FrostySkeletonEditor))]
	public string SkeletonAsset { get; set; } = "";
}
