using Frosty.Core.Viewport;
using MeshSetPlugin.Render;
using MeshSetPlugin.Resources;
using SharpDX;

namespace MeshSetPlugin.Screens;

public class MeshAndPreviewContainer
{
	public MeshSet Mesh;

	public MeshRenderMesh Preview;

	public MeshMaterialCollection Materials;

	public bool bUpdateMaterials;

	public Matrix Transform;

	public int MeshId;

	public MeshAndPreviewContainer(int inMeshId, MeshSet inMesh, MeshRenderMesh inPreview, Matrix inTransform, MeshMaterialCollection inMaterials)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		MeshId = inMeshId;
		Mesh = inMesh;
		Preview = inPreview;
		Materials = inMaterials;
		Transform = inTransform;
	}
}
