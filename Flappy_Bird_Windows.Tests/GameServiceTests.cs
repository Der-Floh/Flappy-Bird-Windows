using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;
using Flappy_Bird_Windows.Services;

namespace Flappy_Bird_Windows.Tests;

public sealed class GameServiceTests
{
    private readonly GameConfig _config = new();
    private readonly FakeGameLoop _loop = new();
    private readonly FakeInput _input = new();
    private readonly FakeScreens _screens = new();
    private readonly BirdService _birds;
    private readonly PipeService _pipes;
    private readonly GameService _game;
    private bool _isClosed;

    public GameServiceTests()
    {
        var playfield = new FakePlayfield();
        var scores = new ScoreService(_config, new FakeScoreRepository());
        _birds = new BirdService(_config, playfield);
        _pipes = new PipeService(_config, playfield, new PipeHeightService(_config, playfield, new Random(1)));
        _game = new GameService(
            _config, _loop, _input, _birds, _pipes,
            new CollisionService(_config, _birds, _pipes, scores),
            scores, new FakeWindows(), _screens, new PerformanceService());
        _game.Closed += (_, _) => _isClosed = true;
    }

    [Fact]
    public void WaitsForAKeyBeforeTheGameBegins()
    {
        _game.Run();
        _loop.RunTicks(100);

        Assert.Equal(GameState.Ready, _game.State);
        Assert.True(_screens.IsTapToStartVisible);
        Assert.Empty(_pipes.Pairs);

        Press(GameAction.FlapYellow);

        Assert.Equal(GameState.Running, _game.State);
        Assert.False(_screens.IsTapToStartVisible);
        Assert.Single(_pipes.Pairs);
        Assert.True(_birds.Birds[0].FallSpeed < 0);
    }

    [Fact]
    public void StartsImmediatelyWithoutTapToStart()
    {
        _config.TapToStart = false;

        _game.Run();

        Assert.Equal(GameState.Running, _game.State);
        Assert.False(_screens.IsTapToStartVisible);
    }

    [Fact]
    public void StandsStillWhilePaused()
    {
        StartGame();
        Press(GameAction.TogglePause);
        var bird = _birds.Birds[0].Bounds;
        var pipe = _pipes.Pairs[0].Pipes[0].Bounds;

        _loop.RunTicks(50);

        Assert.Equal(GameState.Paused, _game.State);
        Assert.Equal(bird, _birds.Birds[0].Bounds);
        Assert.Equal(pipe, _pipes.Pairs[0].Pipes[0].Bounds);

        Press(GameAction.TogglePause);
        Assert.Equal(GameState.Running, _game.State);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EndsWithTheEndGameKeyEvenWhilePaused(bool isPaused)
    {
        StartGame();
        if (isPaused)
            Press(GameAction.TogglePause);

        Press(GameAction.EndGame);

        Assert.Equal(GameState.GameOver, _game.State);
        Assert.NotNull(_screens.GameOverResult);
        Assert.NotEmpty(_pipes.Pairs);
    }

    [Fact]
    public void EndsEvenWhenAnotherPlayerFlapsAtTheSameTime()
    {
        StartGame();

        _input.Press(GameAction.FlapBlue);
        Press(GameAction.EndGame);

        Assert.Equal(GameState.GameOver, _game.State);
        Assert.Empty(_birds.Birds);
    }

    [Fact]
    public void ContinuesUntilTheLastBirdDies()
    {
        StartGame();
        Press(GameAction.FlapBlue);

        _birds.Kill(_birds.Birds[0]);
        _loop.RunTicks(1);
        Assert.Equal(GameState.Running, _game.State);

        _birds.Kill(_birds.Birds[0]);
        _loop.RunTicks(1);
        Assert.Equal(GameState.GameOver, _game.State);
    }

    [Fact]
    public void StartsAFreshRoundAfterRestart()
    {
        StartGame();
        Press(GameAction.EndGame);

        _screens.RequestRestart();

        Assert.Equal(GameState.Ready, _game.State);
        Assert.Null(_screens.GameOverResult);
        Assert.Empty(_pipes.Pairs);
        Assert.Single(_birds.Birds);
    }

    [Fact]
    public void RestartsInstantlyWhenConfigured()
    {
        _config.InstantRestart = true;
        StartGame();

        Press(GameAction.EndGame);

        Assert.Equal(GameState.Ready, _game.State);
        Assert.Null(_screens.GameOverResult);
    }

    [Fact]
    public void ClosesAfterGameOverWhenConfigured()
    {
        _config.CloseOnLoose = true;
        StartGame();

        Press(GameAction.EndGame);

        Assert.True(_isClosed);
        Assert.False(_loop.IsRunning);
    }

    [Fact]
    public void PausesTheLoopWhileOptionsAreOpen()
    {
        var wasRunning = true;
        _screens.WhileOptionsAreOpen = () => wasRunning = _loop.IsRunning;
        _game.Run();

        _screens.RequestOptions();

        Assert.False(wasRunning);
        Assert.True(_loop.IsRunning);
    }

    private void StartGame()
    {
        _game.Run();
        Press(GameAction.FlapYellow);
    }

    private void Press(GameAction action)
    {
        _input.Press(action);
        _loop.RunTicks(1);
    }
}
