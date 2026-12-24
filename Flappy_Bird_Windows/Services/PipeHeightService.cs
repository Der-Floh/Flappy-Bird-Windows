using Flappy_Bird_Windows.Configuration;

namespace Flappy_Bird_Windows.Services;

internal sealed class PipeHeightService(GameConfig config, IPlayfield playfield, Random random) : IPipeHeightService
{
    private int? _previousTop;

    private int ScreenHeight => (int)playfield.Size.Height;

    public (int Top, int Bottom) Next()
    {
        var gap = NextBetween(config.PipeGapMin, config.PipeGapMax);
        var top = NextTop(gap);
        _previousTop = top;
        return (top, ScreenHeight - gap - top);
    }

    private int NextTop(int gap)
    {
        var previous = _previousTop ?? random.Next(ScreenHeight / 2);
        var shortest = config.PipeScreenDistanceMin;
        var longest = Math.Max(ScreenHeight - gap - (shortest * 2), shortest);

        var movesUp = previous == longest || (previous != shortest && random.Next(2) == 0);
        var direction = movesUp ? -1 : 1;

        return NextBetween(
            Clamp(previous + (direction * config.PipeGapShiftMin), shortest, longest),
            Clamp(previous + (direction * config.PipeGapShiftMax), shortest, longest));
    }

    private int NextBetween(int first, int second)
        => random.Next(Math.Min(first, second), Math.Max(first, second));

    private static int Clamp(int value, int minimum, int maximum)
        => Math.Min(Math.Max(value, minimum), maximum);
}
