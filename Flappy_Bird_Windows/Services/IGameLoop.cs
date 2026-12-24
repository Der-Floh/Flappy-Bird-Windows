namespace Flappy_Bird_Windows.Services;

internal interface IGameLoop
{
    event EventHandler<TimeSpan>? Frame;

    void Start();

    void Stop();
}
