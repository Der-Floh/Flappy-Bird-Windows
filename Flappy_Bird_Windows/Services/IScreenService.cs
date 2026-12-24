using Flappy_Bird_Windows.Models;

namespace Flappy_Bird_Windows.Services;

internal interface IScreenService
{
    event EventHandler? OptionsRequested;

    event EventHandler? RestartRequested;

    event EventHandler? CloseRequested;

    void ShowRound(bool waitsForKey);

    void HideTapToStart();

    void ShowGameOver(RoundResult result);

    void ShowOptions();

    void ToggleDebugOverlay();
}
