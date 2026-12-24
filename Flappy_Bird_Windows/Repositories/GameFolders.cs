namespace Flappy_Bird_Windows.Repositories;

internal sealed record GameFolders(string Program, string UserData)
{
    public static GameFolders Default { get; } = new(
        AppDomain.CurrentDomain.BaseDirectory,
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Flappy Bird Windows"));
}
