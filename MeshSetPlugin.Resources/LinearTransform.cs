namespace MeshSetPlugin.Resources;

public struct LinearTransform
{
	public Vec3 right;

	public Vec3 up;

	public Vec3 forward;

	public Vec3 trans;

	public static readonly LinearTransform Identity = new LinearTransform
	{
		right = new Vec3
		{
			x = 1f,
			y = 0f,
			z = 0f
		},
		up = new Vec3
		{
			x = 0f,
			y = 1f,
			z = 0f
		},
		forward = new Vec3
		{
			x = 0f,
			y = 0f,
			z = 1f
		},
		trans = new Vec3
		{
			x = 0f,
			y = 0f,
			z = 0f
		}
	};
}
