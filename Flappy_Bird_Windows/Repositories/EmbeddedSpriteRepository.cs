using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace Flappy_Bird_Windows.Repositories;

internal sealed class EmbeddedSpriteRepository : ISpriteRepository, IDisposable
{
    private readonly Dictionary<string, Bitmap> _sprites = [];
    private readonly Dictionary<string, Icon> _icons = [];
    private readonly PrivateFontCollection _fonts = new();
    private readonly GCHandle _fontData;

    public EmbeddedSpriteRepository()
    {
        var font = ReadFont();
        _fontData = GCHandle.Alloc(font, GCHandleType.Pinned);
        _fonts.AddMemoryFont(_fontData.AddrOfPinnedObject(), font.Length);
    }

    public FontFamily Font => _fonts.Families[0];

    public Bitmap GetSprite(string name)
    {
        if (!_sprites.TryGetValue(name, out var sprite))
            _sprites[name] = sprite = LoadSprite(name);

        return sprite;
    }

    public Icon GetIcon(string name)
    {
        if (!_icons.TryGetValue(name, out var icon))
            _icons[name] = icon = LoadIcon(name);

        return icon;
    }

    public void Dispose()
    {
        foreach (var sprite in _sprites.Values)
            sprite.Dispose();
        foreach (var icon in _icons.Values)
            icon.Dispose();

        _fonts.Dispose();
        _fontData.Free();
    }

    private static Bitmap LoadSprite(string name)
    {
        using var stream = Open($"{name}.png");
        using var image = Image.FromStream(stream);
        var sprite = new Bitmap(image.Width, image.Height, PixelFormat.Format32bppPArgb);
        using var graphics = Graphics.FromImage(sprite);
        graphics.DrawImage(image, 0, 0, image.Width, image.Height);
        return sprite;
    }

    private static Icon LoadIcon(string name)
    {
        using var stream = Open($"{name}.ico");
        return new Icon(stream);
    }

    private static byte[] ReadFont()
    {
        using var stream = Open("font.ttf");
        using var reader = new BinaryReader(stream);
        return reader.ReadBytes((int)stream.Length);
    }

    private static Stream Open(string fileName)
        => typeof(EmbeddedSpriteRepository).Assembly.GetManifestResourceStream(fileName)
            ?? throw new FileNotFoundException("Embedded resource is missing.", fileName);
}
