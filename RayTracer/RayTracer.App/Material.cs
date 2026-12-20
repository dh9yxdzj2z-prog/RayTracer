namespace RayTracer.App;

public abstract class Material
{
    public abstract bool Scatter(in Ray rIn, ref HitInfo hitInfo, out Vector3 attenuation, out Ray scattered);
    public virtual Vector3 Emit() => new Vector3(0, 0, 0);
}