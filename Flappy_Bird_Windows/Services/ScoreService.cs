using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;
using Flappy_Bird_Windows.Repositories;

namespace Flappy_Bird_Windows.Services;

internal sealed class ScoreService(GameConfig config, IScoreRepository repository) : IScoreService
{
    private int? _best;

    public event EventHandler? Changed;

    public int Current { get; private set; }

    public void Reset() => SetCurrent(0);

    public void Add(int points) => SetCurrent(Current + points);

    public RoundResult FinishRound()
    {
        var previousBest = _best ?? (config.SaveScore ? repository.GetBestValue() : 0);
        var isNewBest = Current > previousBest;
        _best = Math.Max(Current, previousBest);

        if (config.SaveScore && Current != 0)
            Save(isNewBest);

        return new(Current, _best.Value, isNewBest);
    }

    private void Save(bool isNewBest)
    {
        var score = new Score(Environment.UserName, Current, DateTime.Now);
        repository.Save(score, config.SavedScoresMax);
        if (isNewBest)
            repository.SaveBest(score, config.SavedScoresMax);
    }

    private void SetCurrent(int value)
    {
        Current = value;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
