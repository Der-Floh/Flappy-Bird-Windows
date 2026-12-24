using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms.Design;

namespace Flappy_Bird_Windows.Forms;

internal sealed class KeyPressEditor : UITypeEditor
{
    public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context) => UITypeEditorEditStyle.DropDown;

    public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
    {
        var editorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
        using var prompt = new KeyPrompt((Keys)value, editorService.CloseDropDown);
        editorService.DropDownControl(prompt);
        return prompt.Key;
    }

    private sealed class KeyPrompt(Keys key, Action close) : Control
    {
        public Keys Key { get; private set; } = key;

        protected override Size DefaultSize => Dpi.ToPixels(new Size(160, 40));

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            Key = keyData & Keys.KeyCode;
            close();
            return true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            TextRenderer.DrawText(e.Graphics, "Press a key", Font, ClientRectangle, ForeColor);
        }
    }
}
