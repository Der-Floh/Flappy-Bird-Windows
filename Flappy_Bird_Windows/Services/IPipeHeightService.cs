namespace Flappy_Bird_Windows.Services;

internal interface IPipeHeightService
{
    (int Top, int Bottom) Next();
}
