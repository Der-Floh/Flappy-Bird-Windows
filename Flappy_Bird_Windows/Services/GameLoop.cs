using System.Diagnostics;

using Flappy_Bird_Windows.Configuration;

using Windows.Win32;
using Windows.Win32.Foundation;

namespace Flappy_Bird_Windows.Services;

internal sealed class GameLoop : NativeWindow, IGameLoop, IDisposable
{
    private const int FallbackDelayMilliseconds = 10;

    private static readonly IntPtr MessageOnlyWindow = new(-3);
    private static readonly TimeSpan Tolerance = TimeSpan.FromMilliseconds(1);

    private readonly GameConfig _config;
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly ManualResetEventSlim _isRunning = new();
    private readonly HWND _window;

    private volatile bool _isDisposed;
    private volatile bool _isFramePending;
    private TimeSpan _frameTime;
    private TimeSpan _previousFrameTime;

    public GameLoop(GameConfig config)
    {
        _config = config;
        CreateHandle(new CreateParams { Parent = MessageOnlyWindow });
        _window = new(Handle);

        var pacer = new Thread(PaceFrames)
        {
            IsBackground = true,
            Name = nameof(GameLoop),
            Priority = ThreadPriority.AboveNormal,
        };
        pacer.Start();
    }

    public event EventHandler<TimeSpan>? Frame;

    public void Start()
    {
        _previousFrameTime = _clock.Elapsed;
        _isRunning.Set();
    }

    public void Stop() => _isRunning.Reset();

    public void Dispose()
    {
        _isDisposed = true;
        _isRunning.Set();
        DestroyHandle();
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg != PInvoke.WM_APP)
        {
            base.WndProc(ref m);
            return;
        }

        try
        {
            if (_isRunning.IsSet)
                RaiseFrame();
        }
        finally
        {
            _isFramePending = false;
        }
    }

    protected override void OnThreadException(Exception e) => Application.OnThreadException(e);

    private void RaiseFrame()
    {
        var elapsed = _frameTime - _previousFrameTime;
        _previousFrameTime = _frameTime;
        Frame?.Invoke(this, elapsed);
    }

    private void PaceFrames()
    {
        while (!_isDisposed)
        {
            _isRunning.Wait();
            WaitForDisplay();

            var now = _clock.Elapsed;
            if (_isFramePending || now - _frameTime + Tolerance < GetMinimumInterval())
                continue;

            _frameTime = now;
            _isFramePending = true;
            PInvoke.PostMessage(_window, PInvoke.WM_APP, default, default);
        }
    }

    private void WaitForDisplay()
    {
        var start = _clock.Elapsed;
        var hasWaited = PInvoke.DwmFlush().Succeeded && _clock.Elapsed - start > Tolerance;
        if (!hasWaited)
            Thread.Sleep(FallbackDelayMilliseconds);
    }

    private TimeSpan GetMinimumInterval()
        => _config.MaxFps > 0 ? TimeSpan.FromTicks(TimeSpan.TicksPerSecond / _config.MaxFps) : TimeSpan.Zero;
}
