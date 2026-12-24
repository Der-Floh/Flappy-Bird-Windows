using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Repositories;
using Flappy_Bird_Windows.Services;

namespace Flappy_Bird_Windows.Forms;

internal sealed class DebugOverlayForm : GameForm
{
    private const int LineCount = 5;

    private static readonly TimeSpan RefreshInterval = TimeSpan.FromMilliseconds(200);

    private readonly IPerformanceService _performance;
    private readonly IBirdService _birds;
    private readonly IPipeService _pipes;
    private TimeSpan _timeSinceRefresh;

    public DebugOverlayForm(
        GameConfig config,
        ISpriteRepository sprites,
        IGameLoop loop,
        IPerformanceService performance,
        IBirdService birds,
        IPipeService pipes)
        : base(config, "Debug", sprites.GetIcon("settings_icon"), new Size(345, 110))
    {
        _performance = performance;
        _birds = birds;
        _pipes = pipes;

        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        Location = Dpi.ToPixels(new PointF(150, 10));
        Font = new Font("Consolas", 14, FontStyle.Bold);
        ForeColor = Color.DarkOrange;
        ClientSize = new Size(ClientSize.Width, Font.Height * LineCount);

        loop.Frame += (_, elapsed) => RefreshRegularly(elapsed);
    }

    protected override bool ShowWithoutActivation => true;

    protected override void Draw(Graphics graphics)
        => TextRenderer.DrawText(graphics, CreateReport(), Font, ClientRectangle, ForeColor, TextFormatFlags.Left);

    private void RefreshRegularly(TimeSpan elapsed)
    {
        _timeSinceRefresh += elapsed;
        if (!Visible || _timeSinceRefresh < RefreshInterval)
            return;

        _timeSinceRefresh = TimeSpan.Zero;
        Refresh();
    }

    private string CreateReport()
    {
        var interval = _performance.FrameInterval;
        var framesPerSecond = interval.Average > 0 ? 1000 / interval.Average : 0;
        return $"""
            FPS: {framesPerSecond:F0}   slowest {interval.Maximum:F1}ms
            Pipes: {_pipes.Pairs.Count}   Birds: {_birds.Birds.Count}
            {Format("Frame", _performance.Frame)}
            {Format("Logic", _performance.Logic)}
            {Format("Move", _performance.Movement)}
            """;
    }

    private static string Format(string name, RollingStatistics statistics)
        => $"{name + ":",-6} avg {statistics.Average:F2}ms  max {statistics.Maximum:F2}ms";
}
