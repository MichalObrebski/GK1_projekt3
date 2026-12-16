using System.Globalization;
using Vector2 = System.Numerics.Vector2;
using System.Windows;
using System.Windows.Media;
using GK_projekt3.Models;

namespace GK_projekt3.Views.Controls;

/// <summary>
/// Wykres chromatyczności CIE xy: obrys podkowy oraz trójkąty gamutów profilu źródłowego i docelowego.
/// </summary>
public sealed class ChromaticityDiagram : FrameworkElement
{
    private const float MaxX = 0.8f;
    private const float MaxY = 0.9f;
    private const float AxisStep = 0.1f;
    private const double PlotMargin = 30;
    private const double WhitePointRadius = 4;

    private static readonly Pen AxisPen = CreatePen(Brushes.Gray, 1);
    private static readonly Pen LocusPen = CreatePen(Brushes.Black, 1.5);
    private static readonly Pen SourcePen = CreatePen(Brushes.OrangeRed, 2);
    private static readonly Pen TargetPen = CreatePen(Brushes.RoyalBlue, 2);

    private Point _origin;
    private double _scale;

    public static readonly DependencyProperty SourceProfileProperty = DependencyProperty.Register(
        nameof(SourceProfile), typeof(ColorProfile), typeof(ChromaticityDiagram),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty TargetProfileProperty = DependencyProperty.Register(
        nameof(TargetProfile), typeof(ColorProfile), typeof(ChromaticityDiagram),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public ColorProfile? SourceProfile
    {
        get => (ColorProfile?)GetValue(SourceProfileProperty);
        set => SetValue(SourceProfileProperty, value);
    }

    public ColorProfile? TargetProfile
    {
        get => (ColorProfile?)GetValue(TargetProfileProperty);
        set => SetValue(TargetProfileProperty, value);
    }

    protected override void OnRender(DrawingContext dc)
    {
        _scale = Math.Min((ActualWidth - 2 * PlotMargin) / MaxX, (ActualHeight - 2 * PlotMargin) / MaxY);
        if (_scale <= 0)
            return;
        _origin = new Point(PlotMargin, PlotMargin + MaxY * _scale);

        DrawAxes(dc);
        dc.DrawGeometry(Brushes.WhiteSmoke, LocusPen, CreatePolygon(SpectralLocus.Points));
        DrawGamut(dc, SourceProfile, SourcePen);
        DrawGamut(dc, TargetProfile, TargetPen);
        DrawLegend(dc);
    }

    #region Rysowanie elementów

    /// <summary>Osie x i y z podziałką i etykietami.</summary>
    private void DrawAxes(DrawingContext dc)
    {
        dc.DrawLine(AxisPen, _origin, ToScreen(new Vector2(MaxX, 0)));
        dc.DrawLine(AxisPen, _origin, ToScreen(new Vector2(0, MaxY)));

        for (float x = 0; x <= MaxX + 1e-3f; x += AxisStep)
        {
            var tick = ToScreen(new Vector2(x, 0));
            dc.DrawLine(AxisPen, tick, tick + new Vector(0, 4));
            dc.DrawText(CreateText(x.ToString("0.0", CultureInfo.InvariantCulture), Brushes.Gray), tick + new Vector(-8, 6));
        }

        for (float y = 0; y <= MaxY + 1e-3f; y += AxisStep)
        {
            var tick = ToScreen(new Vector2(0, y));
            dc.DrawLine(AxisPen, tick, tick + new Vector(-4, 0));
            dc.DrawText(CreateText(y.ToString("0.0", CultureInfo.InvariantCulture), Brushes.Gray), tick + new Vector(-26, -8));
        }
    }

    /// <summary>Trójkąt barw podstawowych i punkt bieli profilu.</summary>
    private void DrawGamut(DrawingContext dc, ColorProfile? profile, Pen pen)
    {
        if (profile is null)
            return;

        dc.DrawGeometry(null, pen, CreatePolygon([profile.Red, profile.Green, profile.Blue]));
        dc.DrawEllipse(pen.Brush, null, ToScreen(profile.White), WhitePointRadius, WhitePointRadius);
    }

    /// <summary>Opis kolorów trójkątów w prawym górnym rogu.</summary>
    private void DrawLegend(DrawingContext dc)
    {
        var position = ToScreen(new Vector2(0.45f, 0.85f));
        dc.DrawText(CreateText($"Źródłowy: {SourceProfile?.Name}", SourcePen.Brush), position);
        dc.DrawText(CreateText($"Docelowy: {TargetProfile?.Name}", TargetPen.Brush), position + new Vector(0, 18));
    }

    #endregion

    #region Pomocnicze

    /// <summary>Przelicza współrzędne xy na piksele kontrolki (oś y skierowana w górę).</summary>
    private Point ToScreen(Vector2 xy) => new(_origin.X + xy.X * _scale, _origin.Y - xy.Y * _scale);

    private StreamGeometry CreatePolygon(IReadOnlyList<Vector2> points)
    {
        var geometry = new StreamGeometry();
        using (var context = geometry.Open())
        {
            context.BeginFigure(ToScreen(points[0]), isFilled: true, isClosed: true);
            context.PolyLineTo(points.Skip(1).Select(ToScreen).ToList(), isStroked: true, isSmoothJoin: true);
        }
        geometry.Freeze();
        return geometry;
    }

    private FormattedText CreateText(string text, Brush brush) => new(
        text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 12, brush,
        VisualTreeHelper.GetDpi(this).PixelsPerDip);

    private static Pen CreatePen(Brush brush, double thickness)
    {
        var pen = new Pen(brush, thickness);
        pen.Freeze();
        return pen;
    }

    #endregion
}
