using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;

namespace Flappy_Bird_Windows.Services;

internal sealed class GameService(
    GameConfig config,
    IGameLoop loop,
    IInputService input,
    IBirdService birds,
    IPipeService pipes,
    ICollisionService collisions,
    IScoreService scores,
    IWindowService windows,
    IScreenService screens,
    IPerformanceService performance) : IGameService
{
    private readonly FixedTimestep _timestep = new(config);

    public event EventHandler? Closed;

    public GameState State { get; private set; }

    public void Run()
    {
        loop.Frame += (_, elapsed) => RunFrame(elapsed);
        screens.OptionsRequested += (_, _) => OpenOptions();
        screens.RestartRequested += (_, _) => StartRound();
        screens.CloseRequested += (_, _) => Close();

        StartRound();
    }

    private void StartRound()
    {
        pipes.Clear();
        scores.Reset();
        screens.ShowRound(waitsForKey: config.TapToStart);

        if (config.TapToStart)
        {
            State = GameState.Ready;
            birds.SpawnHovering(BirdColor.Yellow);
        }
        else
        {
            State = GameState.Running;
            birds.Spawn(BirdColor.Yellow);
        }

        ResumeLoop();
    }

    private void RunFrame(TimeSpan elapsed)
    {
        performance.FrameInterval.Add(elapsed.TotalMilliseconds);
        using (performance.Frame.Measure())
        {
            HandleInput();

            using (performance.Logic.Measure())
                Simulate(elapsed);

            using (performance.Movement.Measure())
                windows.Render(_timestep.TickFraction);
        }

        if (State != GameState.GameOver && birds.Birds.Count == 0)
            EndRound();
    }

    private void HandleInput()
    {
        if (input.WasPressed(GameAction.ToggleDebugOverlay))
            screens.ToggleDebugOverlay();
        if (input.WasPressed(GameAction.TogglePause))
            TogglePause();
        if (input.WasPressed(GameAction.FlapYellow))
            Flap(BirdColor.Yellow);
        if (input.WasPressed(GameAction.FlapBlue))
            Flap(BirdColor.Blue);
        if (input.WasPressed(GameAction.FlapRed))
            Flap(BirdColor.Red);
        if (input.WasPressed(GameAction.EndGame))
            birds.KillAll();
    }

    private void Flap(BirdColor color)
    {
        if (State == GameState.Ready)
        {
            State = GameState.Running;
            screens.HideTapToStart();
        }

        if (State == GameState.Running)
            birds.Flap(color);
    }

    private void TogglePause() => State = State switch
    {
        GameState.Running => GameState.Paused,
        GameState.Paused => GameState.Running,
        _ => State,
    };

    private void Simulate(TimeSpan elapsed)
    {
        if (State is not (GameState.Ready or GameState.Running))
            return;

        for (var ticks = _timestep.Advance(elapsed); ticks > 0; ticks--)
            Tick();
    }

    private void Tick()
    {
        if (State == GameState.Ready)
        {
            birds.Hover();
            return;
        }

        birds.Fall();
        pipes.Advance();
        collisions.Resolve();
    }

    private void EndRound()
    {
        State = GameState.GameOver;
        var result = scores.FinishRound();

        if (config.CloseOnLoose)
            Close();
        else if (config.InstantRestart)
            StartRound();
        else
            screens.ShowGameOver(result);
    }

    private void OpenOptions()
    {
        loop.Stop();
        screens.ShowOptions();
        ResumeLoop();
    }

    private void ResumeLoop()
    {
        input.IgnoreCurrentKeys();
        loop.Start();
    }

    private void Close()
    {
        loop.Stop();
        Closed?.Invoke(this, EventArgs.Empty);
    }
}
