using System.Windows.Media;

namespace MeshSetPlugin;

public class CompositeMeshAssetDefinition : MeshAssetDefinition
{
	public override ImageSource GetIcon()
	{
		return MeshAssetDefinition.compositeMeshSource;
	}
}
