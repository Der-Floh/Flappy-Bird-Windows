using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;
using Flappy_Bird_Windows.Repositories;

namespace Flappy_Bird_Windows.Forms;

internal sealed class ScoreBoardForm : SpriteForm
{
    private static readonly RectangleF MedalArea = new(55, 98, 106, 106);
    private static readonly RectangleF NewBestArea = new(303, 146, 69, 35);
    private static readonly RectangleF ScoreArea = new(244, 85, 228, 54);
    private static readonly RectangleF BestScoreArea = new(244, 195, 228, 54);

    private static readonly StringFormat RightAligned = new()
    {
        Alignment = StringAlignment.Far,
        LineAlignment = StringAlignment.Center,
    };

    private readonly ISpriteRepository _sprites;
    private RoundResult _result = new(0, 0, false);

    public ScoreBoardForm(GameConfig config, ISpriteRepository sprites)
        : base(config, "GameOver", sprites.GetIcon("medal_icon"), sprites.GetSprite("score_board"), new Size(506, 285))
    {
        _sprites = sprites;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        BackColor = Color.FromArgb(222, 216, 149);
        ForeColor = Color.White;
        Font = new Font(sprites.Font, 36);
    }

    public void ShowResult(RoundResult result)
    {
        _result = result;
        Invalidate();
        Show();
    }

    protected override void Draw(Graphics graphics)
    {
        base.Draw(graphics);
        graphics.DrawImage(_sprites.GetSprite(GetMedal(_result.Score)), Dpi.ToPixels(MedalArea));
        DrawScore(graphics, _result.Score, ScoreArea);
        DrawScore(graphics, _result.BestScore, BestScoreArea);

        if (_result.IsNewBest)
            graphics.DrawImage(_sprites.GetSprite("text_new"), Dpi.ToPixels(NewBestArea));
    }

    private void DrawScore(Graphics graphics, int score, RectangleF area)
    {
        using var brush = new SolidBrush(ForeColor);
        graphics.DrawString(score.ToString(), Font, brush, Dpi.ToPixels(area), RightAligned);
    }

    private static string GetMedal(int score) => score switch
    {
        >= 40 => "medal_platinum",
        >= 30 => "medal_gold",
        >= 20 => "medal_silver",
        >= 10 => "medal_bronze",
        _ => "medal_empty",
    };
}
