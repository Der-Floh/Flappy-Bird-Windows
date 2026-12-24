using Flappy_Bird_Windows.Configuration;

namespace Flappy_Bird_Windows.Forms;

internal abstract class SpriteForm(GameConfig config, string taskbarSlot, Icon icon, Bitmap sprite, Size clientSize)
    : GameForm(config, taskbarSlot, icon, clientSize)
{
    protected virtual Rectangle SpriteArea => ClientRectangle;

    protected override void Draw(Graphics graphics) => graphics.DrawImage(sprite, SpriteArea);
}
