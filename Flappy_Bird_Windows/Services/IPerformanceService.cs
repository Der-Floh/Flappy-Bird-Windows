namespace Flappy_Bird_Windows.Services;

internal interface IPerformanceService
{
    RollingStatistics FrameInterval { get; }

    RollingStatistics Frame { get; }

    RollingStatistics Logic { get; }

    RollingStatistics Movement { get; }
}
