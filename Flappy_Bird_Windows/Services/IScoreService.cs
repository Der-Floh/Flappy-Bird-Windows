using Flappy_Bird_Windows.Models;

namespace Flappy_Bird_Windows.Services;

internal interface IScoreService
{
    event EventHandler? Changed;

    int Current { get; }

    void Reset();

    void Add(int points);

    RoundResult FinishRound();
}
