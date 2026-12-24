using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Repositories;

namespace Flappy_Bird_Windows.Forms;

internal sealed class TapToStartForm : SpriteForm
{
    private readonly MenuStrip _menu = new();

    public TapToStartForm(GameConfig config, ISpriteRepository sprites)
        : base(config, "TapToStart", sprites.GetIcon("tap_to_start_icon"), sprites.GetSprite("tap_to_start"), new Size(337, 340))
    {
        _menu.ImageScalingSize = Dpi.ToPixels(_menu.ImageScalingSize);
        _menu.Items.Add("Close", sprites.GetSprite("button_close_image"), (_, _) => CloseRequested?.Invoke(this, EventArgs.Empty));
        _menu.Items.Add("Options", sprites.GetSprite("button_settings_image"), (_, _) => OptionsRequested?.Invoke(this, EventArgs.Empty));
        MainMenuStrip = _menu;
        Controls.Add(_menu);
    }

    public event EventHandler? CloseRequested;

    public event EventHandler? OptionsRequested;

    protected override Rectangle SpriteArea
        => Rectangle.FromLTRB(0, _menu.Bottom, ClientSize.Width, Math.Max(ClientSize.Height, _menu.Bottom));
}
