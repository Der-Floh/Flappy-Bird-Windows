namespace Flappy_Bird_Windows.Models;

internal sealed class Bird(BirdColor color) : GameObject
{
    private const int TicksPerWingPosition = 6;

    private static readonly WingPosition[] WingBeat =
    [
        WingPosition.Up, WingPosition.Middle, WingPosition.Down,
        WingPosition.Down, WingPosition.Middle, WingPosition.Up,
    ];

    private int _ticksAlive;

    public BirdColor Color { get; } = color;

    public float FallSpeed { get; set; }

    public WingPosition Wings => WingBeat[_ticksAlive / TicksPerWingPosition % WingBeat.Length];

    public void AdvanceWings() => _ticksAlive++;
}
