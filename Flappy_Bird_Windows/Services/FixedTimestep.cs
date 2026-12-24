using Flappy_Bird_Windows.Configuration;

namespace Flappy_Bird_Windows.Services;

internal sealed class FixedTimestep(GameConfig config)
{
    public const int TicksPerSecond = 64;

    private const double LongestDelaySeconds = 0.05;

    private double _pendingTicks;

    public float TickFraction => (float)_pendingTicks;

    public int Advance(TimeSpan elapsed)
    {
        var expectedSeconds = config.MaxFps > 0 ? 1d / config.MaxFps : 0;
        var seconds = Math.Min(Math.Max(elapsed.TotalSeconds, 0), expectedSeconds + LongestDelaySeconds);
        _pendingTicks += seconds * TicksPerSecond * Math.Max(config.GameSpeed, 0);

        var ticks = (int)_pendingTicks;
        _pendingTicks -= ticks;
        return ticks;
    }
}
