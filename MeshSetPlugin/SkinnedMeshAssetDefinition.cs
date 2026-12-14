using System.Windows.Media;

namespace MeshSetPlugin;

public class SkinnedMeshAssetDefinition : MeshAssetDefinition
{
	public override ImageSource GetIcon()
	{
		return MeshAssetDefinition.skinnedMeshSource;
	}
}
