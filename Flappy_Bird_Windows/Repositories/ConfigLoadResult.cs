using Flappy_Bird_Windows.Configuration;

namespace Flappy_Bird_Windows.Repositories;

internal sealed record ConfigLoadResult(GameConfig Config, IReadOnlyList<string> Problems);
