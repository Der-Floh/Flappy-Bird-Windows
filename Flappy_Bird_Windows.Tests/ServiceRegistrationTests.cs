using Flappy_Bird_Windows.Repositories;

using Microsoft.Extensions.DependencyInjection;

namespace Flappy_Bird_Windows.Tests;

public sealed class ServiceRegistrationTests
{
    [Fact]
    public void RegistersEverythingTheGameNeeds()
    {
        var services = new ServiceCollection().AddRepositories().AddGameServices().AddWindows();

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });

        Assert.NotNull(provider.GetRequiredService<ISpriteRepository>().GetSprite("yellowbird_upflap"));
    }
}
