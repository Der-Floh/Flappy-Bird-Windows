using System.Diagnostics;

using Microsoft.Extensions.DependencyInjection;

namespace Flappy_Bird_Windows;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.High;

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        using var services = new ServiceCollection()
            .AddRepositories()
            .AddGameServices()
            .AddWindows()
            .BuildServiceProvider();

        Application.Run(services.GetRequiredService<GameApplicationContext>());
    }
}
