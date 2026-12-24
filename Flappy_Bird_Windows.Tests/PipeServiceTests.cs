using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;
using Flappy_Bird_Windows.Services;

namespace Flappy_Bird_Windows.Tests;

public sealed class PipeServiceTests
{
    private readonly GameConfig _config = new();
    private readonly FakePlayfield _playfield = new();
    private readonly PipeService _pipes;
    private readonly List<PipePair> _spawned = [];

    public PipeServiceTests()
    {
        _pipes = new PipeService(_config, _playfield, new PipeHeightService(_config, _playfield, new Random(1)));
        _pipes.Spawned += (_, pair) => _spawned.Add(pair);
    }

    [Fact]
    public void SpawnsTheFirstPairImmediatelyAndTheNextAfterTheDelay()
    {
        const int TicksPerDelay = 192;

        Advance(TicksPerDelay);
        Assert.Single(_spawned);

        Advance(1);
        Assert.Equal(2, _spawned.Count);
    }

    [Fact]
    public void KeepsBothPipesOfAPairAligned()
    {
        Advance(50);

        var (top, bottom) = (_pipes.Pairs[0].Pipes[0].Bounds, _pipes.Pairs[0].Pipes[1].Bounds);
        Assert.Equal(top.X, bottom.X);
        Assert.Equal(0, top.Y);
        Assert.Equal(_playfield.Size.Height, bottom.Bottom);
        Assert.InRange(bottom.Top - top.Bottom, _config.PipeGapMin, _config.PipeGapMax);
    }

    [Fact]
    public void RemovesPipesAtTheLeftBorder()
    {
        _config.PipeSpawnDelay = int.MaxValue;

        Advance(357);
        Assert.Equal(0, Assert.Single(_pipes.Pairs).Pipes[0].Bounds.X);

        Advance(1);
        Assert.Empty(_pipes.Pairs);
    }

    [Fact]
    public void RemovesPipesMovingRightAtTheRightBorder()
    {
        (_config.PipeMoveSpeed, _config.PipeSpawnDelay) = (-5, int.MaxValue);

        Advance(29);
        Assert.Single(_pipes.Pairs);

        Advance(1);
        Assert.Empty(_pipes.Pairs);
    }

    [Theory]
    [InlineData(0, 5f)]
    [InlineData(-3000, 5f)]
    [InlineData(100, 0f)]
    public void NeverExceedsTheMaximumNumberOfPairs(int spawnDelay, float moveSpeed)
    {
        (_config.PipeSpawnDelay, _config.PipeMoveSpeed) = (spawnDelay, moveSpeed);

        for (var tick = 0; tick < 2000; tick++)
        {
            Advance(1);
            Assert.InRange(_pipes.Pairs.Count, 0, _config.PipePairsMax);
        }
    }

    [Fact]
    public void KeepsTheOtherHalfWhenOnePipeIsClosed()
    {
        Advance(1);
        var pair = _pipes.Pairs[0];
        var bottom = pair.Pipes[1];

        _pipes.Remove(pair.Pipes[0]);
        Assert.Equal([bottom], Assert.Single(_pipes.Pairs).Pipes);

        _pipes.Remove(bottom);
        Assert.Empty(_pipes.Pairs);
    }

    [Theory]
    [InlineData(450, 600, 100, 300, 157)]
    [InlineData(600, 450, 300, 100, 157)]
    [InlineData(-200, 5000, -50, 50, -100)]
    [InlineData(0, 0, 0, 0, 0)]
    [InlineData(1080, 1080, 100, 300, 157)]
    public void CreatesHeightsForAnyConfiguration(int gapMin, int gapMax, int shiftMin, int shiftMax, int screenDistance)
    {
        (_config.PipeGapMin, _config.PipeGapMax) = (gapMin, gapMax);
        (_config.PipeGapShiftMin, _config.PipeGapShiftMax) = (shiftMin, shiftMax);
        _config.PipeScreenDistanceMin = screenDistance;
        var heights = new PipeHeightService(_config, _playfield, new Random(1));

        for (var i = 0; i < 500; i++)
        {
            var (top, bottom) = heights.Next();
            Assert.True(top >= screenDistance);
            Assert.InRange(_playfield.Size.Height - top - bottom, Math.Min(gapMin, gapMax), Math.Max(gapMin, gapMax));
        }
    }

    private void Advance(int ticks)
    {
        for (var tick = 0; tick < ticks; tick++)
            _pipes.Advance();
    }
}
