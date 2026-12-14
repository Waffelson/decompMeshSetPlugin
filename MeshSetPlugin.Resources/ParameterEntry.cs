using System;
using System.IO;
using System.Reflection;
using Frosty.Hash;
using FrostySdk;
using FrostySdk.Attributes;
using FrostySdk.IO;

namespace MeshSetPlugin.Resources;

public class ParameterEntry
{
	public uint NameHash;

	public uint TypeHash;

	public ushort Used;

	public byte[] Value;

	private ulong parameterHash;

	public ParameterEntry(string name, object value)
	{
		NameHash = (uint)Fnv1.HashString(name.ToLower());
		Type type = value.GetType();
		Type type2 = null;
		type2 = ((value is bool) ? TypeLibrary.GetType((uint)Fnv1.HashString("Boolean")) : ((value is uint) ? TypeLibrary.GetType((uint)Fnv1.HashString("Uint32")) : ((value is float) ? TypeLibrary.GetType((uint)Fnv1.HashString("Float32")) : ((value is long) ? TypeLibrary.GetType((uint)Fnv1.HashString("Int64")) : ((value is float[]) ? TypeLibrary.GetType((uint)Fnv1.HashString("Vec")) : ((value is Guid) ? TypeLibrary.GetType((uint)Fnv1.HashString("ITexture")) : ((value is PrimitiveType) ? TypeLibrary.GetType((uint)Fnv1.HashString("PrimitiveType")) : ((value is ShaderInstancingMethod) ? TypeLibrary.GetType((uint)Fnv1.HashString("ShaderInstancingMethod")) : ((!(value is RvmLevelOfDetail)) ? type : TypeLibrary.GetType((uint)Fnv1.HashString("RvmLevelOfDetail")))))))))));
		TypeHash = (uint)Fnv1.HashString(type2.Name);
		Used = 1;
		parameterHash = CalculateHash(name, type2);
		SetValue(value);
	}

	public ParameterEntry(NativeReader reader)
	{
		parameterHash = reader.ReadULong((Endian)0);
		TypeHash = reader.ReadUInt((Endian)0);
		Used = reader.ReadUShort((Endian)0);
		NameHash = (uint)((uint)(reader.ReadUShort((Endian)0) << 16) | ((parameterHash >> 48) & 0xFFFF));
		int num = reader.ReadInt((Endian)0);
		if (TypeHash == 2903162835u)
		{
			num = 16;
		}
		Value = reader.ReadBytes(num);
	}

	public object GetValue()
	{
		object result = null;
		switch (TypeHash)
		{
		case 2520298017u:
			result = BitConverter.ToBoolean(Value, 0);
			break;
		case 220002843u:
			result = Value[0];
			break;
		case 2965126178u:
			result = BitConverter.ToUInt32(Value, 0);
			break;
		case 2134484916u:
			result = BitConverter.ToSingle(Value, 0);
			break;
		case 214528500u:
			result = BitConverter.ToInt64(Value, 0);
			break;
		case 2903162835u:
			result = new Guid(Value);
			break;
		case 193460885u:
			result = new float[4]
			{
				BitConverter.ToSingle(Value, 0),
				BitConverter.ToSingle(Value, 4),
				BitConverter.ToSingle(Value, 8),
				BitConverter.ToSingle(Value, 12)
			};
			break;
		case 987330594u:
			result = (RvmLevelOfDetail)BitConverter.ToInt32(Value, 0);
			break;
		case 2520762876u:
			result = (PrimitiveType)BitConverter.ToInt32(Value, 0);
			break;
		case 2246738975u:
			result = (ShaderInstancingMethod)BitConverter.ToInt32(Value, 0);
			break;
		}
		return result;
	}

	public void SetValue(object value)
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		switch (TypeHash)
		{
		case 2520298017u:
			Value = new byte[1] { (byte)(((bool)value) ? 1u : 0u) };
			break;
		case 220002843u:
			Value = new byte[1] { (byte)value };
			break;
		case 2965126178u:
			Value = BitConverter.GetBytes((uint)value);
			break;
		case 2134484916u:
			Value = BitConverter.GetBytes((float)value);
			break;
		case 214528500u:
			Value = BitConverter.GetBytes((long)value);
			break;
		case 193460885u:
		{
			NativeWriter val = new NativeWriter((Stream)new MemoryStream(), false, false);
			try
			{
				float[] array = (float[])value;
				((BinaryWriter)(object)val).Write(array[0]);
				((BinaryWriter)(object)val).Write(array[1]);
				((BinaryWriter)(object)val).Write(array[2]);
				((BinaryWriter)(object)val).Write(array[3]);
				Value = val.ToByteArray();
				break;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		case 2903162835u:
			Value = ((Guid)value).ToByteArray();
			break;
		default:
			Value = BitConverter.GetBytes((int)value);
			break;
		}
	}

	public byte[] ToBytes()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		NativeWriter val = new NativeWriter((Stream)new MemoryStream(), false, false);
		try
		{
			((BinaryWriter)(object)val).Write(parameterHash);
			((BinaryWriter)(object)val).Write(TypeHash);
			((BinaryWriter)(object)val).Write(Used);
			((BinaryWriter)(object)val).Write((ushort)(NameHash >> 16));
			((BinaryWriter)(object)val).Write((TypeHash == 2903162835u) ? 1 : Value.Length);
			((BinaryWriter)(object)val).Write(Value);
			return val.ToByteArray();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private ulong CalculateHash(string name, Type type)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		string name2 = type.Name;
		string text = ((MemberInfo)type).GetCustomAttribute<EbxClassMetaAttribute>().Namespace;
		byte[] array = null;
		NativeWriter val = new NativeWriter((Stream)new MemoryStream(), false, false);
		try
		{
			((BinaryWriter)(object)val).Write(1);
			((BinaryWriter)(object)val).Write(name.Length);
			((BinaryWriter)(object)val).Write(name2.Length);
			((BinaryWriter)(object)val).Write(text.Length);
			val.WriteFixedSizedString(name, name.Length);
			val.WriteFixedSizedString(name2, name2.Length);
			val.WriteFixedSizedString(text, text.Length);
			array = val.ToByteArray();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return (CityHash.Hash64(array) & 0xFFFFFFFFFFFFL) | (ulong)((long)Fnv1.HashString(name.ToLower()) << 48);
	}
}
