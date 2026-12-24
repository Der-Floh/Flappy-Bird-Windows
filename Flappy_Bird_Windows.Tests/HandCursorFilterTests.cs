using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Forms;
using Flappy_Bird_Windows.Repositories;

using Windows.Win32;

namespace Flappy_Bird_Windows.Tests;

public sealed class HandCursorFilterTests : IDisposable
{
    private readonly TemporaryFolders _temporary = new();
    private readonly EmbeddedSpriteRepository _sprites = new();
    private readonly ConfigForm _options;

    public HandCursorFilterTests()
    {
        _options = new ConfigForm(new GameConfig(), new IniConfigRepository(_temporary.Folders), _sprites) { Opacity = 0 };
        _options.Show();
    }

    public void Dispose()
    {
        _options.Dispose();
        _sprites.Dispose();
        _temporary.Dispose();
    }

    [Fact]
    public void ShowsTheHandOnEveryButtonOfTheOptions()
    {
        var buttons = GetDescendants(_options).OfType<ButtonBase>().Where(button => button.Visible).ToList();

        buttons.ForEach(MoveMouseOver);

        Assert.Equal(["", "Cancel", "Reset", "Save"], buttons.Select(button => button.Text).OrderBy(text => text));
        Assert.All(buttons, button => Assert.Equal<IntPtr>(PInvoke.LoadCursor(default, PInvoke.IDC_HAND), button.Cursor.Handle));
    }

    [Fact]
    public void KeepsTheCursorOfTextFields()
    {
        var textField = GetDescendants(_options).OfType<TextBox>().First();

        MoveMouseOver(textField);

        Assert.Equal(Cursors.IBeam, textField.Cursor);
    }

    private static IEnumerable<Control> GetDescendants(Control control)
        => control.Controls.Cast<Control>().SelectMany(child => GetDescendants(child).Prepend(child));

    private static void MoveMouseOver(Control control)
    {
        var message = Message.Create(control.Handle, (int)PInvoke.WM_MOUSEMOVE, default, default);
        new HandCursorFilter().PreFilterMessage(ref message);
    }
}
