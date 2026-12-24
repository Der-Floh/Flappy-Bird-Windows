namespace Flappy_Bird_Windows.Models;

internal sealed class Pipe(PipeEnd end) : GameObject
{
    public PipeEnd End { get; } = end;
}
