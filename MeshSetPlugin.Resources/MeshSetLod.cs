using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Frosty.Hash;
using FrostySdk;
using FrostySdk.IO;
using FrostySdk.Managers;

namespace MeshSetPlugin.Resources;

public class MeshSetLod
{
	[StructLayout(LayoutKind.Explicit)]
	private struct IndexBufferFormatStruct
	{
		[FieldOffset(0)]
		public int format;

		[FieldOffset(0)]
		public IndexBufferFormat formatEnum;
	}

	private MeshType m_meshType;

	private uint m_maxInstances;

	private uint m_unknownUInt;

	private MeshLayoutFlags m_flags;

	private IndexBufferFormatStruct m_indexBufferFormat;

	private uint m_indexBufferSize;

	private uint m_vertexBufferSize;

	private int m_adjacencyBufferSize;

	private Guid m_chunkId;

	private string m_shaderDebugName;

	private string m_name;

	private string m_shortName;

	private uint m_nameHash;

	private List<MeshSetSection> m_sections = new List<MeshSetSection>();

	private int m_sectionCount;

	private List<List<byte>> m_subsetCategories = new List<List<byte>>();

	private List<uint> m_boneIndexArray = new List<uint>();

	private List<uint> m_boneShortNameArray = new List<uint>();

	private List<AxisAlignedBox> m_partBoundingBoxes = new List<AxisAlignedBox>();

	private List<LinearTransform> m_partTransforms = new List<LinearTransform>();

	private List<List<int>> m_partIndices = new List<List<int>>();

	private byte[] m_inlineData;

	private uint m_inlineDataOffset;

	private byte[] m_adjacencyData;

	private bool m_hasBoneShortNames;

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

	public List<MeshSetSection> Sections => m_sections;

	public int SectionCount
	{
		get
		{
			return m_sectionCount;
		}
		set
		{
			m_sectionCount = value;
		}
	}

	public MeshLayoutFlags Flags => m_flags;

	public int IndexUnitSize
	{
		get
		{
			ProfileVersion[] array = new ProfileVersion[4];
			RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._2D4E88F88F0326DF1C8BAF22A20F40B98C37B3F52B4E9B18B4A7FDAFAA05AF23));
			if (ProfilesLibrary.IsLoaded(array))
			{
				return (m_indexBufferFormat.formatEnum == IndexBufferFormat.IndexBufferFormat_16Bit) ? 16 : 32;
			}
			int num = (int)Enum.Parse(TypeLibrary.GetType("RenderFormat"), "RenderFormat_R32_UINT");
			return (m_indexBufferFormat.format == num) ? 32 : 16;
		}
	}

	public uint IndexBufferSize
	{
		get
		{
			return m_indexBufferSize;
		}
		set
		{
			m_indexBufferSize = value;
		}
	}

	public uint VertexBufferSize
	{
		get
		{
			return m_vertexBufferSize;
		}
		set
		{
			m_vertexBufferSize = value;
		}
	}

	public int AdjacencyBufferSize => m_adjacencyBufferSize;

	public Guid ChunkId
	{
		get
		{
			return m_chunkId;
		}
		set
		{
			m_chunkId = value;
		}
	}

	public string FullName
	{
		get
		{
			return m_shaderDebugName;
		}
		set
		{
			m_shaderDebugName = value + m_shortName.Substring(m_shortName.LastIndexOf("_"));
			m_name = value + m_shortName.Substring(m_shortName.LastIndexOf("_"));
			m_shortName = value.Substring(value.LastIndexOf("/") + 1) + m_shortName.Substring(m_shortName.LastIndexOf("_"));
			m_nameHash = (uint)Fnv1.HashString(m_name);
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
			m_shaderDebugName = "Mesh:" + value + m_shortName.Substring(m_shortName.LastIndexOf("_"));
			m_name = value + m_shortName.Substring(m_shortName.LastIndexOf("_"));
			m_shortName = value.Substring(value.LastIndexOf("/") + 1) + m_shortName.Substring(m_shortName.LastIndexOf("_"));
			m_nameHash = (uint)Fnv1.HashString(m_name);
		}
	}

	public string ShortName
	{
		get
		{
			return m_shortName;
		}
		set
		{
			m_shortName = value + m_shortName.Substring(m_shortName.LastIndexOf("_"));
			m_name = m_name.Substring(0, m_name.LastIndexOf("/") + 1) + m_shortName;
			m_shaderDebugName = "Mesh:" + m_name;
			m_nameHash = (uint)Fnv1.HashString(m_name);
		}
	}

	public int BoneCount => m_boneIndexArray.Count;

	public List<uint> BoneIndexArray => m_boneIndexArray;

	public List<uint> BoneShortNameArray => m_boneShortNameArray;

	public int PartCount => m_partBoundingBoxes.Count;

	public List<AxisAlignedBox> PartBoundingBoxes => m_partBoundingBoxes;

	public List<LinearTransform> PartTransforms => m_partTransforms;

	public List<List<int>> PartIndices => m_partIndices;

	public byte[] InlineData => m_inlineData;

	public List<List<byte>> CategorySubsetIndices => m_subsetCategories;

	public int MaxCategories
	{
		get
		{
			int dataVersion = ProfilesLibrary.DataVersion;
			int num = dataVersion;
			if (num == 20131115 || num == 20140225 || (uint)(num - 20141117) <= 1u)
			{
				return 4;
			}
			return 5;
		}
	}

	public bool HasAdjacencyInMesh
	{
		get
		{
			switch (ProfilesLibrary.DataVersion)
			{
			case 20131115:
			case 20140225:
			case 20141117:
			case 20141118:
			case 20160607:
			case 20161021:
			case 20171117:
			case 20180628:
			case 20201001:
				return true;
			default:
				return false;
			}
		}
	}

	public MeshSetLod(NativeReader reader, AssetManager am, ref int sectionIndex)
	{
		m_meshType = (MeshType)reader.ReadUInt((Endian)0);
		m_maxInstances = reader.ReadUInt((Endian)0);
		if (ProfilesLibrary.IsLoaded(new ProfileVersion[1] { (ProfileVersion)20181207 }))
		{
			m_unknownUInt = reader.ReadUInt((Endian)0);
		}
		m_sectionCount = reader.ReadInt((Endian)0);
		long position = reader.ReadLong((Endian)0);
		long position2 = reader.Position;
		reader.Position = position;
		for (int i = 0; i < m_sectionCount; i++)
		{
			m_sections.Add(new MeshSetSection(reader, am, sectionIndex++));
		}
		reader.Position = position2;
		for (int j = 0; j < MaxCategories; j++)
		{
			int num = reader.ReadInt((Endian)0);
			long position3 = reader.ReadLong((Endian)0);
			m_subsetCategories.Add(new List<byte>());
			position2 = reader.Position;
			reader.Position = position3;
			for (int k = 0; k < num; k++)
			{
				m_subsetCategories[j].Add(reader.ReadByte());
			}
			reader.Position = position2;
		}
		if (ProfilesLibrary.IsLoaded(new ProfileVersion[2]
		{
			(ProfileVersion)20170929,
			(ProfileVersion)20180807
		}))
		{
			m_unknownUInt = reader.ReadUInt((Endian)0);
		}
		m_flags = (MeshLayoutFlags)reader.ReadUInt((Endian)0);
		ProfileVersion[] array = new ProfileVersion[4];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._7198438B32F1E6D39BADD317B801381AC634B323E5BA98B960646ED1A998C499));
		if (!ProfilesLibrary.IsLoaded(array))
		{
			m_indexBufferFormat.format = reader.ReadInt((Endian)0);
		}
		else
		{
			m_indexBufferFormat.formatEnum = (IndexBufferFormat)reader.ReadInt((Endian)0);
		}
		m_indexBufferSize = reader.ReadUInt((Endian)0);
		m_vertexBufferSize = reader.ReadUInt((Endian)0);
		if (HasAdjacencyInMesh)
		{
			m_adjacencyBufferSize = reader.ReadInt((Endian)0);
			m_adjacencyData = new byte[m_adjacencyBufferSize];
		}
		m_chunkId = reader.ReadGuid((Endian)0);
		m_inlineDataOffset = reader.ReadUInt((Endian)0);
		long position4 = 0L;
		if (HasAdjacencyInMesh)
		{
			position4 = reader.ReadLong((Endian)0);
		}
		long position5 = reader.ReadLong((Endian)0);
		long position6 = reader.ReadLong((Endian)0);
		long position7 = reader.ReadLong((Endian)0);
		m_nameHash = reader.ReadUInt((Endian)0);
		reader.ReadLong((Endian)0);
		uint num2 = 0u;
		long num3 = 0L;
		long num4 = 0L;
		long num5 = 0L;
		if (MeshSet.HasNewPartBoneLayout)
		{
			if (m_meshType == MeshType.MeshType_Skinned)
			{
				num2 = reader.ReadUInt((Endian)0);
				num3 = reader.ReadLong((Endian)0);
			}
			else if (m_meshType == MeshType.MeshType_Composite)
			{
				num5 = reader.ReadLong((Endian)0);
			}
		}
		else
		{
			num2 = reader.ReadUInt((Endian)0);
			if (m_meshType >= MeshType.MeshType_Skinned)
			{
				num3 = reader.ReadLong((Endian)0);
				num4 = reader.ReadLong((Endian)0);
				if (m_meshType == MeshType.MeshType_Composite)
				{
					num5 = reader.ReadLong((Endian)0);
				}
			}
		}
		reader.Pad(16);
		position2 = reader.Position;
		if (m_meshType == MeshType.MeshType_Skinned)
		{
			reader.Position = num3;
			for (int l = 0; l < num2; l++)
			{
				m_boneIndexArray.Add(reader.ReadUInt((Endian)0));
			}
			if (num4 != 0)
			{
				reader.Position = num4;
				for (int m = 0; m < num2; m++)
				{
					m_boneShortNameArray.Add(reader.ReadUInt((Endian)0));
				}
			}
		}
		else if (m_meshType == MeshType.MeshType_Composite)
		{
			if (num3 != 0)
			{
				reader.Position = num3;
				for (int n = 0; n < num2; n++)
				{
					m_partBoundingBoxes.Add(reader.ReadAxisAlignedBox());
				}
			}
			if (num4 != 0)
			{
				reader.Position = num4;
				for (int num6 = 0; num6 < num2; num6++)
				{
					m_partTransforms.Add(reader.ReadLinearTransform());
				}
			}
			if (num5 != 0)
			{
				reader.Position = num5;
				for (int num7 = 0; num7 < m_sectionCount; num7++)
				{
					List<int> list = new List<int>();
					for (int num8 = 0; num8 < 24; num8++)
					{
						int num9 = reader.ReadByte();
						for (int num10 = 0; num10 < 8; num10++)
						{
							if ((num9 & 1) != 0)
							{
								list.Add(num8 * 8 + num10);
							}
							num9 >>= 1;
						}
					}
					m_partIndices.Add(list);
				}
			}
		}
		reader.Position = position4;
		m_adjacencyData = reader.ReadBytes(m_adjacencyBufferSize);
		reader.Position = position5;
		m_shaderDebugName = reader.ReadNullTerminatedString();
		reader.Position = position6;
		m_name = reader.ReadNullTerminatedString();
		reader.Position = position7;
		m_shortName = reader.ReadNullTerminatedString();
		reader.Position = position2;
		m_hasBoneShortNames = m_boneShortNameArray.Count > 0;
	}

	public void SetIndexBufferFormatSize(int newSize)
	{
		ProfileVersion[] array = new ProfileVersion[4];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._7198438B32F1E6D39BADD317B801381AC634B323E5BA98B960646ED1A998C499));
		if (!ProfilesLibrary.IsLoaded(array))
		{
			m_indexBufferFormat.format = (int)((newSize == 2) ? Enum.Parse(TypeLibrary.GetType("RenderFormat"), "RenderFormat_R16_UINT") : Enum.Parse(TypeLibrary.GetType("RenderFormat"), "RenderFormat_R32_UINT"));
		}
		else
		{
			m_indexBufferFormat.formatEnum = ((newSize != 2) ? IndexBufferFormat.IndexBufferFormat_32Bit : IndexBufferFormat.IndexBufferFormat_16Bit);
		}
	}

	public bool IsSectionInCategory(MeshSetSection section, MeshSubsetCategory category)
	{
		int sectionIndex = GetSectionIndex(section);
		if ((int)category >= m_subsetCategories.Count)
		{
			return false;
		}
		return m_subsetCategories[(int)category].Contains((byte)sectionIndex);
	}

	public bool IsSectionRenderable(MeshSetSection section)
	{
		return section.PrimitiveCount != 0 && (IsSectionInCategory(section, MeshSubsetCategory.MeshSubsetCategory_Opaque) || IsSectionInCategory(section, MeshSubsetCategory.MeshSubsetCategory_Transparent) || IsSectionInCategory(section, MeshSubsetCategory.MeshSubsetCategory_TransparentDecal));
	}

	public void SetSectionCategory(MeshSetSection inSection, MeshSubsetCategory category)
	{
		byte b = (byte)GetSectionIndex(inSection);
		if (b != byte.MaxValue && !m_subsetCategories[(int)category].Contains(b))
		{
			m_subsetCategories[(int)category].Add(b);
		}
	}

	public void SetParts(List<LinearTransform> inPartTransforms, List<AxisAlignedBox> inPartBBoxes, List<List<int>> inPartIndices = null)
	{
		m_partTransforms = inPartTransforms;
		m_partBoundingBoxes = inPartBBoxes;
		if (inPartIndices != null)
		{
			m_partIndices = inPartIndices;
			if (m_partIndices.Count < m_sectionCount)
			{
				HashSet<int> hashSet = new HashSet<int>();
				foreach (List<int> partIndex in m_partIndices)
				{
					hashSet.UnionWith(partIndex);
				}
				List<int> list = hashSet.ToList();
				list.Sort();
				while (m_partIndices.Count < m_sectionCount)
				{
					m_partIndices.Add(list);
				}
			}
		}
		if (m_partTransforms.Count != m_partBoundingBoxes.Count)
		{
			while (m_partTransforms.Count < m_partBoundingBoxes.Count)
			{
				m_partTransforms.Add(LinearTransform.Identity);
			}
		}
	}

	public void ClearBones()
	{
		m_boneIndexArray.Clear();
		m_boneShortNameArray.Clear();
	}

	public void ClearPartData()
	{
		m_partTransforms.Clear();
		m_partBoundingBoxes.Clear();
		m_partIndices.Clear();
	}

	public void AddBones(IEnumerable<ushort> bones, IEnumerable<string> boneNames)
	{
		foreach (ushort bone in bones)
		{
			if (!m_boneIndexArray.Contains(bone))
			{
				m_boneIndexArray.Add(bone);
			}
		}
		if (!m_hasBoneShortNames)
		{
			return;
		}
		foreach (string boneName in boneNames)
		{
			uint item = (uint)Fnv1.HashString(boneName.ToLower());
			if (!m_boneShortNameArray.Contains(item))
			{
				m_boneShortNameArray.Add(item);
			}
		}
	}

	public MeshSubsetCategoryFlags GetSectionCategories(int index)
	{
		MeshSubsetCategoryFlags meshSubsetCategoryFlags = ~MeshSubsetCategoryFlags.MeshSubsetCategoryFlags_All;
		for (int i = 0; i < m_subsetCategories.Count; i++)
		{
			if (m_subsetCategories[i].Contains((byte)index))
			{
				meshSubsetCategoryFlags = (MeshSubsetCategoryFlags)((uint)meshSubsetCategoryFlags | (uint)(ushort)(1 << i));
			}
		}
		return meshSubsetCategoryFlags;
	}

	public void ClearCategories()
	{
		for (int i = 0; i < m_subsetCategories.Count; i++)
		{
			m_subsetCategories[i].Clear();
		}
	}

	public void ReadInlineData(NativeReader reader)
	{
		if (m_chunkId == Guid.Empty)
		{
			m_inlineData = reader.ReadBytes((int)(m_vertexBufferSize + m_indexBufferSize));
			while (reader.Position % 16 != 0)
			{
				long position = reader.Position;
				reader.Position = position + 1;
			}
		}
	}

	public void SetInlineData(byte[] inBuffer)
	{
		m_inlineData = inBuffer;
		m_chunkId = Guid.Empty;
	}

	private int GetSectionIndex(MeshSetSection inSection)
	{
		int result = -1;
		for (int i = 0; i < m_sections.Count; i++)
		{
			if (m_sections[i] == inSection)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	internal void PreProcess(MeshContainer meshContainer, ref uint inInlineDataOffset, int lodIdx)
	{
		m_inlineDataOffset = uint.MaxValue;
		if (m_inlineData != null)
		{
			m_inlineDataOffset = inInlineDataOffset;
			inInlineDataOffset += (uint)m_inlineData.Length;
		}
		meshContainer.AddRelocArray("SECTION", m_sections.Count, m_sections);
		foreach (MeshSetSection section in m_sections)
		{
			section.PreProcess(meshContainer);
		}
		foreach (List<byte> subsetCategory in m_subsetCategories)
		{
			meshContainer.AddRelocArray("SUBSET", subsetCategory.Count, subsetCategory);
		}
		if (HasAdjacencyInMesh && m_inlineDataOffset != uint.MaxValue)
		{
			meshContainer.AddRelocPtr("ADJACENCY", m_adjacencyData);
		}
		meshContainer.AddString(m_shaderDebugName, "Mesh:", ignoreNull: true);
		meshContainer.AddString(m_name, m_name.Replace(m_shortName, ""), ignoreNull: true);
		meshContainer.AddString(m_shortName, m_shortName);
		if (m_meshType == MeshType.MeshType_Skinned)
		{
			if (m_boneIndexArray.Count != 0)
			{
				meshContainer.AddRelocPtr("BONES", m_boneIndexArray);
			}
			if (m_boneShortNameArray.Count != 0 && !MeshSet.HasNewPartBoneLayout)
			{
				meshContainer.AddRelocPtr("BONESNAMES", m_boneShortNameArray);
			}
		}
		else
		{
			if (m_meshType != MeshType.MeshType_Composite)
			{
				return;
			}
			if (!MeshSet.HasNewPartBoneLayout)
			{
				if (m_partBoundingBoxes.Count != 0)
				{
					meshContainer.AddRelocPtr("PARTBBOXES" + lodIdx, m_partBoundingBoxes);
				}
				if (m_partTransforms.Count != 0)
				{
					meshContainer.AddRelocPtr("PARTTRANSFORMS" + lodIdx, m_partTransforms);
				}
			}
			if (m_partIndices.Count != 0)
			{
				meshContainer.AddRelocPtr("PARTINDICES" + lodIdx, m_partIndices);
			}
		}
	}

	internal void Process(NativeWriter writer, MeshContainer meshContainer, int lodIdx)
	{
		((BinaryWriter)(object)writer).Write((int)m_meshType);
		((BinaryWriter)(object)writer).Write(m_maxInstances);
		if (ProfilesLibrary.IsLoaded(new ProfileVersion[1] { (ProfileVersion)20181207 }))
		{
			((BinaryWriter)(object)writer).Write(m_unknownUInt);
		}
		meshContainer.WriteRelocArray("SECTION", m_sections, writer);
		foreach (List<byte> subsetCategory in m_subsetCategories)
		{
			meshContainer.WriteRelocArray("SUBSET", subsetCategory, writer);
		}
		if (ProfilesLibrary.IsLoaded(new ProfileVersion[2]
		{
			(ProfileVersion)20170929,
			(ProfileVersion)20180807
		}))
		{
			((BinaryWriter)(object)writer).Write(m_unknownUInt);
		}
		((BinaryWriter)(object)writer).Write((int)m_flags);
		ProfileVersion[] array = new ProfileVersion[4];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._7198438B32F1E6D39BADD317B801381AC634B323E5BA98B960646ED1A998C499));
		if (!ProfilesLibrary.IsLoaded(array))
		{
			((BinaryWriter)(object)writer).Write(m_indexBufferFormat.format);
		}
		else
		{
			((BinaryWriter)(object)writer).Write((int)m_indexBufferFormat.formatEnum);
		}
		((BinaryWriter)(object)writer).Write(m_indexBufferSize);
		((BinaryWriter)(object)writer).Write(m_vertexBufferSize);
		if (HasAdjacencyInMesh)
		{
			((BinaryWriter)(object)writer).Write(m_adjacencyData.Length);
		}
		writer.Write(m_chunkId);
		((BinaryWriter)(object)writer).Write(m_inlineDataOffset);
		if (HasAdjacencyInMesh)
		{
			if (m_inlineDataOffset != uint.MaxValue)
			{
				meshContainer.WriteRelocPtr("ADJACENCY", m_adjacencyData, writer);
			}
			else
			{
				((BinaryWriter)(object)writer).Write(0L);
			}
		}
		meshContainer.WriteRelocPtr("STR", m_shaderDebugName, writer);
		meshContainer.WriteRelocPtr("STR", m_name, writer);
		meshContainer.WriteRelocPtr("STR", m_shortName, writer);
		((BinaryWriter)(object)writer).Write(m_nameHash);
		((BinaryWriter)(object)writer).Write(0L);
		if (m_meshType == MeshType.MeshType_Skinned)
		{
			((BinaryWriter)(object)writer).Write(BoneCount);
			if (m_boneIndexArray.Count != 0)
			{
				meshContainer.WriteRelocPtr("BONES", m_boneIndexArray, writer);
			}
			if (m_boneShortNameArray.Count != 0 && !MeshSet.HasNewPartBoneLayout)
			{
				meshContainer.WriteRelocPtr("BONESNAMES", m_boneShortNameArray, writer);
			}
		}
		else if (m_meshType == MeshType.MeshType_Composite)
		{
			if (!MeshSet.HasNewPartBoneLayout)
			{
				((BinaryWriter)(object)writer).Write(Math.Max(m_partTransforms.Count, m_partBoundingBoxes.Count));
				if (m_partBoundingBoxes.Count != 0)
				{
					meshContainer.WriteRelocPtr("PARTBBOXES" + lodIdx, m_partBoundingBoxes, writer);
				}
				if (m_partTransforms.Count != 0)
				{
					meshContainer.WriteRelocPtr("PARTTRANSFORMS" + lodIdx, m_partTransforms, writer);
				}
			}
			if (m_partIndices.Count != 0)
			{
				meshContainer.WriteRelocPtr("PARTINDICES" + lodIdx, m_partIndices, writer);
			}
		}
		writer.WritePadding((byte)16);
	}
}
