using Flappy_Bird_Windows.Models;

namespace Flappy_Bird_Windows.Services;

internal interface IBirdService
{
    event EventHandler<Bird>? Spawned;

    event EventHandler<Bird>? Died;

    IReadOnlyList<Bird> Birds { get; }

    void SpawnHovering(BirdColor color);

    void Spawn(BirdColor color);

    void Flap(BirdColor color);

    void Hover();

    void Fall();

    void Kill(Bird bird);

    void KillAll();
}
