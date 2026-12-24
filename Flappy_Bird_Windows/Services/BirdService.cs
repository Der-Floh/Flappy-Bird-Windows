using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;

namespace Flappy_Bird_Windows.Services;

internal sealed class BirdService(GameConfig config, IPlayfield playfield) : IBirdService
{
    private const float SpawnX = 200;
    private const float RisingGravityFactor = 1.8f;
    private const float FlapFactor = 2 / RisingGravityFactor;

    private readonly List<Bird> _birds = [];
    private int _hoverDirection = 1;

    public event EventHandler<Bird>? Spawned;

    public event EventHandler<Bird>? Died;

    public IReadOnlyList<Bird> Birds => _birds;

    private float HighestHoverY => (playfield.Size.Height / 2) - (playfield.BirdSize.Height / 2);

    private float LowestHoverY => (playfield.Size.Height / 2) - (playfield.BirdSize.Height / 3);

    public void SpawnHovering(BirdColor color) => SpawnAt(color, HighestHoverY);

    public void Spawn(BirdColor color) => SpawnAt(color, 0);

    public void Flap(BirdColor color)
    {
        var bird = _birds.Find(candidate => candidate.Color == color) ?? SpawnAt(color, 0);
        bird.FallSpeed = -config.BirdFlapPower * FlapFactor;
    }

    public void Hover()
    {
        foreach (var bird in _birds)
        {
            bird.AdvanceWings();
            if (bird.IsHeldByUser)
                continue;

            if (bird.Bounds.Y >= LowestHoverY)
                _hoverDirection = -1;
            else if (bird.Bounds.Y <= HighestHoverY)
                _hoverDirection = 1;

            bird.MoveTo(bird.Bounds.X, bird.Bounds.Y + _hoverDirection);
        }
    }

    public void Fall()
    {
        for (var i = _birds.Count - 1; i >= 0; i--)
        {
            var bird = _birds[i];
            bird.AdvanceWings();
            if (bird.IsHeldByUser)
            {
                bird.FallSpeed = 0;
                continue;
            }

            ApplyGravity(bird);
            if (bird.Bounds.Y > playfield.Size.Height)
                Kill(bird);
        }
    }

    public void Kill(Bird bird)
    {
        if (_birds.Remove(bird))
            Died?.Invoke(this, bird);
    }

    public void KillAll()
    {
        while (_birds.Count > 0)
            Kill(_birds[_birds.Count - 1]);
    }

    private void ApplyGravity(Bird bird)
    {
        var gravity = bird.FallSpeed < 0 ? config.BirdGravity * RisingGravityFactor : config.BirdGravity;
        bird.FallSpeed = Math.Min(bird.FallSpeed + gravity, config.BirdMaxFallSpeed);
        bird.MoveTo(bird.Bounds.X, Math.Max(bird.Bounds.Y + bird.FallSpeed, 0));
    }

    private Bird SpawnAt(BirdColor color, float y)
    {
        var bird = new Bird(color);
        bird.PlaceAt(new RectangleF(new PointF(SpawnX, y), playfield.BirdSize));
        _birds.Add(bird);
        Spawned?.Invoke(this, bird);
        return bird;
    }
}
