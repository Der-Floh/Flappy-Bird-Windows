using Flappy_Bird_Windows.Configuration;

namespace Flappy_Bird_Windows.Repositories;

internal interface IConfigRepository
{
    ConfigLoadResult Load();

    void Save(GameConfig config);
}
