using Flappy_Bird_Windows.Services;

namespace Flappy_Bird_Windows;

internal sealed class GameApplicationContext : ApplicationContext
{
    public GameApplicationContext(IGameService game)
    {
        game.Closed += (_, _) => ExitThread();
        game.Run();
    }
}
