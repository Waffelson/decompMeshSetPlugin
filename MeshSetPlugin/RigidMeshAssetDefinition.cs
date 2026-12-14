using System.Windows.Media;

namespace MeshSetPlugin;

public class RigidMeshAssetDefinition : MeshAssetDefinition
{
	public override ImageSource GetIcon()
	{
		return MeshAssetDefinition.rigidMeshSource;
	}
}
