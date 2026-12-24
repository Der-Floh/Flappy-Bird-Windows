using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;
using Flappy_Bird_Windows.Repositories;

namespace Flappy_Bird_Windows.Forms;

internal sealed class PipeForm(GameConfig config, ISpriteRepository sprites, PipeEnd end, string taskbarSlot)
    : GameObjectForm(config, taskbarSlot, sprites.GetIcon(end == PipeEnd.Top ? "pipe_top_icon" : "pipe_bottom_icon"), SpriteSize)
{
    public static readonly Size SpriteSize = new(124, 124);

    private readonly Bitmap _opening = sprites.GetSprite(end == PipeEnd.Top ? "pipe_top" : "pipe_bottom");
    private readonly Bitmap _shaft = sprites.GetSprite("pipe_middle");

    protected override void Draw(Graphics graphics)
    {
        var width = ClientSize.Width;
        var shaftHeight = ClientSize.Height - width;
        var isTop = end == PipeEnd.Top;

        if (shaftHeight > 0)
            graphics.DrawImage(_shaft, 0, isTop ? 0 : width, width, shaftHeight);
        graphics.DrawImage(_opening, 0, isTop ? shaftHeight : 0, width, width);
    }
}
