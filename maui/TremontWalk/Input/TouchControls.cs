namespace TremontWalk.Input;

/// <summary>
/// Bare-min split controls: left half = move stick, right half = look drag.
/// </summary>
public sealed class TouchControls
{
    public float MoveX { get; private set; }
    public float MoveZ { get; private set; }

    private int? _lookId;
    private int? _moveId;
    private float _lastLookX, _lastLookY;
    private float _moveOriginX, _moveOriginY;
    private float _viewW = 1080, _viewH = 1920;
    private const float StickRadius = 120f;

    public float LookDeltaX { get; private set; }
    public float LookDeltaY { get; private set; }

    public void SetViewSize(float w, float h) { _viewW = w; _viewH = h; }

    public void OnPressed(int pointerId, float x, float y)
    {
        if (x < _viewW * 0.5f)
        {
            _moveId = pointerId;
            _moveOriginX = x;
            _moveOriginY = y;
            MoveX = MoveZ = 0;
        }
        else
        {
            _lookId = pointerId;
            _lastLookX = x;
            _lastLookY = y;
        }
    }

    public void OnMoved(int pointerId, float x, float y)
    {
        LookDeltaX = LookDeltaY = 0;
        if (_lookId == pointerId)
        {
            LookDeltaX = x - _lastLookX;
            LookDeltaY = y - _lastLookY;
            _lastLookX = x;
            _lastLookY = y;
        }
        if (_moveId == pointerId)
        {
            float dx = x - _moveOriginX;
            float dy = y - _moveOriginY;
            float len = MathF.Sqrt(dx * dx + dy * dy);
            if (len > StickRadius) { dx *= StickRadius / len; dy *= StickRadius / len; len = StickRadius; }
            MoveX = dx / StickRadius;
            MoveZ = -dy / StickRadius;
        }
    }

    public void OnReleased(int pointerId)
    {
        if (_lookId == pointerId) { _lookId = null; LookDeltaX = LookDeltaY = 0; }
        if (_moveId == pointerId) { _moveId = null; MoveX = MoveZ = 0; }
    }

    public void EndFrame()
    {
        LookDeltaX = 0;
        LookDeltaY = 0;
    }
}
