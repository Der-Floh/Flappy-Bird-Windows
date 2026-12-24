using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Forms;
using Flappy_Bird_Windows.Repositories;
using Flappy_Bird_Windows.Services;

using Microsoft.Extensions.DependencyInjection;

namespace Flappy_Bird_Windows;

internal static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddRepositories() => services
            .AddSingleton(GameFolders.Default)
            .AddSingleton<IConfigRepository, IniConfigRepository>()
            .AddSingleton<IScoreRepository, CsvScoreRepository>()
            .AddSingleton<ISpriteRepository, EmbeddedSpriteRepository>()
            .AddSingleton(provider => LoadConfig(provider.GetRequiredService<IConfigRepository>()));

        public IServiceCollection AddGameServices() => services
            .AddSingleton<Random>()
            .AddSingleton<IBirdService, BirdService>()
            .AddSingleton<IPipeHeightService, PipeHeightService>()
            .AddSingleton<IPipeService, PipeService>()
            .AddSingleton<ICollisionService, CollisionService>()
            .AddSingleton<IScoreService, ScoreService>()
            .AddSingleton<IPerformanceService, PerformanceService>()
            .AddSingleton<IInputService, KeyboardInputService>()
            .AddSingleton<IGameLoop, GameLoop>()
            .AddSingleton<IGameService, GameService>();

        public IServiceCollection AddWindows() => services
            .AddSingleton<IPlayfield, DesktopPlayfield>()
            .AddSingleton<IWindowService, WindowService>()
            .AddSingleton<IScreenService, ScreenService>()
            .AddSingleton<ScoreForm>()
            .AddSingleton<TapToStartForm>()
            .AddSingleton<GameOverForm>()
            .AddSingleton<ScoreBoardForm>()
            .AddSingleton<RestartButtonForm>()
            .AddSingleton<CloseButtonForm>()
            .AddSingleton<ConfigForm>()
            .AddSingleton<Func<ConfigForm>>(provider => provider.GetRequiredService<ConfigForm>)
            .AddSingleton<DebugOverlayForm>()
            .AddSingleton<GameApplicationContext>();
    }

    private static GameConfig LoadConfig(IConfigRepository repository)
    {
        var (config, problems) = repository.Load();
        if (problems.Count > 0)
        {
            MessageBox.Show(
                $"These settings in config.ini are invalid. Their default values are used instead.\n\n{string.Join("\n", problems)}",
                "Config Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        return config;
    }
}
