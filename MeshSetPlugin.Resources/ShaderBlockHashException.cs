using System;

namespace MeshSetPlugin.Resources;

public class ShaderBlockHashException : Exception
{
	public ShaderBlockHashException(int length)
		: base("A hashing exception has occurred. Length = " + length)
	{
	}
}
