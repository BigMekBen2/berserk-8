using Raylib_cs;

namespace Berserk8.Rendering;

public class PanelAnimator
{
    private Dictionary<RoomId, Rectangle> _current = new();
    private Dictionary<RoomId, Rectangle> _target  = new();
    private float _t = 1f;
    private const float Duration = 0.3f;

    public void SetTarget(Dictionary<RoomId, Rectangle> newLayout)
    {
        foreach (var (id, rect) in newLayout)
            if (!_current.ContainsKey(id))
                _current[id] = rect;
        _target = newLayout;
        _t = 0f;
    }

    public void Update(float dt)
    {
        _t = Math.Min(_t + dt / Duration, 1f);
        float ease = EaseOutQuad(_t);
        foreach (var id in _target.Keys)
        {
            var from = _current.GetValueOrDefault(id, _target[id]);
            _current[id] = LerpRect(from, _target[id], ease);
        }
        foreach (var id in _current.Keys.Except(_target.Keys).ToList())
            _current.Remove(id);
    }

    public Rectangle Get(RoomId id) =>
        _current.TryGetValue(id, out var r) ? r : default;

    public bool IsSettled => _t >= 1f;

    private static Rectangle LerpRect(Rectangle a, Rectangle b, float t) =>
        new Rectangle(
            a.X + (b.X - a.X) * t,
            a.Y + (b.Y - a.Y) * t,
            a.Width  + (b.Width  - a.Width)  * t,
            a.Height + (b.Height - a.Height) * t);

    private static float EaseOutQuad(float t) => 1f - (1f - t) * (1f - t);
}
