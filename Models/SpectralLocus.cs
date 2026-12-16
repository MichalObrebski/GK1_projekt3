using System.Numerics;

namespace GK_projekt3.Models;

/// <summary>
/// Chromatyczności xy barw widmowych CIE 1931 (2°) od 380 do 700 nm co 5 nm — brzeg „podkowy”.
/// </summary>
public static class SpectralLocus
{
    public static IReadOnlyList<Vector2> Points { get; } =
    [
        new(0.1741f, 0.0050f), new(0.1740f, 0.0050f), new(0.1738f, 0.0049f), new(0.1736f, 0.0049f),
        new(0.1733f, 0.0048f), new(0.1730f, 0.0048f), new(0.1726f, 0.0048f), new(0.1721f, 0.0048f),
        new(0.1714f, 0.0051f), new(0.1703f, 0.0058f), new(0.1689f, 0.0069f), new(0.1669f, 0.0086f),
        new(0.1644f, 0.0109f), new(0.1611f, 0.0138f), new(0.1566f, 0.0177f), new(0.1510f, 0.0227f),
        new(0.1440f, 0.0297f), new(0.1355f, 0.0399f), new(0.1241f, 0.0578f), new(0.1096f, 0.0868f),
        new(0.0913f, 0.1327f), new(0.0687f, 0.2007f), new(0.0454f, 0.2950f), new(0.0235f, 0.4127f),
        new(0.0082f, 0.5384f), new(0.0039f, 0.6548f), new(0.0139f, 0.7502f), new(0.0389f, 0.8120f),
        new(0.0743f, 0.8338f), new(0.1142f, 0.8262f), new(0.1547f, 0.8059f), new(0.1929f, 0.7816f),
        new(0.2296f, 0.7543f), new(0.2658f, 0.7243f), new(0.3016f, 0.6923f), new(0.3373f, 0.6589f),
        new(0.3731f, 0.6245f), new(0.4087f, 0.5896f), new(0.4441f, 0.5547f), new(0.4788f, 0.5202f),
        new(0.5125f, 0.4866f), new(0.5448f, 0.4544f), new(0.5752f, 0.4242f), new(0.6029f, 0.3965f),
        new(0.6270f, 0.3725f), new(0.6482f, 0.3514f), new(0.6658f, 0.3340f), new(0.6801f, 0.3197f),
        new(0.6915f, 0.3083f), new(0.7006f, 0.2993f), new(0.7079f, 0.2920f), new(0.7140f, 0.2859f),
        new(0.7190f, 0.2809f), new(0.7230f, 0.2770f), new(0.7260f, 0.2740f), new(0.7283f, 0.2717f),
        new(0.7300f, 0.2700f), new(0.7311f, 0.2689f), new(0.7320f, 0.2680f), new(0.7327f, 0.2673f),
        new(0.7334f, 0.2666f), new(0.7340f, 0.2660f), new(0.7344f, 0.2656f), new(0.7346f, 0.2654f),
        new(0.7347f, 0.2653f),
    ];
}
