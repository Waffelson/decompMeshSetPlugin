using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Frosty.Core;
using FrostySdk;
using FrostySdk.Interfaces;
using FrostySdk.IO;
using FrostySdk.Managers;
using FrostySdk.Resources;
using MeshSetPlugin.Fbx;
using MeshSetPlugin.Resources;
using SharpDX;

namespace MeshSetPlugin;

public class FBXImporter
{
	private MeshSet meshSet;

	private List<ShaderBlockDepot> shaderBlockDepots;

	private ResAssetEntry resEntry;

	private ILogger logger;

	private FrostyMeshImportSettings settings;

	public float Scale { get; set; } = 1f;

	public int XAxis { get; set; } = 0;

	public int YAxis { get; set; } = 1;

	public int ZAxis { get; set; } = 2;

	public float FlipZ { get; set; } = 1f;

	public FBXImporter(ILogger inLogger)
	{
		logger = inLogger;
	}

	public void ImportFBX(string filename, MeshSet inMeshSet, EbxAsset asset, EbxAssetEntry entry, FrostyMeshImportSettings inSettings)
	{
		ulong num = ((dynamic)asset.RootObject).MeshSetResource;
		resEntry = App.AssetManager.GetResEntry(num);
		settings = inSettings;
		meshSet = inMeshSet;
		shaderBlockDepots = new List<ShaderBlockDepot>();
		if (ProfilesLibrary.DataVersion == 20171117)
		{
			string value = "/" + ((AssetEntry)entry).Filename.ToLower();
			foreach (ResAssetEntry item in App.AssetManager.EnumerateRes(3639990959u, false, ""))
			{
				if (((AssetEntry)item).Name.Contains(value))
				{
					shaderBlockDepots.Add(App.AssetManager.GetResAs<ShaderBlockDepot>(item, (ModifiedResource)null));
				}
			}
		}
		((AssetEntry)entry).LinkedAssets.Clear();
		((AssetEntry)resEntry).LinkedAssets.Clear();
		using (FbxManager fbxManager = new FbxManager())
		{
			FbxIOSettings iOSettings = new FbxIOSettings(fbxManager, "IOSRoot");
			fbxManager.SetIOSettings(iOSettings);
			FbxScene fbxScene = new FbxScene(fbxManager, "");
			LoadScene(fbxManager, fbxScene, filename);
			List<FbxNode>[] array = new List<FbxNode>[7];
			int num2 = 0;
			foreach (FbxNode child in fbxScene.RootNode.Children)
			{
				string text = child.Name.ToLower();
				if (!text.Contains("lod"))
				{
					continue;
				}
				if (text.Contains(":"))
				{
					text = text.Substring(text.LastIndexOf(':') + 4);
					if (int.TryParse(text, out var result))
					{
						if (array[result] == null)
						{
							array[result] = new List<FbxNode>();
							num2++;
						}
						array[result].Add(child);
					}
					continue;
				}
				text = text.Substring(text.Length - 1);
				if (int.TryParse(text, out var result2))
				{
					if (array[result2] == null)
					{
						array[result2] = new List<FbxNode>();
						num2++;
					}
					array[result2].AddRange(child.Children);
				}
			}
			if (num2 < meshSet.Lods.Count)
			{
				throw new FBXImportInvalidLodCountException();
			}
			meshSet.ClearPartData();
			List<BoundingBox> partBbox = new List<BoundingBox>();
			List<LinearTransform> transforms = new List<LinearTransform>();
			for (int i = 0; i < meshSet.Lods.Count; i++)
			{
				ProcessLod(array[i], i, ref partBbox, ref transforms);
			}
			if (meshSet.Type == MeshType.MeshType_Composite)
			{
				meshSet.SetParts(ToAxisAlignedBoundingBoxes(partBbox), transforms);
			}
		}
		meshSet.FullName = ((AssetEntry)resEntry).Name;
		App.AssetManager.ModifyRes(num, (Resource)(object)meshSet);
		((AssetEntry)entry).LinkAsset((AssetEntry)(object)resEntry);
	}

	private List<AxisAlignedBox> ToAxisAlignedBoundingBoxes(List<BoundingBox> inBoundingBoxes)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		List<AxisAlignedBox> list = new List<AxisAlignedBox>(inBoundingBoxes.Count);
		foreach (BoundingBox inBoundingBox in inBoundingBoxes)
		{
			Vec3 min = new Vec3
			{
				x = inBoundingBox.Minimum.X,
				y = inBoundingBox.Minimum.Y,
				z = inBoundingBox.Minimum.Z
			};
			Vec3 max = new Vec3
			{
				x = inBoundingBox.Maximum.X,
				y = inBoundingBox.Maximum.Y,
				z = inBoundingBox.Maximum.Z
			};
			list.Add(new AxisAlignedBox
			{
				min = min,
				max = max
			});
		}
		return list;
	}

	private float CubeMapFaceID(float inX, float inY, float inZ)
	{
		if (Math.Abs(inZ) >= Math.Abs(inX) && Math.Abs(inZ) >= Math.Abs(inY))
		{
			return (inZ < 0f) ? 5f : 4f;
		}
		if (Math.Abs(inY) >= Math.Abs(inX))
		{
			return (inY < 0f) ? 3f : 2f;
		}
		return (inX < 0f) ? 1f : 0f;
	}

	private int FindGreatestComponent(Quaternion quat)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)(CubeMapFaceID(quat.X, quat.Y, quat.Z) * 0.5f);
		return (Math.Abs(quat.W) > Math.Max(Math.Abs(quat.X), Math.Max(Math.Abs(quat.Y), Math.Abs(quat.Z)))) ? 3 : num;
	}

	private void LoadScene(FbxManager manager, FbxScene scene, string filename)
	{
		FbxManager.GetFileFormatVersion(out var _, out var _, out var _);
		using (FbxImporter fbxImporter = new FbxImporter(manager, ""))
		{
			if (!fbxImporter.Initialize(filename, -1, manager.GetIOSettings()))
			{
				string errorString = fbxImporter.Status.ErrorString;
				logger.Log(errorString, Array.Empty<object>());
				return;
			}
			fbxImporter.GetFileVersion(out var _, out var _, out var _);
			if (fbxImporter.IsFBX() && !fbxImporter.Import(scene))
			{
				logger.Log(fbxImporter.Status.ErrorString, Array.Empty<object>());
				return;
			}
		}
		FbxDocumentInfo sceneInfo = scene.SceneInfo;
	}

	private void ProcessLod(List<FbxNode> nodes, int lodIndex, ref List<BoundingBox> partBbox, ref List<LinearTransform> transforms)
	{
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Expected Obj, but got Unknown
		MeshSetLod meshSetLod = meshSet.Lods[lodIndex];
		List<FbxNode> list = new List<FbxNode>();
		foreach (FbxNode node in nodes)
		{
			FbxNodeAttribute nodeAttribute = node.GetNodeAttribute(FbxNodeAttribute.EType.eMesh);
			if (nodeAttribute != null)
			{
				list.Add(node);
			}
		}
		if (list.Count == 0)
		{
			throw new FBXImportNoMeshesFoundException(lodIndex);
		}
		List<MeshSetSection> list2 = new List<MeshSetSection>();
		List<MeshSetSection> list3 = new List<MeshSetSection>();
		List<MeshSetSection> list4 = new List<MeshSetSection>();
		foreach (MeshSetSection section in meshSetLod.Sections)
		{
			if (section.Name != "")
			{
				list2.Add(section);
			}
			else if (meshSetLod.IsSectionInCategory(section, MeshSubsetCategory.MeshSubsetCategory_ZOnly))
			{
				list3.Add(section);
			}
			else
			{
				list4.Add(section);
			}
		}
		List<FbxNode> list5 = new List<FbxNode>();
		List<FbxNode> list6 = new List<FbxNode>();
		List<FbxNode> list7 = new List<FbxNode>();
		list5.AddRange(new FbxNode[list2.Count]);
		foreach (FbxNode item in list)
		{
			string sectionName = item.Name;
			if (sectionName.Contains(':'))
			{
				sectionName = sectionName.Remove(sectionName.IndexOf(':'));
			}
			int num = list2.FindIndex((MeshSetSection a) => a.Name == sectionName);
			if (num != -1 && list5[num] == null)
			{
				list5[num] = item;
			}
			else
			{
				list6.Add(item);
			}
		}
		List<byte[]> list8 = new List<byte[]>();
		List<List<uint>> list9 = new List<List<uint>>();
		uint num2 = 0u;
		uint startIndex = 0u;
		meshSetLod.ClearBones();
		for (int num3 = 0; num3 < list5.Count; num3++)
		{
			FbxNode fbxNode = list5[num3];
			int sectionIndex = meshSetLod.Sections.IndexOf(list2[num3]);
			if (fbxNode == null)
			{
				if (list6.Count <= 0)
				{
					list2[num3].VertexCount = 0u;
					list2[num3].PrimitiveCount = 0u;
					list2[num3].VertexOffset = 0u;
					list2[num3].StartIndex = 0u;
					continue;
				}
				fbxNode = list6.First();
				list6.RemoveAt(0);
			}
			MemoryStream memoryStream = new MemoryStream();
			List<uint> list10 = new List<uint>();
			ProcessSection(new FbxNode[1] { fbxNode }, meshSetLod, sectionIndex, memoryStream, list10, num2, ref startIndex);
			list8.Add(memoryStream.ToArray());
			list9.Add(list10);
			num2 += (uint)(int)memoryStream.Length;
			memoryStream.Dispose();
			list7.Add(fbxNode);
		}
		for (int num4 = 0; num4 < list3.Count; num4++)
		{
			int sectionIndex2 = meshSetLod.Sections.IndexOf(list3[num4]);
			if (num4 == 0)
			{
				MemoryStream memoryStream2 = new MemoryStream();
				List<uint> list11 = new List<uint>();
				ProcessSection(list7.ToArray(), meshSetLod, sectionIndex2, memoryStream2, list11, num2, ref startIndex);
				list8.Add(memoryStream2.ToArray());
				list9.Add(list11);
				num2 += (uint)(int)memoryStream2.Length;
				memoryStream2.Dispose();
			}
			else
			{
				list3[num4].VertexCount = 0u;
				list3[num4].PrimitiveCount = 0u;
				list3[num4].VertexOffset = 0u;
				list3[num4].StartIndex = 0u;
			}
		}
		for (int num5 = 0; num5 < list4.Count; num5++)
		{
			int sectionIndex3 = meshSetLod.Sections.IndexOf(list4[num5]);
			if (num5 == 0)
			{
				MemoryStream memoryStream3 = new MemoryStream();
				List<uint> list12 = new List<uint>();
				ProcessSection(list7.ToArray(), meshSetLod, sectionIndex3, memoryStream3, list12, num2, ref startIndex);
				list8.Add(memoryStream3.ToArray());
				list9.Add(list12);
				num2 += (uint)(int)memoryStream3.Length;
				memoryStream3.Dispose();
			}
			else
			{
				list4[num5].VertexCount = 0u;
				list4[num5].PrimitiveCount = 0u;
				list4[num5].VertexOffset = 0u;
				list4[num5].StartIndex = 0u;
			}
		}
		if (meshSet.Type == MeshType.MeshType_Composite)
		{
			CalculateCompositePartDataForLod(list5, meshSetLod, ref partBbox, ref transforms);
		}
		if (ProfilesLibrary.DataVersion == 20171117)
		{
			foreach (ShaderBlockDepot shaderBlockDepot in shaderBlockDepots)
			{
				ShaderBlockEntry sectionEntry = shaderBlockDepot.GetSectionEntry(lodIndex);
				for (int num6 = 0; num6 < meshSetLod.Sections.Count; num6++)
				{
					MeshParamDbBlock meshParams = sectionEntry.GetMeshParams(num6);
					if (meshParams != null)
					{
						meshParams.SetParameterValue("!primitiveCount", meshSetLod.Sections[num6].PrimitiveCount);
						meshParams.SetParameterValue("!vertexStreamOffsets0", meshSetLod.Sections[num6].VertexOffset);
						meshParams.SetParameterValue("!startIndex", meshSetLod.Sections[num6].StartIndex);
						meshParams.IsModified = true;
					}
				}
				App.AssetManager.ModifyRes(((Resource)shaderBlockDepot).ResourceId, (Resource)(object)shaderBlockDepot);
				((AssetEntry)resEntry).LinkAsset((AssetEntry)(object)App.AssetManager.GetResEntry(((Resource)shaderBlockDepot).ResourceId));
			}
		}
		bool flag = false;
		foreach (MeshSetSection section2 in meshSetLod.Sections)
		{
			if (section2.VertexCount > 65535)
			{
				flag = true;
				break;
			}
		}
		NativeWriter val = new NativeWriter((Stream)new MemoryStream(), false, false);
		try
		{
			foreach (byte[] item2 in list8)
			{
				((BinaryWriter)(object)val).Write(item2);
			}
			val.WritePadding((byte)16);
			meshSetLod.VertexBufferSize = (uint)val.Position;
			foreach (List<uint> item3 in list9)
			{
				foreach (uint item4 in item3)
				{
					if (flag)
					{
						((BinaryWriter)(object)val).Write(item4);
					}
					else
					{
						((BinaryWriter)(object)val).Write((ushort)item4);
					}
				}
			}
			val.WritePadding((byte)16);
			meshSetLod.IndexBufferSize = (uint)(val.Position - meshSetLod.VertexBufferSize);
			meshSetLod.SetIndexBufferFormatSize(flag ? 4 : 2);
			if (meshSetLod.ChunkId != Guid.Empty)
			{
				App.AssetManager.ModifyChunk(meshSetLod.ChunkId, val.ToByteArray(), (Texture)null);
				ChunkAssetEntry chunkEntry = App.AssetManager.GetChunkEntry(meshSetLod.ChunkId);
				((AssetEntry)resEntry).LinkAsset((AssetEntry)(object)chunkEntry);
			}
			else
			{
				meshSetLod.SetInlineData(val.ToByteArray());
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private LinearTransform FbxTransformToLinearTransform(FbxNode inFbxNode)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		LinearTransform result = default;
		float num = (float)Math.PI / 180f;
		Vector3 val = new Vector3(inFbxNode.LclRotation.X * num, inFbxNode.LclRotation.Y * num, inFbxNode.LclRotation.Z * num);
		Matrix identity = Matrix.Identity;
		identity *= Matrix.RotationX(val.X);
		identity *= Matrix.RotationY(val.Y);
		identity *= Matrix.RotationZ(val.Z);
		Vector3 lclScaling = inFbxNode.LclScaling;
		Matrix val2 = new Matrix
		{
			M11 = identity.M11 * lclScaling.X,
			M12 = identity.M12 * lclScaling.Y,
			M13 = identity.M13 * lclScaling.Z,
			M21 = identity.M21 * lclScaling.X,
			M22 = identity.M22 * lclScaling.Y,
			M23 = identity.M23 * lclScaling.Z,
			M31 = identity.M31 * lclScaling.X,
			M32 = identity.M32 * lclScaling.Y,
			M33 = identity.M33 * lclScaling.Z,
			M41 = inFbxNode.LclTranslation.X,
			M42 = inFbxNode.LclTranslation.Y,
			M43 = inFbxNode.LclTranslation.Z,
			M14 = 0f,
			M24 = 0f,
			M34 = 0f,
			M44 = 1f
		};
		result.trans.x = inFbxNode.LclTranslation.X;
		result.trans.y = inFbxNode.LclTranslation.Y;
		result.trans.z = inFbxNode.LclTranslation.Z;
		result.right.x = val2.M11;
		result.right.y = val2.M12;
		result.right.z = val2.M13;
		result.up.x = val2.M21;
		result.up.y = val2.M22;
		result.up.z = val2.M23;
		result.forward.x = val2.M31;
		result.forward.y = val2.M32;
		result.forward.z = val2.M33;
		return result;
	}

	private unsafe List<Vector3> GetVerticesFromCluster(FbxMesh fmesh, FbxCluster cluster, Matrix sectionMatrix)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		IntPtr controlPoints = fmesh.GetControlPoints();
		int[] controlPointIndices = cluster.GetControlPointIndices();
		int num = controlPointIndices.Count();
		List<int> list = new List<int>();
		List<Vector3> list2 = new List<Vector3>();
		for (int i = 0; i < fmesh.PolygonCount; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				int polygonIndex = fmesh.GetPolygonIndex(i, j);
				if (num > polygonIndex && controlPointIndices[polygonIndex] >= 0)
				{
					list.Add(polygonIndex);
				}
			}
		}
		foreach (int item in list)
		{
			double* ptr = (double*)(void*)(controlPoints + item * 32);
			Vector3 val = new Vector3((float)ptr[XAxis] * Scale, (float)ptr[YAxis] * Scale, (float)(ptr[ZAxis] * (double)FlipZ) * Scale);
			Vector4 val2 = Vector3.Transform(val, sectionMatrix);
			val.X = val2.X;
			val.Y = val2.Y;
			val.Z = val2.Z;
			list2.Add(val);
		}
		return list2;
	}

	private void CalculateCompositePartDataForLod(List<FbxNode> nodes, MeshSetLod meshLod, ref List<BoundingBox> bbox, ref List<LinearTransform> transforms)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		List<LinearTransform> list = new List<LinearTransform>();
		List<AxisAlignedBox> list2 = new List<AxisAlignedBox>();
		List<List<int>> list3 = new List<List<int>>();
		Dictionary<ushort, List<Vector3>> dictionary = new Dictionary<ushort, List<Vector3>>();
		foreach (FbxNode node in nodes)
		{
			FbxNodeAttribute nodeAttribute = node.GetNodeAttribute(FbxNodeAttribute.EType.eMesh);
			FbxMesh fbxMesh = new FbxMesh(nodeAttribute);
			FbxSkin fbxSkin = ((fbxMesh.GetDeformerCount(FbxDeformer.EDeformerType.eSkin) != 0) ? new FbxSkin(fbxMesh.GetDeformer(0, FbxDeformer.EDeformerType.eSkin)) : null);
			if (fbxSkin == null)
			{
				return;
			}
			List<int> list4 = new List<int>();
			foreach (FbxCluster cluster in fbxSkin.Clusters)
			{
				if (cluster.ControlPointIndicesCount == 0)
				{
					continue;
				}
				FbxNode link = cluster.GetLink();
				ushort num = ushort.Parse(link.Name.Substring(link.Name.LastIndexOf('_') + 1));
				list4.Add(num);
				Matrix sectionMatrix = new FbxMatrix(node.EvaluateGlobalTransform()).ToSharpDX();
				if (!dictionary.ContainsKey(num))
				{
					while (list.Count <= num)
					{
						list.Add(LinearTransform.Identity);
					}
					list[num] = FbxTransformToLinearTransform(link);
					while (transforms.Count <= num)
					{
						transforms.Add(LinearTransform.Identity);
					}
					transforms[num] = list[num];
					dictionary.Add(num, GetVerticesFromCluster(fbxMesh, cluster, sectionMatrix));
				}
				else
				{
					dictionary[num].AddRange(GetVerticesFromCluster(fbxMesh, cluster, sectionMatrix));
				}
			}
			list3.Add(list4);
		}
		foreach (KeyValuePair<ushort, List<Vector3>> item in dictionary)
		{
			(AxisAlignedBox, BoundingBox) tuple = AABBFromPoints(item.Value);
			while (list2.Count <= item.Key)
			{
				list2.Add(default);
			}
			list2[item.Key] = tuple.Item1;
			if (bbox.Count > item.Key)
			{
				bbox[item.Key] = BoundingBox.Merge(bbox[item.Key], tuple.Item2);
				continue;
			}
			for (int i = bbox.Count; i < item.Key; i++)
			{
				bbox.Add(default);
			}
			bbox.Add(tuple.Item2);
		}
		meshLod.ClearPartData();
		meshLod.SetParts(list, list2, list3);
	}

	private unsafe void ProcessSection(FbxNode[] sectionNodes, MeshSetLod meshLod, int sectionIndex, MemoryStream verticesBuffer, List<uint> indicesBuffer, uint vertexOffset, ref uint startIndex)
	{
		//IL_0def: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fad: Expected Obj, but got Unknown
		//IL_1244: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fde: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2018: Unknown result type (might be due to invalid IL or missing references)
		//IL_201e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2020: Unknown result type (might be due to invalid IL or missing references)
		//IL_2025: Unknown result type (might be due to invalid IL or missing references)
		//IL_2027: Unknown result type (might be due to invalid IL or missing references)
		//IL_202e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2035: Unknown result type (might be due to invalid IL or missing references)
		//IL_203c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2041: Unknown result type (might be due to invalid IL or missing references)
		//IL_2043: Unknown result type (might be due to invalid IL or missing references)
		//IL_2048: Unknown result type (might be due to invalid IL or missing references)
		//IL_2053: Unknown result type (might be due to invalid IL or missing references)
		//IL_2059: Unknown result type (might be due to invalid IL or missing references)
		//IL_205b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2060: Unknown result type (might be due to invalid IL or missing references)
		//IL_2062: Unknown result type (might be due to invalid IL or missing references)
		//IL_2067: Unknown result type (might be due to invalid IL or missing references)
		//IL_2072: Unknown result type (might be due to invalid IL or missing references)
		//IL_2078: Unknown result type (might be due to invalid IL or missing references)
		//IL_207a: Unknown result type (might be due to invalid IL or missing references)
		//IL_207f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2081: Unknown result type (might be due to invalid IL or missing references)
		//IL_2086: Unknown result type (might be due to invalid IL or missing references)
		//IL_2091: Unknown result type (might be due to invalid IL or missing references)
		//IL_2097: Unknown result type (might be due to invalid IL or missing references)
		//IL_2099: Unknown result type (might be due to invalid IL or missing references)
		//IL_209e: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_136a: Unknown result type (might be due to invalid IL or missing references)
		//IL_164e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1662: Unknown result type (might be due to invalid IL or missing references)
		//IL_1676: Unknown result type (might be due to invalid IL or missing references)
		//IL_168a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2120: Unknown result type (might be due to invalid IL or missing references)
		//IL_2125: Unknown result type (might be due to invalid IL or missing references)
		//IL_2128: Unknown result type (might be due to invalid IL or missing references)
		//IL_212a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2130: Invalid comparison between Unknown and I4
		//IL_2da7: Unknown result type (might be due to invalid IL or missing references)
		//IL_213d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1746: Unknown result type (might be due to invalid IL or missing references)
		//IL_174b: Unknown result type (might be due to invalid IL or missing references)
		//IL_174e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1750: Unknown result type (might be due to invalid IL or missing references)
		//IL_1755: Unknown result type (might be due to invalid IL or missing references)
		//IL_1757: Unknown result type (might be due to invalid IL or missing references)
		//IL_1759: Unknown result type (might be due to invalid IL or missing references)
		//IL_175b: Unknown result type (might be due to invalid IL or missing references)
		//IL_175f: Invalid comparison between Unknown and I4
		//IL_214a: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d6: Invalid comparison between Unknown and I4
		//IL_1761: Unknown result type (might be due to invalid IL or missing references)
		//IL_1765: Invalid comparison between Unknown and I4
		//IL_1717: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f8: Invalid comparison between Unknown and I4
		//IL_17d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_17dc: Invalid comparison between Unknown and I4
		//IL_17b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_17bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_17bd: Invalid comparison between Unknown and I4
		//IL_1767: Unknown result type (might be due to invalid IL or missing references)
		//IL_1796: Expected I4, but got Unknown
		//IL_2160: Unknown result type (might be due to invalid IL or missing references)
		//IL_2162: Unknown result type (might be due to invalid IL or missing references)
		//IL_2167: Unknown result type (might be due to invalid IL or missing references)
		//IL_2169: Unknown result type (might be due to invalid IL or missing references)
		//IL_216b: Unknown result type (might be due to invalid IL or missing references)
		//IL_216d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2171: Invalid comparison between Unknown and I4
		//IL_21d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_21d5: Invalid comparison between Unknown and I4
		//IL_2173: Unknown result type (might be due to invalid IL or missing references)
		//IL_2177: Invalid comparison between Unknown and I4
		//IL_17ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1806: Invalid comparison between Unknown and I4
		//IL_17e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e7: Invalid comparison between Unknown and I4
		//IL_17c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c8: Invalid comparison between Unknown and I4
		//IL_1798: Unknown result type (might be due to invalid IL or missing references)
		//IL_179c: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b2: Expected I4, but got Unknown
		//IL_1ca5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cab: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cad: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f4: Invalid comparison between Unknown and I4
		//IL_21d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_21db: Invalid comparison between Unknown and I4
		//IL_21b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_21bc: Invalid comparison between Unknown and I4
		//IL_2179: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a8: Expected I4, but got Unknown
		//IL_1b77: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b79: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b80: Invalid comparison between Unknown and I4
		//IL_1ce8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d04: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d06: Unknown result type (might be due to invalid IL or missing references)
		//IL_26f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_26f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_26fd: Invalid comparison between Unknown and I4
		//IL_221b: Unknown result type (might be due to invalid IL or missing references)
		//IL_221d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2223: Invalid comparison between Unknown and I4
		//IL_2483: Unknown result type (might be due to invalid IL or missing references)
		//IL_2485: Unknown result type (might be due to invalid IL or missing references)
		//IL_248c: Invalid comparison between Unknown and I4
		//IL_253c: Unknown result type (might be due to invalid IL or missing references)
		//IL_253e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2545: Invalid comparison between Unknown and I4
		//IL_264c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2660: Unknown result type (might be due to invalid IL or missing references)
		//IL_2674: Unknown result type (might be due to invalid IL or missing references)
		//IL_26a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_26b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_26c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_25f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_260b: Unknown result type (might be due to invalid IL or missing references)
		//IL_261f: Unknown result type (might be due to invalid IL or missing references)
		//IL_230a: Unknown result type (might be due to invalid IL or missing references)
		//IL_230c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2312: Invalid comparison between Unknown and I4
		//IL_1b82: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b8b: Invalid comparison between Unknown and I4
		//IL_1d2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d31: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d33: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d41: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d47: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d49: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2202: Invalid comparison between Unknown and I4
		//IL_2709: Unknown result type (might be due to invalid IL or missing references)
		//IL_270b: Unknown result type (might be due to invalid IL or missing references)
		//IL_270d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2712: Unknown result type (might be due to invalid IL or missing references)
		//IL_2716: Unknown result type (might be due to invalid IL or missing references)
		//IL_271e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2725: Unknown result type (might be due to invalid IL or missing references)
		//IL_2734: Unknown result type (might be due to invalid IL or missing references)
		//IL_273b: Unknown result type (might be due to invalid IL or missing references)
		//IL_274a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2751: Unknown result type (might be due to invalid IL or missing references)
		//IL_2765: Unknown result type (might be due to invalid IL or missing references)
		//IL_276d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2775: Unknown result type (might be due to invalid IL or missing references)
		//IL_2782: Unknown result type (might be due to invalid IL or missing references)
		//IL_2784: Unknown result type (might be due to invalid IL or missing references)
		//IL_278f: Unknown result type (might be due to invalid IL or missing references)
		//IL_21e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_21e6: Invalid comparison between Unknown and I4
		//IL_29e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_29e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_29eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_29f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_29f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a03: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a12: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a21: Unknown result type (might be due to invalid IL or missing references)
		//IL_21c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_21c7: Invalid comparison between Unknown and I4
		//IL_2225: Unknown result type (might be due to invalid IL or missing references)
		//IL_2227: Unknown result type (might be due to invalid IL or missing references)
		//IL_222d: Invalid comparison between Unknown and I4
		//IL_2351: Unknown result type (might be due to invalid IL or missing references)
		//IL_2353: Unknown result type (might be due to invalid IL or missing references)
		//IL_2359: Invalid comparison between Unknown and I4
		//IL_231d: Unknown result type (might be due to invalid IL or missing references)
		//IL_231f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2321: Unknown result type (might be due to invalid IL or missing references)
		//IL_2323: Unknown result type (might be due to invalid IL or missing references)
		//IL_21aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ae: Invalid comparison between Unknown and I4
		//IL_19b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b58: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d74: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d76: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_27a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_27b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_27c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_235b: Unknown result type (might be due to invalid IL or missing references)
		//IL_235d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2363: Invalid comparison between Unknown and I4
		//IL_1c38: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a65: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a72: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2aa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2209: Unknown result type (might be due to invalid IL or missing references)
		//IL_2210: Invalid comparison between Unknown and I4
		//IL_27d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_27da: Unknown result type (might be due to invalid IL or missing references)
		//IL_27e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_27e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ca4: Invalid comparison between Unknown and I4
		//IL_2286: Unknown result type (might be due to invalid IL or missing references)
		//IL_2288: Unknown result type (might be due to invalid IL or missing references)
		//IL_228e: Invalid comparison between Unknown and I4
		//IL_223b: Unknown result type (might be due to invalid IL or missing references)
		//IL_224a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2259: Unknown result type (might be due to invalid IL or missing references)
		//IL_2266: Unknown result type (might be due to invalid IL or missing references)
		//IL_2268: Unknown result type (might be due to invalid IL or missing references)
		//IL_226e: Invalid comparison between Unknown and I4
		//IL_2969: Unknown result type (might be due to invalid IL or missing references)
		//IL_296f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2971: Unknown result type (might be due to invalid IL or missing references)
		//IL_2976: Unknown result type (might be due to invalid IL or missing references)
		//IL_297a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2989: Unknown result type (might be due to invalid IL or missing references)
		//IL_2998: Unknown result type (might be due to invalid IL or missing references)
		//IL_29a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_192c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2822: Unknown result type (might be due to invalid IL or missing references)
		//IL_2829: Unknown result type (might be due to invalid IL or missing references)
		//IL_2830: Unknown result type (might be due to invalid IL or missing references)
		//IL_2837: Unknown result type (might be due to invalid IL or missing references)
		//IL_283c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2849: Unknown result type (might be due to invalid IL or missing references)
		//IL_285d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2867: Unknown result type (might be due to invalid IL or missing references)
		//IL_286c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2870: Unknown result type (might be due to invalid IL or missing references)
		//IL_2877: Unknown result type (might be due to invalid IL or missing references)
		//IL_287e: Unknown result type (might be due to invalid IL or missing references)
		//IL_288e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2898: Unknown result type (might be due to invalid IL or missing references)
		//IL_28ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_28c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_28d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_28ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_28f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_28f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_28f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2801: Unknown result type (might be due to invalid IL or missing references)
		//IL_2808: Unknown result type (might be due to invalid IL or missing references)
		//IL_280f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2816: Unknown result type (might be due to invalid IL or missing references)
		//IL_281d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ca8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2caf: Invalid comparison between Unknown and I4
		//IL_2290: Unknown result type (might be due to invalid IL or missing references)
		//IL_2292: Unknown result type (might be due to invalid IL or missing references)
		//IL_2298: Invalid comparison between Unknown and I4
		//IL_2452: Unknown result type (might be due to invalid IL or missing references)
		//IL_2454: Unknown result type (might be due to invalid IL or missing references)
		//IL_2456: Unknown result type (might be due to invalid IL or missing references)
		//IL_2458: Unknown result type (might be due to invalid IL or missing references)
		//IL_2372: Unknown result type (might be due to invalid IL or missing references)
		//IL_2374: Unknown result type (might be due to invalid IL or missing references)
		//IL_237a: Invalid comparison between Unknown and I4
		//IL_2b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b11: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2404: Unknown result type (might be due to invalid IL or missing references)
		//IL_2413: Unknown result type (might be due to invalid IL or missing references)
		//IL_2422: Unknown result type (might be due to invalid IL or missing references)
		//IL_2424: Unknown result type (might be due to invalid IL or missing references)
		//IL_2426: Unknown result type (might be due to invalid IL or missing references)
		//IL_2428: Unknown result type (might be due to invalid IL or missing references)
		//IL_2385: Unknown result type (might be due to invalid IL or missing references)
		//IL_2399: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_23c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_23c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_23c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_23c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ddd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ddf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dea: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d76: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d78: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cce: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_22a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_22ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_22ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e8: Invalid comparison between Unknown and I4
		//IL_1c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d13: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d19: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d20: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d28: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d45: Unknown result type (might be due to invalid IL or missing references)
		MeshSetSection meshSetSection = meshLod.Sections[sectionIndex];
		uint num = 0u;
		meshSetSection.VertexOffset = vertexOffset;
		meshSetSection.StartIndex = startIndex;
		meshSetSection.VertexCount = 0u;
		meshSetSection.PrimitiveCount = 0u;
		List<ushort> list = new List<ushort>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		dynamic val = null;
		if (settings != null && settings.SkeletonAsset != "")
		{
			val = App.AssetManager.GetEbx(App.AssetManager.GetEbxEntry(settings.SkeletonAsset), false).RootObject;
		}
		foreach (FbxNode fbxNode in sectionNodes)
		{
			if (fbxNode == null)
			{
				continue;
			}
			FbxNodeAttribute nodeAttribute = fbxNode.GetNodeAttribute(FbxNodeAttribute.EType.eMesh);
			FbxMesh fbxMesh = new FbxMesh(nodeAttribute);
			FbxSkin fbxSkin = ((fbxMesh.GetDeformerCount(FbxDeformer.EDeformerType.eSkin) != 0) ? new FbxSkin(fbxMesh.GetDeformer(0, FbxDeformer.EDeformerType.eSkin)) : null);
			if (!(fbxSkin != null))
			{
				continue;
			}
			foreach (FbxCluster cluster in fbxSkin.Clusters)
			{
				FbxNode link = cluster.GetLink();
				if (link.Name.StartsWith("PROC") && !list3.Contains(link.Name))
				{
					list3.Add(link.Name);
				}
			}
			if (meshSet.Type != MeshType.MeshType_Composite && (ProfilesLibrary.DataVersion == 20180807 || ProfilesLibrary.DataVersion == 20160927 || ProfilesLibrary.DataVersion == 20170929 || ProfilesLibrary.DataVersion == 20190729))
			{
				for (int j = 0; j < val.BoneNames.Count; j++)
				{
					if (!list.Contains((ushort)j))
					{
						list.Add((ushort)j);
						list2.Add(val.BoneNames[j]);
					}
				}
				continue;
			}
			if (meshSet.Type != MeshType.MeshType_Composite && (ProfilesLibrary.DataVersion == 20160607 || ProfilesLibrary.DataVersion == 20180628 || ProfilesLibrary.DataVersion == 20171117 || ProfilesLibrary.DataVersion == 20180914 || ProfilesLibrary.DataVersion == 20190911 || ProfilesLibrary.DataVersion == 20201001))
			{
				for (int k = 0; k < val.BoneNames.Count; k++)
				{
					if (!list.Contains((ushort)k))
					{
						list.Add((ushort)k);
						list2.Add(val.BoneNames[k]);
					}
				}
				foreach (string item in list3)
				{
					ushort num2 = ushort.Parse(item.Replace("PROC_Bone", ""));
					for (int l = 0; l <= num2; l++)
					{
						if (!list.Contains((ushort)(val.BoneNames.Count + l)))
						{
							list.Add((ushort)(val.BoneNames.Count + l));
							list2.Add("PROC_Bone" + l);
						}
					}
				}
				continue;
			}
			foreach (FbxCluster cluster2 in fbxSkin.Clusters)
			{
				if (cluster2.ControlPointIndicesCount == 0)
				{
					continue;
				}
				FbxNode link2 = cluster2.GetLink();
				ushort num3 = ((meshSet.Type != MeshType.MeshType_Composite) ? ((ushort)val.BoneNames.IndexOf(link2.Name)) : ushort.Parse(link2.Name.Substring(link2.Name.LastIndexOf('_') + 1)));
				if (!list.Contains(num3))
				{
					list.Add(num3);
					if (meshSet.Type == MeshType.MeshType_Composite)
					{
						list2.Add(link2.Name);
					}
					else
					{
						list2.Add(val.BoneNames[num3]);
					}
				}
			}
		}
		ushort[] array = list.ToArray();
		string[] array2 = list2.ToArray();
		Array.Sort(array, array2);
		meshSetSection.SetBones(array);
		meshLod.AddBones(array, array2);
		list.Clear();
		list.AddRange(array);
		foreach (FbxNode fbxNode2 in sectionNodes)
		{
			if (fbxNode2 == null)
			{
				continue;
			}
			FbxNodeAttribute nodeAttribute2 = fbxNode2.GetNodeAttribute(FbxNodeAttribute.EType.eMesh);
			FbxMesh fbxMesh2 = new FbxMesh(nodeAttribute2);
			FbxSkin fbxSkin2 = ((fbxMesh2.GetDeformerCount(FbxDeformer.EDeformerType.eSkin) != 0) ? new FbxSkin(fbxMesh2.GetDeformer(0, FbxDeformer.EDeformerType.eSkin)) : null);
			if (fbxMesh2.GetElementUV(0, FbxLayerElement.EType.eUnknown) == null)
			{
				throw new FBXImportMissingUvsException();
			}
			if (fbxMesh2.GetElementTangent(0) == null || fbxMesh2.GetElementBinormal(0) == null)
			{
				throw new FBXImportMissingTangentsException();
			}
			Matrix val2 = new FbxMatrix(fbxNode2.EvaluateGlobalTransform()).ToSharpDX();
			List<List<ushort>> list4 = new List<List<ushort>>();
			List<List<byte>> boneWeights = new List<List<byte>>();
			int num4 = 0;
			if (fbxSkin2 != null)
			{
				foreach (FbxCluster cluster3 in fbxSkin2.Clusters)
				{
					if (cluster3.ControlPointIndicesCount == 0)
					{
						continue;
					}
					int[] controlPointIndices = cluster3.GetControlPointIndices();
					double[] controlPointWeights = cluster3.GetControlPointWeights();
					FbxNode link3 = cluster3.GetLink();
					ushort num5 = ushort.MaxValue;
					if (list3.Contains(link3.Name))
					{
						num5 = (ushort)(0x8000 | ushort.Parse(link3.Name.Replace("PROC_Bone", "")));
					}
					else if (meshSet.Type == MeshType.MeshType_Composite)
					{
						num5 = ushort.Parse(link3.Name.Substring(link3.Name.LastIndexOf('_') + 1));
					}
					else
					{
						num5 = (ushort)val.BoneNames.IndexOf(link3.Name);
						num5 = (ushort)list.IndexOf(num5);
					}
					for (int n = 0; n < controlPointIndices.Length; n++)
					{
						int num6 = controlPointIndices[n];
						while (list4.Count <= num6)
						{
							list4.Add(new List<ushort>());
							boneWeights.Add(new List<byte>());
						}
						if ((byte)Math.Round(controlPointWeights[n] * 255.0) > 0)
						{
							list4[num6].Add(num5);
							boneWeights[num6].Add((byte)Math.Round(controlPointWeights[n] * 255.0));
						}
					}
				}
				num4 = meshSetSection.BonesPerVertex;
			}
			List<DbObject> list5 = new List<DbObject>();
			list5.AddRange(new DbObject[fbxMesh2.ControlPointsCount]);
			List<int>[] array3 = new List<int>[fbxMesh2.ControlPointsCount];
			List<int> list6 = new List<int>();
			IntPtr controlPoints = fbxMesh2.GetControlPoints();
			int num7 = 0;
			for (int num8 = 0; num8 < fbxMesh2.PolygonCount; num8++)
			{
				for (int num9 = 0; num9 < 3; num9++)
				{
					int vertexIndex = fbxMesh2.GetPolygonIndex(num8, num9);
					DbObject val3 = DbObject.CreateObject();
					ushort[] array4 = null;
					byte[] array5 = null;
					double* ptr = (double*)(void*)(controlPoints + vertexIndex * 32);
					Vector4 val4 = new Vector4((float)ptr[XAxis] * Scale, (float)ptr[YAxis] * Scale, (float)(ptr[ZAxis] * (double)FlipZ) * Scale, 1f);
					FbxLayerElementNormal elementNormal = fbxMesh2.GetElementNormal(0);
					int num10 = ((elementNormal.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (num8 * 3 + num9));
					int outValue = num10;
					if (elementNormal.ReferenceMode != EReferenceMode.eDirect)
					{
						elementNormal.IndexArray.GetAt(num10, out outValue);
					}
					elementNormal.DirectArray.GetAt(outValue, out Vector4 outValue2);
					Vector3 val5 = new Vector3(outValue2[XAxis], outValue2[YAxis], outValue2[ZAxis] * FlipZ);
					FbxLayerElementTangent elementTangent = fbxMesh2.GetElementTangent(0);
					int num11 = ((elementTangent.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (num8 * 3 + num9));
					int outValue3 = num11;
					if (elementTangent.ReferenceMode != EReferenceMode.eDirect)
					{
						elementTangent.IndexArray.GetAt(num11, out outValue3);
					}
					elementTangent.DirectArray.GetAt(outValue3, out Vector4 outValue4);
					Vector3 val6 = new Vector3(outValue4[XAxis], outValue4[YAxis], outValue4[ZAxis] * FlipZ);
					FbxLayerElementBinormal elementBinormal = fbxMesh2.GetElementBinormal(0);
					int num12 = ((elementBinormal.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (num8 * 3 + num9));
					int outValue5 = num12;
					if (elementBinormal.ReferenceMode != EReferenceMode.eDirect)
					{
						elementBinormal.IndexArray.GetAt(num12, out outValue5);
					}
					elementBinormal.DirectArray.GetAt(outValue5, out Vector4 outValue6);
					Vector3 val7 = new Vector3(outValue6[XAxis], outValue6[YAxis], outValue6[ZAxis] * FlipZ);
					if (fbxSkin2 != null)
					{
						List<ushort> list7 = new List<ushort>();
						List<byte> list8 = new List<byte>();
						var source = list4[vertexIndex].Select((ushort boneIndex, int z) => new
						{
							boneIndex = boneIndex,
							boneWeight = boneWeights[vertexIndex][z]
						});
						source = source.OrderByDescending(a => a.boneWeight);
						list7.AddRange(source.Select(a => a.boneIndex));
						list8.AddRange(source.Select(a => a.boneWeight));
						num7 = ((list7.Count > num7) ? list7.Count : num7);
						while (list7.Count > num4)
						{
							list7.RemoveRange(num4, list7.Count - num4);
							list8.RemoveRange(num4, list8.Count - num4);
						}
						int num13 = 0;
						for (int num14 = 0; num14 < list8.Count; num14++)
						{
							num13 += list8[num14];
						}
						if (num13 != 255)
						{
							for (int num15 = 0; num15 < list8.Count; num15++)
							{
								list8[num15] = (byte)Math.Round((double)(int)list8[num15] / (double)num13 * 255.0);
								if (list8[num15] <= 0)
								{
									list7[num15] = 0;
								}
							}
							num13 = 0;
							int num16 = 0;
							int index = -1;
							for (int num17 = 0; num17 < list8.Count; num17++)
							{
								num13 += list8[num17];
								if (list8[num17] > num16)
								{
									num16 = list8[num17];
									index = num17;
								}
							}
							if (num13 != 255)
							{
								list8[index] = (byte)(num16 + (255 - num13));
							}
						}
						array4 = list7.ToArray();
						array5 = list8.ToArray();
						Array.Sort(array4, array5);
						list7.Clear();
						list8.Clear();
						int num18 = array4.Length;
						for (int num19 = 0; num19 < 8 - num18; num19++)
						{
							list7.Add(array4[0]);
						}
						list7.AddRange(array4);
						list8.AddRange(new byte[8 - num18]);
						list8.AddRange(array5);
						array4 = list7.ToArray();
						array5 = list8.ToArray();
					}
					val3.SetValue("Pos", (object)val4);
					val3.SetValue("Binormal", (object)val7);
					val3.SetValue("Normal", (object)val5);
					val3.SetValue("Tangent", (object)val6);
					FbxLayerElementUV elementUV = fbxMesh2.GetElementUV(0, FbxLayerElement.EType.eUnknown);
					if (elementUV != null)
					{
						int num20 = ((elementUV.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (num8 * 3 + num9));
						int outValue7 = num20;
						if (elementUV.ReferenceMode != EReferenceMode.eDirect)
						{
							elementUV.IndexArray.GetAt(num20, out outValue7);
						}
						elementUV.DirectArray.GetAt(outValue7, out Vector2 outValue8);
						val3.SetValue("TexCoord" + 0, (object)outValue8);
					}
					Element[] elements = meshSetSection.GeometryDeclDesc[0].Elements;
					foreach (Element val8 in elements)
					{
						VertexElementUsage usage = val8.Usage;
						VertexElementUsage val9 = usage;
						if ((int)val9 <= 52)
						{
							if ((int)val9 <= 33)
							{
								switch ((int)val9)
								{
								case 2:
									val3.SetValue("BoneIndices", (object)array4);
									continue;
								case 4:
									val3.SetValue("BoneWeights", (object)array5);
									continue;
								case 0:
								case 1:
								case 3:
								case 5:
								case 6:
								case 7:
								case 8:
								case 9:
									continue;
								}
								switch (val9 - 30)
								{
								case 0:
								{
									FbxLayerElementVertexColor elementVertexColor2 = fbxMesh2.GetElementVertexColor(0);
									if (elementVertexColor2 != null)
									{
										int num23 = ((elementVertexColor2.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (num8 * 3 + num9));
										int outValue11 = num23;
										if (elementVertexColor2.ReferenceMode != EReferenceMode.eDirect)
										{
											elementVertexColor2.IndexArray.GetAt(num23, out outValue11);
										}
										elementVertexColor2.DirectArray.GetAt(outValue11, out ColorBGRA outValue12);
										val3.SetValue("Color0", (object)outValue12);
									}
									continue;
								}
								case 1:
								{
									FbxLayerElementVertexColor elementVertexColor = fbxMesh2.GetElementVertexColor(1);
									if (elementVertexColor != null)
									{
										int num22 = ((elementVertexColor.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (num8 * 3 + num9));
										int outValue9 = num22;
										if (elementVertexColor.ReferenceMode != EReferenceMode.eDirect)
										{
											elementVertexColor.IndexArray.GetAt(num22, out outValue9);
										}
										elementVertexColor.DirectArray.GetAt(outValue9, out ColorBGRA outValue10);
										val3.SetValue("Color1", (object)outValue10);
									}
									continue;
								}
								case 3:
									continue;
								}
							}
							else if (val9 - 41 <= 1 || (int)val9 == 52)
							{
								continue;
							}
						}
						else if ((int)val9 <= 101)
						{
							if ((int)val9 == 100)
							{
								FbxLayerElementVertexColor elementVertexColor3 = fbxMesh2.GetElementVertexColor("RegionIds");
								if (elementVertexColor3 != null)
								{
									int num24 = ((elementVertexColor3.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (num8 * 3 + num9));
									int outValue13 = num24;
									if (elementVertexColor3.ReferenceMode != EReferenceMode.eDirect)
									{
										elementVertexColor3.IndexArray.GetAt(num24, out outValue13);
									}
									elementVertexColor3.DirectArray.GetAt(outValue13, out ColorBGRA outValue14);
									val3.SetValue("Delta", (object)(int)outValue14.R);
								}
								continue;
							}
							if ((int)val9 == 101)
							{
								FbxLayerElementVertexColor elementVertexColor4 = fbxMesh2.GetElementVertexColor("BlendWeights");
								if (elementVertexColor4 != null)
								{
									int num25 = ((elementVertexColor4.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (num8 * 3 + num9));
									int outValue15 = num25;
									if (elementVertexColor4.ReferenceMode != EReferenceMode.eDirect)
									{
										elementVertexColor4.IndexArray.GetAt(num25, out outValue15);
									}
									elementVertexColor4.DirectArray.GetAt(outValue15, out ColorBGRA outValue16);
									val3.SetValue("Delta", (object)((float)(int)outValue16.R / 255f));
								}
								continue;
							}
						}
						else
						{
							if ((int)val9 == 188)
							{
								FbxLayerElementUV elementUV2 = fbxMesh2.GetElementUV("MaskUv");
								if (elementUV2 != null)
								{
									int num26 = ((elementUV2.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (num8 * 3 + num9));
									int outValue17 = num26;
									if (elementUV2.ReferenceMode != EReferenceMode.eDirect)
									{
										elementUV2.IndexArray.GetAt(num26, out outValue17);
									}
									elementUV2.DirectArray.GetAt(outValue17, out Vector2 outValue18);
									val3.SetValue("MaskUv", (object)outValue18);
								}
								continue;
							}
							if ((int)val9 == 208)
							{
								FbxLayerElementVertexColor elementVertexColor5 = fbxMesh2.GetElementVertexColor("Delta");
								if (elementVertexColor5 != null)
								{
									int num27 = ((elementVertexColor5.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (num8 * 3 + num9));
									int outValue19 = num27;
									if (elementVertexColor5.ReferenceMode != EReferenceMode.eDirect)
									{
										elementVertexColor5.IndexArray.GetAt(num27, out outValue19);
									}
									elementVertexColor5.DirectArray.GetAt(outValue19, out ColorBGRA outValue20);
									val3.SetValue("Delta", (object)outValue20);
								}
								continue;
							}
						}
						if ((int)val8.Usage >= 34 && (int)val8.Usage <= 40)
						{
							int index2 = (byte)(val8.Usage - 33);
							FbxLayerElementUV elementUV3 = fbxMesh2.GetElementUV(index2, FbxLayerElement.EType.eUnknown);
							if (elementUV3 != null)
							{
								int num28 = ((elementUV3.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (num8 * 3 + num9));
								int outValue21 = num28;
								if (elementUV3.ReferenceMode != EReferenceMode.eDirect)
								{
									elementUV3.IndexArray.GetAt(num28, out outValue21);
								}
								elementUV3.DirectArray.GetAt(outValue21, out Vector2 outValue22);
								val3.SetValue("TexCoord" + index2, (object)outValue22);
							}
							continue;
						}
						throw new FBXImportUnimplementDataTypeException(val8.Usage);
					}
					int num29 = -1;
					if (array3[vertexIndex] != null)
					{
						foreach (int item2 in array3[vertexIndex])
						{
							if (list5[item2].GetValue<Vector4>("Pos", default(Vector4)) != val3.GetValue<Vector4>("Pos", default(Vector4)) || list5[item2].GetValue<Vector3>("Normal", default(Vector3)) != val3.GetValue<Vector3>("Normal", default(Vector3)) || list5[item2].GetValue<Vector3>("Tangent", default(Vector3)) != val3.GetValue<Vector3>("Tangent", default(Vector3)) || list5[item2].GetValue<Vector3>("Binormal", default(Vector3)) != val3.GetValue<Vector3>("Binormal", default(Vector3)))
							{
								continue;
							}
							for (int num30 = 0; num30 < 8; num30++)
							{
								string text = "TexCoord" + num30;
								if (val3.HasValue(text) && list5[item2].GetValue<Vector2>(text, default(Vector2)) != val3.GetValue<Vector2>(text, default(Vector2)))
								{
									num29 = -2;
									break;
								}
							}
							if (num29 != -1)
							{
								continue;
							}
							num29 = item2;
							break;
						}
					}
					else
					{
						array3[vertexIndex] = new List<int>();
					}
					if (num29 < 0)
					{
						if (list5[vertexIndex] == null)
						{
							list5[vertexIndex] = val3;
							array3[vertexIndex].Add(vertexIndex);
							list6.Add(vertexIndex);
						}
						else
						{
							list5.Add(val3);
							array3[vertexIndex].Add(list5.Count - 1);
							list6.Add(list5.Count - 1);
						}
					}
					else
					{
						list6.Add(num29);
					}
				}
			}
			List<int> list9 = new List<int>(new int[list5.Count]);
			int num31 = 0;
			int num32 = 0;
			while (num32 < list5.Count)
			{
				if (list5[num32] == null)
				{
					list5.RemoveAt(num32);
					num32--;
				}
				else
				{
					list9[num31] = num32;
				}
				num32++;
				num31++;
			}
			NativeWriter val10 = new NativeWriter((Stream)verticesBuffer, true, false);
			try
			{
				val10.Position = val10.Length;
				for (int num33 = 0; num33 < meshSetSection.GeometryDeclDesc[0].Streams.Length; num33++)
				{
					Stream val11 = meshSetSection.GeometryDeclDesc[0].Streams[num33];
					if (val11.VertexStride == 0)
					{
						continue;
					}
					foreach (DbObject item3 in list5)
					{
						Vector4 value = item3.GetValue<Vector4>("Pos", default(Vector4));
						Vector4 val12 = Vector3.Transform(new Vector3(value.X, value.Y, value.Z), val2);
						Vector3 val13 = Vector3.TransformNormal(item3.GetValue<Vector3>("Normal", default(Vector3)), val2);
						Vector3 val14 = Vector3.TransformNormal(item3.GetValue<Vector3>("Tangent", default(Vector3)), val2);
						Vector3 val15 = Vector3.TransformNormal(item3.GetValue<Vector3>("Binormal", default(Vector3)), val2);
						val14 *= -1f;
						ushort[] array6 = item3.GetValue<ushort[]>("BoneIndices", (ushort[])null);
						byte[] array7 = item3.GetValue<byte[]>("BoneWeights", (byte[])null);
						if (array6 == null)
						{
							array6 = new ushort[8];
						}
						if (array7 == null)
						{
							array7 = new byte[8];
						}
						int num34 = 0;
						Element[] elements2 = meshSetSection.GeometryDeclDesc[0].Elements;
						for (int num35 = 0; num35 < elements2.Length; num35++)
						{
							Element val16 = elements2[num35];
							if ((int)val16.Usage == 0 || val16.StreamIndex != num33 || num34 >= val11.VertexStride)
							{
								continue;
							}
							VertexElementUsage usage2 = val16.Usage;
							VertexElementUsage val17 = usage2;
							if ((int)val17 <= 42)
							{
								if ((int)val17 <= 30)
								{
									switch ((int)val17)
									{
									case 1:
										goto IL_221a;
									case 9:
										goto IL_2309;
									case 2:
										goto IL_2482;
									case 4:
										((BinaryWriter)(object)val10).Write(array7[4]);
										((BinaryWriter)(object)val10).Write(array7[5]);
										((BinaryWriter)(object)val10).Write(array7[6]);
										((BinaryWriter)(object)val10).Write(array7[7]);
										goto IL_2d86;
									case 3:
										goto IL_253b;
									case 5:
										((BinaryWriter)(object)val10).Write(array7[0]);
										((BinaryWriter)(object)val10).Write(array7[1]);
										((BinaryWriter)(object)val10).Write(array7[2]);
										((BinaryWriter)(object)val10).Write(array7[3]);
										goto IL_2d86;
									case 8:
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(val15.X));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(val15.Y));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(val15.Z));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(1f));
										goto IL_2d86;
									case 6:
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(val13.X));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(val13.Y));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(val13.Z));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(1f));
										goto IL_2d86;
									case 7:
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(val14.X));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(val14.Y));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(val14.Z));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(1f));
										goto IL_2d86;
									case 0:
										goto IL_2d86;
									}
									if ((int)val17 != 30)
									{
										goto IL_2c9a;
									}
									if (item3.HasValue("Color0"))
									{
										ColorBGRA value2 = item3.GetValue<ColorBGRA>("Color0", default(ColorBGRA));
										((BinaryWriter)(object)val10).Write(value2.R);
										((BinaryWriter)(object)val10).Write(value2.G);
										((BinaryWriter)(object)val10).Write(value2.B);
										((BinaryWriter)(object)val10).Write(value2.A);
									}
									else
									{
										((BinaryWriter)(object)val10).Write(0);
									}
								}
								else if ((int)val17 != 31)
								{
									if ((int)val17 != 42)
									{
										goto IL_2c9a;
									}
									((BinaryWriter)(object)val10).Write(HalfUtils.Pack(0f));
									((BinaryWriter)(object)val10).Write(HalfUtils.Pack(0f));
								}
								else if (item3.HasValue("Color1"))
								{
									ColorBGRA value3 = item3.GetValue<ColorBGRA>("Color0", default(ColorBGRA));
									((BinaryWriter)(object)val10).Write(value3.R);
									((BinaryWriter)(object)val10).Write(value3.G);
									((BinaryWriter)(object)val10).Write(value3.B);
									((BinaryWriter)(object)val10).Write(value3.A);
								}
								else
								{
									((BinaryWriter)(object)val10).Write(0);
								}
							}
							else if ((int)val17 <= 100)
							{
								if ((int)val17 != 52)
								{
									if ((int)val17 != 100)
									{
										goto IL_2c9a;
									}
									if (item3.HasValue("RegionIds"))
									{
										int value4 = item3.GetValue<int>("RegionIds", 0);
										((BinaryWriter)(object)val10).Write(value4);
									}
									else
									{
										((BinaryWriter)(object)val10).Write(0);
									}
								}
								else if ((int)val16.Format == 32)
								{
									Vector3 val18 = Vector3.Cross(val13, val14);
									Quaternion val19 = new Quaternion
									{
										X = val13.Y - val15.Z,
										Y = val14.Z - val13.X,
										Z = val15.X - val14.Y,
										W = 1f + val14.X + val15.Y + val13.Z
									};
									val19.Normalize();
									int num36 = FindGreatestComponent(val19);
									if (num36 == 0)
									{
										val19 = new Quaternion(val19.W, val19.X, val19.Y, val19.Z);
									}
									if (num36 == 1)
									{
										val19 = new Quaternion(val19.X, val19.W, val19.Y, val19.Z);
									}
									if (num36 == 2)
									{
										val19 = new Quaternion(val19.X, val19.Y, val19.W, val19.Z);
									}
									Vector3 val20 = new Vector3(val19.X, val19.Y, val19.Z) * (float)Math.Sign(val19.W) * (float)Math.Sqrt(0.5) + 0.5f;
									Vector4 val21 = new Vector4(val20.X, val20.Y, val20.Z, (float)num36 / 3f);
									uint num37 = 0u;
									num37 |= (uint)(val21.X * 1023f) << 22;
									num37 |= (uint)(val21.Y * 511f) << 13;
									num37 |= (uint)(val21.Z * 1023f) << 3;
									num37 |= (uint)(val21.W * 3f) << 1;
									num37 |= ((Vector3.Dot(Vector3.Cross(val13, val14), val15) < 0f) ? 1u : 0u);
									((BinaryWriter)(object)val10).Write(num37);
								}
							}
							else if ((int)val17 != 101)
							{
								if ((int)val17 != 188)
								{
									if ((int)val17 != 208)
									{
										goto IL_2c9a;
									}
									if (item3.HasValue("Delta"))
									{
										ColorBGRA value5 = item3.GetValue<ColorBGRA>("Delta", default(ColorBGRA));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack((float)(int)value5.R * 255f));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack((float)(int)value5.G * 255f));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack((float)(int)value5.B * 255f));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack((float)(int)value5.A * 255f));
									}
									else
									{
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(0f));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(0f));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(0f));
										((BinaryWriter)(object)val10).Write(HalfUtils.Pack(0f));
									}
								}
								else if (item3.HasValue("MaskUv"))
								{
									Vector2 value6 = item3.GetValue<Vector2>("MaskUv", default(Vector2));
									((BinaryWriter)(object)val10).Write((short)((value6.X * 2f - 1f) * 32767f));
									((BinaryWriter)(object)val10).Write((short)((value6.Y * 2f - 1f) * 32767f));
								}
								else
								{
									((BinaryWriter)(object)val10).Write((ushort)0);
									((BinaryWriter)(object)val10).Write((ushort)0);
								}
							}
							else if (item3.HasValue("BlendWeights"))
							{
								float value7 = item3.GetValue<float>("BlendWeights", 0f);
								((BinaryWriter)(object)val10).Write(value7);
							}
							else
							{
								((BinaryWriter)(object)val10).Write(0f);
							}
							goto IL_2d86;
							IL_2309:
							if ((int)val16.Format == 5)
							{
								((BinaryWriter)(object)val10).Write(HalfUtils.Pack((Vector3.Dot(val15, Vector3.Cross(val13, val14)) < 0f) ? 1f : (-1f)));
							}
							else if ((int)val16.Format == 8 || (int)val16.Format == 4)
							{
								if ((int)val16.Format == 8)
								{
									((BinaryWriter)(object)val10).Write(HalfUtils.Pack(val14.X));
									((BinaryWriter)(object)val10).Write(HalfUtils.Pack(val14.Y));
									((BinaryWriter)(object)val10).Write(HalfUtils.Pack(val14.Z));
									((BinaryWriter)(object)val10).Write(HalfUtils.Pack((Vector3.Dot(val15, Vector3.Cross(val13, val14)) < 0f) ? 1f : (-1f)));
								}
								else
								{
									((BinaryWriter)(object)val10).Write(val14.X);
									((BinaryWriter)(object)val10).Write(val14.Y);
									((BinaryWriter)(object)val10).Write(val14.Z);
									((BinaryWriter)(object)val10).Write((Vector3.Dot(val15, Vector3.Cross(val13, val14)) < 0f) ? 1f : (-1f));
								}
							}
							else
							{
								((BinaryWriter)(object)val10).Write((Vector3.Dot(val15, Vector3.Cross(val13, val14)) < 0f) ? 1f : (-1f));
							}
							goto IL_2d86;
							IL_221a:
							if ((int)val16.Format == 3 || (int)val16.Format == 4)
							{
								((BinaryWriter)(object)val10).Write(val12.X);
								((BinaryWriter)(object)val10).Write(val12.Y);
								((BinaryWriter)(object)val10).Write(val12.Z);
								if ((int)val16.Format == 4)
								{
									((BinaryWriter)(object)val10).Write(1f);
								}
							}
							else if ((int)val16.Format == 7 || (int)val16.Format == 8)
							{
								((BinaryWriter)(object)val10).Write(HalfUtils.Pack(val12.X));
								((BinaryWriter)(object)val10).Write(HalfUtils.Pack(val12.Y));
								((BinaryWriter)(object)val10).Write(HalfUtils.Pack(val12.Z));
								if ((int)val16.Format == 8)
								{
									((BinaryWriter)(object)val10).Write(HalfUtils.Pack(1f));
								}
							}
							goto IL_2d86;
							IL_2482:
							if ((int)val16.Format == 23)
							{
								((BinaryWriter)(object)val10).Write(array6[4]);
								((BinaryWriter)(object)val10).Write(array6[5]);
								((BinaryWriter)(object)val10).Write(array6[6]);
								((BinaryWriter)(object)val10).Write(array6[7]);
							}
							else
							{
								((BinaryWriter)(object)val10).Write((byte)array6[4]);
								((BinaryWriter)(object)val10).Write((byte)array6[5]);
								((BinaryWriter)(object)val10).Write((byte)array6[6]);
								((BinaryWriter)(object)val10).Write((byte)array6[7]);
							}
							goto IL_2d86;
							IL_2d86:
							num34 += val16.Size;
							continue;
							IL_2c9a:
							if ((int)val16.Usage >= 33 && (int)val16.Usage <= 40)
							{
								string text2 = "TexCoord" + (int)(byte)(val16.Usage - 33);
								if (item3.HasValue(text2))
								{
									Vector2 value8 = item3.GetValue<Vector2>(text2, default(Vector2));
									((BinaryWriter)(object)val10).Write(HalfUtils.Pack(value8.X));
									((BinaryWriter)(object)val10).Write(HalfUtils.Pack(1f - value8.Y));
								}
								else
								{
									((BinaryWriter)(object)val10).Write((ushort)0);
									((BinaryWriter)(object)val10).Write((ushort)0);
								}
								goto IL_2d86;
							}
							throw new FBXImportUnimplementDataTypeException(val16.Usage);
							IL_253b:
							if ((int)val16.Format == 23)
							{
								((BinaryWriter)(object)val10).Write(array6[0]);
								((BinaryWriter)(object)val10).Write(array6[1]);
								((BinaryWriter)(object)val10).Write(array6[2]);
								((BinaryWriter)(object)val10).Write(array6[3]);
							}
							else
							{
								((BinaryWriter)(object)val10).Write((byte)array6[0]);
								((BinaryWriter)(object)val10).Write((byte)array6[1]);
								((BinaryWriter)(object)val10).Write((byte)array6[2]);
								((BinaryWriter)(object)val10).Write((byte)array6[3]);
							}
							goto IL_2d86;
						}
						if (num34 != val11.VertexStride)
						{
							val10.Position += val11.VertexStride - num34;
						}
					}
				}
				meshSetSection.VertexCount += (uint)list5.Count;
			}
			finally
			{
				((IDisposable)val10)?.Dispose();
			}
			int num38 = 0;
			for (int num39 = 0; num39 < list6.Count; num39++)
			{
				indicesBuffer.Add((uint)(num + list9[list6[num39]]));
				num38++;
			}
			meshSetSection.PrimitiveCount += (uint)(num38 / 3);
			startIndex += (uint)num38;
			num += (uint)list5.Count;
		}
	}

	private (AxisAlignedBox, BoundingBox) AABBFromPoints(List<Vector3> points)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		BoundingBox val = BoundingBox.FromPoints(points.ToArray());
		Vec3 min = new Vec3
		{
			x = val.Minimum.X,
			y = val.Minimum.Y,
			z = val.Minimum.Z
		};
		Vec3 max = new Vec3
		{
			x = val.Maximum.X,
			y = val.Maximum.Y,
			z = val.Maximum.Z
		};
		return (new AxisAlignedBox
		{
			min = min,
			max = max
		}, val);
	}
}
