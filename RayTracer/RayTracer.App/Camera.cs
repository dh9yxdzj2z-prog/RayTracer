namespace RayTracer.App;

public class Camera
{
    private float _fov = 90.0f;
    private float _aspectRatio = 16.0f / 9.0f;
    private int _imageWidth = 1200;
    private Vector3 _position = new Vector3(0, 0, 0);
    private Vector3 _target = new Vector3(0, 0, -1);
    private int _imageHeight;
    private Vector3 _pixelDu;
    private Vector3 _pixelDv;
    private Vector3 _viewportCorner;
    private float _defocusAngle = 0;
    private float _focusDist = 10;
    private Vector3 _defocusDiskU;
    private Vector3 _defocusDiskV;
    public int MaxDepth { get; set; } = 50;
    public int SamplesPerPixel { get; set; } = 500;
    
    public float Fov
    {
        get => _fov;
        set
        {
            _fov = value;
            Recalculate();
        }
    }

    public float AspectRatio
    {
        get => _aspectRatio;
        set
        {
            _aspectRatio = value;
            Recalculate();
        }
    }

    public int ImageWidth
    {
        get => _imageWidth;
        set
        {
            _imageWidth = value;
            Recalculate();
        }
    }

    public Vector3 Position
    {
        get => _position;
        set
        {
            _position = value;
            Recalculate();
        }
    }

    public Vector3 Target
    {
        get => _target;
        set
        {
            _target = value;
            Recalculate();
        }
    }

    public float DefocusAngle
    {
        get => _defocusAngle;
        set
        {
            _defocusAngle = value;
            Recalculate();
        }
    }

    public float FocusDist
    {
        get => _focusDist;
        set
        {
            _focusDist = value;
            Recalculate();
        }
    }

    public Camera()
    {
        Recalculate();
    }

    private void Recalculate()
    {
        _imageHeight = (int)(ImageWidth / AspectRatio);
        float theta = Fov * MathF.PI / 180.0f;
        float h = MathF.Tan(theta / 2.0f);
        float viewportHeight = 2.0f * h * FocusDist;
        float viewportWidth = viewportHeight * AspectRatio;
        Vector3 w = (Position - Target).Normalize();
        Vector3 u = Vector3.Cross(new Vector3(0, 1, 0), w).Normalize();
        Vector3 v = Vector3.Cross(w, u);
        Vector3 viewportU = viewportWidth * u;
        Vector3 viewPortV = viewportHeight * -v;
        _pixelDu = viewportU / ImageWidth;
        _pixelDv = viewPortV / _imageHeight;
        _viewportCorner = Position - (FocusDist * w) - viewportU / 2.0f - viewPortV / 2.0f +
                          0.5f * (_pixelDu + _pixelDv);
        var defocusRadius = FocusDist * MathF.Tan(DefocusAngle * MathF.PI / 180.0f);
        _defocusDiskU = u * defocusRadius;
        _defocusDiskV = v * defocusRadius;
    }

    public Image Render(IHittable world)
    {
        Image image = new Image(_imageWidth, _imageHeight);
        for (int j = 0; j < image.Height; j++)
        {
            for (int i = 0; i < image.Width; i++)
            {
                Vector3 accumulator = new Vector3(0, 0, 0);
                for(int k = 0; k < SamplesPerPixel; k++)
                {
                    float offsetX = (float)Random.Shared.NextDouble() - 0.5f;
                    float offsetY = (float)Random.Shared.NextDouble() - 0.5f;
                    Vector3 pixelSample = _viewportCorner + ((i + offsetX) * _pixelDu) + ((j + offsetY) * _pixelDv);
                    Vector3 rayOrigin = (DefocusAngle <= 0) ? Position : DefocusDiskSample();
                    Vector3 rayDirection = pixelSample - rayOrigin;
                    Ray ray = new Ray(rayOrigin, rayDirection);
                    accumulator += RayColor(ray, MaxDepth, world);
                }

                image[i, j] = accumulator / SamplesPerPixel;
            }
        }

        return image;
    }

    public Vector3 DefocusDiskSample()
    {
        var p = Vector3.RandomInUnitDisk();
        return Position + (p.X * _defocusDiskU) + (p.Y * _defocusDiskV);
    }

    private Vector3 RayColor(Ray ray, int depth, IHittable world)
    {
        if (depth <= 0)
            return new Vector3(0, 0, 0);

        if (world.Hit(ray, 0.001f, float.PositiveInfinity, out HitInfo hitInfo))
        {
            Vector3 emitted = hitInfo.Mat?.Emit() ?? new Vector3(0, 0, 0);
            if (hitInfo.Mat != null &&
                hitInfo.Mat.Scatter(in ray, ref hitInfo, out Vector3 attenuation, out Ray scattered))
            {
                return emitted + attenuation * RayColor(scattered, depth - 1, world);
            }

            return emitted;
        }

        return new Vector3(0, 0, 0);
    }
}