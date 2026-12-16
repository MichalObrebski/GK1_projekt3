using System.Numerics;

namespace GK_projekt3.Models;

/// <summary>
/// Profil kolorów RGB opisany gammą oraz chromatycznościami xy barw podstawowych i bieli.
/// </summary>
public sealed record ColorProfile(
    string Name,
    float Gamma,
    Vector2 Red,
    Vector2 Green,
    Vector2 Blue,
    Vector2 White);
