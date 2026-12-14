using FrostySdk.Attributes;
using MeshSetPlugin.Editors;

namespace MeshSetPlugin;

public class SkinnedMeshExportSettings : MeshExportSettings
{
	private string skeletonAsset = "";

	[DisplayName("Skeleton")]
	[Editor(typeof(FrostySkeletonEditor))]
	public string SkeletonAsset
	{
		get
		{
			return skeletonAsset;
		}
		set
		{
			skeletonAsset = value;
		}
	}
}
