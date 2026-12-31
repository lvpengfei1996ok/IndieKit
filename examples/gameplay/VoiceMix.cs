using System.Numerics;

namespace IndieKit.Examples;

// Horizontal coordinates only. World units, not pixels. Pass a unit camera-right axis.
public readonly record struct VoiceMix(float Gain, float Pan)
{
    public static VoiceMix At(Vector2 speaker, Vector2 player, Vector2 right)
    {
        Vector2 delta = speaker - player;
        float distance = delta.Length();
        float t = Math.Clamp((distance - 2.5f) / 11.5f, 0, 1);
        float pan = Vector2.Dot(delta, right) * 0.66f / Math.Max(2.5f, distance);
        return new(1 - t * t * (3 - 2 * t), Math.Clamp(pan, -0.66f, 0.66f));
    }

    public VoiceMix Approach(VoiceMix target, float seconds)
    {
        float amount = 1 - MathF.Exp(-14 * Math.Max(0, seconds));
        return new(Gain + (target.Gain - Gain) * amount, Pan + (target.Pan - Pan) * amount);
    }

    public static float MouthAt(ReadOnlySpan<byte> envelope, double playbackSeconds)
    {
        double position = playbackSeconds * 40;
        if (!double.IsFinite(position) || position < 0 || position >= envelope.Length - 1) return 0;
        int index = (int)position;
        return (float)((envelope[index] + (envelope[index+1] - envelope[index]) * (position-index)) / 255);
    }
}
