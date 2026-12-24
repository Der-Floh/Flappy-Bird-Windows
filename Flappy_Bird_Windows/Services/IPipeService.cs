using Flappy_Bird_Windows.Models;

namespace Flappy_Bird_Windows.Services;

internal interface IPipeService
{
    event EventHandler<PipePair>? Spawned;

    event EventHandler<Pipe>? Removed;

    IReadOnlyList<PipePair> Pairs { get; }

    void Advance();

    void Remove(Pipe pipe);

    void Clear();
}
