using System.ComponentModel;
using System.Drawing.Design;

using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Repositories;

namespace Flappy_Bird_Windows.Forms;

internal sealed class ConfigForm : Form
{
    private readonly GameConfig _config;
    private readonly GameConfig _editedConfig = new();
    private readonly IConfigRepository _repository;
    private readonly PropertyGrid _grid;

    static ConfigForm()
        => TypeDescriptor.AddAttributes(typeof(Keys), new EditorAttribute(typeof(KeyPressEditor), typeof(UITypeEditor)));

    public ConfigForm(GameConfig config, IConfigRepository repository, ISpriteRepository sprites)
    {
        _config = config;
        _repository = repository;

        Text = "Options";
        Icon = sprites.GetIcon("settings_icon");
        Font = SystemFonts.MessageBoxFont;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = Dpi.ToPixels(new Size(520, 720));
        Height = Math.Min(Height, Screen.PrimaryScreen.WorkingArea.Height);

        _grid = new PropertyGrid
        {
            Dock = DockStyle.Fill,
            PropertySort = PropertySort.Categorized,
            SelectedObject = _editedConfig,
            ToolbarVisible = false,
        };
        Controls.Add(_grid);
        Controls.Add(CreateButtons());
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        TopMost = _config.AlwaysOnTop;
        _editedConfig.CopyFrom(_config);
        _grid.Refresh();
    }

    private FlowLayoutPanel CreateButtons()
    {
        var cancel = CreateButton("Cancel", Close);
        CancelButton = cancel;

        var panel = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
        };
        panel.Controls.Add(cancel);
        panel.Controls.Add(CreateButton("Save", Save));
        panel.Controls.Add(CreateButton("Reset", Reset));
        return panel;
    }

    private static Button CreateButton(string text, Action onClick)
    {
        var button = new Button { Text = text, Size = Dpi.ToPixels(new Size(100, 32)) };
        button.Click += (_, _) => onClick();
        return button;
    }

    private void Save()
    {
        try
        {
            _repository.Save(_editedConfig);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _config.CopyFrom(_editedConfig);
        Close();
    }

    private void Reset()
    {
        _editedConfig.Reset();
        _grid.Refresh();
    }
}
