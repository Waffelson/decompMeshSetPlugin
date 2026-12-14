#define DEBUG
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Frosty.Hash;
using FrostySdk;
using FrostySdk.IO;
using FrostySdk.Managers;
using FrostySdk.Resources;

namespace MeshSetPlugin.Resources;

public class MeshSet : Resource
{
	public const int MaxLodCount = 6;

	private TangentSpaceCompressionType m_tangentSpaceCompressionType;

	private AxisAlignedBox m_boundingBox;

	private string m_fullname;

	private string m_name;

	private uint m_nameHash;

	private MeshType m_meshType;

	private MeshSetLayoutFlags m_flags;

	private ushort[] m_lodFadeDistanceFactors = new ushort[12];

	private uint[] m_unknownUInts = new uint[4];

	private short m_shaderDrawOrder;

	private short m_shaderDrawOrderUserSlot;

	private short m_shaderDrawOrderSubOrder;

	private List<MeshSetLod> m_lods = new List<MeshSetLod>();

	private ushort m_unknownUShort;

	private uint m_bonePartCount;

	private uint m_boneCount;

	private List<ushort> m_boneIndices = new List<ushort>();

	private List<AxisAlignedBox> m_boneBoundingBoxes = new List<AxisAlignedBox>();

	private List<AxisAlignedBox> m_partBoundingBoxes = new List<AxisAlignedBox>();

	private List<LinearTransform> m_partTransforms = new List<LinearTransform>();

	private byte[] m_unknownbfv;

	public TangentSpaceCompressionType TangentSpaceCompressionType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_tangentSpaceCompressionType;
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			m_tangentSpaceCompressionType = value;
			foreach (MeshSetLod lod in m_lods)
			{
				foreach (MeshSetSection section in lod.Sections)
				{
					section.TangentSpaceCompressionType = value;
				}
			}
		}
	}

	public AxisAlignedBox BoundingBox => m_boundingBox;

	public List<MeshSetLod> Lods => m_lods;

	public MeshType Type
	{
		get
		{
			return m_meshType;
		}
		set
		{
			m_meshType = value;
		}
	}

	public MeshSetLayoutFlags Flags => m_flags;

	public string FullName
	{
		get
		{
			return m_fullname;
		}
		set
		{
			m_fullname = value.ToLower();
			m_nameHash = (uint)Fnv1.HashString(m_fullname);
			int num = m_fullname.LastIndexOf('/');
			m_name = ((num != -1) ? m_fullname.Substring(num + 1) : "");
		}
	}

	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value.ToLower();
			int num = m_fullname.LastIndexOf('/');
			m_fullname = ((num != -1) ? m_fullname.Substring(0, num + 1) : "") + m_name;
			m_nameHash = (uint)Fnv1.HashString(m_fullname);
		}
	}

	public uint NameHash
	{
		get
		{
			return m_nameHash;
		}
		set
		{
			m_nameHash = value;
		}
	}

	public int HeaderSize => BitConverter.ToUInt16(base.resMeta, 12);

	public static bool HasNewPartBoneLayout
	{
		get
		{
			switch (ProfilesLibrary.DataVersion)
			{
			case 20160927:
			case 20170321:
			case 20170929:
			case 20171110:
			case 20171117:
			case 20180807:
			case 20180914:
			case 20181207:
			case 20190729:
			case 20190905:
			case 20190911:
			case 20191101:
			case 20201001:
				return true;
			default:
				return false;
			}
		}
	}

	public override void Read(NativeReader reader, AssetManager am, ResAssetEntry entry, ModifiedResource modifiedData)
	{
		((Resource)this).Read(reader, am, entry, modifiedData);
		m_boundingBox = reader.ReadAxisAlignedBox();
		List<long> list = new List<long>();
		for (int i = 0; i < 6; i++)
		{
			list.Add(reader.ReadLong((Endian)0));
		}
		ProfileVersion[] array = new ProfileVersion[4];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E.EEEAAF97E9979251E4F10B30DEA8A57EF099330485CDA66C74496A146BDE7622));
		if (!ProfilesLibrary.IsLoaded(array))
		{
			reader.ReadLong((Endian)0);
		}
		long position = reader.ReadLong((Endian)0);
		long position2 = reader.ReadLong((Endian)0);
		m_nameHash = reader.ReadUInt((Endian)0);
		m_meshType = (MeshType)reader.ReadUInt((Endian)0);
		ProfileVersion[] array2 = new ProfileVersion[9];
		RuntimeHelpers.InitializeArray(array2, __ldtoken(_003CPrivateImplementationDetails_003E._4BB994A9332267D2F540FFB63A125092A0314D39F2573DD77054505C9A0D3B6A));
		if (!ProfilesLibrary.IsLoaded(array2))
		{
			for (int j = 0; j < 12; j++)
			{
				m_lodFadeDistanceFactors[j] = reader.ReadUShort((Endian)0);
			}
		}
		ProfileVersion[] array3 = new ProfileVersion[6];
		RuntimeHelpers.InitializeArray(array3, __ldtoken(_003CPrivateImplementationDetails_003E._7C7646610818F57A3769345FF582D5A3F342C701B855AA201F7D9337940550BB));
		if (ProfilesLibrary.IsLoaded(array3))
		{
			m_flags = (MeshSetLayoutFlags)reader.ReadULong((Endian)0);
		}
		else
		{
			m_flags = (MeshSetLayoutFlags)reader.ReadUInt((Endian)0);
		}
		if (HasNewPartBoneLayout)
		{
			m_shaderDrawOrder = reader.ReadByte();
			m_shaderDrawOrderUserSlot = reader.ReadByte();
			m_shaderDrawOrderSubOrder = reader.ReadShort((Endian)0);
		}
		if (ProfilesLibrary.IsLoaded(new ProfileVersion[2]
		{
			(ProfileVersion)20171210,
			(ProfileVersion)20190729
		}))
		{
			m_unknownUShort = reader.ReadUShort((Endian)0);
		}
		ushort num = reader.ReadUShort((Endian)0);
		ushort num2 = reader.ReadUShort((Endian)0);
		if (m_meshType != MeshType.MeshType_Rigid && HasNewPartBoneLayout)
		{
			if (m_meshType == MeshType.MeshType_Skinned)
			{
				m_boneCount = reader.ReadUShort((Endian)0);
				if (ProfilesLibrary.IsLoaded(new ProfileVersion[1] { (ProfileVersion)20190729 }))
				{
					m_bonePartCount = reader.ReadUInt((Endian)0);
				}
				else
				{
					m_bonePartCount = reader.ReadUShort((Endian)0);
				}
				if (m_boneCount != 0 || m_bonePartCount != 0)
				{
					long num3 = reader.ReadLong((Endian)0);
					long num4 = reader.ReadLong((Endian)0);
					long position3 = reader.Position;
					if (num3 != 0)
					{
						reader.Position = num3;
						for (int k = 0; k < m_bonePartCount; k++)
						{
							m_boneIndices.Add(reader.ReadUShort((Endian)0));
						}
					}
					if (num4 != 0)
					{
						reader.Position = num4;
						for (int l = 0; l < m_bonePartCount; l++)
						{
							m_boneBoundingBoxes.Add(reader.ReadAxisAlignedBox());
						}
					}
					reader.Position = position3;
				}
			}
			else
			{
				m_bonePartCount = reader.ReadUShort((Endian)0);
				if (ProfilesLibrary.IsLoaded(new ProfileVersion[1] { (ProfileVersion)20190729 }))
				{
					m_boneCount = reader.ReadUInt((Endian)0);
				}
				else
				{
					m_boneCount = reader.ReadUShort((Endian)0);
				}
				if (m_boneCount != 0 || m_bonePartCount != 0)
				{
					long num5 = reader.ReadLong((Endian)0);
					long num6 = reader.ReadLong((Endian)0);
					long position4 = reader.Position;
					if (num5 != 0)
					{
						reader.Position = num5;
						for (int m = 0; m < m_bonePartCount; m++)
						{
							m_partTransforms.Add(reader.ReadLinearTransform());
						}
					}
					if (num6 != 0)
					{
						reader.Position = num6;
						for (int n = 0; n < m_bonePartCount; n++)
						{
							m_partBoundingBoxes.Add(reader.ReadAxisAlignedBox());
						}
					}
					reader.Position = position4;
				}
			}
		}
		reader.Pad(16);
		if (ProfilesLibrary.IsLoaded(new ProfileVersion[1] { (ProfileVersion)20180628 }))
		{
			m_unknownbfv = reader.ReadBytes(16);
		}
		int sectionIndex = 0;
		for (int num7 = 0; num7 < num; num7++)
		{
			Debug.Assert(reader.Position == list[num7]);
			m_lods.Add(new MeshSetLod(reader, am, ref sectionIndex));
			if (HasNewPartBoneLayout)
			{
				m_lods[num7].SetParts(m_partTransforms, m_partBoundingBoxes);
			}
		}
		reader.Pad(16);
		reader.Position = position;
		m_fullname = reader.ReadNullTerminatedString();
		reader.Position = position2;
		m_name = reader.ReadNullTerminatedString();
		ProfileVersion[] array4 = new ProfileVersion[4];
		RuntimeHelpers.InitializeArray(array4, __ldtoken(_003CPrivateImplementationDetails_003E.BAABBF7A0583D7C94A68376F55F3847A77D240CBD1A14161FBBAF9542387B320));
		if (ProfilesLibrary.IsLoaded(array4))
		{
			reader.Pad(16);
			foreach (MeshSetLod lod in m_lods)
			{
				foreach (MeshSetSection section in lod.Sections)
				{
					if (section.HasUnknown)
					{
						reader.Position += section.VertexCount * 4;
					}
				}
			}
			reader.Pad(16);
			List<int> list2 = new List<int>();
			foreach (MeshSetLod lod2 in m_lods)
			{
				foreach (MeshSetSection section2 in lod2.Sections)
				{
					if (section2.HasUnknown2)
					{
						int num8 = 0;
						for (int num9 = 0; num9 < section2.VertexCount; num9++)
						{
							num8 += reader.ReadUShort((Endian)0);
						}
						list2.Add(num8);
					}
				}
			}
			reader.Pad(16);
			foreach (MeshSetLod lod3 in m_lods)
			{
				foreach (MeshSetSection section3 in lod3.Sections)
				{
					if (section3.HasUnknown3)
					{
						reader.Position += list2[0] * 2;
						list2.RemoveAt(0);
					}
				}
			}
		}
		uint num10 = BitConverter.ToUInt32(base.resMeta, 0);
		uint num11 = BitConverter.ToUInt32(base.resMeta, 4);
		if (num10 == 0 || num11 == 0)
		{
			return;
		}
		reader.Position = num10;
		foreach (MeshSetLod lod4 in m_lods)
		{
			lod4.ReadInlineData(reader);
		}
	}

	public unsafe override byte[] SaveBytes()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		MeshContainer meshContainer = new MeshContainer();
		PreProcess(meshContainer);
		NativeWriter val = new NativeWriter((Stream)new MemoryStream(), false, false);
		try
		{
			Process(val, meshContainer);
			uint num = (uint)val.Position;
			uint num2 = 0u;
			uint num3 = 0u;
			foreach (MeshSetLod lod in m_lods)
			{
				if (lod.ChunkId == Guid.Empty)
				{
					((BinaryWriter)(object)val).Write(lod.InlineData);
					val.WritePadding((byte)16);
				}
			}
			num2 = (uint)(val.Position - num);
			meshContainer.FixupRelocPtrs(val);
			meshContainer.WriteRelocTable(val);
			num3 = (uint)(val.Position - num - num2);
			fixed (byte* ptr = &base.resMeta[0])
			{
				*(uint*)ptr = num;
				((int*)ptr)[1] = (int)num2;
				((int*)ptr)[2] = (int)num3;
			}
			return val.ToByteArray();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void PreProcess(MeshContainer meshContainer)
	{
		uint inInlineDataOffset = 0u;
		int num = 0;
		foreach (MeshSetLod lod in m_lods)
		{
			lod.PreProcess(meshContainer, ref inInlineDataOffset, num++);
		}
		foreach (MeshSetLod lod2 in m_lods)
		{
			meshContainer.AddRelocPtr("LOD", lod2);
		}
		meshContainer.AddString(m_fullname, m_fullname.Replace(m_name, ""), ignoreNull: true);
		meshContainer.AddString(m_name, m_name);
		if (!HasNewPartBoneLayout)
		{
			return;
		}
		if (m_meshType == MeshType.MeshType_Skinned)
		{
			if (m_boneIndices.Count != 0)
			{
				meshContainer.AddRelocPtr("BONEINDICES", m_boneIndices);
			}
			if (m_boneBoundingBoxes.Count != 0)
			{
				meshContainer.AddRelocPtr("BONEBBOXES", m_boneBoundingBoxes);
			}
		}
		else if (m_meshType == MeshType.MeshType_Composite)
		{
			if (m_partTransforms.Count != 0)
			{
				meshContainer.AddRelocPtr("PARTTRANSFORMS", m_partTransforms);
			}
			if (m_partBoundingBoxes.Count != 0)
			{
				meshContainer.AddRelocPtr("PARTBBOXES", m_partBoundingBoxes);
			}
		}
	}

	private void Process(NativeWriter writer, MeshContainer meshContainer)
	{
		writer.Write(m_boundingBox);
		for (int i = 0; i < 6; i++)
		{
			if (i < m_lods.Count)
			{
				meshContainer.WriteRelocPtr("LOD", m_lods[i], writer);
			}
			else
			{
				((BinaryWriter)(object)writer).Write(0uL);
			}
		}
		ProfileVersion[] array = new ProfileVersion[4];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E.EEEAAF97E9979251E4F10B30DEA8A57EF099330485CDA66C74496A146BDE7622));
		if (!ProfilesLibrary.IsLoaded(array))
		{
			((BinaryWriter)(object)writer).Write(0L);
		}
		meshContainer.WriteRelocPtr("STR", m_fullname, writer);
		meshContainer.WriteRelocPtr("STR", m_name, writer);
		((BinaryWriter)(object)writer).Write(m_nameHash);
		((BinaryWriter)(object)writer).Write((uint)m_meshType);
		ProfileVersion[] array2 = new ProfileVersion[9];
		RuntimeHelpers.InitializeArray(array2, __ldtoken(_003CPrivateImplementationDetails_003E._4BB994A9332267D2F540FFB63A125092A0314D39F2573DD77054505C9A0D3B6A));
		if (!ProfilesLibrary.IsLoaded(array2))
		{
			for (int j = 0; j < 12; j++)
			{
				((BinaryWriter)(object)writer).Write(m_lodFadeDistanceFactors[j]);
			}
		}
		ProfileVersion[] array3 = new ProfileVersion[6];
		RuntimeHelpers.InitializeArray(array3, __ldtoken(_003CPrivateImplementationDetails_003E._7C7646610818F57A3769345FF582D5A3F342C701B855AA201F7D9337940550BB));
		if (ProfilesLibrary.IsLoaded(array3))
		{
			((BinaryWriter)(object)writer).Write((ulong)m_flags);
		}
		else
		{
			((BinaryWriter)(object)writer).Write((uint)m_flags);
		}
		if (HasNewPartBoneLayout)
		{
			((BinaryWriter)(object)writer).Write((byte)m_shaderDrawOrder);
			((BinaryWriter)(object)writer).Write((byte)m_shaderDrawOrderUserSlot);
			((BinaryWriter)(object)writer).Write(m_shaderDrawOrderSubOrder);
		}
		if (ProfilesLibrary.IsLoaded(new ProfileVersion[2]
		{
			(ProfileVersion)20171210,
			(ProfileVersion)20190729
		}))
		{
			((BinaryWriter)(object)writer).Write(m_unknownUShort);
		}
		((BinaryWriter)(object)writer).Write((ushort)m_lods.Count);
		ushort num = 0;
		foreach (MeshSetLod lod in m_lods)
		{
			num += (ushort)lod.Sections.Count;
		}
		((BinaryWriter)(object)writer).Write(num);
		if (m_meshType != MeshType.MeshType_Rigid && HasNewPartBoneLayout)
		{
			if (m_meshType == MeshType.MeshType_Skinned)
			{
				((BinaryWriter)(object)writer).Write((ushort)m_boneCount);
				if (ProfilesLibrary.IsLoaded(new ProfileVersion[1] { (ProfileVersion)20190729 }))
				{
					((BinaryWriter)(object)writer).Write(m_bonePartCount);
				}
				else
				{
					((BinaryWriter)(object)writer).Write((ushort)m_bonePartCount);
				}
				if (m_boneCount != 0 || m_bonePartCount != 0)
				{
					if (m_boneIndices.Count != 0)
					{
						meshContainer.WriteRelocPtr("BONEINDICES", m_boneIndices, writer);
					}
					else
					{
						((BinaryWriter)(object)writer).Write(0L);
					}
					if (m_boneBoundingBoxes.Count != 0)
					{
						meshContainer.WriteRelocPtr("BONEBBOXES", m_boneBoundingBoxes, writer);
					}
					else
					{
						((BinaryWriter)(object)writer).Write(0L);
					}
				}
			}
			else
			{
				((BinaryWriter)(object)writer).Write((ushort)m_bonePartCount);
				if (ProfilesLibrary.IsLoaded(new ProfileVersion[1] { (ProfileVersion)20190729 }))
				{
					((BinaryWriter)(object)writer).Write(m_boneCount);
				}
				else
				{
					((BinaryWriter)(object)writer).Write((ushort)m_boneCount);
				}
				if (m_boneCount != 0 || m_bonePartCount != 0)
				{
					if (m_partTransforms.Count != 0)
					{
						meshContainer.WriteRelocPtr("PARTTRANSFORMS", m_partTransforms, writer);
					}
					else
					{
						((BinaryWriter)(object)writer).Write(0L);
					}
					if (m_partBoundingBoxes.Count != 0)
					{
						meshContainer.WriteRelocPtr("PARTBBOXES", m_partBoundingBoxes, writer);
					}
					else
					{
						((BinaryWriter)(object)writer).Write(0L);
					}
				}
			}
		}
		writer.WritePadding((byte)16);
		if (ProfilesLibrary.IsLoaded(new ProfileVersion[1] { (ProfileVersion)20180628 }))
		{
			((BinaryWriter)(object)writer).Write(m_unknownbfv);
		}
		Debug.Assert(writer.Position == HeaderSize);
		int num2 = 0;
		foreach (MeshSetLod lod2 in m_lods)
		{
			meshContainer.AddOffset("LOD", lod2, writer);
			lod2.Process(writer, meshContainer, num2++);
		}
		foreach (MeshSetLod lod3 in m_lods)
		{
			meshContainer.AddOffset("SECTION", lod3.Sections, writer);
			foreach (MeshSetSection section in lod3.Sections)
			{
				section.Process(writer, meshContainer);
			}
		}
		writer.WritePadding((byte)16);
		foreach (MeshSetLod lod4 in m_lods)
		{
			foreach (MeshSetSection section2 in lod4.Sections)
			{
				if (section2.BoneList.Count <= 0)
				{
					continue;
				}
				meshContainer.AddOffset("BONELIST", section2.BoneList, writer);
				foreach (ushort bone in section2.BoneList)
				{
					((BinaryWriter)(object)writer).Write(bone);
				}
			}
		}
		writer.WritePadding((byte)16);
		meshContainer.WriteStrings(writer);
		writer.WritePadding((byte)16);
		foreach (MeshSetLod lod5 in m_lods)
		{
			foreach (List<byte> categorySubsetIndex in lod5.CategorySubsetIndices)
			{
				meshContainer.AddOffset("SUBSET", categorySubsetIndex, writer);
				((BinaryWriter)(object)writer).Write(categorySubsetIndex.ToArray());
			}
		}
		writer.WritePadding((byte)16);
		num2 = 0;
		foreach (MeshSetLod lod6 in m_lods)
		{
			if (m_meshType == MeshType.MeshType_Skinned)
			{
				meshContainer.AddOffset("BONES", lod6.BoneIndexArray, writer);
				foreach (uint item in lod6.BoneIndexArray)
				{
					((BinaryWriter)(object)writer).Write(item);
				}
				if (lod6.BoneShortNameArray.Count != 0 && !HasNewPartBoneLayout)
				{
					meshContainer.AddOffset("BONESNAMES", lod6.BoneShortNameArray, writer);
					foreach (uint item2 in lod6.BoneShortNameArray)
					{
						((BinaryWriter)(object)writer).Write(item2);
					}
				}
			}
			else if (m_meshType == MeshType.MeshType_Composite)
			{
				if (!HasNewPartBoneLayout)
				{
					if (lod6.PartBoundingBoxes.Count != 0)
					{
						meshContainer.AddOffset("PARTBBOXES" + num2, lod6.PartBoundingBoxes, writer);
						foreach (AxisAlignedBox partBoundingBox in m_partBoundingBoxes)
						{
							writer.Write(partBoundingBox);
						}
						writer.WritePadding((byte)16);
					}
					if (lod6.PartTransforms.Count != 0)
					{
						meshContainer.AddOffset("PARTTRANSFORMS" + num2, lod6.PartTransforms, writer);
						foreach (LinearTransform partTransform in m_partTransforms)
						{
							writer.Write(partTransform);
						}
						writer.WritePadding((byte)16);
					}
				}
				if (lod6.PartIndices.Count != 0)
				{
					meshContainer.AddOffset("PARTINDICES" + num2, lod6.PartIndices, writer);
					foreach (List<int> partIndex in lod6.PartIndices)
					{
						byte[] array4 = new byte[24];
						for (int k = 0; k < partIndex.Count; k++)
						{
							int num3 = partIndex[k] / 8;
							array4[num3] |= (byte)(1 << partIndex[k] % 8);
						}
						((BinaryWriter)(object)writer).Write(array4);
					}
					writer.WritePadding((byte)16);
				}
			}
			num2++;
		}
		writer.WritePadding((byte)16);
		if (!HasNewPartBoneLayout)
		{
			return;
		}
		if (m_meshType == MeshType.MeshType_Skinned)
		{
			if (m_boneIndices.Count != 0)
			{
				meshContainer.AddOffset("BONEINDICES", m_boneIndices, writer);
				foreach (ushort boneIndex in m_boneIndices)
				{
					((BinaryWriter)(object)writer).Write(boneIndex);
				}
				writer.WritePadding((byte)16);
			}
			if (m_boneBoundingBoxes.Count == 0)
			{
				return;
			}
			meshContainer.AddOffset("BONEBBOXES", m_boneBoundingBoxes, writer);
			foreach (AxisAlignedBox boneBoundingBox in m_boneBoundingBoxes)
			{
				writer.Write(boneBoundingBox);
			}
			writer.WritePadding((byte)16);
		}
		else
		{
			if (m_meshType != MeshType.MeshType_Composite)
			{
				return;
			}
			if (m_partTransforms.Count != 0)
			{
				meshContainer.AddOffset("PARTTRANSFORMS", m_partTransforms, writer);
				foreach (LinearTransform partTransform2 in m_partTransforms)
				{
					writer.Write(partTransform2);
				}
				writer.WritePadding((byte)16);
			}
			if (m_partBoundingBoxes.Count == 0)
			{
				return;
			}
			meshContainer.AddOffset("PARTBBOXES", m_partBoundingBoxes, writer);
			foreach (AxisAlignedBox partBoundingBox2 in m_partBoundingBoxes)
			{
				writer.Write(partBoundingBox2);
			}
			writer.WritePadding((byte)16);
		}
	}

	public void ClearPartData()
	{
		m_partTransforms.Clear();
		m_partBoundingBoxes.Clear();
	}

	public void SetParts(List<AxisAlignedBox> inPartBoundingBoxes, List<LinearTransform> inPartTransforms)
	{
		m_partBoundingBoxes = inPartBoundingBoxes;
		m_partTransforms = inPartTransforms;
	}
}
