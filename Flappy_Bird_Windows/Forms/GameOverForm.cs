using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Repositories;

namespace Flappy_Bird_Windows.Forms;

internal sealed class GameOverForm : SpriteForm
{
    public GameOverForm(GameConfig config, ISpriteRepository sprites)
        : base(config, "GameOver", sprites.GetIcon("medal_icon"), sprites.GetSprite("text_game_over"), new Size(508, 104))
        => BackColor = Color.FromArgb(234, 252, 219);
}
