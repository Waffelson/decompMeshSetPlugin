using FrostySdk.IO;

namespace MeshSetPlugin.Resources;

internal static class ReaderExtensions
{
	public static Vec3 ReadVec3(this NativeReader reader)
	{
		return new Vec3
		{
			x = reader.ReadFloat((Endian)0),
			y = reader.ReadFloat((Endian)0),
			z = reader.ReadFloat((Endian)0),
			pad = reader.ReadFloat((Endian)0)
		};
	}

	public static Vec2 ReadVec2(this NativeReader reader)
	{
		return new Vec2
		{
			x = reader.ReadFloat((Endian)0),
			y = reader.ReadFloat((Endian)0)
		};
	}

	public static AxisAlignedBox2 ReadAxisAlignedBox2(this NativeReader reader)
	{
		return new AxisAlignedBox2
		{
			min = reader.ReadVec2(),
			max = reader.ReadVec2()
		};
	}

	public static AxisAlignedBox ReadAxisAlignedBox(this NativeReader reader)
	{
		return new AxisAlignedBox
		{
			min = reader.ReadVec3(),
			max = reader.ReadVec3()
		};
	}

	public static LinearTransform ReadLinearTransform(this NativeReader reader)
	{
		return new LinearTransform
		{
			right = reader.ReadVec3(),
			up = reader.ReadVec3(),
			forward = reader.ReadVec3(),
			trans = reader.ReadVec3()
		};
	}
}
