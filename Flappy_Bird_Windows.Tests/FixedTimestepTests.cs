using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;
using Flappy_Bird_Windows.Services;

namespace Flappy_Bird_Windows.Tests;

public sealed class FixedTimestepTests
{
    private readonly GameConfig _config = new();
    private readonly FixedTimestep _timestep;

    public FixedTimestepTests() => _timestep = new FixedTimestep(_config);

    [Theory]
    [InlineData(30, 1f, 64)]
    [InlineData(60, 1f, 64)]
    [InlineData(144, 1f, 64)]
    [InlineData(240, 1f, 64)]
    [InlineData(60, 2f, 128)]
    [InlineData(60, 0f, 0)]
    [InlineData(60, -1f, 0)]
    public void RunsTheGameAtTheSameSpeedOnEveryDisplay(int framesPerSecond, float speed, int expectedTicks)
    {
        _config.GameSpeed = speed;
        var frame = TimeSpan.FromTicks(TimeSpan.TicksPerSecond / framesPerSecond);

        var ticks = Enumerable.Range(0, framesPerSecond).Sum(_ => _timestep.Advance(frame));

        Assert.InRange(ticks, expectedTicks - 1, expectedTicks);
        Assert.InRange(_timestep.TickFraction, 0, 1);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    public void KeepsTheSpeedWithAVeryLowFrameRateLimit(int maxFps)
    {
        _config.MaxFps = maxFps;
        var frame = TimeSpan.FromTicks(TimeSpan.TicksPerSecond / maxFps);

        Assert.InRange(Enumerable.Range(0, maxFps).Sum(_ => _timestep.Advance(frame)), 63, 64);
    }

    [Fact]
    public void StandsStillDuringALongInterruptionInsteadOfCatchingUp()
        => Assert.Equal(3, _timestep.Advance(TimeSpan.FromMinutes(1)));

    [Fact]
    public void NeverRunsBackwards()
    {
        Assert.Equal(0, _timestep.Advance(TimeSpan.FromMilliseconds(-5)));
        Assert.Equal(0, _timestep.TickFraction);
    }

    [Fact]
    public void MovesSmoothlyBetweenTicks()
    {
        var pipe = new Pipe(PipeEnd.Top);
        pipe.PlaceAt(new RectangleF(100, 0, 140, 200));
        pipe.MoveTo(95, 0);

        Assert.Equal(100, pipe.GetLocationBetweenTicks(0).X);
        Assert.Equal(97.5f, pipe.GetLocationBetweenTicks(0.5f).X);
        Assert.Equal(95, pipe.GetLocationBetweenTicks(1).X);
    }
}
