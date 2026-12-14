using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using FrostySdk;
using FrostySdk.IO;
using FrostySdk.Managers;

namespace MeshSetPlugin.Resources;

public class MeshSetSection
{
	public TangentSpaceCompressionType TangentSpaceCompressionType;

	private long m_offset1;

	private long m_offset2;

	private string m_materialName;

	private int m_materialId;

	private uint m_lightMapUvMappingIndex;

	private uint m_primitiveCount;

	private uint m_startIndex;

	private uint m_vertexOffset;

	private uint m_vertexCount;

	private GeometryDeclarationDesc[] m_geometryDeclarationDesc = new GeometryDeclarationDesc[2];

	private byte m_vertexStride;

	private PrimitiveType m_primitiveType;

	private byte m_bonesPerVertex;

	private ushort m_unk1;

	private uint m_unk2;

	private bool m_hasUnknown;

	private bool m_hasUnknown2;

	private bool m_hasUnknown3;

	private long m_unknownHash1;

	private long m_unknownHash2;

	private uint m_unknownHash3;

	private List<ushort> m_boneList = new List<ushort>();

	private List<float> m_texCoordRatios = new List<float>();

	private byte[] m_unknownData = null;

	private AxisAlignedBox m_boundingBox;

	private int m_sectionIndex;

	public string Name => m_materialName;

	public int MaterialId => m_materialId;

	public uint LightMapUvMappingIndex => m_lightMapUvMappingIndex;

	public uint PrimitiveCount
	{
		get
		{
			return m_primitiveCount;
		}
		set
		{
			m_primitiveCount = value;
		}
	}

	public uint StartIndex
	{
		get
		{
			return m_startIndex;
		}
		set
		{
			m_startIndex = value;
		}
	}

	public uint VertexOffset
	{
		get
		{
			return m_vertexOffset;
		}
		set
		{
			m_vertexOffset = value;
		}
	}

	public uint VertexCount
	{
		get
		{
			return m_vertexCount;
		}
		set
		{
			m_vertexCount = value;
		}
	}

	public GeometryDeclarationDesc[] GeometryDeclDesc => m_geometryDeclarationDesc;

	public List<ushort> BoneList => m_boneList;

	public uint VertexStride => m_vertexStride;

	public PrimitiveType PrimitiveType => m_primitiveType;

	public byte BonesPerVertex
	{
		get
		{
			return m_bonesPerVertex;
		}
		set
		{
			m_bonesPerVertex = value;
			if (m_bonesPerVertex > 8)
			{
				m_bonesPerVertex = 8;
			}
		}
	}

	public int DeclCount
	{
		get
		{
			switch (ProfilesLibrary.DataVersion)
			{
			case 20160607:
			case 20161021:
			case 20171117:
			case 20180628:
			case 20201001:
				return 2;
			default:
				return 1;
			}
		}
	}

	public bool HasUnknown => m_hasUnknown;

	public bool HasUnknown2 => m_hasUnknown2;

	public bool HasUnknown3 => m_hasUnknown3;

	internal MeshSetSection()
	{
	}

	public MeshSetSection(NativeReader reader, AssetManager am, int index)
	{
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		m_sectionIndex = index;
		m_offset1 = reader.ReadLong((Endian)0);
		ProfileVersion[] array = new ProfileVersion[5];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._45BBBF2DCAE07898AC3267EB0ECF29D5C03BCCD61BD7FB5DB6B68B4E5DC36991));
		if (ProfilesLibrary.IsLoaded(array))
		{
			m_offset2 = reader.ReadLong((Endian)0);
		}
		long position = reader.ReadLong((Endian)0);
		long num = 0L;
		uint num2 = 0u;
		m_materialId = reader.ReadInt((Endian)0);
		ProfileVersion[] array2 = new ProfileVersion[5];
		RuntimeHelpers.InitializeArray(array2, __ldtoken(_003CPrivateImplementationDetails_003E._7AD24299FEEC4453776B4F95CA893CBBE8AD0616352DC22B34ABD6A9EB6ECF86));
		if (!ProfilesLibrary.IsLoaded(array2))
		{
			m_lightMapUvMappingIndex = reader.ReadUInt((Endian)0);
		}
		m_primitiveCount = reader.ReadUInt((Endian)0);
		m_startIndex = reader.ReadUInt((Endian)0);
		m_vertexOffset = reader.ReadUInt((Endian)0);
		m_vertexCount = reader.ReadUInt((Endian)0);
		m_vertexStride = reader.ReadByte();
		m_primitiveType = (PrimitiveType)reader.ReadByte();
		m_bonesPerVertex = reader.ReadByte();
		num2 = reader.ReadByte();
		ProfileVersion[] array3 = new ProfileVersion[9];
		RuntimeHelpers.InitializeArray(array3, __ldtoken(_003CPrivateImplementationDetails_003E._9A8744FEA5ECF6F69FC9194DB51950E606448E78ED361ACC23F345B92A10DC93));
		if (ProfilesLibrary.IsLoaded(array3))
		{
			num2 = reader.ReadUInt((Endian)0);
		}
		else
		{
			ProfileVersion[] array4 = new ProfileVersion[5];
			RuntimeHelpers.InitializeArray(array4, __ldtoken(_003CPrivateImplementationDetails_003E._45BBBF2DCAE07898AC3267EB0ECF29D5C03BCCD61BD7FB5DB6B68B4E5DC36991));
			if (ProfilesLibrary.IsLoaded(array4))
			{
				reader.ReadUInt((Endian)0);
				reader.ReadUInt((Endian)0);
				reader.ReadUInt((Endian)0);
				ProfileVersion[] array5 = new ProfileVersion[3];
				RuntimeHelpers.InitializeArray(array5, __ldtoken(_003CPrivateImplementationDetails_003E.CA03AD3B284B2D767B90D2B2B1B406B5ED6B0D8009C851436810E0E443803A69));
				if (ProfilesLibrary.IsLoaded(array5))
				{
					m_bonesPerVertex = reader.ReadByte();
					reader.ReadByte();
					num2 = reader.ReadUShort((Endian)0);
				}
				else
				{
					m_bonesPerVertex = reader.ReadByte();
					num2 = reader.ReadUShort((Endian)0);
					reader.ReadByte();
				}
			}
		}
		num = reader.ReadLong((Endian)0);
		ProfileVersion[] array6 = new ProfileVersion[11];
		RuntimeHelpers.InitializeArray(array6, __ldtoken(_003CPrivateImplementationDetails_003E._16AE2183E16AF4142B6A5EA39AD542800C91FA0C5F1C8BA17FD5FB5D9793B249));
		if (ProfilesLibrary.IsLoaded(array6))
		{
			reader.ReadULong((Endian)0);
		}
		ProfileVersion[] array7 = new ProfileVersion[3];
		RuntimeHelpers.InitializeArray(array7, __ldtoken(_003CPrivateImplementationDetails_003E.EC6473574C3CFB29CDA010E3FCFC5B37AC8F9D49E7456A578C7FBCA9751544DD));
		if (ProfilesLibrary.IsLoaded(array7))
		{
			long num3 = reader.ReadLong((Endian)0);
			if (num3 != 0)
			{
				m_hasUnknown = true;
			}
			num3 = reader.ReadLong((Endian)0);
			if (num3 != 0)
			{
				m_hasUnknown2 = true;
			}
			num3 = reader.ReadLong((Endian)0);
			if (num3 != 0)
			{
				m_hasUnknown3 = true;
			}
		}
		for (int i = 0; i < DeclCount; i++)
		{
			m_geometryDeclarationDesc[i].Elements = new Element[GeometryDeclarationDesc.MaxElements];
			m_geometryDeclarationDesc[i].Streams = new Stream[GeometryDeclarationDesc.MaxStreams];
			for (int j = 0; j < GeometryDeclarationDesc.MaxElements; j++)
			{
				Element val = new Element
				{
					Usage = (VertexElementUsage)reader.ReadByte(),
					Format = (VertexElementFormat)reader.ReadByte(),
					Offset = reader.ReadByte(),
					StreamIndex = reader.ReadByte()
				};
				m_geometryDeclarationDesc[i].Elements[j] = val;
			}
			for (int k = 0; k < GeometryDeclarationDesc.MaxStreams; k++)
			{
				Stream val2 = new Stream
				{
					VertexStride = reader.ReadByte(),
					Classification = (VertexElementClassification)reader.ReadByte()
				};
				m_geometryDeclarationDesc[i].Streams[k] = val2;
			}
			m_geometryDeclarationDesc[i].ElementCount = reader.ReadByte();
			m_geometryDeclarationDesc[i].StreamCount = reader.ReadByte();
			reader.ReadBytes(2);
		}
		for (int l = 0; l < 6; l++)
		{
			m_texCoordRatios.Add(reader.ReadFloat((Endian)0));
		}
		int num4 = 0;
		switch (ProfilesLibrary.DataVersion)
		{
		case 20170321:
			num4 = 48;
			break;
		case 20150223:
		case 20151103:
		case 20171110:
			num4 = 40;
			break;
		case 20151117:
		case 20160607:
		case 20160927:
		case 20161021:
		case 20180628:
		case 20180914:
		case 20181207:
		case 20190729:
		case 20190905:
		case 20190911:
		case 20191101:
			num4 = 36;
			break;
		default:
			num4 = 44;
			break;
		}
		m_unknownData = reader.ReadBytes(num4);
		long position2 = reader.Position;
		reader.Position = num;
		for (int m = 0; m < num2; m++)
		{
			m_boneList.Add(reader.ReadUShort((Endian)0));
		}
		reader.Position = position;
		m_materialName = reader.ReadNullTerminatedString();
		reader.Position = position2;
	}

	public void SetBones(IEnumerable<ushort> bones)
	{
		m_boneList.Clear();
		foreach (ushort bone in bones)
		{
			m_boneList.Add(bone);
		}
	}

	internal void PreProcess(MeshContainer meshContainer)
	{
		meshContainer.AddString(m_sectionIndex + ":" + m_materialName, m_materialName);
		if (m_boneList.Count > 0)
		{
			meshContainer.AddRelocPtr("BONELIST", m_boneList);
		}
	}

	internal void Process(NativeWriter writer, MeshContainer meshContainer)
	{
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Expected I4, but got Unknown
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Expected I4, but got Unknown
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		((BinaryWriter)(object)writer).Write(m_offset1);
		ProfileVersion[] array = new ProfileVersion[5];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._45BBBF2DCAE07898AC3267EB0ECF29D5C03BCCD61BD7FB5DB6B68B4E5DC36991));
		if (ProfilesLibrary.IsLoaded(array))
		{
			((BinaryWriter)(object)writer).Write(m_offset2);
		}
		meshContainer.WriteRelocPtr("STR", m_sectionIndex + ":" + m_materialName, writer);
		((BinaryWriter)(object)writer).Write(m_materialId);
		ProfileVersion[] array2 = new ProfileVersion[5];
		RuntimeHelpers.InitializeArray(array2, __ldtoken(_003CPrivateImplementationDetails_003E._7AD24299FEEC4453776B4F95CA893CBBE8AD0616352DC22B34ABD6A9EB6ECF86));
		if (!ProfilesLibrary.IsLoaded(array2))
		{
			((BinaryWriter)(object)writer).Write(m_lightMapUvMappingIndex);
		}
		((BinaryWriter)(object)writer).Write(m_primitiveCount);
		((BinaryWriter)(object)writer).Write(m_startIndex);
		((BinaryWriter)(object)writer).Write(m_vertexOffset);
		((BinaryWriter)(object)writer).Write(m_vertexCount);
		((BinaryWriter)(object)writer).Write(m_vertexStride);
		((BinaryWriter)(object)writer).Write((byte)m_primitiveType);
		ProfileVersion[] array3 = new ProfileVersion[9];
		RuntimeHelpers.InitializeArray(array3, __ldtoken(_003CPrivateImplementationDetails_003E._9A8744FEA5ECF6F69FC9194DB51950E606448E78ED361ACC23F345B92A10DC93));
		if (ProfilesLibrary.IsLoaded(array3))
		{
			((BinaryWriter)(object)writer).Write(m_bonesPerVertex);
			((BinaryWriter)(object)writer).Write((byte)0);
			((BinaryWriter)(object)writer).Write(m_boneList.Count);
		}
		else
		{
			ProfileVersion[] array4 = new ProfileVersion[5];
			RuntimeHelpers.InitializeArray(array4, __ldtoken(_003CPrivateImplementationDetails_003E._45BBBF2DCAE07898AC3267EB0ECF29D5C03BCCD61BD7FB5DB6B68B4E5DC36991));
			if (ProfilesLibrary.IsLoaded(array4))
			{
				((BinaryWriter)(object)writer).Write((ushort)0);
				((BinaryWriter)(object)writer).Write(0u);
				((BinaryWriter)(object)writer).Write(0u);
				((BinaryWriter)(object)writer).Write(0u);
				ProfileVersion[] array5 = new ProfileVersion[3];
				RuntimeHelpers.InitializeArray(array5, __ldtoken(_003CPrivateImplementationDetails_003E.CA03AD3B284B2D767B90D2B2B1B406B5ED6B0D8009C851436810E0E443803A69));
				if (ProfilesLibrary.IsLoaded(array5))
				{
					((BinaryWriter)(object)writer).Write(m_bonesPerVertex);
					((BinaryWriter)(object)writer).Write((byte)0);
					((BinaryWriter)(object)writer).Write((ushort)m_boneList.Count);
				}
				else
				{
					((BinaryWriter)(object)writer).Write(m_bonesPerVertex);
					((BinaryWriter)(object)writer).Write((ushort)m_boneList.Count);
					((BinaryWriter)(object)writer).Write((byte)0);
				}
			}
			else
			{
				((BinaryWriter)(object)writer).Write(m_bonesPerVertex);
				((BinaryWriter)(object)writer).Write((byte)m_boneList.Count);
			}
		}
		if (m_boneList.Count > 0)
		{
			meshContainer.WriteRelocPtr("BONELIST", m_boneList, writer);
		}
		else
		{
			((BinaryWriter)(object)writer).Write(0uL);
		}
		ProfileVersion[] array6 = new ProfileVersion[11];
		RuntimeHelpers.InitializeArray(array6, __ldtoken(_003CPrivateImplementationDetails_003E._16AE2183E16AF4142B6A5EA39AD542800C91FA0C5F1C8BA17FD5FB5D9793B249));
		if (ProfilesLibrary.IsLoaded(array6))
		{
			((BinaryWriter)(object)writer).Write(0uL);
		}
		ProfileVersion[] array7 = new ProfileVersion[3];
		RuntimeHelpers.InitializeArray(array7, __ldtoken(_003CPrivateImplementationDetails_003E.EC6473574C3CFB29CDA010E3FCFC5B37AC8F9D49E7456A578C7FBCA9751544DD));
		if (ProfilesLibrary.IsLoaded(array7))
		{
		}
		for (int i = 0; i < DeclCount; i++)
		{
			for (int j = 0; j < m_geometryDeclarationDesc[i].Elements.Length; j++)
			{
				((BinaryWriter)(object)writer).Write((byte)(int)m_geometryDeclarationDesc[i].Elements[j].Usage);
				((BinaryWriter)(object)writer).Write((byte)(int)m_geometryDeclarationDesc[i].Elements[j].Format);
				((BinaryWriter)(object)writer).Write(m_geometryDeclarationDesc[i].Elements[j].Offset);
				((BinaryWriter)(object)writer).Write(m_geometryDeclarationDesc[i].Elements[j].StreamIndex);
			}
			for (int k = 0; k < m_geometryDeclarationDesc[i].Streams.Length; k++)
			{
				((BinaryWriter)(object)writer).Write(m_geometryDeclarationDesc[i].Streams[k].VertexStride);
				((BinaryWriter)(object)writer).Write((byte)m_geometryDeclarationDesc[i].Streams[k].Classification);
			}
			((BinaryWriter)(object)writer).Write(m_geometryDeclarationDesc[i].ElementCount);
			((BinaryWriter)(object)writer).Write(m_geometryDeclarationDesc[i].StreamCount);
			((BinaryWriter)(object)writer).Write((ushort)0);
		}
		for (int l = 0; l < 6; l++)
		{
			((BinaryWriter)(object)writer).Write(m_texCoordRatios[l]);
		}
		((BinaryWriter)(object)writer).Write(m_unknownData);
	}
}
