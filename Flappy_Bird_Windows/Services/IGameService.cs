using Flappy_Bird_Windows.Models;

namespace Flappy_Bird_Windows.Services;

internal interface IGameService
{
    event EventHandler? Closed;

    GameState State { get; }

    void Run();
}
