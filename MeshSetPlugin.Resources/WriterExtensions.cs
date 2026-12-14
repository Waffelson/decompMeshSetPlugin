using System.IO;
using FrostySdk.IO;

namespace MeshSetPlugin.Resources;

internal static class WriterExtensions
{
	public static void Write(this NativeWriter writer, Vec3 vec)
	{
		((BinaryWriter)(object)writer).Write(vec.x);
		((BinaryWriter)(object)writer).Write(vec.y);
		((BinaryWriter)(object)writer).Write(vec.z);
		((BinaryWriter)(object)writer).Write(vec.pad);
	}

	public static void Write(this NativeWriter writer, AxisAlignedBox aab)
	{
		writer.Write(aab.min);
		writer.Write(aab.max);
	}

	public static void Write(this NativeWriter writer, LinearTransform lt)
	{
		writer.Write(lt.right);
		writer.Write(lt.up);
		writer.Write(lt.forward);
		writer.Write(lt.trans);
	}
}
