using Flappy_Bird_Windows.Models;
using Flappy_Bird_Windows.Services;

namespace Flappy_Bird_Windows.Forms;

internal sealed class ScreenService : IScreenService
{
    private const float TapToStartX = 375;
    private const float TapToStartDistanceAboveCenter = 11;
    private const int GameOverSpacing = 20;

    private readonly ScoreForm _score;
    private readonly TapToStartForm _tapToStart;
    private readonly GameOverForm _gameOver;
    private readonly ScoreBoardForm _scoreBoard;
    private readonly RestartButtonForm _restart;
    private readonly CloseButtonForm _close;
    private readonly Func<ConfigForm> _getOptions;
    private readonly DebugOverlayForm _debugOverlay;

    public ScreenService(
        ScoreForm score,
        TapToStartForm tapToStart,
        GameOverForm gameOver,
        ScoreBoardForm scoreBoard,
        RestartButtonForm restart,
        CloseButtonForm close,
        Func<ConfigForm> getOptions,
        DebugOverlayForm debugOverlay)
    {
        _score = score;
        _tapToStart = tapToStart;
        _gameOver = gameOver;
        _scoreBoard = scoreBoard;
        _restart = restart;
        _close = close;
        _getOptions = getOptions;
        _debugOverlay = debugOverlay;

        _tapToStart.OptionsRequested += (_, _) => OptionsRequested?.Invoke(this, EventArgs.Empty);
        _tapToStart.CloseRequested += RequestClose;
        _restart.Click += (_, _) => RestartRequested?.Invoke(this, EventArgs.Empty);
        _restart.ClosedByUser += RequestClose;
        _close.Click += RequestClose;
        _close.ClosedByUser += RequestClose;
    }

    public event EventHandler? OptionsRequested;

    public event EventHandler? RestartRequested;

    public event EventHandler? CloseRequested;

    public void ShowRound(bool waitsForKey)
    {
        _score.Show();
        _gameOver.Hide();
        _scoreBoard.Hide();
        _restart.Hide();
        _close.Hide();

        var screen = Dpi.FromPixels(Screen.PrimaryScreen.Bounds);
        _tapToStart.Location = Dpi.ToPixels(new PointF(TapToStartX, (screen.Height / 2) - TapToStartDistanceAboveCenter));
        _tapToStart.Visible = waitsForKey;
    }

    public void HideTapToStart()
    {
        _score.Activate();
        _tapToStart.Hide();
    }

    public void ShowGameOver(RoundResult result)
    {
        ArrangeGameOverWindows();
        _gameOver.Show();
        _scoreBoard.ShowResult(result);
        _restart.Show();
        _close.Show();
        _score.Hide();
        _tapToStart.Hide();
    }

    public void ShowOptions() => _getOptions().ShowDialog();

    public void ToggleDebugOverlay() => _debugOverlay.Visible = !_debugOverlay.Visible;

    private void ArrangeGameOverWindows()
    {
        var spacing = Dpi.ToPixels(new Size(GameOverSpacing, GameOverSpacing));
        var screen = Screen.PrimaryScreen.Bounds;
        var center = new Point(screen.Width / 2, screen.Height / 2);

        _scoreBoard.Location = new Point(center.X - (_scoreBoard.Width / 2), center.Y - (_scoreBoard.Height / 2));
        _gameOver.Location = new Point(center.X - (_gameOver.Width / 2), _scoreBoard.Top - _gameOver.Height - spacing.Height);
        _restart.Location = new Point(center.X - _restart.Width - spacing.Width, _scoreBoard.Bottom + spacing.Height);
        _close.Location = new Point(center.X + spacing.Width, _scoreBoard.Bottom + spacing.Height);
    }

    private void RequestClose(object? sender, EventArgs e) => CloseRequested?.Invoke(this, EventArgs.Empty);
}
