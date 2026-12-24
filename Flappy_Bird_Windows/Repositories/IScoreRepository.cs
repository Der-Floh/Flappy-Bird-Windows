using Flappy_Bird_Windows.Models;

namespace Flappy_Bird_Windows.Repositories;

internal interface IScoreRepository
{
    int GetBestValue();

    void Save(Score score, int maxEntries);

    void SaveBest(Score score, int maxEntries);
}
