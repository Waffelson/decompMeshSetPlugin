using Frosty.Core.Controls.Editors;

namespace MeshSetPlugin.Editors;

public class FrostySkeletonEditor : FrostyTypeEditor<FrostySkeletonControl>
{
	public FrostySkeletonEditor()
	{
		base.ValueProperty = FrostySkeletonControl.ResultProperty;
	}
}
