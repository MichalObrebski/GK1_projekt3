using System.Numerics;

namespace GK_projekt3.Models;

/// <summary>
/// Konwertuje kolory RGB z profilu źródłowego do docelowego przez przestrzeń XYZ.
/// Macierze są w konwencji System.Numerics: wektor wierszowy mnożony z lewej (v * M).
/// </summary>
public sealed class ProfileConverter
{
    private const float GamutTolerance = 1e-4f;

    private static readonly Matrix4x4 Bradford = new(
        0.8951f, -0.7502f, 0.0389f, 0,
        0.2664f, 1.7135f, -0.0685f, 0,
        -0.1614f, 0.0367f, 1.0296f, 0,
        0, 0, 0, 1);

    private readonly float _sourceGamma;
    private readonly float _targetGamma;
    private readonly Matrix4x4 _linearSourceToTarget;

    public ProfileConverter(ColorProfile source, ColorProfile target)
    {
        _sourceGamma = source.Gamma;
        _targetGamma = target.Gamma;

        Matrix4x4.Invert(RgbToXyz(target), out var xyzToTarget);
        _linearSourceToTarget = RgbToXyz(source) * BradfordAdaptation(source.White, target.White) * xyzToTarget;
    }

    /// <summary>Konwertuje kolor o składowych z [0, 1]; wynik jest przycięty do gamutu docelowego.</summary>
    public Vector3 Convert(Vector3 rgb, out bool isInGamut)
    {
        var linear = Vector3.Transform(Decode(rgb, _sourceGamma), _linearSourceToTarget);

        isInGamut = linear == Vector3.Clamp(linear, new Vector3(-GamutTolerance), new Vector3(1 + GamutTolerance));

        return Encode(Vector3.Clamp(linear, Vector3.Zero, Vector3.One), _targetGamma);
    }

    #region Gamma

    private static Vector3 Decode(Vector3 rgb, float gamma) =>
        new(MathF.Pow(rgb.X, gamma), MathF.Pow(rgb.Y, gamma), MathF.Pow(rgb.Z, gamma));

    private static Vector3 Encode(Vector3 linear, float gamma) => Decode(linear, 1 / gamma);

    #endregion

    #region Macierze przestrzeni barw

    /// <summary>Macierz RGB (liniowe) → XYZ: wiersze to XYZ barw podstawowych przeskalowane tak, by RGB(1,1,1) dało biel.</summary>
    private static Matrix4x4 RgbToXyz(ColorProfile profile)
    {
        var primaries = FromRows(ToXyz(profile.Red), ToXyz(profile.Green), ToXyz(profile.Blue));
        Matrix4x4.Invert(primaries, out var inverse);

        var scale = Vector3.Transform(ToXyz(profile.White), inverse);
        return Matrix4x4.CreateScale(scale) * primaries;
    }

    /// <summary>Macierz adaptacji chromatycznej Bradforda (XYZ → XYZ) między punktami bieli.</summary>
    private static Matrix4x4 BradfordAdaptation(Vector2 sourceWhite, Vector2 targetWhite)
    {
        var sourceCone = Vector3.Transform(ToXyz(sourceWhite), Bradford);
        var targetCone = Vector3.Transform(ToXyz(targetWhite), Bradford);
        Matrix4x4.Invert(Bradford, out var inverse);

        return Bradford * Matrix4x4.CreateScale(targetCone / sourceCone) * inverse;
    }

    /// <summary>Współrzędne XYZ (Y = 1) punktu o chromatyczności xy.</summary>
    private static Vector3 ToXyz(Vector2 xy) => new(xy.X / xy.Y, 1, (1 - xy.X - xy.Y) / xy.Y);

    private static Matrix4x4 FromRows(Vector3 r1, Vector3 r2, Vector3 r3) => new(
        r1.X, r1.Y, r1.Z, 0,
        r2.X, r2.Y, r2.Z, 0,
        r3.X, r3.Y, r3.Z, 0,
        0, 0, 0, 1);

    #endregion
}
