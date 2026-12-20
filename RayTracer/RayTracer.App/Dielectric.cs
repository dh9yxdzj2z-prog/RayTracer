namespace RayTracer.App;

public class Dielectric : Material
{   
    public float RefractionIndex { get; set; }

    public Dielectric(float refractionIndex)
    {
        RefractionIndex = refractionIndex;
    }

    public override bool Scatter(in Ray rIn, ref HitInfo hitInfo, out Vector3 attenuation, out Ray scattered)
    {
        attenuation = new Vector3(1.0f, 1.0f, 1.0f);
        float ri = hitInfo.FrontFace ? (1.0f / RefractionIndex) : RefractionIndex;
        Vector3 unitDirection = Vector3.UnitVector(rIn.Direction);
        float cosTheta = float.Min(Vector3.Dot(-unitDirection, hitInfo.Normal), 1.0f);
        float sinTheta = MathF.Sqrt(1.0f - cosTheta * cosTheta);
        bool cannotRefract = ri * sinTheta > 1.0;
        Vector3 direction;
        if (cannotRefract || Reflectance(cosTheta, ri) > (float)Random.Shared.NextDouble())
        {
            direction = Vector3.Reflect(unitDirection, hitInfo.Normal);
        }
        else
        {
            direction = Vector3.Refract(unitDirection, hitInfo.Normal, ri);
        }
        scattered = new Ray(hitInfo.Position, direction);
        return true;
    }

    public float Reflectance(float cosine, float refractionIndex)
    {
        var r0 = (1 - refractionIndex) / (1 + refractionIndex);
        r0 = r0 * r0;
        return r0 + (1 - r0) * MathF.Pow((1 - cosine), 5);
    }
}