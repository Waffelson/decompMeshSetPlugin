using FrostySdk.Attributes;

namespace MeshSetPlugin;

public class MeshExportSettings
{
	public MeshExportVersion Version { get; set; }

	public MeshExportScale Scale { get; set; }

	[DisplayName("Flatten Hierarchy (Blender)")]
	public bool FlattenHierarchy { get; set; }

	public bool ExportSingleLod { get; set; }

	[DisplayName("Export Additional Meshes")]
	public bool ExportAdditionalMeshes { get; set; }
}
