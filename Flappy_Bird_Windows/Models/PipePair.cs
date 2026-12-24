namespace Flappy_Bird_Windows.Models;

internal sealed class PipePair
{
    private readonly List<Pipe> _pipes = [new(PipeEnd.Top), new(PipeEnd.Bottom)];

    public IReadOnlyList<Pipe> Pipes => _pipes;

    public bool IsScored { get; set; }

    public float ScoreLineX => _pipes[0].Bounds.X + (_pipes[0].Bounds.Width / 2);

    public bool Remove(Pipe pipe) => _pipes.Remove(pipe);
}
