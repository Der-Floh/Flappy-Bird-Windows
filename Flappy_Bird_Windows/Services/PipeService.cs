using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;

namespace Flappy_Bird_Windows.Services;

internal sealed class PipeService(GameConfig config, IPlayfield playfield, IPipeHeightService heights) : IPipeService
{
    private readonly List<PipePair> _pairs = [];
    private float _ticksUntilSpawn;

    public event EventHandler<PipePair>? Spawned;

    public event EventHandler<Pipe>? Removed;

    public IReadOnlyList<PipePair> Pairs => _pairs;

    public void Advance()
    {
        for (var i = _pairs.Count - 1; i >= 0; i--)
            Move(_pairs[i]);

        _ticksUntilSpawn = Math.Max(_ticksUntilSpawn - 1, -1);
        if (_ticksUntilSpawn < 0 && _pairs.Count < config.PipePairsMax)
            Spawn();
    }

    public void Remove(Pipe pipe)
    {
        var pair = _pairs.Find(candidate => candidate.Remove(pipe));
        if (pair is null)
            return;

        if (pair.Pipes.Count == 0)
            _pairs.Remove(pair);

        Removed?.Invoke(this, pipe);
    }

    public void Clear()
    {
        while (_pairs.Count > 0)
            Remove(_pairs[0].Pipes[0]);

        _ticksUntilSpawn = 0;
    }

    private void Move(PipePair pair)
    {
        for (var i = pair.Pipes.Count - 1; i >= 0; i--)
            Move(pair.Pipes[i]);
    }

    private void Move(Pipe pipe)
    {
        if (pipe.IsHeldByUser)
            return;

        pipe.MoveTo(pipe.Bounds.X - config.PipeMoveSpeed, pipe.Bounds.Y);
        if (HasLeftScreen(pipe))
            Remove(pipe);
    }

    private bool HasLeftScreen(Pipe pipe) => config.PipeMoveSpeed < 0
        ? pipe.Bounds.X - config.PipeDespawnOffset > playfield.Size.Width
        : pipe.Bounds.X + config.PipeDespawnOffset < 0;

    private void Spawn()
    {
        _ticksUntilSpawn += config.PipeSpawnDelay / 1000f * FixedTimestep.TicksPerSecond;

        var (topHeight, bottomHeight) = heights.Next();
        var x = playfield.Size.Width - playfield.PipeWidth + config.PipeSpawnOffset;
        var pair = new PipePair();
        pair.Pipes[0].PlaceAt(new RectangleF(x, 0, playfield.PipeWidth, topHeight));
        pair.Pipes[1].PlaceAt(new RectangleF(x, playfield.Size.Height - bottomHeight, playfield.PipeWidth, bottomHeight));
        _pairs.Add(pair);
        Spawned?.Invoke(this, pair);
    }
}
