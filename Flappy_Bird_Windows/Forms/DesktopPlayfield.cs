using Flappy_Bird_Windows.Services;

using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.UI.WindowsAndMessaging;

namespace Flappy_Bird_Windows.Forms;

internal sealed class DesktopPlayfield : IPlayfield
{
    public SizeF Size => Dpi.FromPixels(Screen.PrimaryScreen.Bounds.Size);

    public SizeF BirdSize { get; } = GetWindowSize(BirdForm.SpriteSize);

    public float PipeWidth { get; } = GetWindowSize(PipeForm.SpriteSize).Width;

    private static SizeF GetWindowSize(Size clientSize)
    {
        var bounds = new RECT(Point.Empty, Dpi.ToPixels(clientSize));
        PInvoke.AdjustWindowRectEx(ref bounds, WINDOW_STYLE.WS_OVERLAPPEDWINDOW, false, WINDOW_EX_STYLE.WS_EX_LEFT);
        return Dpi.FromPixels(bounds.Size);
    }
}
