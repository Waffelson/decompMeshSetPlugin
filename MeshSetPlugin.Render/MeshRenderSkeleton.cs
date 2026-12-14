using System;
using System.Collections.Generic;
using Frosty.Core.Viewport;
using Frosty.Hash;
using SharpDX;

namespace MeshSetPlugin.Render;

public class MeshRenderSkeleton
{
	public class ExpressionValue<T>
	{
		protected T value;

		public ExpressionValue(T inValue)
		{
			value = inValue;
		}

		public virtual T Evaluate(int hash)
		{
			return value;
		}
	}

	public class BoneQueryExpressionValue : ExpressionValue<Matrix>
	{
		private int WorldTransformHash = Fnv1.HashString("WorldTransform");

		protected MeshRenderSkeleton skeleton;

		protected int boneId;

		public BoneQueryExpressionValue(MeshRenderSkeleton inSkeleton, int inBoneId)
			: base(Matrix.Identity)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			skeleton = inSkeleton;
			boneId = inBoneId;
		}

		public override Matrix Evaluate(int hash)
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			if (hash == WorldTransformHash)
			{
				return skeleton.GetBoneWorldMatrix(boneId);
			}
			return skeleton.GetBone(boneId).LocalPose;
		}
	}

	public class TestRollBoneExpression
	{
		private int WorldTransformHash = Fnv1.HashString("WorldTransform");

		private int ValueHash = Fnv1.HashString("Value");

		private ExpressionValue<Vector3> param1;

		private ExpressionValue<float> param2;

		private ExpressionValue<Matrix> param3;

		private ExpressionValue<Matrix> param4;

		private ExpressionValue<Matrix> param5;

		public TestRollBoneExpression(ExpressionValue<Vector3> inParam1, ExpressionValue<float> inParam2, ExpressionValue<Matrix> inParam3, ExpressionValue<Matrix> inParam4, ExpressionValue<Matrix> inParam5)
		{
			param1 = inParam1;
			param2 = inParam2;
			param3 = inParam3;
			param4 = inParam4;
			param5 = inParam5;
		}

		public Matrix Evaluate(Matrix input)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			Matrix val = input * param3.Evaluate(WorldTransformHash);
			Vector3 val2 = default;
			Quaternion val3 = default;
			Vector3 val4 = default;
			val.Decompose(ref val2, ref val3, ref val4);
			Matrix val5 = param4.Evaluate(WorldTransformHash);
			Vector3 val6 = default;
			Quaternion val7 = default;
			Vector3 val8 = default;
			val5.Decompose(ref val6, ref val7, ref val8);
			val5 = param5.Evaluate(WorldTransformHash);
			Vector3 val9 = default;
			Quaternion val10 = default;
			Vector3 val11 = default;
			val5.Decompose(ref val9, ref val10, ref val11);
			Quaternion val12 = Quaternion.Invert(val10);
			Quaternion val13 = val7 * val12;
			Vector3 val14 = SharpDXUtils.ExtractEulerAngles(SharpDXUtils.FromQuaternion(val13)) * new Vector3((float)Math.PI / 180f);
			Vector3 val15 = val14 * param1.Evaluate(ValueHash);
			Vector3 val16 = val15 + new Vector3(0f, 0f, param2.Evaluate(ValueHash));
			Quaternion val17 = Quaternion.Normalize(SharpDXUtils.CreateFromEulerAngles(val16.X, val16.Y, val16.Z));
			Quaternion val18 = val17 * val10;
			return Matrix.Scaling(val2) * Matrix.RotationQuaternion(val18) * Matrix.Translation(val4);
		}
	}

	public class Bone
	{
		public int NameHash;

		public Matrix ModelPose;

		public Matrix LocalPose;

		public int ParentBoneId;

		public bool IsProcedural;
	}

	private List<Bone> bones = new List<Bone>();

	private int proceduralBoneIndex = -1;

	private Dictionary<int, TestRollBoneExpression> expressions = new Dictionary<int, TestRollBoneExpression>();

	public int BoneCount => proceduralBoneIndex;

	public IEnumerable<Bone> Bones => bones;

	public void AddExpression(int boneId, TestRollBoneExpression expr)
	{
		expressions.Add(boneId, expr);
	}

	public void AddBone(Bone bone)
	{
		bones.Add(bone);
		if (bone.IsProcedural && proceduralBoneIndex == -1)
		{
			proceduralBoneIndex = bones.Count - 1;
		}
	}

	public Matrix GetBoneWorldMatrix(int idx)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (idx >= bones.Count)
		{
			return Matrix.Identity;
		}
		Matrix val = bones[idx].LocalPose;
		while (idx != -1)
		{
			idx = bones[idx].ParentBoneId;
			if (idx != -1)
			{
				val *= bones[idx].LocalPose;
			}
		}
		return val;
	}

	public Matrix GetBoneMatrix(int idx)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (idx >= bones.Count)
		{
			return Matrix.Identity;
		}
		Matrix modelPose = bones[idx].ModelPose;
		Matrix val = GetBoneWorldMatrix(idx);
		if (expressions.ContainsKey(idx))
		{
			val = expressions[idx].Evaluate(bones[idx].LocalPose);
		}
		return modelPose * val;
	}

	public Bone GetBone(int boneId)
	{
		return bones[boneId];
	}

	public int GetBoneId(int nameHash)
	{
		return bones.FindIndex((Bone a) => a.NameHash == nameHash);
	}

	public void UpdateBone(int boneId, Nullable modelPose = null, Nullable localPose = null)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (boneId < bones.Count)
		{
			if (modelPose.HasValue)
			{
				bones[boneId].ModelPose = modelPose.Value;
			}
			if (localPose.HasValue)
			{
				bones[boneId].LocalPose = localPose.Value;
			}
		}
	}

	public void UpdateBone(string boneName, Nullable modelPose = null, Nullable localPose = null)
	{
		int hash = Fnv1.HashString(boneName);
		int num = bones.FindIndex((Bone a) => a.NameHash == hash);
		if (num != -1)
		{
			UpdateBone(num, modelPose, localPose);
		}
	}
}
