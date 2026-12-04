using System.Text.Json;

namespace EarthBlocksApp.Views;

public partial class MainPage : ContentPage
{
    float _camX = 1566, _camZ = 1513;
    float _lastX, _lastY;
    bool _dragging;
    PackData? _pack;
    const float MetersPerPixel = 0.45f;

    public MainPage()
    {
        InitializeComponent();
        Loaded += async (_, _) => await InitAsync();
    }

    async Task InitAsync()
    {
        try
        {
            _pack = await PackData.LoadBundledAsync("CityPacks/tremont-il.json");
            if (_pack.Spawn is { Length: >= 3 })
            {
                _camX = _pack.Spawn[0];
                _camZ = _pack.Spawn[2];
            }
            StatusLabel.Text = $"{_pack.Name}  ·  {_pack.Buildings.Count} buildings  ·  spawn library area";
            TitleLabel.Text = "EarthBlocks — " + _pack.Name;
        }
        catch (Exception ex)
        {
            StatusLabel.Text = "Pack load: " + ex.Message;
            _pack = PackData.DemoFallback();
        }

        MapView.Drawable = new MapDrawable(this);
        MapView.Invalidate();
    }

    void OnStartInteraction(object? sender, TouchEventArgs e)
    {
        var t = e.Touches.FirstOrDefault();
        if (t == null) return;
        _dragging = true;
        _lastX = t.X;
        _lastY = t.Y;
    }

    void OnDragInteraction(object? sender, TouchEventArgs e)
    {
        if (!_dragging) return;
        var t = e.Touches.FirstOrDefault();
        if (t == null) return;
        var dx = t.X - _lastX;
        var dy = t.Y - _lastY;
        _lastX = t.X;
        _lastY = t.Y;
        _camX -= dx * MetersPerPixel;
        _camZ += dy * MetersPerPixel;
        MapView.Invalidate();
    }

    void OnEndInteraction(object? sender, TouchEventArgs e) => _dragging = false;

    void Paint(ICanvas canvas, RectF dirty)
    {
        canvas.FillColor = Color.FromRgb(45, 90, 50);
        canvas.FillRectangle(dirty);

        float cx = dirty.Width * 0.5f;
        float cy = dirty.Height * 0.5f;

        PointF W(float x, float z) =>
            new(cx + (x - _camX) / MetersPerPixel, cy - (z - _camZ) / MetersPerPixel);

        if (_pack == null) return;

        foreach (var r in _pack.Roads)
        {
            if (r.Min is not { Length: >= 3 } || r.Max is not { Length: >= 3 }) continue;
            var a = W(r.Min[0], r.Min[2]);
            var b = W(r.Max[0], r.Max[2]);
            canvas.FillColor = Color.FromRgb(45, 45, 45);
            canvas.FillRectangle(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y),
                Math.Max(2, Math.Abs(b.X - a.X)), Math.Max(2, Math.Abs(b.Y - a.Y)));
        }

        foreach (var b in _pack.Buildings)
        {
            if (b.Min is not { Length: >= 3 } || b.Max is not { Length: >= 3 }) continue;
            var a = W(b.Min[0], b.Min[2]);
            var c = W(b.Max[0], b.Max[2]);
            canvas.FillColor = Mat(b.Material);
            canvas.FillRectangle(Math.Min(a.X, c.X), Math.Min(a.Y, c.Y),
                Math.Max(2, Math.Abs(c.X - a.X)), Math.Max(2, Math.Abs(c.Y - a.Y)));
        }

        canvas.FillColor = Colors.Yellow;
        canvas.FillCircle(cx, cy, 7);
        canvas.FontColor = Colors.White;
        canvas.FontSize = 12;
        canvas.DrawString($"{_camX:0}, {_camZ:0}", 12, dirty.Height - 28, HorizontalAlignment.Left);
    }

    static Color Mat(string? m) => m switch
    {
        "school" => Color.FromRgb(139, 69, 19),
        "church" => Color.FromRgb(112, 128, 144),
        "library" => Color.FromRgb(95, 158, 160),
        "civic" => Color.FromRgb(205, 133, 63),
        "fire" => Color.FromRgb(178, 34, 34),
        "commercial" => Color.FromRgb(210, 105, 30),
        "residential" => Color.FromRgb(196, 165, 116),
        "road" => Color.FromRgb(40, 40, 40),
        _ => Colors.Gray
    };

    sealed class MapDrawable(MainPage page) : IDrawable
    {
        public void Draw(ICanvas canvas, RectF dirty) => page.Paint(canvas, dirty);
    }
}

public sealed class PackData
{
    public string Name { get; set; } = "";
    public List<Solid> Buildings { get; set; } = new();
    public List<Solid> Roads { get; set; } = new();
    public float[]? Spawn { get; set; }

    public sealed class Solid
    {
        public float[]? Min { get; set; }
        public float[]? Max { get; set; }
        public string? Material { get; set; }
    }

    public static async Task<PackData> LoadBundledAsync(string logicalName)
    {
        await using var stream = await FileSystem.OpenAppPackageFileAsync(logicalName);
        using var reader = new StreamReader(stream);
        var json = await reader.ReadToEndAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var pack = new PackData { Name = root.GetProperty("name").GetString() ?? "City" };
        if (root.TryGetProperty("spawn", out var sp) && sp.TryGetProperty("position", out var pos))
            pack.Spawn = pos.EnumerateArray().Select(x => x.GetSingle()).ToArray();

        void ReadSolids(string prop, List<Solid> list)
        {
            if (!root.TryGetProperty(prop, out var arr)) return;
            foreach (var el in arr.EnumerateArray())
            {
                var s = new Solid { Material = el.TryGetProperty("material", out var m) ? m.GetString() : "commercial" };
                if (el.TryGetProperty("min", out var mn))
                    s.Min = mn.EnumerateArray().Select(x => x.GetSingle()).ToArray();
                if (el.TryGetProperty("max", out var mx))
                    s.Max = mx.EnumerateArray().Select(x => x.GetSingle()).ToArray();
                list.Add(s);
            }
        }
        ReadSolids("buildings", pack.Buildings);
        ReadSolids("roads", pack.Roads);
        return pack;
    }

    public static PackData DemoFallback() => new()
    {
        Name = "Demo",
        Spawn = new[] { 0f, 1.7f, 0f },
        Buildings = { new Solid { Min = new[] { -10f, 0f, -10f }, Max = new[] { 10f, 6f, 10f }, Material = "library" } }
    };
}
