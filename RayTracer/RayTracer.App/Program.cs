// See https://aka.ms/new-console-template for more information

namespace RayTracer.App;

class Program
{
    static void Main(string[] args)
    {
        Scene world = new Scene();
        var groundMaterial = new Lambertian(new Vector3(0.5f, 0.5f, 0.5f));
        world.Add(new Sphere(new Vector3(0, -1000, 0), 1000, groundMaterial));
        world.Add(new Sphere(new Vector3(0, 0, 0), 1000, new EmissiveMaterial(new Vector3(0.5f, 0.7f, 1.0f))));
        for(int a = -11; a < 11; a++)
        {
            for (int b = -11; b < 11; b++)
            {
                float chooseMat = (float)Random.Shared.NextDouble();
                Vector3 center = new Vector3(a + 0.9f * (float)Random.Shared.NextDouble(), 0.2f,
                    b + 0.9f * (float)Random.Shared.NextDouble());
                if ((center - new Vector3(4, 0.2f, 0)).Length() > 0.9)
                {
                    Material sphereMaterial;
                    if (chooseMat < 0.8f)
                    {
                        // diffuse
                        var albedo =
                            new Vector3((float)Random.Shared.NextDouble(), (float)Random.Shared.NextDouble(),
                                (float)Random.Shared.NextDouble()) * new Vector3((float)Random.Shared.NextDouble(),
                                (float)Random.Shared.NextDouble(), (float)Random.Shared.NextDouble());
                        sphereMaterial = new Lambertian(albedo);
                        world.Add(new Sphere(center, 0.2f, sphereMaterial));
                    }
                    else if (chooseMat < 0.95f)
                    {
                        // metal
                        var albedo = new Vector3((float)Random.Shared.NextDouble() * 0.5f + 0.5f,
                            (float)Random.Shared.NextDouble() * 0.5f + 0.5f,
                            (float)Random.Shared.NextDouble() * 0.5f + 0.5f);
                        var fuzz = (float)Random.Shared.NextDouble() * 0.5f;
                        sphereMaterial = new Metal(albedo, fuzz);
                        world.Add(new Sphere(center, 0.2f, sphereMaterial));
                    }
                    else
                    {
                        // glass
                        sphereMaterial = new Dielectric(1.5f);
                        world.Add(new Sphere(center, 0.2f, sphereMaterial));
                    }
                }
            }
        } 
        var material1 = new Dielectric(1.5f);
        world.Add(new Sphere(new Vector3(0, 1, 0), 1.0f, material1));
        var material2 = new Lambertian(new Vector3(0.4f, 0.2f, 0.1f));
        world.Add(new Sphere(new Vector3(-4, 1, 0), 1.0f, material2));
        var material3 = new Metal(new Vector3(0.7f, 0.6f, 0.5f), 0.0f);
        world.Add(new Sphere(new Vector3(4, 1, 0), 1.0f, material3));
        Camera camera = new Camera();
        camera.Fov = 20.0f;
        camera.Position = new Vector3(13, 2, 3);
        camera.Target = new Vector3(0, 0, -1);
        camera.DefocusAngle = 0.6f;
        camera.FocusDist = 10.0f;
        Image image = camera.Render(world);
        Console.WriteLine(image);
    }
}
