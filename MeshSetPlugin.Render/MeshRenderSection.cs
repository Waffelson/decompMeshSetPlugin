using System.Collections.Generic;
using Frosty.Core.Viewport;
using MeshSetPlugin.Resources;
using SharpDX;
using SharpDX.Direct3D;
using SharpDX.Direct3D11;

namespace MeshSetPlugin.Render;

public class MeshRenderSection
{
	public ShaderPermutation Permutation;

	public MeshRenderSkeleton Skeleton;

	public Buffer VertexParameters;

	public Buffer PixelParameters;

	public Buffer[] VertexBuffers;

	public VertexBufferBinding[] VertexBufferBindings;

	public List<ShaderResourceView> VertexTextures = new List<ShaderResourceView>();

	public List<SamplerState> VertexSamplers = new List<SamplerState>();

	public List<ShaderResourceView> PixelTextures = new List<ShaderResourceView>();

	public MeshSetSection MeshSection;

	public int StartIndex;

	public int VertexOffset;

	public int PrimitiveCount;

	public PrimitiveTopology PrimitiveType;

	public int VertexStride;

	public bool IsFallback;

	public bool IsSelected;

	public bool IsVisible = true;

	public List<uint> BoneIndices = new List<uint>();

	public string DebugName => MeshSection.Name;

	public void SetState(DeviceContext context, MeshRenderPath renderPath)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Invalid comparison between Unknown and I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (Permutation.IsSkinned)
		{
			List<Matrix> list = new List<Matrix>();
			for (int i = 0; i < BoneIndices.Count; i++)
			{
				int num = (int)BoneIndices[i];
				if ((BoneIndices[i] & 0x8000) != 0)
				{
					num = (num & 0x7FFF) + Skeleton.BoneCount;
				}
				while (i >= list.Count)
				{
					list.Add(Matrix.Identity);
				}
				if (num != -1)
				{
					list[i] = Skeleton.GetBoneMatrix(num);
				}
			}
			Permutation.boneBuffer.Update(context, Skeleton.BoneCount, list.ToArray());
		}
		Permutation.SetState(context, renderPath);
		context.InputAssembler.PrimitiveTopology = PrimitiveType;
		context.InputAssembler.SetVertexBuffers(0, VertexBufferBindings);
		if ((int)renderPath != 2)
		{
			((CommonShaderStage)context.PixelShader).SetShaderResources(1, PixelTextures.ToArray());
			((CommonShaderStage)context.PixelShader).SetConstantBuffer(2, PixelParameters);
		}
	}

	public void Draw(DeviceContext context)
	{
		context.DrawIndexed(PrimitiveCount * 3, StartIndex, 0);
	}
}
