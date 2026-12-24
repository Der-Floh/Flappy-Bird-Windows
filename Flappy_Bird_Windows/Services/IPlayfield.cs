namespace Flappy_Bird_Windows.Services;

internal interface IPlayfield
{
    SizeF Size { get; }

    SizeF BirdSize { get; }

    float PipeWidth { get; }
}
