using System.Diagnostics;

namespace Flappy_Bird_Windows.Services;

internal sealed class RollingStatistics
{
    private readonly double[] _samples = new double[100];
    private int _count;
    private int _next;

    public double Average => _count == 0 ? 0 : _samples.Take(_count).Average();

    public double Maximum => _count == 0 ? 0 : _samples.Take(_count).Max();

    public void Add(double value)
    {
        _samples[_next] = value;
        _next = (_next + 1) % _samples.Length;
        _count = Math.Min(_count + 1, _samples.Length);
    }

    public Measurement Measure() => new(this);

    public readonly struct Measurement(RollingStatistics statistics) : IDisposable
    {
        private readonly long _start = Stopwatch.GetTimestamp();

        public void Dispose()
            => statistics.Add((Stopwatch.GetTimestamp() - _start) * 1000d / Stopwatch.Frequency);
    }
}
