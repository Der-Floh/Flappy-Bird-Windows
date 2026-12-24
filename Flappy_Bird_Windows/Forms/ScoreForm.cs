using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Repositories;
using Flappy_Bird_Windows.Services;

namespace Flappy_Bird_Windows.Forms;

internal sealed class ScoreForm : GameForm
{
    private static readonly StringFormat Centered = new()
    {
        Alignment = StringAlignment.Center,
        LineAlignment = StringAlignment.Center,
    };

    private readonly IScoreService _scores;

    public ScoreForm(GameConfig config, ISpriteRepository sprites, IScoreService scores)
        : base(config, "Score", sprites.GetIcon("medal_icon"), new Size(120, 52))
    {
        Text = "Score";
        Font = new Font(sprites.Font, 28);
        _scores = scores;
        _scores.Changed += (_, _) => Refresh();
    }

    protected override void Draw(Graphics graphics)
        => graphics.DrawString(_scores.Current.ToString(), Font, SystemBrushes.ControlText, ClientRectangle, Centered);
}
