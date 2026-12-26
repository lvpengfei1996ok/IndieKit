using Godot;

namespace IndieKit;

public static class Controls
{
    public static void Bind()
    {
        Bind("left", Key.A, Key.Left); Bind("right", Key.D, Key.Right);
        Bind("up", Key.W, Key.Up); Bind("down", Key.S, Key.Down);
        Bind("use", Key.E, Key.Space); Bind("pause", Key.Escape);
        Bind("mute", Key.M); Bind("save", Key.F5); Bind("load", Key.F9);
    }

    static void Bind(string name, params Key[] keys)
    {
        if (InputMap.HasAction(name)) return;
        InputMap.AddAction(name);
        foreach (var key in keys) InputMap.ActionAddEvent(name, new InputEventKey { Keycode = key });
    }

    public static Vector2 Move(Vector2 position, Vector2 direction, float speed, float delta, Rect2 bounds)
        => (position + direction.LimitLength()*speed*delta).Clamp(bounds.Position,bounds.End);
}
