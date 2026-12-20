namespace RayTracer.App;

public class Scene : IHittable
{
    public List<IHittable> Objects { get; } = new List<IHittable>();

    public void Add(IHittable obj) => Objects.Add(obj);

    public bool Hit(Ray ray, float tMin, float tMax, out HitInfo hitInfo)
    {
        HitInfo tempHitInfo;
        bool hitAnything = false;
        float closestSoFar = tMax;
        hitInfo = new HitInfo();
        foreach ( var i in Objects )
        {
            if (i.Hit(ray, tMin, closestSoFar, out tempHitInfo))
            {
                closestSoFar = tempHitInfo.T;
                hitAnything = true;
                hitInfo = tempHitInfo;
            }
        }

        return hitAnything;
    }
}