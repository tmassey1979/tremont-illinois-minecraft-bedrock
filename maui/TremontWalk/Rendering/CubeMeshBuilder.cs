using TremontWalk.World;

namespace TremontWalk.Rendering;

/// <summary>
/// Builds triangle list (pos + color) from chunk solids for GPU upload.
/// </summary>
public static class CubeMeshBuilder
{
    public static float[] Build(IEnumerable<BoxSolid> solids, Func<string, (float r, float g, float b)> materialColor)
    {
        var list = new List<float>(4096);
        foreach (var b in solids)
        {
            var (r, g, bl) = materialColor(b.Material);
            EmitBox(list, b.MinX, b.MinY, b.MinZ, b.MaxX, b.MaxY, b.MaxZ, r, g, bl);
        }
        return list.ToArray();
    }

    static void EmitBox(List<float> v, float x0, float y0, float z0, float x1, float y1, float z1, float r, float g, float b)
    {
        Quad(v, x0,y0,z0, x1,y0,z0, x1,y1,z0, x0,y1,z0, r,g,b);
        Quad(v, x1,y0,z1, x0,y0,z1, x0,y1,z1, x1,y1,z1, r,g,b);
        Quad(v, x0,y0,z1, x0,y0,z0, x0,y1,z0, x0,y1,z1, r,g,b);
        Quad(v, x1,y0,z0, x1,y0,z1, x1,y1,z1, x1,y1,z0, r,g,b);
        Quad(v, x0,y0,z1, x1,y0,z1, x1,y0,z0, x0,y0,z0, r,g,b);
        Quad(v, x0,y1,z0, x1,y1,z0, x1,y1,z1, x0,y1,z1, r,g,b);
    }

    static void Quad(List<float> v,
        float ax, float ay, float az, float bx, float by, float bz,
        float cx, float cy, float cz, float dx, float dy, float dz,
        float r, float g, float b)
    {
        Tri(v, ax,ay,az, bx,by,bz, cx,cy,cz, r,g,b);
        Tri(v, ax,ay,az, cx,cy,cz, dx,dy,dz, r,g,b);
    }

    static void Tri(List<float> v, float x0,float y0,float z0, float x1,float y1,float z1, float x2,float y2,float z2, float r,float g,float b)
    {
        v.Add(x0); v.Add(y0); v.Add(z0); v.Add(r); v.Add(g); v.Add(b);
        v.Add(x1); v.Add(y1); v.Add(z1); v.Add(r); v.Add(g); v.Add(b);
        v.Add(x2); v.Add(y2); v.Add(z2); v.Add(r); v.Add(g); v.Add(b);
    }

    public static (float r, float g, float b) DefaultPalette(string material) => material switch
    {
        "school" or "brick" => (0.55f, 0.27f, 0.07f),
        "church" => (0.44f, 0.50f, 0.56f),
        "library" => (0.37f, 0.62f, 0.63f),
        "civic" => (0.80f, 0.52f, 0.25f),
        "fire" => (0.70f, 0.13f, 0.13f),
        "commercial" => (0.82f, 0.41f, 0.12f),
        "road" => (0.18f, 0.18f, 0.18f),
        "ground" => (0.24f, 0.36f, 0.23f),
        _ => (0.7f, 0.7f, 0.7f)
    };
}
