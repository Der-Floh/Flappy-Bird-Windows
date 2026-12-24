using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;
using Flappy_Bird_Windows.Repositories;

namespace Flappy_Bird_Windows.Forms;

internal sealed class BirdForm : GameObjectForm
{
    public static readonly Size SpriteSize = new(120, 86);

    private readonly Bitmap[] _sprites;
    private WingPosition _wings;

    public BirdForm(GameConfig config, ISpriteRepository sprites, BirdColor color)
        : base(config, $"Bird.{color}", sprites.GetIcon($"{GetSpriteName(color)}_icon"), SpriteSize)
    {
        var name = GetSpriteName(color);
        _sprites = [sprites.GetSprite($"{name}_upflap"), sprites.GetSprite($"{name}_midflap"), sprites.GetSprite($"{name}_downflap")];
        Color = color;
    }

    public BirdColor Color { get; }

    public override bool PrepareFrame(float tickFraction)
    {
        if (Target is Bird bird && bird.Wings != _wings)
        {
            _wings = bird.Wings;
            Refresh();
        }
        return base.PrepareFrame(tickFraction);
    }

    protected override void Draw(Graphics graphics) => graphics.DrawImage(_sprites[(int)_wings], ClientRectangle);

    private static string GetSpriteName(BirdColor color) => $"{color.ToString().ToLowerInvariant()}bird";
}
