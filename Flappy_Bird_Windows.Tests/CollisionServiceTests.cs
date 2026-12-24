using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;
using Flappy_Bird_Windows.Services;

namespace Flappy_Bird_Windows.Tests;

public sealed class CollisionServiceTests
{
    private readonly GameConfig _config = new() { ScoreMultiplier = 3 };
    private readonly BirdService _birds;
    private readonly PipeService _pipes;
    private readonly ScoreService _scores;
    private readonly CollisionService _collisions;

    public CollisionServiceTests()
    {
        var playfield = new FakePlayfield();
        _birds = new BirdService(_config, playfield);
        _pipes = new PipeService(_config, playfield, new PipeHeightService(_config, playfield, new Random(1)));
        _scores = new ScoreService(_config, new FakeScoreRepository());
        _collisions = new CollisionService(_config, _birds, _pipes, _scores);
        _pipes.Advance();
    }

    [Fact]
    public void KillsBirdsTouchingAPipe()
    {
        PlaceBird(BirdColor.Yellow, x: 1700, y: 0);
        PlaceBird(BirdColor.Blue, x: 100, y: 0);

        _collisions.Resolve();

        Assert.Equal(BirdColor.Blue, Assert.Single(_birds.Birds).Color);
    }

    [Fact]
    public void ScoresAPairOnlyOnceForAllBirds()
    {
        var pair = _pipes.Pairs[0];
        var insideGap = pair.Pipes[0].Bounds.Bottom + 1;
        PlaceBird(BirdColor.Yellow, x: pair.ScoreLineX - 50, y: insideGap);
        PlaceBird(BirdColor.Blue, x: pair.ScoreLineX - 50, y: insideGap);

        _collisions.Resolve();
        _collisions.Resolve();

        Assert.Equal(2, _birds.Birds.Count);
        Assert.Equal(3, _scores.Current);
    }

    private void PlaceBird(BirdColor color, float x, float y)
    {
        _birds.Spawn(color);
        var bird = _birds.Birds.Single(candidate => candidate.Color == color);
        bird.PlaceAt(bird.Bounds with { X = x, Y = y });
    }
}
