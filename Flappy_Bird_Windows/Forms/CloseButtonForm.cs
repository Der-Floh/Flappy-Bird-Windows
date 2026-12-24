using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Repositories;

namespace Flappy_Bird_Windows.Forms;

internal sealed class CloseButtonForm(GameConfig config, ISpriteRepository sprites)
    : ButtonForm(config, sprites, "button_close");
