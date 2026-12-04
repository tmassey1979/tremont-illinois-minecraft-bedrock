using TremontWalk.Data;
using TremontWalk.Rendering;

namespace TremontWalk.Views;

public partial class WalkPage : ContentPage
{
    AppBootstrap? _boot;
    TopDownPreview _preview = new() { MetersPerPixel = 0.4f };
    float _camX, _camZ;
    float _lastX, _lastY;
    bool _dragging;
    IDispatcherTimer? _timer;

    public WalkPage()
    {
        InitializeComponent();
        Loaded += async (_, _) => await InitAsync();
    }

    async Task InitAsync()
    {
        try
        {
            var root = Path.Combine(FileSystem.AppDataDirectory, "CityPacks");
            if (!Directory.Exists(root) || !Directory.EnumerateFiles(root, "*.json", SearchOption.AllDirectories).Any())
            {
                var alt = Path.Combine(AppContext.BaseDirectory, "CityPacks");
                if (Directory.Exists(alt)) root = alt;
            }

            _boot = new AppBootstrap
            {
                StartConfig = new StartLocationConfig
                {
                    Mode = StartMode.Poi,
                    Poi = "Tremont District Public Library"
                }
            };
            await _boot.InitializeAsync(root);
            _camX = _boot.Start.X;
            _camZ = _boot.Start.Z;
            StatusLabel.Text = $"Start: {_boot.Start.Label}  |  Packs: {_boot.Registry.All.Count}";
            MapView.Drawable = new MapDrawable(this);
            MapView.Invalidate();

            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(33);
            _timer.Tick += (_, _) => MapView.Invalidate();
            _timer.Start();
        }
        catch (Exception ex)
        {
            StatusLabel.Text = "Init error: " + ex.Message;
        }
    }

    void OnStartInteraction(object? sender, TouchEventArgs e)
    {
        var p = e.Touches.FirstOrDefault();
        if (p == null) return;
        _dragging = true;
        _lastX = p.X; _lastY = p.Y;
    }

    void OnDragInteraction(object? sender, TouchEventArgs e)
    {
        if (!_dragging) return;
        var p = e.Touches.FirstOrDefault();
        if (p == null) return;
        float dx = p.X - _lastX, dy = p.Y - _lastY;
        _lastX = p.X; _lastY = p.Y;
        float mpp = _preview.MetersPerPixel;
        _camX -= dx * mpp;
        _camZ += dy * mpp;
        _boot?.Chunks?.Update(_camX, _camZ);
    }

    void OnEndInteraction(object? sender, TouchEventArgs e) => _dragging = false;

    sealed class MapDrawable : IDrawable
    {
        readonly WalkPage _page;
        public MapDrawable(WalkPage page) => _page = page;
        public void Draw(ICanvas canvas, RectF dirty)
        {
            if (_page._boot == null) return;
            _page._preview.Draw(canvas, dirty, _page._boot.Registry, _page._camX, _page._camZ);
        }
    }
}
