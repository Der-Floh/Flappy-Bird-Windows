using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Repositories;

namespace Flappy_Bird_Windows.Forms;

internal abstract class ButtonForm : SpriteForm
{
    protected ButtonForm(GameConfig config, ISpriteRepository sprites, string sprite)
        : base(config, "Buttons", sprites.GetIcon("button_icon"), sprites.GetSprite(sprite), new Size(222, 83))
    {
        BackColor = Color.FromArgb(85, 48, 0);
        Cursor = Cursors.Hand;
    }
}
