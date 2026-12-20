namespace RayTracer.App;

public struct Vector3
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }

    public Vector3(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public override string ToString()
    {
        return $"{X} {Y} {Z}";
    }

    public static Vector3 operator -(Vector3 v) => new Vector3(-v.X, -v.Y, -v.Z);
    public static Vector3 operator +(Vector3 v, Vector3 u) => new Vector3(v.X + u.X, v.Y + u.Y, v.Z + u.Z);
    public static Vector3 operator -(Vector3 v, Vector3 u) => new Vector3(v.X - u.X, v.Y - u.Y, v.Z - u.Z);
    public static Vector3 operator *(Vector3 v, float a) => new Vector3(a * v.X, a * v.Y, a * v.Z);
    public static Vector3 operator *(float a, Vector3 v) => v * a;
    public static Vector3 operator /(Vector3 v, float a) => new Vector3(v.X / a, v.Y / a, v.Z / a);
    public static Vector3 operator *(Vector3 v, Vector3 u) => new Vector3(v.X * u.X, v.Y * u.Y, v.Z * u.Z);

    public float LengthSquared() => X * X + Y * Y + Z * Z;
    public float Length() => MathF.Sqrt(LengthSquared());
    public static float Dot(Vector3 v, Vector3 u) => v.X * u.X + v.Y * u.Y + v.Z * u.Z;

    public static Vector3 Cross(Vector3 v, Vector3 u) =>
        new Vector3(v.Y * u.Z - v.Z * u.Y, v.Z * u.X - v.X * u.Z, v.X * u.Y - v.Y * u.X);

    public Vector3 Normalize() => this / Length();

    public bool NearZero()
    {
        if (MathF.Abs(X) < 1e-8f && MathF.Abs(Y) < 1e-8f && MathF.Abs(Z) < 1e-8f)
            return true;
        return false;
    }

    public static Vector3 RandomUnitSphere()
    {
        while (true)
        {
            Vector3 result = new Vector3((float)Random.Shared.NextDouble() * 2 - 1,
                (float)Random.Shared.NextDouble() * 2 - 1, (float)Random.Shared.NextDouble() * 2 - 1);
            if (result.LengthSquared() < 1)
                return result;
        }
    }

    public static Vector3 RandomUnitVector()
    {
        while (true)
        {
            Vector3 result = RandomUnitSphere();
            if (!result.NearZero())
                return result.Normalize();
        }
    }

    public static Vector3 Reflect(Vector3 v, Vector3 n) => v - 2 * Dot(v, n) * n;
    public static Vector3 UnitVector(Vector3 v) => v / v.Length();

    public static Vector3 Refract(Vector3 uv, Vector3 n, float etaiOverEtat)
    {
        var cosTheta = float.Min(Vector3.Dot(-uv, n), 1.0f);
        Vector3 rOutPerp = etaiOverEtat * (uv + cosTheta * n);
        Vector3 rOutParrarel = -MathF.Sqrt(MathF.Abs(1.0f - rOutPerp.LengthSquared())) * n;
        return rOutPerp + rOutParrarel;
    }

    public static Vector3 RandomInUnitDisk()
    {
        while (true)
        {
            var p = new Vector3((float)Random.Shared.NextDouble() * 2 - 1,
                (float)Random.Shared.NextDouble() * 2 - 1, 0);
            if (p.LengthSquared() < 1)
                return p;
        }
    }
}