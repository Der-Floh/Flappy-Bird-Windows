using System.Drawing.Drawing2D;

using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Interop;

using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.UI.WindowsAndMessaging;

namespace Flappy_Bird_Windows.Forms;

internal abstract class GameForm : Form
{
    private readonly GameConfig _config;
    private readonly string _taskbarSlot;

    protected GameForm(GameConfig config, string taskbarSlot, Icon icon, Size clientSize)
    {
        _config = config;
        _taskbarSlot = taskbarSlot;
        AutoScaleMode = AutoScaleMode.None;
        StartPosition = FormStartPosition.Manual;
        MaximizeBox = false;
        MinimizeBox = false;
        DoubleBuffered = true;
        ResizeRedraw = true;
        Icon = icon;
        ClientSize = Dpi.ToPixels(clientSize);
        config.Changed += (_, _) => ApplyAlwaysOnTop();
    }

    public event EventHandler? ClosedByUser;

    protected abstract void Draw(Graphics graphics);

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
        Draw(e.Graphics);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        TaskbarSlot.Assign(Handle, _taskbarSlot);
        ApplyAlwaysOnTop();
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        TaskbarSlot.Clear(Handle);
        base.OnHandleDestroyed(e);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.CloseReason is not (CloseReason.UserClosing or CloseReason.TaskManagerClosing))
            return;

        e.Cancel = true;
        Hide();
        ClosedByUser?.Invoke(this, EventArgs.Empty);
    }

    protected void PlaceBehind(HWND other) => PInvoke.SetWindowPos(
        new HWND(Handle), other, 0, 0, 0, 0,
        SET_WINDOW_POS_FLAGS.SWP_NOMOVE | SET_WINDOW_POS_FLAGS.SWP_NOSIZE | SET_WINDOW_POS_FLAGS.SWP_NOACTIVATE);

    // Form.TopMost would activate the window every time it is shown, even with ShowWithoutActivation.
    private void ApplyAlwaysOnTop()
    {
        if (IsHandleCreated)
            PlaceBehind(_config.AlwaysOnTop ? HWND.HWND_TOPMOST : HWND.HWND_NOTOPMOST);
    }
}
