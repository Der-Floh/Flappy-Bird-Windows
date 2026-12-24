using Flappy_Bird_Windows.Models;
using Flappy_Bird_Windows.Repositories;
using Flappy_Bird_Windows.Services;

namespace Flappy_Bird_Windows.Tests;

internal sealed record FakePlayfield : IPlayfield
{
    public SizeF Size => new(1920, 1080);

    public SizeF BirdSize => new(136, 125);

    public float PipeWidth => 140;
}

internal sealed class FakeGameLoop : IGameLoop
{
    public event EventHandler<TimeSpan>? Frame;

    public bool IsRunning { get; private set; }

    public void Start() => IsRunning = true;

    public void Stop() => IsRunning = false;

    public void RunTicks(int ticks)
    {
        for (var i = 0; i < ticks; i++)
            Frame?.Invoke(this, TimeSpan.FromTicks(TimeSpan.TicksPerSecond / FixedTimestep.TicksPerSecond));
    }
}

internal sealed class FakeInput : IInputService
{
    private readonly HashSet<GameAction> _pressed = [];

    public void Press(GameAction action) => _pressed.Add(action);

    public bool WasPressed(GameAction action) => _pressed.Remove(action);

    public void IgnoreCurrentKeys() => _pressed.Clear();
}

internal sealed class FakeWindows : IWindowService
{
    public void Render(float tickFraction)
    {
    }
}

internal sealed class FakeScreens : IScreenService
{
    public event EventHandler? OptionsRequested;

    public event EventHandler? RestartRequested;

    public event EventHandler? CloseRequested;

    public bool IsTapToStartVisible { get; private set; }

    public RoundResult? GameOverResult { get; private set; }

    public Action? WhileOptionsAreOpen { get; set; }

    public void ShowRound(bool waitsForKey)
    {
        IsTapToStartVisible = waitsForKey;
        GameOverResult = null;
    }

    public void HideTapToStart() => IsTapToStartVisible = false;

    public void ShowGameOver(RoundResult result) => GameOverResult = result;

    public void ShowOptions() => WhileOptionsAreOpen?.Invoke();

    public void ToggleDebugOverlay()
    {
    }

    public void RequestOptions() => OptionsRequested?.Invoke(this, EventArgs.Empty);

    public void RequestRestart() => RestartRequested?.Invoke(this, EventArgs.Empty);

    public void RequestClose() => CloseRequested?.Invoke(this, EventArgs.Empty);
}

internal sealed class FakeScoreRepository : IScoreRepository
{
    public List<Score> Scores { get; } = [];

    public List<Score> BestScores { get; } = [];

    public int GetBestValue() => BestScores.Select(score => score.Value).DefaultIfEmpty().Max();

    public void Save(Score score, int maxEntries) => Scores.Add(score);

    public void SaveBest(Score score, int maxEntries) => BestScores.Add(score);
}

internal sealed class TemporaryFolders : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

    public TemporaryFolders()
    {
        Folders = new(Path.Combine(_root, "Program"), Path.Combine(_root, "UserData"));
        Directory.CreateDirectory(Folders.Program);
    }

    public GameFolders Folders { get; }

    public void Dispose() => Directory.Delete(_root, recursive: true);
}
