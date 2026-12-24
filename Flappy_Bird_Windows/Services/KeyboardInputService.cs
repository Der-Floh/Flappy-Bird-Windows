using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;

using Windows.Win32;

namespace Flappy_Bird_Windows.Services;

internal sealed class KeyboardInputService(GameConfig config) : IInputService
{
    private const int IsDownFlag = 0x8000;
    private const int WasPressedSinceLastCallFlag = 0x0001;

    private static readonly GameAction[] Actions = (GameAction[])Enum.GetValues(typeof(GameAction));

    private readonly bool[] _isHeld = new bool[Actions.Length];

    public bool WasPressed(GameAction action)
    {
        var state = PInvoke.GetAsyncKeyState((int)(GetKey(action) & Keys.KeyCode));
        var wasHeld = _isHeld[(int)action];
        _isHeld[(int)action] = (state & IsDownFlag) != 0;
        return !wasHeld && (state & (IsDownFlag | WasPressedSinceLastCallFlag)) != 0;
    }

    public void IgnoreCurrentKeys()
    {
        foreach (var action in Actions)
            WasPressed(action);
    }

    private Keys GetKey(GameAction action) => action switch
    {
        GameAction.FlapYellow => config.Player1,
        GameAction.FlapBlue => config.Player2,
        GameAction.FlapRed => config.Player3,
        GameAction.EndGame => config.GameOver,
        GameAction.TogglePause => config.Pause,
        GameAction.ToggleDebugOverlay => config.DebugOverlay,
        _ => throw new ArgumentOutOfRangeException(nameof(action), action, null),
    };
}
