using System.ComponentModel;

namespace Flappy_Bird_Windows.Configuration;

internal sealed class GameConfig
{
    private const string Controls = "Controls";
    private const string Gameplay = "Gameplay";
    private const string Program = "Program";

    public GameConfig() => Reset();

    public event EventHandler? Changed;

    [Category(Controls), DefaultValue(Keys.Space)]
    [Description("Flap key of player 1 (yellow bird).")]
    public Keys Player1 { get; set; }

    [Category(Controls), DefaultValue(Keys.Up)]
    [Description("Flap key of player 2 (blue bird). Press it during a game to join.")]
    public Keys Player2 { get; set; }

    [Category(Controls), DefaultValue(Keys.NumPad8)]
    [Description("Flap key of player 3 (red bird). Press it during a game to join.")]
    public Keys Player3 { get; set; }

    [Category(Controls), DefaultValue(Keys.Escape)]
    [Description("Ends the current game.")]
    public Keys GameOver { get; set; }

    [Category(Controls), DefaultValue(Keys.P)]
    [Description("Pauses and resumes the current game.")]
    public Keys Pause { get; set; }

    [Category(Controls), DefaultValue(Keys.F3)]
    [Description("Shows or hides the FPS counter.")]
    public Keys DebugOverlay { get; set; }

    [Category(Gameplay), DefaultValue(1f)]
    [Description("Speed of the whole game. At 1 a tick takes 1/64 second, at 2 everything runs twice as fast.")]
    public float GameSpeed { get; set; }

    [Category(Gameplay), DefaultValue(1f)]
    [Description("Fall speed in pixels a bird gains per tick. Negative values pull it upwards.")]
    public float BirdGravity { get; set; }

    [Category(Gameplay), DefaultValue(30f)]
    [Description("Strength of a flap in pixels per tick. Negative values push the bird downwards.")]
    public float BirdFlapPower { get; set; }

    [Category(Gameplay), DefaultValue(30f)]
    [Description("Maximum fall speed of a bird in pixels per tick.")]
    public float BirdMaxFallSpeed { get; set; }

    [Category(Gameplay), DefaultValue(157)]
    [Description("Minimum distance in pixels between a pipe opening and the screen border, which is the minimum pipe length.")]
    public int PipeScreenDistanceMin { get; set; }

    [Category(Gameplay), DefaultValue(450)]
    [Description("Minimum height in pixels of the gap between the two pipes of a pair.")]
    public int PipeGapMin { get; set; }

    [Category(Gameplay), DefaultValue(600)]
    [Description("Maximum height in pixels of the gap between the two pipes of a pair.")]
    public int PipeGapMax { get; set; }

    [Category(Gameplay), DefaultValue(100)]
    [Description("Minimum distance in pixels the gap moves up or down compared to the previous pair.")]
    public int PipeGapShiftMin { get; set; }

    [Category(Gameplay), DefaultValue(300)]
    [Description("Maximum distance in pixels the gap moves up or down compared to the previous pair.")]
    public int PipeGapShiftMax { get; set; }

    [Category(Gameplay), DefaultValue(5f)]
    [Description("Move speed of the pipes in pixels per tick. Negative values move them to the right.")]
    public float PipeMoveSpeed { get; set; }

    [Category(Gameplay), DefaultValue(0)]
    [Description("Horizontal offset in pixels from the right screen border at which pipes appear.")]
    public int PipeSpawnOffset { get; set; }

    [Category(Gameplay), DefaultValue(0)]
    [Description("Distance in pixels pipes keep moving past the screen border before they disappear.")]
    public int PipeDespawnOffset { get; set; }

    [Category(Gameplay), DefaultValue(3000)]
    [Description("Time in milliseconds between two pipe pairs.")]
    public int PipeSpawnDelay { get; set; }

    [Category(Gameplay), DefaultValue(50)]
    [Description("Maximum number of pipe pairs on the screen at the same time.")]
    public int PipePairsMax { get; set; }

    [Category(Gameplay), DefaultValue(1)]
    [Description("Points per passed pipe pair.")]
    public int ScoreMultiplier { get; set; }

    [Category(Gameplay), DefaultValue(false)]
    [Description("Starts the next game immediately after a game over.")]
    public bool InstantRestart { get; set; }

    [Category(Gameplay), DefaultValue(false)]
    [Description("Closes the program after a game over.")]
    public bool CloseOnLoose { get; set; }

    [Category(Gameplay), DefaultValue(true)]
    [Description("Shows the start window and waits for a key before the game begins.")]
    public bool TapToStart { get; set; }

    [Category(Program), DefaultValue(true)]
    [Description("Keeps the game windows on top of all other windows.")]
    public bool AlwaysOnTop { get; set; }

    [Category(Program), DefaultValue(true)]
    [Description("Saves the scores and the best score.")]
    public bool SaveScore { get; set; }

    [Category(Program), DefaultValue(1000)]
    [Description("Maximum number of saved scores before the oldest ones are deleted.")]
    public int SavedScoresMax { get; set; }

    [Category(Program), DefaultValue(0)]
    [Description("Maximum number of window movements per second. 0 uses the refresh rate of the display.")]
    public int MaxFps { get; set; }

    public void Reset()
    {
        foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(this))
            property.ResetValue(this);
    }

    public void CopyFrom(GameConfig source)
    {
        foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(this))
            property.SetValue(this, property.GetValue(source));

        Changed?.Invoke(this, EventArgs.Empty);
    }
}
