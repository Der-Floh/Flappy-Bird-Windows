using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;

using Windows.Win32.Foundation;

namespace Flappy_Bird_Windows.Forms;

internal abstract class GameObjectForm(GameConfig config, string taskbarSlot, Icon icon, Size clientSize)
    : GameForm(config, taskbarSlot, icon, clientSize)
{
    public GameObject? Target { get; private set; }

    public Point NextLocation { get; private set; }

    protected override bool ShowWithoutActivation => true;

    public void CreateWindow() => CreateHandle();

    public void ShowFor(GameObject target, Form frontWindow)
    {
        Target = target;
        Bounds = Dpi.ToPixels(target.Bounds);
        AdoptWindowBounds();
        Show();
        Refresh();
        PlaceBehind(new HWND(frontWindow.Handle));
    }

    public void Release()
    {
        Target = null;
        Hide();
    }

    public virtual bool PrepareFrame(float tickFraction)
    {
        if (Target is null || Target.IsHeldByUser)
            return false;

        NextLocation = Dpi.ToPixels(Target.GetLocationBetweenTicks(tickFraction));
        return NextLocation != Location;
    }

    protected override void OnLocationChanged(EventArgs e)
    {
        base.OnLocationChanged(e);
        if (Location != NextLocation)
            AdoptWindowBounds();
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        AdoptWindowBounds();
    }

    protected override void OnResizeBegin(EventArgs e)
    {
        base.OnResizeBegin(e);
        Target?.IsHeldByUser = true;
    }

    protected override void OnResizeEnd(EventArgs e)
    {
        base.OnResizeEnd(e);
        AdoptWindowBounds();
        Target?.IsHeldByUser = false;
    }

    private void AdoptWindowBounds()
    {
        if (WindowState != FormWindowState.Minimized)
            Target?.PlaceAt(Dpi.FromPixels(Bounds));
    }
}
