using System.Text.Json;

namespace EarthBlocksApp.Views;

public partial class MainPage : ContentPage
{
    float _camX = 1566, _camY = 1.7f, _camZ = 1513;
    float _yaw, _pitch;
    float _lastX, _lastY;
    bool _dragging;
    PackData? _pack;
    float _mpp = 0.45f;
    bool _walkMode;
    const float PlayerRadius = 0.4f;
    float _moveFwd, _moveStrafe;
    IDispatcherTimer? _walkTimer;

    public MainPage()
    {
        InitializeComponent();
        Loaded += async (_, _) => await InitAsync();
        _walkTimer = Dispatcher.CreateTimer();
        _walkTimer.Interval = TimeSpan.FromMilliseconds(16);
        _walkTimer.Tick += OnWalkTick;
    }

    async Task InitAsync()
    {
        try
        {
            _pack = await PackData.LoadAllBundledAsync();
            GoToSpawn();
            StatusLabel.Text = $"{_pack.Name}  ·  {_pack.Buildings.Count} bld  ·  {_pack.Roads.Count} roads  ·  chunk {_pack.ChunkSize}";
            TitleLabel.Text = "EarthBlocks";
            SyncYawUi();
        }
        catch (Exception ex)
        {
            StatusLabel.Text = "Pack load: " + ex.Message;
            _pack = PackData.DemoFallback();
        }
        MapView.Drawable = new MapDrawable(this);
        MapView.Invalidate();
        UpdateHint();
    }

    void GoToSpawn()
    {
        if (_pack?.Spawn is { Length: >= 3 } s)
        {
            _camX = s[0];
            _camY = s.Length > 1 ? Math.Max(s[1], 1.7f) : 1.7f;
            _camZ = s[2];
        }
    }

    void JumpToPoi(string nameContains)
    {
        var poi = _pack?.Pois.FirstOrDefault(p =>
            p.Name?.Contains(nameContains, StringComparison.OrdinalIgnoreCase) == true);
        if (poi?.Position is { Length: >= 3 } pos)
        {
            _camX = pos[0]; _camZ = pos[2];
            StatusLabel.Text = $"At: {poi.Name}";
            MapView.Invalidate();
        }
    }

    void OnJumpLibrary(object? s, EventArgs e) => JumpToPoi("Library");
    void OnJumpFire(object? s, EventArgs e) => JumpToPoi("Fire");
    void OnJumpHs(object? s, EventArgs e) => JumpToPoi("High School");

    void OnHome(object? s, EventArgs e)
    {
        GoToSpawn(); _yaw = 0; _pitch = 0; SyncYawUi();
        StatusLabel.Text = _pack != null ? $"{_pack.Name}  ·  home" : "Home";
        MapView.Invalidate();
    }

    async void OnAbout(object? s, EventArgs e)
    {
        var p = _pack;
        var body = p == null ? "EarthBlocks 0.3.13\nNo pack."
            : $"EarthBlocks 0.3.13\n{p.Name}\n{p.Buildings.Count} buildings · {p.Roads.Count} roads\nChunk size: {p.ChunkSize}m\n{p.Streets.Count} street labels\n\nWalk: slider turns · hold to move\n\ncom.tremont.earthblocks";
        await DisplayAlert("About", body, "OK");
    }

    async void OnShowPois(object? s, EventArgs e)
    {
        if (_pack == null || _pack.Pois.Count == 0) return;
        var names = _pack.Pois.Select(p => p.Name ?? "?").ToArray();
        var pick = await DisplayActionSheet("Jump to POI", "Cancel", null, names);
        if (pick == null || pick == "Cancel") return;
        JumpToPoi(pick);
    }

    void OnModeMap(object? s, EventArgs e)
    {
        _walkMode = false; StopWalkMotion(); if (WalkBar != null) WalkBar.IsVisible = false;
        UpdateHint(); MapView.Invalidate();
    }

    void OnModeWalk(object? s, EventArgs e)
    {
        _walkMode = true; if (WalkBar != null) WalkBar.IsVisible = true; SyncYawUi();
        UpdateHint(); MapView.Invalidate();
    }

    void OnZoomIn(object? s, EventArgs e)
    {
        if (_walkMode) return;
        _mpp = Math.Max(0.12f, _mpp * 0.75f); MapView.Invalidate();
    }
    void OnZoomOut(object? s, EventArgs e)
    {
        if (_walkMode) return;
        _mpp = Math.Min(4f, _mpp * 1.35f); MapView.Invalidate();
    }

    void UpdateHint()
    {
        HintLabel.Text = _walkMode
            ? "Hold ↑ forward · ↓ back · ←→ strafe · slider turns"
            : "Map: pan · +/- zoom · street names when zoomed in";
    }

    void SyncYawUi()
    {
        float y = _yaw % 360f; if (y < 0) y += 360f; _yaw = y;
        if (YawSlider != null)
        {
            YawSlider.ValueChanged -= OnYawSliderChanged;
            YawSlider.Value = y;
            YawSlider.ValueChanged += OnYawSliderChanged;
        }
        if (YawLabel != null) YawLabel.Text = $"{y:0}°";
    }

    void OnYawSliderChanged(object? sender, ValueChangedEventArgs e)
    {
        _yaw = (float)e.NewValue;
        if (YawLabel != null) YawLabel.Text = $"{_yaw:0}°";
        if (_walkMode) MapView.Invalidate();
    }

    void OnStartInteraction(object? sender, TouchEventArgs e)
    {
        var t = e.Touches.FirstOrDefault();
        if (t == null) return;
        _dragging = true;
        _lastX = t.X; _lastY = t.Y;
        _moveFwd = 0; _moveStrafe = 0;
    }

    void OnDragInteraction(object? sender, TouchEventArgs e)
    {
        if (!_dragging) return;
        var t = e.Touches.FirstOrDefault();
        if (t == null) return;
        float dx = t.X - _lastX, dy = t.Y - _lastY;
        _lastX = t.X; _lastY = t.Y;
        if (_walkMode)
        {
            if (Math.Abs(dx) < 2 && Math.Abs(dy) < 2) return;
            if (Math.Abs(dy) >= Math.Abs(dx))
            { _moveFwd = dy < 0 ? 1f : -1f; _moveStrafe = 0; }
            else
            { _moveStrafe = dx < 0 ? -1f : 1f; _moveFwd = 0; }
            if (_walkTimer != null && !_walkTimer.IsRunning) _walkTimer.Start();
        }
        else
        {
            _camX -= dx * _mpp; _camZ += dy * _mpp; MapView.Invalidate();
        }
    }

    void OnEndInteraction(object? sender, TouchEventArgs e)
    { _dragging = false; StopWalkMotion(); }

    void StopWalkMotion()
    { _moveFwd = 0; _moveStrafe = 0; _walkTimer?.Stop(); }

    void OnWalkTick(object? sender, EventArgs e)
    {
        if (!_walkMode || (!_dragging && _moveFwd == 0 && _moveStrafe == 0))
        { _walkTimer?.Stop(); return; }
        float yawR = _yaw * (float)(Math.PI / 180.0);
        float fx = MathF.Sin(yawR), fz = MathF.Cos(yawR);
        float rx = fz, rz = -fx;
        const float speed = 0.55f;
        TryMove(_camX + fx * _moveFwd * speed + rx * _moveStrafe * speed,
                _camZ + fz * _moveFwd * speed + rz * _moveStrafe * speed);
        MapView.Invalidate();
    }

    void TryMove(float nx, float nz)
    {
        if (!Collides(nx, _camZ)) _camX = nx;
        if (!Collides(_camX, nz)) _camZ = nz;
    }

    bool Collides(float x, float z)
    {
        if (_pack == null) return false;
        foreach (var b in _pack.Buildings)
        {
            if (b.Min is not { Length: >= 3 } || b.Max is not { Length: >= 3 }) continue;
            if (b.Max[1] < 0.5f) continue;
            if (x >= b.Min[0] - PlayerRadius && x <= b.Max[0] + PlayerRadius &&
                z >= b.Min[2] - PlayerRadius && z <= b.Max[2] + PlayerRadius) return true;
        }
        return false;
    }

    void Paint(ICanvas canvas, RectF dirty)
    {
        if (_walkMode) { PaintWalk(canvas, dirty); PaintMinimap(canvas, dirty); }
        else PaintMap(canvas, dirty);
    }

    void PaintMinimap(ICanvas canvas, RectF dirty)
    {
        const float size = 110f;
        float ox = dirty.Width - size - 12, oy = 12;
        var box = new RectF(ox, oy, size, size);
        canvas.SaveState();
        canvas.FillColor = Color.FromRgba(0, 0, 0, 160);
        canvas.FillRoundedRectangle(box, 8);
        canvas.ClipRectangle(box);
        float mpp = 2.5f, cx = ox + size * 0.5f, cy = oy + size * 0.5f;
        PointF W(float x, float z) => new(cx + (x - _camX) / mpp, cy - (z - _camZ) / mpp);
        const float range = 320f;
        if (_pack != null)
        {
            foreach (var r in _pack.Roads)
            {
                if (r.Min is not { Length: >= 3 } || r.Max is not { Length: >= 3 }) continue;
                float mx = (r.Min[0] + r.Max[0]) * 0.5f, mz = (r.Min[2] + r.Max[2]) * 0.5f;
                if (Math.Abs(mx - _camX) > range || Math.Abs(mz - _camZ) > range) continue;
                var a = W(r.Min[0], r.Min[2]); var b = W(r.Max[0], r.Max[2]);
                canvas.FillColor = Color.FromRgb(55, 55, 55);
                canvas.FillRectangle(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(1, Math.Abs(b.X - a.X)), Math.Max(1, Math.Abs(b.Y - a.Y)));
            }
            foreach (var b in _pack.Buildings)
            {
                if (b.Min is not { Length: >= 3 } || b.Max is not { Length: >= 3 }) continue;
                float mx = (b.Min[0] + b.Max[0]) * 0.5f, mz = (b.Min[2] + b.Max[2]) * 0.5f;
                if (Math.Abs(mx - _camX) > range || Math.Abs(mz - _camZ) > range) continue;
                var a = W(b.Min[0], b.Min[2]); var c = W(b.Max[0], b.Max[2]);
                canvas.FillColor = Mat(b.Material);
                canvas.FillRectangle(Math.Min(a.X, c.X), Math.Min(a.Y, c.Y), Math.Max(1, Math.Abs(c.X - a.X)), Math.Max(1, Math.Abs(c.Y - a.Y)));
            }
        }
        canvas.FillColor = Colors.Yellow; canvas.FillCircle(cx, cy, 4);
        float yawR = _yaw * (float)(Math.PI / 180.0);
        canvas.StrokeColor = Colors.Yellow; canvas.StrokeSize = 2;
        canvas.DrawLine(cx, cy, cx + MathF.Sin(yawR) * 12, cy - MathF.Cos(yawR) * 12);
        canvas.RestoreState();
        canvas.StrokeColor = Color.FromRgba(255, 255, 255, 180); canvas.StrokeSize = 1.5f;
        canvas.DrawRoundedRectangle(box, 8);
    }

    void PaintMap(ICanvas canvas, RectF dirty)
    {
        canvas.FillColor = Color.FromRgb(45, 90, 50); canvas.FillRectangle(dirty);
        float cx = dirty.Width * 0.5f, cy = dirty.Height * 0.5f;
        PointF W(float x, float z) => new(cx + (x - _camX) / _mpp, cy - (z - _camZ) / _mpp);
        if (_pack == null) return;
        foreach (var r in _pack.Roads)
        {
            if (r.Min is not { Length: >= 3 } || r.Max is not { Length: >= 3 }) continue;
            var a = W(r.Min[0], r.Min[2]); var b = W(r.Max[0], r.Max[2]);
            canvas.FillColor = Color.FromRgb(45, 45, 45);
            canvas.FillRectangle(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(2, Math.Abs(b.X - a.X)), Math.Max(2, Math.Abs(b.Y - a.Y)));
        }
        foreach (var b in _pack.Buildings)
        {
            if (b.Min is not { Length: >= 3 } || b.Max is not { Length: >= 3 }) continue;
            var a = W(b.Min[0], b.Min[2]); var c = W(b.Max[0], b.Max[2]);
            canvas.FillColor = Mat(b.Material);
            canvas.FillRectangle(Math.Min(a.X, c.X), Math.Min(a.Y, c.Y), Math.Max(2, Math.Abs(c.X - a.X)), Math.Max(2, Math.Abs(c.Y - a.Y)));
        }
        foreach (var p in _pack.Pois)
        {
            if (p.Position is not { Length: >= 3 }) continue;
            var s = W(p.Position[0], p.Position[2]);
            canvas.FillColor = Colors.White; canvas.FillCircle(s.X, s.Y, 3);
        }
        if (_mpp < 1.6f && _pack.Streets.Count > 0)
        {
            canvas.FontSize = 11;
            canvas.FontColor = Color.FromRgba(255, 245, 200, 220);
            foreach (var st in _pack.Streets)
            {
                if (st.Position is not { Length: >= 3 } || string.IsNullOrEmpty(st.Name)) continue;
                float sdx = st.Position[0] - _camX, sdz = st.Position[2] - _camZ;
                if (Math.Abs(sdx) > 400 || Math.Abs(sdz) > 400) continue;
                var sp = W(st.Position[0], st.Position[2]);
                if (sp.X < -40 || sp.X > dirty.Width + 40 || sp.Y < -20 || sp.Y > dirty.Height + 20) continue;
                canvas.DrawString(st.Name, sp.X, sp.Y, HorizontalAlignment.Center);
            }
        }
        canvas.FillColor = Colors.Yellow; canvas.FillCircle(cx, cy, 7);
        canvas.FontColor = Colors.White; canvas.FontSize = 12;
        canvas.DrawString($"{_camX:0}, {_camZ:0}", 12, dirty.Height - 28, HorizontalAlignment.Left);
    }

    void PaintWalk(ICanvas canvas, RectF dirty)
    {
        float horizon = dirty.Height * (0.45f + _pitch / 200f);
        horizon = Math.Clamp(horizon, dirty.Height * 0.25f, dirty.Height * 0.65f);
        canvas.FillColor = Color.FromRgb(135, 180, 220);
        canvas.FillRectangle(0, 0, dirty.Width, horizon);
        canvas.FillColor = Color.FromRgb(45, 90, 50);
        canvas.FillRectangle(0, horizon, dirty.Width, dirty.Height - horizon);
        float cx = dirty.Width * 0.5f;
        float yawR = _yaw * (float)(Math.PI / 180.0);
        float cos = MathF.Cos(yawR), sin = MathF.Sin(yawR);
        var draws = new List<(float depth, Action draw)>();

        void ProjectBox(float x0, float y0, float z0, float x1, float y1, float z1, Color color)
        {
            var corners = new (float x, float y, float z)[8];
            int i = 0;
            foreach (var (x, y, z) in new[] {
                (x0,y0,z0),(x1,y0,z0),(x1,y0,z1),(x0,y0,z1),
                (x0,y1,z0),(x1,y1,z0),(x1,y1,z1),(x0,y1,z1)})
            {
                float lx = x - _camX, lz = z - _camZ;
                corners[i++] = (lx * cos - lz * sin, y - _camY, lx * sin + lz * cos);
            }
            float minD = float.MaxValue;
            for (int k = 0; k < 8; k++)
                if (corners[k].z > 0.5f) minD = Math.Min(minD, corners[k].z);
            if (minD > 220 || minD == float.MaxValue) return;
            PointF Proj((float x, float y, float z) c)
            {
                float d = Math.Max(c.z, 0.5f);
                float scale = 220f / d;
                return new PointF(cx + c.x * scale, horizon - c.y * scale);
            }
            draws.Add((minD, () =>
            {
                for (int e = 0; e < 4; e++)
                {
                    int n = (e + 1) % 4;
                    if (corners[e].z < 0.3f && corners[n].z < 0.3f) continue;
                    var a = Proj(corners[e]); var b = Proj(corners[n]);
                    var cpt = Proj(corners[n + 4]); var dpt = Proj(corners[e + 4]);
                    var path = new PathF();
                    path.MoveTo(a); path.LineTo(b); path.LineTo(cpt); path.LineTo(dpt); path.Close();
                    canvas.FillColor = color; canvas.FillPath(path);
                    canvas.StrokeColor = Color.FromRgba(0, 0, 0, 80); canvas.StrokeSize = 1; canvas.DrawPath(path);
                }
            }));
        }

        if (_pack != null)
        {
            foreach (var r in _pack.Roads)
            {
                if (r.Min is not { Length: >= 3 } || r.Max is not { Length: >= 3 }) continue;
                ProjectBox(r.Min[0], 0, r.Min[2], r.Max[0], 0.12f, r.Max[2], Color.FromRgb(50, 50, 50));
            }
            foreach (var b in _pack.Buildings)
            {
                if (b.Min is not { Length: >= 3 } || b.Max is not { Length: >= 3 }) continue;
                ProjectBox(b.Min[0], b.Min[1], b.Min[2], b.Max[0], Math.Max(b.Max[1], 3f), b.Max[2], Mat(b.Material));
            }
        }
        foreach (var item in draws.OrderByDescending(d => d.depth)) item.draw();
        canvas.StrokeColor = Colors.White; canvas.StrokeSize = 1;
        canvas.DrawLine(cx - 8, dirty.Height * 0.5f, cx + 8, dirty.Height * 0.5f);
        canvas.DrawLine(cx, dirty.Height * 0.5f - 8, cx, dirty.Height * 0.5f + 8);
        canvas.FontColor = Colors.White; canvas.FontSize = 12;
        canvas.DrawString($"walk  {_camX:0},{_camZ:0}", 12, dirty.Height - 28, HorizontalAlignment.Left);
    }

    static Color Mat(string? m) => m switch
    {
        "school" => Color.FromRgb(160, 110, 70),
        "church" => Color.FromRgb(130, 140, 150),
        "library" => Color.FromRgb(100, 150, 160),
        "civic" => Color.FromRgb(190, 150, 100),
        "fire" => Color.FromRgb(180, 60, 50),
        "commercial" => Color.FromRgb(200, 140, 90),
        "residential" => Color.FromRgb(200, 175, 140),
        "road" => Color.FromRgb(40, 40, 40),
        _ => Color.FromRgb(150, 150, 150)
    };

    sealed class MapDrawable(MainPage page) : IDrawable
    {
        public void Draw(ICanvas canvas, RectF dirty) => page.Paint(canvas, dirty);
    }
}

public sealed class PackData
{
    public string Name { get; set; } = "";
    public int ChunkSize { get; set; } = 256;
    public List<Solid> Buildings { get; set; } = new();
    public List<Solid> Roads { get; set; } = new();
    public List<Poi> Pois { get; set; } = new();
    public List<Street> Streets { get; set; } = new();
    public float[]? Spawn { get; set; }

    public sealed class Solid
    {
        public string? Id { get; set; }
        public float[]? Min { get; set; }
        public float[]? Max { get; set; }
        public string? Material { get; set; }
    }
    public sealed class Poi { public string? Name { get; set; } public float[]? Position { get; set; } public string? Type { get; set; } }
    public sealed class Street { public string? Name { get; set; } public float[]? Position { get; set; } }

    public static async Task<PackData> LoadAllBundledAsync()
    {
        return await LoadOneAsync("CityPacks/tremont-il.json");
    }

    static async Task<PackData> LoadOneAsync(string logicalName)
    {
        await using var stream = await FileSystem.OpenAppPackageFileAsync(logicalName);
        using var reader = new StreamReader(stream);
        var json = await reader.ReadToEndAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var pack = new PackData { Name = root.GetProperty("name").GetString() ?? "City" };
        if (root.TryGetProperty("chunkSize", out var cs) && cs.TryGetInt32(out var csv)) pack.ChunkSize = csv;
        if (root.TryGetProperty("spawn", out var sp) && sp.TryGetProperty("position", out var pos))
            pack.Spawn = pos.EnumerateArray().Select(x => x.GetSingle()).ToArray();

        void ReadSolids(string prop, List<Solid> list)
        {
            if (!root.TryGetProperty(prop, out var arr)) return;
            foreach (var el in arr.EnumerateArray())
            {
                var s = new Solid
                {
                    Id = el.TryGetProperty("id", out var id) ? id.GetString() : null,
                    Material = el.TryGetProperty("material", out var m) ? m.GetString() : "residential",
                };
                if (el.TryGetProperty("min", out var mn)) s.Min = mn.EnumerateArray().Select(x => x.GetSingle()).ToArray();
                if (el.TryGetProperty("max", out var mx)) s.Max = mx.EnumerateArray().Select(x => x.GetSingle()).ToArray();
                list.Add(s);
            }
        }
        ReadSolids("buildings", pack.Buildings);
        ReadSolids("roads", pack.Roads);

        async Task LoadPartArraysAsync(string prop, List<Solid> target)
        {
            if (!root.TryGetProperty(prop, out var arr) || arr.ValueKind != JsonValueKind.Array) return;
            foreach (var el in arr.EnumerateArray())
            {
                var partName = el.GetString();
                if (string.IsNullOrEmpty(partName)) continue;
                var file = partName.Split('/').Last();
                foreach (var logical in new[] { partName, "CityPacks/" + file, file })
                {
                    try
                    {
                        await using var ps = await FileSystem.OpenAppPackageFileAsync(logical);
                        using var pr = new StreamReader(ps);
                        var pjson = await pr.ReadToEndAsync();
                        using var pdoc = JsonDocument.Parse(pjson);
                        if (pdoc.RootElement.ValueKind != JsonValueKind.Array) continue;
                        foreach (var pe in pdoc.RootElement.EnumerateArray())
                        {
                            var s = new Solid
                            {
                                Id = pe.TryGetProperty("id", out var id) ? id.GetString() : null,
                                Material = pe.TryGetProperty("material", out var m) ? m.GetString() : "residential",
                            };
                            if (pe.TryGetProperty("min", out var mn))
                                s.Min = mn.EnumerateArray().Select(x => x.GetSingle()).ToArray();
                            if (pe.TryGetProperty("max", out var mx))
                                s.Max = mx.EnumerateArray().Select(x => x.GetSingle()).ToArray();
                            target.Add(s);
                        }
                        break;
                    }
                    catch { }
                }
            }
        }
        await LoadPartArraysAsync("buildingParts", pack.Buildings);
        await LoadPartArraysAsync("roadParts", pack.Roads);

        if (root.TryGetProperty("pois", out var pois))
        {
            foreach (var el in pois.EnumerateArray())
            {
                var p = new Poi
                {
                    Name = el.TryGetProperty("name", out var n) ? n.GetString() : null,
                    Type = el.TryGetProperty("type", out var t) ? t.GetString() : null
                };
                if (el.TryGetProperty("position", out var pp))
                    p.Position = pp.EnumerateArray().Select(x => x.GetSingle()).ToArray();
                pack.Pois.Add(p);
            }
        }
        if (root.TryGetProperty("streets", out var streets) && streets.ValueKind == JsonValueKind.Array)
        {
            foreach (var el in streets.EnumerateArray())
            {
                var st = new Street { Name = el.TryGetProperty("name", out var sn) ? sn.GetString() : null };
                if (el.TryGetProperty("position", out var spp))
                    st.Position = spp.EnumerateArray().Select(x => x.GetSingle()).ToArray();
                pack.Streets.Add(st);
            }
        }
        return pack;
    }

    public static PackData DemoFallback() => new()
    {
        Name = "Tremont, Illinois (fallback)",
        ChunkSize = 256,
        Spawn = new[] { 1566f, 1.7f, 1513f },
        Buildings =
        {
            new Solid { Id="library", Min=new[]{1552f,0f,1503f}, Max=new[]{1580f,6f,1523f}, Material="library" },
        },
        Pois = { new Poi { Name = "Tremont District Public Library", Position = new[] { 1566f, 0f, 1513f }, Type = "library" } }
    };
}
