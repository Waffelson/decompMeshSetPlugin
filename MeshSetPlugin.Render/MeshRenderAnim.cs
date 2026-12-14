using System;
using System.Collections.Generic;
using SharpDX;

namespace MeshSetPlugin.Render;

public class MeshRenderAnim
{
	public class Keyframe<T>
	{
		public int FrameTime;

		public T Value;
	}

	public class Bone
	{
		public int NameHash;

		public List<Keyframe<Quaternion>> Rotations = new List<Keyframe<Quaternion>>();

		public List<Keyframe<Vector3>> Translations = new List<Keyframe<Vector3>>();

		public List<Keyframe<Vector3>> Scales = new List<Keyframe<Vector3>>();
	}

	private struct InterpolatedValue
	{
		public Nullable Rotation;

		public Nullable Translation;

		public Nullable Scale;

		public int LastRotIndex;

		public int LastTransIndex;

		public int LastScaleIndex;
	}

	private List<Bone> bones = new List<Bone>();

	private InterpolatedValue[] interpolatedValues = null;

	private int frameCount;

	private double currentTime = 0.0;

	private int frame = 0;

	private const float Speed = 1f / 30f;

	public MeshRenderAnim(int inFrameCount)
	{
		frameCount = inFrameCount;
	}

	public void AddBones(IEnumerable<Bone> inBones)
	{
		bones.AddRange(inBones);
		interpolatedValues = new InterpolatedValue[bones.Count];
	}

	public void Update(double deltaTime)
	{
		currentTime += deltaTime;
		if (currentTime > 0.03333333507180214)
		{
			frame++;
			if (frame >= frameCount)
			{
				frame = 0;
			}
			currentTime = 0.0;
		}
		for (int i = 0; i < bones.Count; i++)
		{
			Bone bone = bones[i];
			interpolatedValues[i].Rotation = InterpolateRotation(frame, bone.Rotations, ref interpolatedValues[i].LastRotIndex);
			interpolatedValues[i].Translation = Interpolate(frame, bone.Translations, ref interpolatedValues[i].LastTransIndex);
			interpolatedValues[i].Scale = Interpolate(frame, bone.Scales, ref interpolatedValues[i].LastScaleIndex);
		}
	}

	public void UpdateSkeleton(MeshRenderSkeleton skeleton)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		Vector3 value = default;
		Quaternion value2 = default;
		Vector3 value3 = default;
		foreach (MeshRenderSkeleton.Bone skelBone in skeleton.Bones)
		{
			int num = bones.FindIndex((Bone a) => a.NameHash == skelBone.NameHash);
			if (num != -1)
			{
				Nullable val = interpolatedValues[num].Rotation;
				Nullable val2 = interpolatedValues[num].Translation;
				Nullable val3 = interpolatedValues[num].Scale;
				skelBone.LocalPose.Decompose(ref value, ref value2, ref value3);
				if (!val.HasValue)
				{
					val = value2;
				}
				if (!val2.HasValue)
				{
					val2 = value3;
				}
				if (!val3.HasValue)
				{
					val3 = value;
				}
				int boneId = skeleton.GetBoneId(skelBone.NameHash);
				Nullable localPose = Matrix.Scaling(val3.Value) * Matrix.RotationQuaternion(val.Value) * Matrix.Translation(val2.Value);
				skeleton.UpdateBone(boneId, null, localPose);
			}
		}
	}

	private Nullable Interpolate(int index, List<Keyframe<Vector3>> list, ref int lastIndex)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		GetKeyframes(index, list, out var first, out var second, out var interp, ref lastIndex);
		if (first == null && second == null)
		{
			return null;
		}
		return Vector3.Lerp(first.Value, second.Value, interp);
	}

	private Nullable InterpolateRotation(int index, List<Keyframe<Quaternion>> list, ref int lastIndex)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		GetKeyframes(index, list, out var first, out var second, out var interp, ref lastIndex);
		if (first == null && second == null)
		{
			return null;
		}
		return Quaternion.Slerp(first.Value, second.Value, interp);
	}

	private void GetKeyframes<T>(int index, List<Keyframe<T>> list, out Keyframe<T> first, out Keyframe<T> second, out float interp, ref int lastIndex)
	{
		first = null;
		second = null;
		interp = 0f;
		if (list.Count == 0)
		{
			return;
		}
		if (list.Count == 1)
		{
			first = list[0];
			second = list[0];
			return;
		}
		if (lastIndex > index)
		{
			lastIndex = 0;
		}
		for (int i = lastIndex; i < list.Count; i++)
		{
			if (first == null && list[i].FrameTime > index)
			{
				first = list[i - 1];
				lastIndex = i - 1;
			}
			if (second == null && first != null && list[i].FrameTime > index && list[i].FrameTime > first.FrameTime)
			{
				second = list[i];
			}
			if (first != null && second != null)
			{
				break;
			}
		}
		if (first == null && second == null)
		{
			first = list[list.Count - 2];
			second = list[list.Count - 1];
		}
		interp = (float)(index - first.FrameTime) / (float)(second.FrameTime - first.FrameTime);
	}
}
