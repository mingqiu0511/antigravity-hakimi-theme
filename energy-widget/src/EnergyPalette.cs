using System.Windows.Media;

namespace AntigravityEnergy;

public static class EnergyPalette
{
    // Smooth 8-stop spectrum: 0% deep crimson -> red -> orange -> amber -> yellow -> lime -> 100% emerald
    private static readonly (double At, string Hex)[] Stops =
    [
        (0, "#7F1D1D"),
        (10, "#B91C1C"),
        (25, "#EF4444"),
        (40, "#F97316"),
        (55, "#F59E0B"),
        (70, "#EAB308"),
        (85, "#84CC16"),
        (100, "#22C55E")
    ];

    public static Color At(double remainingPercent)
    {
        remainingPercent = double.IsFinite(remainingPercent) ? Math.Clamp(remainingPercent, 0, 100) : 0;
        int hi = Math.Max(1, Array.FindIndex(Stops, s => s.At >= remainingPercent));
        var a = (Color)ColorConverter.ConvertFromString(Stops[hi - 1].Hex);
        var b = (Color)ColorConverter.ConvertFromString(Stops[hi].Hex);
        double t = (remainingPercent - Stops[hi - 1].At) / (Stops[hi].At - Stops[hi - 1].At);
        byte Mix(byte first, byte last) => (byte)Math.Round(first + (last - first) * t);
        return Color.FromRgb(Mix(a.R, b.R), Mix(a.G, b.G), Mix(a.B, b.B));
    }

    public static SolidColorBrush Brush(string hex)
    {
        var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        b.Freeze();
        return b;
    }

    public static SolidColorBrush Brush(Color c, byte alpha = 255)
    {
        var b = new SolidColorBrush(Color.FromArgb(alpha, c.R, c.G, c.B));
        b.Freeze();
        return b;
    }
}
