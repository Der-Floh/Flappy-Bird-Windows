using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Repositories;

namespace Flappy_Bird_Windows.Forms;

internal sealed class RestartButtonForm(GameConfig config, ISpriteRepository sprites)
    : ButtonForm(config, sprites, "button_restart");
