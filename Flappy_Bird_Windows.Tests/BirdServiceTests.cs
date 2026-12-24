using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;
using Flappy_Bird_Windows.Services;

namespace Flappy_Bird_Windows.Tests;

public sealed class BirdServiceTests
{
    private const float PixelRoundingOfVersion1 = 0.51f;

    private readonly GameConfig _config = new();
    private readonly FakePlayfield _playfield = new();
    private readonly BirdService _birds;

    public BirdServiceTests() => _birds = new BirdService(_config, _playfield);

    [Theory]
    [InlineData(1f, 30f, 30f)]
    [InlineData(0.5f, 18f, 12f)]
    [InlineData(2f, 45f, 60f)]
    [InlineData(-1f, 30f, 30f)]
    [InlineData(-1f, -30f, 30f)]
    [InlineData(1f, 30f, 0f)]
    public void FliesLikeVersion1(float gravity, float flapPower, float maxFallSpeed)
    {
        const int TicksBetweenFlaps = 40;
        (_config.BirdGravity, _config.BirdFlapPower, _config.BirdMaxFallSpeed) = (gravity, flapPower, maxFallSpeed);
        var reference = new Version1Bird(gravity, flapPower, maxFallSpeed) { Y = 478 };
        _birds.Spawn(BirdColor.Yellow);
        var bird = _birds.Birds[0];

        for (var tick = 0; tick < 200 && reference.Y < _playfield.Size.Height - maxFallSpeed; tick++)
        {
            bird.PlaceAt(bird.Bounds with { Y = reference.Y });
            if (tick % TicksBetweenFlaps == 0)
            {
                reference.Flap();
                _birds.Flap(BirdColor.Yellow);
            }

            reference.Move();
            _birds.Fall();

            Assert.Equal(reference.Velocity, bird.FallSpeed, tolerance: 0.001f);
            Assert.Equal(reference.Y, bird.Bounds.Y, PixelRoundingOfVersion1);
        }
    }

    [Fact]
    public void StaysOnScreenWithoutGravity()
    {
        _config.BirdGravity = 0;
        _birds.Spawn(BirdColor.Yellow);
        _birds.Flap(BirdColor.Yellow);

        _birds.Fall();

        Assert.Equal(0, _birds.Birds[0].Bounds.Y);
    }

    [Fact]
    public void DiesBelowTheScreen()
    {
        var deaths = new List<Bird>();
        _birds.Died += (_, bird) => deaths.Add(bird);
        _birds.Spawn(BirdColor.Yellow);

        for (var tick = 0; tick < 100; tick++)
            _birds.Fall();

        Assert.Empty(_birds.Birds);
        Assert.Single(deaths);
    }

    [Fact]
    public void FlappingWithoutBirdJoinsTheGame()
    {
        _birds.Spawn(BirdColor.Yellow);

        _birds.Flap(BirdColor.Blue);
        _birds.Flap(BirdColor.Blue);

        Assert.Equal([BirdColor.Yellow, BirdColor.Blue], _birds.Birds.Select(bird => bird.Color));
    }

    [Fact]
    public void HoversAroundTheMiddleOfTheScreen()
    {
        _birds.SpawnHovering(BirdColor.Yellow);
        var heights = new List<float>();

        for (var tick = 0; tick < 100; tick++)
        {
            _birds.Hover();
            heights.Add(_birds.Birds[0].Bounds.Y);
        }

        Assert.InRange(heights.Min(), 476, 479);
        Assert.InRange(heights.Max(), 498, 501);
    }

    [Fact]
    public void DoesNotMoveBirdsHeldByTheUser()
    {
        _birds.Spawn(BirdColor.Yellow);
        var bird = _birds.Birds[0];
        bird.FallSpeed = 20;
        bird.IsHeldByUser = true;

        _birds.Fall();

        Assert.Equal(0, bird.Bounds.Y);
        Assert.Equal(0, bird.FallSpeed);
    }

    private sealed class Version1Bird(float gravity, float flapPower, float maxFallSpeed)
    {
        public float Velocity { get; private set; }

        public int Y { get; set; }

        public void Flap() => Velocity = -(flapPower * (gravity / (gravity * 1.8f / 2)));

        public void Move()
        {
            if (Velocity < 0)
                Velocity += gravity * 1.8f;
            else
                Velocity += gravity;

            if (Velocity > maxFallSpeed)
                Velocity = maxFallSpeed;

            Y = (int)Math.Round(Math.Max(Y + Velocity, 0));
        }
    }
}
