using Flappy_Bird_Windows.Models;

namespace Flappy_Bird_Windows.Services;

internal interface IInputService
{
    bool WasPressed(GameAction action);

    void IgnoreCurrentKeys();
}
