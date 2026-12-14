using System;
using System.Collections.Generic;
using System.IO;
using Frosty.Core;
using Frosty.Core.Viewport;
using Frosty.Hash;
using FrostySdk;
using FrostySdk.IO;
using FrostySdk.Managers;
using MeshSetPlugin.Resources;
using SharpDX;
using SharpDX.Direct3D;
using SharpDX.Direct3D11;
using SharpDX.DXGI;

namespace MeshSetPlugin.Render;

public class MeshRenderLod : MeshRenderBase, IDisposable
{
	private Buffer indexBuffer;

	private Format indexBufferFormat;

	private List<MeshRenderSection> sections = new List<MeshRenderSection>();

	private MeshSetLod meshLod;

	public IEnumerable<MeshRenderSection> Sections => sections;

	public override string DebugName => meshLod.ShortName;

	public MeshRenderLod(RenderCreateState state, MeshSetLod lod, MeshMaterialCollection materials, MeshRenderSkeleton skeleton)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		meshLod = lod;
		byte[] chunkData = GetChunkData();
		DataStream val = new DataStream((int)lod.IndexBufferSize, false, true);
		try
		{
			((Stream)(object)val).Write(chunkData, (int)lod.VertexBufferSize, (int)lod.IndexBufferSize);
			((Stream)(object)val).Position = 0L;
			indexBuffer = new Buffer(state.Device, val, (int)lod.IndexBufferSize, (ResourceUsage)0, (BindFlags)2, (CpuAccessFlags)0, (ResourceOptionFlags)0, lod.IndexUnitSize / 8);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		indexBufferFormat = (Format)((lod.IndexUnitSize == 16) ? 57 : 42);
		foreach (MeshSetSection section in lod.Sections)
		{
			if ((!lod.IsSectionRenderable(section) && !lod.IsSectionInCategory(section, MeshSubsetCategory.MeshSubsetCategory_ZOnly)) || section.VertexCount == 0)
			{
				continue;
			}
			MeshMaterial val2 = materials[section.MaterialId];
			EbxAssetEntry ebxEntry = App.AssetManager.GetEbxEntry(val2.Shader.External.FileGuid);
			if (ebxEntry == null)
			{
				continue;
			}
			ShaderPermutation val3 = state.ShaderLibrary.GetUserShader(((AssetEntry)ebxEntry).Name, section.GeometryDeclDesc[0]);
			MeshRenderSection meshRenderSection = new MeshRenderSection();
			if (val3 != null && !val3.LoadShaders(state.Device))
			{
				val3 = null;
			}
			meshRenderSection.StartIndex = (int)section.StartIndex;
			meshRenderSection.VertexOffset = (int)section.VertexOffset;
			meshRenderSection.PrimitiveCount = (int)section.PrimitiveCount;
			meshRenderSection.VertexStride = (int)section.VertexStride;
			meshRenderSection.MeshSection = section;
			if (lod.Type == MeshType.MeshType_Composite)
			{
				skeleton = new MeshRenderSkeleton();
				foreach (LinearTransform partTransform in lod.PartTransforms)
				{
					skeleton.AddBone(new MeshRenderSkeleton.Bone
					{
						NameHash = Fnv1.HashString("Part"),
						ModelPose = Matrix.Identity,
						LocalPose = SharpDXUtils.FromLinearTransform((object)partTransform),
						ParentBoneId = -1
					});
				}
			}
			meshRenderSection.Skeleton = skeleton;
			switch (section.PrimitiveType)
			{
			case PrimitiveType.PrimitiveType_LineList:
				meshRenderSection.PrimitiveType = (PrimitiveTopology)2;
				break;
			case PrimitiveType.PrimitiveType_LineStrip:
				meshRenderSection.PrimitiveType = (PrimitiveTopology)3;
				break;
			case PrimitiveType.PrimitiveType_PointList:
				meshRenderSection.PrimitiveType = (PrimitiveTopology)1;
				break;
			case PrimitiveType.PrimitiveType_TriangleList:
				meshRenderSection.PrimitiveType = (PrimitiveTopology)4;
				break;
			case PrimitiveType.PrimitiveType_TriangleStrip:
				meshRenderSection.PrimitiveType = (PrimitiveTopology)5;
				break;
			}
			sections.Add(meshRenderSection);
			RebuildSection(state, meshRenderSection, val3, chunkData);
			if (meshRenderSection.IsFallback)
			{
				meshRenderSection.Permutation = state.ShaderLibrary.GetFallbackShader();
				meshRenderSection.Permutation.AssignFallbackParameters(state, (object)meshRenderSection, val2);
			}
			else
			{
				meshRenderSection.Permutation = val3;
				meshRenderSection.Permutation.AssignParameters(state, val2, ref meshRenderSection.PixelParameters, ref meshRenderSection.PixelTextures);
			}
		}
	}

	public void UpdateSectionMaterial(RenderCreateState state, MeshRenderSection section, MeshMaterial material)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		EbxAssetEntry ebxEntry = App.AssetManager.GetEbxEntry(material.Shader.External.FileGuid);
		ShaderPermutation val = ((ebxEntry == null) ? null : state.ShaderLibrary.GetUserShader(((AssetEntry)ebxEntry).Name, section.MeshSection.GeometryDeclDesc[0]));
		ShaderPermutation permutation = section.Permutation;
		if (val != null && !val.LoadShaders(state.Device))
		{
			val = null;
		}
		if ((section.IsFallback && val != null) || (!section.IsFallback && val == null))
		{
			RebuildSection(state, section, val, GetChunkData());
		}
		if (section.IsFallback)
		{
			section.Permutation = state.ShaderLibrary.GetFallbackShader();
			section.Permutation.AssignFallbackParameters(state, (object)section, material);
		}
		else
		{
			section.Permutation = val;
			section.Permutation.AssignParameters(state, material, ref section.PixelParameters, ref section.PixelTextures);
		}
		state.ShaderLibrary.UnloadShader(permutation);
	}

	public void SetMaterial(RenderCreateState state, int materialIdx, MeshMaterial material)
	{
		foreach (MeshRenderSection section in sections)
		{
			if (section.MeshSection.MaterialId == materialIdx)
			{
				UpdateSectionMaterial(state, section, material);
			}
		}
	}

	public void SetMaterials(RenderCreateState state, MeshMaterialCollection materials)
	{
		foreach (MeshRenderSection section in sections)
		{
			if (section.MeshSection.MaterialId < materials.Count)
			{
				UpdateSectionMaterial(state, section, materials[section.MeshSection.MaterialId]);
			}
		}
	}

	public MeshRenderSection GetSection(int idx)
	{
		if (idx >= sections.Count)
		{
			return null;
		}
		return sections[idx];
	}

	public override void Render(DeviceContext context, MeshRenderPath renderPath)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Invalid comparison between Unknown and I4
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Invalid comparison between Unknown and I4
		if (sections.Count == 0)
		{
			return;
		}
		context.InputAssembler.SetIndexBuffer(indexBuffer, indexBufferFormat, 0);
		foreach (MeshRenderSection section in sections)
		{
			if (((int)renderPath != 2 || meshLod.IsSectionInCategory(section.MeshSection, MeshSubsetCategory.MeshSubsetCategory_ZOnly)) && ((int)renderPath == 2 || meshLod.IsSectionRenderable(section.MeshSection)) && ((int)renderPath != 3 || section.IsSelected) && (section.IsVisible || ((int)renderPath == 3 && section.IsSelected)))
			{
				D3DUtils.BeginPerfEvent(context, section.DebugName);
				RasterizerState state = context.Rasterizer.State;
				section.SetState(context, renderPath);
				section.Draw(context);
				context.Rasterizer.State = state;
				D3DUtils.EndPerfEvent(context);
			}
		}
	}

	private void RebuildSection(RenderCreateState state, MeshRenderSection section, ShaderPermutation permutation, byte[] chunkData)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected Obj, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		if (section.VertexBuffers != null)
		{
			Buffer[] vertexBuffers = section.VertexBuffers;
			foreach (Buffer val in vertexBuffers)
			{
				((DisposeBase)val).Dispose();
			}
		}
		NativeReader val2 = new NativeReader((Stream)new MemoryStream(chunkData));
		try
		{
			val2.Position = section.VertexOffset;
			if (permutation == null)
			{
				section.VertexStride = Utilities.SizeOf<FallbackVertex>();
				section.IsFallback = true;
				int num = (int)(section.VertexStride * section.MeshSection.VertexCount);
				AssignFallbackVertices(state, section, section.MeshSection, val2, meshLod.VertexBufferSize);
			}
			else
			{
				section.IsFallback = false;
				section.VertexBuffers = new Buffer[section.MeshSection.GeometryDeclDesc[0].StreamCount];
				section.VertexBufferBindings = new VertexBufferBinding[section.MeshSection.GeometryDeclDesc[0].StreamCount];
				for (int j = 0; j < section.VertexBuffers.Length; j++)
				{
					Stream val3 = section.MeshSection.GeometryDeclDesc[0].Streams[j];
					int num2 = (int)(val3.VertexStride * section.MeshSection.VertexCount);
					DataStream val4 = new DataStream(num2, false, true);
					try
					{
						((Stream)(object)val4).Write(val2.ReadBytes(num2), 0, num2);
						((Stream)(object)val4).Position = 0L;
						section.VertexBuffers[j] = new Buffer(state.Device, val4, num2, (ResourceUsage)0, (BindFlags)1, (CpuAccessFlags)0, (ResourceOptionFlags)0, 0);
						section.VertexBufferBindings[j] = new VertexBufferBinding(section.VertexBuffers[j], (int)val3.VertexStride, 0);
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				}
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (meshLod.Type == MeshType.MeshType_Rigid && section.IsFallback)
		{
			section.BoneIndices.Add(0u);
			return;
		}
		if (meshLod.Type == MeshType.MeshType_Composite)
		{
			if (section.MeshSection.BoneList.Count > 0)
			{
				uint num3 = 0u;
				{
					foreach (ushort bone in section.MeshSection.BoneList)
					{
						while ((long)section.BoneIndices.Count <= (long)bone)
						{
							section.BoneIndices.Add(num3++);
						}
					}
					return;
				}
			}
			if (meshLod.PartCount > 0)
			{
				for (uint num4 = 0u; num4 < meshLod.PartCount; num4++)
				{
					section.BoneIndices.Add(num4);
				}
			}
			else
			{
				section.BoneIndices.Add(0u);
			}
			return;
		}
		foreach (ushort bone2 in section.MeshSection.BoneList)
		{
			section.BoneIndices.Add(bone2);
		}
		if (ProfilesLibrary.DataVersion == 20181207 || ProfilesLibrary.DataVersion == 20180914 || ProfilesLibrary.DataVersion == 20190911 || ProfilesLibrary.DataVersion == 20190905)
		{
			section.BoneIndices.Clear();
			section.BoneIndices.AddRange(meshLod.BoneIndexArray);
		}
		else
		{
			if (ProfilesLibrary.DataVersion != 20180807 && ProfilesLibrary.DataVersion != 20160927 && ProfilesLibrary.DataVersion != 20170929 && ProfilesLibrary.DataVersion != 20190729)
			{
				return;
			}
			section.BoneIndices.Clear();
			uint num5 = 0u;
			foreach (uint item in meshLod.BoneIndexArray)
			{
				while (section.BoneIndices.Count <= item)
				{
					section.BoneIndices.Add(num5++);
				}
			}
		}
	}

	private byte[] GetChunkData()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		ChunkAssetEntry chunkEntry = App.AssetManager.GetChunkEntry(meshLod.ChunkId);
		byte[] result = meshLod.InlineData;
		if (chunkEntry != null)
		{
			result = new NativeReader(App.AssetManager.GetChunk(chunkEntry)).ReadToEnd();
		}
		return result;
	}

	private void AssignFallbackVertices(RenderCreateState state, MeshRenderSection section, MeshSetSection meshSection, NativeReader reader, long indexBufferOffset)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f09: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5b: Expected Obj, but got Unknown
		//IL_0f71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Invalid comparison between Unknown and I4
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Invalid comparison between Unknown and I4
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Invalid comparison between Unknown and I4
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Invalid comparison between Unknown and I4
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Invalid comparison between Unknown and I4
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Invalid comparison between Unknown and I4
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Invalid comparison between Unknown and I4
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Invalid comparison between Unknown and I4
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Invalid comparison between Unknown and I4
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Invalid comparison between Unknown and I4
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Invalid comparison between Unknown and I4
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Invalid comparison between Unknown and I4
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Invalid comparison between Unknown and I4
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Invalid comparison between Unknown and I4
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Invalid comparison between Unknown and I4
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Invalid comparison between Unknown and I4
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Invalid comparison between Unknown and I4
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Invalid comparison between Unknown and I4
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Invalid comparison between Unknown and I4
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Invalid comparison between Unknown and I4
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Invalid comparison between Unknown and I4
		//IL_06be: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Invalid comparison between Unknown and I4
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Invalid comparison between Unknown and I4
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Invalid comparison between Unknown and I4
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Invalid comparison between Unknown and I4
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Invalid comparison between Unknown and I4
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Invalid comparison between Unknown and I4
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Invalid comparison between Unknown and I4
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Invalid comparison between Unknown and I4
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Invalid comparison between Unknown and I4
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Invalid comparison between Unknown and I4
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Invalid comparison between Unknown and I4
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Invalid comparison between Unknown and I4
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Invalid comparison between Unknown and I4
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Invalid comparison between Unknown and I4
		//IL_07be: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c7: Invalid comparison between Unknown and I4
		//IL_0750: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_0758: Invalid comparison between Unknown and I4
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Invalid comparison between Unknown and I4
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Invalid comparison between Unknown and I4
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Invalid comparison between Unknown and I4
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Invalid comparison between Unknown and I4
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d8: Invalid comparison between Unknown and I4
		//IL_0780: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Invalid comparison between Unknown and I4
		//IL_0773: Unknown result type (might be due to invalid IL or missing references)
		//IL_0778: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Invalid comparison between Unknown and I4
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_0949: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Invalid comparison between Unknown and I4
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_085c: Invalid comparison between Unknown and I4
		//IL_0800: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_0808: Invalid comparison between Unknown and I4
		//IL_07f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Invalid comparison between Unknown and I4
		//IL_0a50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a58: Invalid comparison between Unknown and I4
		//IL_095c: Unknown result type (might be due to invalid IL or missing references)
		//IL_095e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0965: Invalid comparison between Unknown and I4
		//IL_08af: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Invalid comparison between Unknown and I4
		//IL_089f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afd: Invalid comparison between Unknown and I4
		//IL_0a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6d: Invalid comparison between Unknown and I4
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c0: Invalid comparison between Unknown and I4
		//IL_09a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f7: Invalid comparison between Unknown and I4
		//IL_08e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba2: Invalid comparison between Unknown and I4
		//IL_0b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b12: Invalid comparison between Unknown and I4
		//IL_09f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a00: Invalid comparison between Unknown and I4
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0a: Invalid comparison between Unknown and I4
		//IL_0a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a44: Unknown result type (might be due to invalid IL or missing references)
		FallbackVertex[] array = new FallbackVertex[meshSection.VertexCount];
		int num = 0;
		bool flag = false;
		Stream[] streams = meshSection.GeometryDeclDesc[0].Streams;
		foreach (Stream val in streams)
		{
			if (val.VertexStride == 0)
			{
				continue;
			}
			for (int j = 0; j < meshSection.VertexCount; j++)
			{
				FallbackVertex val2 = array[j];
				int num2 = 0;
				Element[] elements = meshSection.GeometryDeclDesc[0].Elements;
				for (int k = 0; k < elements.Length; k++)
				{
					Element val3 = elements[k];
					if ((int)val3.Usage == 0)
					{
						continue;
					}
					if (num2 >= num && num2 < num + val.VertexStride)
					{
						if ((int)val3.Usage == 1)
						{
							if ((int)val3.Format == 3 || (int)val3.Format == 4)
							{
								val2.Position = new Vector3(reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0));
								if ((int)val3.Format == 4)
								{
									reader.ReadFloat((Endian)0);
								}
							}
							else if ((int)val3.Format == 7 || (int)val3.Format == 8)
							{
								val2.Position = new Vector3(HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)));
								if ((int)val3.Format == 8)
								{
									HalfUtils.Unpack(reader.ReadUShort((Endian)0));
								}
							}
						}
						else if ((int)val3.Usage == 6)
						{
							if ((int)val3.Format == 3 || (int)val3.Format == 4)
							{
								val2.Normal = new Vector4(reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0), 1f);
								if ((int)val3.Format == 4)
								{
									val2.Normal.W = reader.ReadFloat((Endian)0);
								}
							}
							else if ((int)val3.Format == 7 || (int)val3.Format == 8)
							{
								val2.Normal = new Vector4(HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)), 1f);
								if ((int)val3.Format == 8)
								{
									val2.Normal.W = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
								}
							}
						}
						else if ((int)val3.Usage == 8)
						{
							if ((int)val3.Format == 3 || (int)val3.Format == 4)
							{
								val2.Bitangent = new Vector4(reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0), 1f);
								if ((int)val3.Format == 4)
								{
									val2.Bitangent.W = reader.ReadFloat((Endian)0);
								}
							}
							else if ((int)val3.Format == 7 || (int)val3.Format == 8)
							{
								val2.Bitangent = new Vector4(HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)), 1f);
								if ((int)val3.Format == 8)
								{
									val2.Bitangent.W = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
								}
							}
						}
						else if ((int)val3.Usage == 7)
						{
							if ((int)val3.Format == 3 || (int)val3.Format == 4)
							{
								val2.Tangent = new Vector4(reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0), 1f);
								if ((int)val3.Format == 4)
								{
									val2.Tangent.W = reader.ReadFloat((Endian)0);
								}
							}
							else if ((int)val3.Format == 7 || (int)val3.Format == 8)
							{
								val2.Tangent = new Vector4(HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)), 1f);
								if ((int)val3.Format == 8)
								{
									val2.Tangent.W = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
								}
							}
						}
						else if ((int)val3.Usage == 9)
						{
							if ((int)val3.Format == 8)
							{
								val2.Tangent = new Vector4(HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)), 1f);
								val2.Bitangent.W = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
							}
							else if ((int)val3.Format == 4)
							{
								val2.Tangent = new Vector4(reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0), 1f);
								val2.Bitangent.W = reader.ReadFloat((Endian)0);
							}
							else
							{
								val2.Bitangent.W = (((int)val3.Format == 1) ? reader.ReadFloat((Endian)0) : HalfUtils.Unpack(reader.ReadUShort((Endian)0)));
							}
							flag = true;
						}
						else if ((int)val3.Usage == 52)
						{
							if ((int)val3.Format == 13)
							{
								val2.Bitangent = new Vector4((float)(int)reader.ReadByte() / 255f, (float)(int)reader.ReadByte() / 255f, (float)(int)reader.ReadByte() / 255f, (float)(int)reader.ReadByte() / 255f);
								val2.TangentSpace = 1u;
							}
							else if ((int)val3.Format == 25)
							{
								val2.Bitangent = new Vector4((float)(int)reader.ReadUShort((Endian)0) / 65535f, (float)(int)reader.ReadUShort((Endian)0) / 65535f, (float)(int)reader.ReadUShort((Endian)0) / 65535f, (float)(int)reader.ReadUShort((Endian)0) / 65535f);
								val2.TangentSpace = 1u;
							}
							else
							{
								val2.TangentSpace = reader.ReadUInt((Endian)0);
							}
						}
						else if ((int)val3.Usage == 33)
						{
							if ((int)val3.Format == 2)
							{
								val2.TexCoord0 = new Vector2(reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0));
							}
							else if ((int)val3.Format == 6)
							{
								val2.TexCoord0 = new Vector2(HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)));
							}
						}
						else if ((int)val3.Usage == 34)
						{
							if ((int)val3.Format == 2)
							{
								val2.TexCoord1 = new Vector2(reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0));
							}
							else if ((int)val3.Format == 6)
							{
								val2.TexCoord1 = new Vector2(HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)));
							}
						}
						else if ((int)val3.Usage == 35)
						{
							if ((int)val3.Format == 2)
							{
								val2.TexCoord2 = new Vector2(reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0));
							}
							else if ((int)val3.Format == 6)
							{
								val2.TexCoord2 = new Vector2(HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)));
							}
						}
						else if ((int)val3.Usage == 30)
						{
							if ((int)val3.Format == 13)
							{
								val2.Color0 = new Vector4((float)(int)reader.ReadByte() / 255f, (float)(int)reader.ReadByte() / 255f, (float)(int)reader.ReadByte() / 255f, (float)(int)reader.ReadByte() / 255f);
							}
							else if ((int)val3.Format == 4)
							{
								val2.Color0 = new Vector4(reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0));
							}
							else if ((int)val3.Format == 8)
							{
								val2.Color0 = new Vector4(HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)));
							}
						}
						else if ((int)val3.Usage == 31)
						{
							if ((int)val3.Format == 13)
							{
								val2.Color1 = new Vector4((float)(int)reader.ReadByte() / 255f, (float)(int)reader.ReadByte() / 255f, (float)(int)reader.ReadByte() / 255f, (float)(int)reader.ReadByte() / 255f);
							}
							else if ((int)val3.Format == 4)
							{
								val2.Color1 = new Vector4(reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0), reader.ReadFloat((Endian)0));
							}
							else if ((int)val3.Format == 8)
							{
								val2.Color1 = new Vector4(HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)), HalfUtils.Unpack(reader.ReadUShort((Endian)0)));
							}
						}
						else if ((int)val3.Usage == 2)
						{
							if ((int)val3.Format == 23)
							{
								val2.BoneIndices0 = reader.ReadUShort((Endian)0);
								val2.BoneIndices1 = reader.ReadUShort((Endian)0);
								val2.BoneIndices2 = reader.ReadUShort((Endian)0);
								val2.BoneIndices3 = reader.ReadUShort((Endian)0);
							}
							else
							{
								val2.BoneIndices0 = reader.ReadByte();
								val2.BoneIndices1 = reader.ReadByte();
								val2.BoneIndices2 = reader.ReadByte();
								val2.BoneIndices3 = reader.ReadByte();
							}
						}
						else if ((int)val3.Usage == 3)
						{
							if ((int)val3.Format == 23)
							{
								val2.BoneIndices4 = reader.ReadUShort((Endian)0);
								val2.BoneIndices5 = reader.ReadUShort((Endian)0);
								val2.BoneIndices6 = reader.ReadUShort((Endian)0);
								val2.BoneIndices7 = reader.ReadUShort((Endian)0);
							}
							else
							{
								val2.BoneIndices4 = reader.ReadByte();
								val2.BoneIndices5 = reader.ReadByte();
								val2.BoneIndices6 = reader.ReadByte();
								val2.BoneIndices7 = reader.ReadByte();
							}
						}
						else if ((int)val3.Usage == 4)
						{
							val2.BoneWeights0 = (float)(int)reader.ReadByte() / 255f;
							val2.BoneWeights1 = (float)(int)reader.ReadByte() / 255f;
							val2.BoneWeights2 = (float)(int)reader.ReadByte() / 255f;
							val2.BoneWeights3 = (float)(int)reader.ReadByte() / 255f;
						}
						else if ((int)val3.Usage == 5)
						{
							val2.BoneWeights4 = (float)(int)reader.ReadByte() / 255f;
							val2.BoneWeights5 = (float)(int)reader.ReadByte() / 255f;
							val2.BoneWeights6 = (float)(int)reader.ReadByte() / 255f;
							val2.BoneWeights7 = (float)(int)reader.ReadByte() / 255f;
						}
						else
						{
							reader.Position += val3.Size;
						}
					}
					num2 += val3.Size;
				}
				if (meshLod.Type == MeshType.MeshType_Composite)
				{
					val2.BoneWeights3 = 1f;
				}
				else if (meshLod.Type == MeshType.MeshType_Rigid)
				{
					val2.BoneIndices0 = 0u;
					val2.BoneIndices1 = 0u;
					val2.BoneIndices2 = 0u;
					val2.BoneIndices3 = 0u;
					val2.BoneIndices4 = 0u;
					val2.BoneIndices5 = 0u;
					val2.BoneIndices6 = 0u;
					val2.BoneIndices7 = 0u;
					val2.BoneWeights0 = 0f;
					val2.BoneWeights1 = 0f;
					val2.BoneWeights2 = 0f;
					val2.BoneWeights3 = 1f;
					val2.BoneWeights4 = 0f;
					val2.BoneWeights5 = 0f;
					val2.BoneWeights6 = 0f;
					val2.BoneWeights7 = 0f;
				}
				array[j] = val2;
				if (num2 < val.VertexStride)
				{
					reader.Position += val.VertexStride - num2;
				}
			}
			num += val.VertexStride;
		}
		if (flag)
		{
			for (int l = 0; l < meshSection.VertexCount; l++)
			{
				FallbackVertex val4 = array[l];
				Vector3 val5 = new Vector3(val4.Tangent.X, val4.Tangent.Y, val4.Tangent.Z);
				Vector3 val6 = new Vector3(val4.Normal.X, val4.Normal.Y, val4.Normal.Z);
				Vector3 val7 = Vector3.Cross(val6, val5) * val4.Bitangent.W;
				val4.Bitangent = new Vector4(val7.X, val7.Y, val7.Z, 1f);
				val4.Bitangent.Normalize();
				array[l] = val4;
			}
		}
		section.VertexBuffers = new Buffer[1];
		section.VertexBufferBindings = new VertexBufferBinding[1];
		int num3 = (int)(Utilities.SizeOf<FallbackVertex>() * meshSection.VertexCount);
		DataStream val8 = new DataStream(num3, false, true);
		try
		{
			FallbackVertex[] array2 = array;
			foreach (FallbackVertex val9 in array2)
			{
				val8.Write<FallbackVertex>(val9);
			}
			((Stream)(object)val8).Position = 0L;
			section.VertexBuffers[0] = new Buffer(state.Device, val8, num3, (ResourceUsage)0, (BindFlags)1, (CpuAccessFlags)0, (ResourceOptionFlags)0, 0);
			section.VertexBufferBindings[0] = new VertexBufferBinding(section.VertexBuffers[0], section.VertexStride, 0);
		}
		finally
		{
			((IDisposable)val8)?.Dispose();
		}
	}

	public void Dispose()
	{
		foreach (MeshRenderSection section in sections)
		{
			Buffer[] vertexBuffers = section.VertexBuffers;
			foreach (Buffer val in vertexBuffers)
			{
				((DisposeBase)val).Dispose();
			}
			Buffer pixelParameters = section.PixelParameters;
			if (pixelParameters != null)
			{
				((DisposeBase)pixelParameters).Dispose();
			}
			section.PixelTextures.Clear();
		}
		((DisposeBase)indexBuffer).Dispose();
	}
}
