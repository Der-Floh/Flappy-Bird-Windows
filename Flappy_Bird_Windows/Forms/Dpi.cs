namespace Flappy_Bird_Windows.Forms;

internal static class Dpi
{
    private const float DefaultDpi = 96;

    public static float Scale { get; } = GetScale();

    public static Size ToPixels(Size size) => Size.Round(new SizeF(size.Width * Scale, size.Height * Scale));

    public static Rectangle ToPixels(RectangleF bounds) => Rectangle.Round(new RectangleF(
        bounds.X * Scale, bounds.Y * Scale, bounds.Width * Scale, bounds.Height * Scale));

    public static Point ToPixels(PointF location) => Point.Round(new PointF(location.X * Scale, location.Y * Scale));

    public static SizeF FromPixels(Size size) => new(size.Width / Scale, size.Height / Scale);

    public static RectangleF FromPixels(Rectangle bounds) => new(
        bounds.X / Scale, bounds.Y / Scale, bounds.Width / Scale, bounds.Height / Scale);

    private static float GetScale()
    {
        using var desktop = Graphics.FromHwnd(IntPtr.Zero);
        return desktop.DpiX / DefaultDpi;
    }
}
