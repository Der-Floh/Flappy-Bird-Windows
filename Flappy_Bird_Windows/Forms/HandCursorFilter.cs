using Windows.Win32;

namespace Flappy_Bird_Windows.Forms;

internal sealed class HandCursorFilter : IMessageFilter
{
    // Cursors.Hand is a black and white bitmap on .NET Framework, not the hand of the Windows cursor theme.
    private static readonly Cursor Hand = new(PInvoke.LoadCursor(default, PInvoke.IDC_HAND));

    public bool PreFilterMessage(ref Message m)
    {
        if (m.Msg == PInvoke.WM_MOUSEMOVE)
            UpdateCursor(Control.FromHandle(m.HWnd));
        return false;
    }

    private static void UpdateCursor(Control? control)
    {
        if (control is ButtonBase or ListBox or ButtonForm)
            control.Cursor = Hand;
        else if (control is ToolStrip strip)
            strip.Cursor = strip.GetItemAt(strip.PointToClient(Control.MousePosition)) is null ? Cursors.Default : Hand;
    }
}
