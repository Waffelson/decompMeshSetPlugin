using System;

namespace MeshSetPlugin.Resources;

[Flags]
public enum MeshSubsetCategoryFlags : ushort
{
	MeshSubsetCategoryFlags_Opaque = 1,
	MeshSubsetCategoryFlags_Transparent = 2,
	MeshSubsetCategoryFlags_TransparentDecal = 4,
	MeshSubsetCategoryFlags_ZOnly = 8,
	MeshSubsetCategoryFlags_Shadow = 0x10,
	MeshSubsetCategoryFlags_DynamicReflection = 0x20,
	MeshSubsetCategoryFlags_PlanarReflection = 0x40,
	MeshSubsetCategoryFlags_StaticReflection = 0x80,
	MeshSubsetCategoryFlags_ShadowOverride = 0x100,
	MeshSubsetCategoryFlags_DynamicReflectionOverride = 0x200,
	MeshSubsetCategoryFlags_PlanarReflectionOverride = 0x400,
	MeshSubsetCategoryFlags_StaticReflectionOverride = 0x800,
	MeshSubsetCategoryFlags_SunShadow = 0x1000,
	MeshSubsetCategoryFlags_SunShadowOverride = 0x2000,
	MeshSubsetCategoryFlags_LocalShadow = 0x4000,
	MeshSubsetCategoryFlags_LocalShadowOverride = 0x8000,
	MeshSubsetCategoryFlags_Normal = MeshSubsetCategoryFlags_Opaque | MeshSubsetCategoryFlags_Transparent | MeshSubsetCategoryFlags_TransparentDecal,
	MeshSubsetCategoryFlags_AllShadow = MeshSubsetCategoryFlags_Shadow | MeshSubsetCategoryFlags_SunShadow | MeshSubsetCategoryFlags_LocalShadow,
	MeshSubsetCategoryFlags_All = MeshSubsetCategoryFlags_Normal | MeshSubsetCategoryFlags_AllShadow | MeshSubsetCategoryFlags_ZOnly | MeshSubsetCategoryFlags_DynamicReflection | MeshSubsetCategoryFlags_PlanarReflection | MeshSubsetCategoryFlags_StaticReflection | MeshSubsetCategoryFlags_ShadowOverride | MeshSubsetCategoryFlags_DynamicReflectionOverride | MeshSubsetCategoryFlags_PlanarReflectionOverride | MeshSubsetCategoryFlags_StaticReflectionOverride | MeshSubsetCategoryFlags_SunShadowOverride | MeshSubsetCategoryFlags_LocalShadowOverride
}
