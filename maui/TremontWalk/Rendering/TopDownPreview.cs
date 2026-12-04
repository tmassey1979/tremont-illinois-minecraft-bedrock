using TremontWalk.Data;

namespace TremontWalk.Rendering;

/// <summary>
/// CPU top-down draw for MAUI GraphicsView until full 3D is wired.
/// </summary>
public sealed class TopDownPreview
{
    public float MetersPerPixel { get; set; } = 0.5f;
    public float CenterX { get; set; }
    public float CenterZ { get; set; }

    public void Draw(ICanvas canvas, RectF dirty, CityRegistry registry, float camX, float camZ)
    {
        CenterX = camX;
        CenterZ = camZ;
        canvas.FillColor = Color.FromRgb(45, 90, 50);
        canvas.FillRectangle(dirty);

        float cx = dirty.Width * 0.5f;
        float cy = dirty.Height * 0.5f;

        PointF WorldToScreen(float x, float z)
        {
            float sx = cx + (x - CenterX) / MetersPerPixel;
            float sy = cy - (z - CenterZ) / MetersPerPixel;
            return new PointF(sx, sy);
        }

        foreach (var pack in registry.All)
        {
            foreach (var r in pack.Roads)
            {
                r.GetAabb(out var x0, out _, out var z0, out var x1, out _, out var z1);
                var a = WorldToScreen(x0, z0);
                var b = WorldToScreen(x1, z1);
                canvas.FillColor = Color.FromRgb(40, 40, 40);
                canvas.FillRectangle(
                    Math.Min(a.X, b.X), Math.Min(a.Y, b.Y),
                    Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y));
            }
            foreach (var bld in pack.Buildings)
            {
                bld.GetAabb(out var x0, out _, out var z0, out var x1, out _, out var z1);
                var a = WorldToScreen(x0, z0);
                var b = WorldToScreen(x1, z1);
                canvas.FillColor = MaterialColor(bld.Material);
                canvas.FillRectangle(
                    Math.Min(a.X, b.X), Math.Min(a.Y, b.Y),
                    Math.Abs(b.X - a.X) + 1, Math.Abs(b.Y - a.Y) + 1);
            }
        }

        canvas.FillColor = Colors.Yellow;
        canvas.FillCircle(cx, cy, 6);
    }

    static Color MaterialColor(string m) => m switch
    {
        "school" => Color.FromRgb(139, 69, 19),
        "church" => Color.FromRgb(112, 128, 144),
        "library" => Color.FromRgb(95, 158, 160),
        "civic" => Color.FromRgb(205, 133, 63),
        "fire" => Color.FromRgb(178, 34, 34),
        "commercial" => Color.FromRgb(210, 105, 30),
        "road" => Color.FromRgb(40, 40, 40),
        _ => Colors.Gray
    };
}
