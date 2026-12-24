using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;
using Flappy_Bird_Windows.Repositories;
using Flappy_Bird_Windows.Services;

using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.UI.WindowsAndMessaging;

namespace Flappy_Bird_Windows.Forms;

internal sealed class WindowService : IWindowService, IDisposable
{
    private const int PreparedPipeWindows = 3;

    private const SET_WINDOW_POS_FLAGS MoveOnly =
        SET_WINDOW_POS_FLAGS.SWP_NOSIZE |
        SET_WINDOW_POS_FLAGS.SWP_NOZORDER |
        SET_WINDOW_POS_FLAGS.SWP_NOACTIVATE;

    private readonly GameConfig _config;
    private readonly ISpriteRepository _sprites;
    private readonly IBirdService _birds;
    private readonly IPipeService _pipes;
    private readonly List<GameObjectForm> _forms = [];
    private readonly List<PipeWindows> _pipeWindows = [];

    public WindowService(GameConfig config, ISpriteRepository sprites, IBirdService birds, IPipeService pipes, ScoreForm score)
    {
        _config = config;
        _sprites = sprites;
        _birds = birds;
        _pipes = pipes;

        _birds.Spawned += (_, bird) => GetIdleBirdWindow(bird.Color).ShowFor(bird, frontWindow: score);
        _birds.Died += (_, bird) => Release(bird);
        _pipes.Spawned += (_, pair) => GetIdlePipeWindows().ShowFor(pair, frontWindow: score);
        _pipes.Removed += (_, pipe) => Release(pipe);
    }

    public void Render(float tickFraction)
    {
        if (_pipeWindows.Count < PreparedPipeWindows)
            CreatePipeWindows();

        var batch = PInvoke.BeginDeferWindowPos(_forms.Count);
        foreach (var form in _forms)
        {
            if (form.PrepareFrame(tickFraction))
                batch = PInvoke.DeferWindowPos(batch, new HWND(form.Handle), default, form.NextLocation.X, form.NextLocation.Y, 0, 0, MoveOnly);
        }
        PInvoke.EndDeferWindowPos(batch);
    }

    public void Dispose()
    {
        foreach (var form in _forms)
            form.Dispose();
    }

    private BirdForm GetIdleBirdWindow(BirdColor color)
        => _forms.OfType<BirdForm>().FirstOrDefault(form => form.Color == color)
            ?? Register(new BirdForm(_config, _sprites, color));

    private PipeWindows GetIdlePipeWindows() => _pipeWindows.Find(windows => windows.AreIdle) ?? CreatePipeWindows();

    private PipeWindows CreatePipeWindows()
    {
        var taskbarSlot = $"Pipes.{_pipeWindows.Count}";
        var windows = new PipeWindows(
            Register(new PipeForm(_config, _sprites, PipeEnd.Top, taskbarSlot)),
            Register(new PipeForm(_config, _sprites, PipeEnd.Bottom, taskbarSlot)));
        _pipeWindows.Add(windows);
        return windows;
    }

    private TForm Register<TForm>(TForm form) where TForm : GameObjectForm
    {
        form.CreateWindow();
        form.ClosedByUser += (_, _) => RemoveTarget(form);
        _forms.Add(form);
        return form;
    }

    private void RemoveTarget(GameObjectForm form)
    {
        if (form.Target is Bird bird)
            _birds.Kill(bird);
        else if (form.Target is Pipe pipe)
            _pipes.Remove(pipe);
    }

    private void Release(GameObject target) => _forms.Find(form => form.Target == target)?.Release();

    private sealed record PipeWindows(PipeForm Top, PipeForm Bottom)
    {
        public bool AreIdle => Top.Target is null && Bottom.Target is null;

        public void ShowFor(PipePair pair, Form frontWindow)
        {
            Top.ShowFor(pair.Pipes[0], frontWindow);
            Bottom.ShowFor(pair.Pipes[1], frontWindow);
        }
    }
}
