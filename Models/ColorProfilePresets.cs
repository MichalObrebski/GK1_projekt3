using System.Numerics;

namespace GK_projekt3.Models;

/// <summary>
/// Predefiniowane profile kolorów.
/// </summary>
public static class ColorProfilePresets
{
    private static readonly Vector2 D50 = new(0.3457f, 0.3585f);
    private static readonly Vector2 D65 = new(0.3127f, 0.3290f);
    private static readonly Vector2 E = new(1f / 3, 1f / 3);

    public static ColorProfile SRgb { get; } =
        new("sRGB", 2.2f, new(0.64f, 0.33f), new(0.30f, 0.60f), new(0.15f, 0.06f), D65);

    public static ColorProfile WideGamut { get; } =
        new("Wide Gamut", 1.2f, new(0.7347f, 0.2653f), new(0.1152f, 0.8264f), new(0.1566f, 0.0177f), D50);

    public static IReadOnlyList<ColorProfile> All { get; } =
    [
        SRgb,
        new("Adobe RGB", 2.2f, new(0.64f, 0.33f), new(0.21f, 0.71f), new(0.15f, 0.06f), D65),
        new("Apple RGB", 1.8f, new(0.625f, 0.34f), new(0.28f, 0.595f), new(0.155f, 0.07f), D65),
        new("CIE RGB", 2.2f, new(0.735f, 0.265f), new(0.274f, 0.717f), new(0.167f, 0.009f), E),
        WideGamut,
        new("ProPhoto RGB", 1.8f, new(0.7347f, 0.2653f), new(0.1596f, 0.8404f), new(0.0366f, 0.0001f), D50),
        new("Rec. 2020", 2.4f, new(0.708f, 0.292f), new(0.170f, 0.797f), new(0.131f, 0.046f), D65),
    ];
}
