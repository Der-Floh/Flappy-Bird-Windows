namespace Flappy_Bird_Windows.Services;

internal sealed class PerformanceService : IPerformanceService
{
    public RollingStatistics FrameInterval { get; } = new();

    public RollingStatistics Frame { get; } = new();

    public RollingStatistics Logic { get; } = new();

    public RollingStatistics Movement { get; } = new();
}
