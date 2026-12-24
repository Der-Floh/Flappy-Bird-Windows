using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;

namespace Flappy_Bird_Windows.Services;

internal sealed class CollisionService(GameConfig config, IBirdService birds, IPipeService pipes, IScoreService scores) : ICollisionService
{
    public void Resolve()
    {
        for (var i = birds.Birds.Count - 1; i >= 0; i--)
            Resolve(birds.Birds[i]);
    }

    private void Resolve(Bird bird)
    {
        var hasCrashed = false;
        for (var i = 0; i < pipes.Pairs.Count; i++)
        {
            var pair = pipes.Pairs[i];
            hasCrashed |= IsTouching(bird, pair);
            ScorePassedPair(bird, pair);
        }

        if (hasCrashed)
            birds.Kill(bird);
    }

    private void ScorePassedPair(Bird bird, PipePair pair)
    {
        if (pair.IsScored || pair.ScoreLineX < bird.Bounds.Left || pair.ScoreLineX >= bird.Bounds.Right)
            return;

        pair.IsScored = true;
        scores.Add(config.ScoreMultiplier);
    }

    private static bool IsTouching(Bird bird, PipePair pair)
    {
        for (var i = 0; i < pair.Pipes.Count; i++)
        {
            if (bird.Bounds.IntersectsWith(pair.Pipes[i].Bounds))
                return true;
        }
        return false;
    }
}
