namespace RayTracer.App;

public class Metal : Material
{
    public Vector3 Albedo { get; set; }
    public float Fuzz { get; set; }

    public Metal(Vector3 albedo, float fuzz)
    {
        Albedo = albedo;
        Fuzz = fuzz;
    }

    public override bool Scatter(in Ray rIn, ref HitInfo hitInfo, out Vector3 attenuation, out Ray scattered)
    {
        Vector3 reflected = Vector3.Reflect(rIn.Direction, hitInfo.Normal);
        reflected = Vector3.UnitVector(reflected) + (Fuzz * Vector3.RandomUnitVector());
        scattered = new Ray(hitInfo.Position, reflected);
        attenuation = Albedo;
        return (Vector3.Dot(scattered.Direction, hitInfo.Normal) > 0);
    }
}