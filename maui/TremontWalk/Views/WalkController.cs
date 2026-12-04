namespace TremontWalk.Views;

/// <summary>Main walk loop host logic for a GraphicsView page.</summary>
public class WalkController
{
    public Data.AppBootstrap Boot { get; }
    public WorldSession Session { get; }
    public Rendering.TopDownPreview Preview { get; } = new();

    public WalkController(Data.AppBootstrap boot)
    {
        Boot = boot;
        Session = new WorldSession(boot);
    }

    public void OnTouchPress(int id, float x, float y) => Session.Touch.OnPressed(id, x, y);
    public void OnTouchMove(int id, float x, float y) => Session.Touch.OnMoved(id, x, y);
    public void OnTouchRelease(int id) => Session.Touch.OnReleased(id);
    public void OnResize(float w, float h) => Session.Touch.SetViewSize(w, h);

    public void Frame(float dt) => Session.Tick(dt);

    public void Paint(ICanvas canvas, RectF dirty)
    {
        Preview.Draw(canvas, dirty, Boot.Registry, Session.Camera.X, Session.Camera.Z);
    }
}
