namespace Flappy_Bird_Windows.Repositories;

internal interface ISpriteRepository
{
    FontFamily Font { get; }

    Bitmap GetSprite(string name);

    Icon GetIcon(string name);
}
