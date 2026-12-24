using System.Text;

using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Repositories;

namespace Flappy_Bird_Windows.Tests;

public sealed class IniConfigRepositoryTests : IDisposable
{
    private readonly TemporaryFolders _temporary = new();
    private readonly IniConfigRepository _repository;

    public IniConfigRepositoryTests() => _repository = new IniConfigRepository(_temporary.Folders);

    private string ProgramFile => Path.Combine(_temporary.Folders.Program, "config.ini");

    private string UserFile => Path.Combine(_temporary.Folders.UserData, "config.ini");

    public void Dispose() => _temporary.Dispose();

    [Fact]
    public void UsesDefaultsWithoutFile()
    {
        var (config, problems) = _repository.Load();

        Assert.Empty(problems);
        Assert.Equal(1, config.BirdGravity);
        Assert.Equal(Keys.NumPad8, config.Player3);
        Assert.True(config.TapToStart);
    }

    [Fact]
    public void ReadsFilesOfVersion1()
    {
        const string Version1File =
            "[controls]\r\nPlayer1=W\r\nPlayer2=1\r\nPause=OemMinus\r\n\r\n" +
            "[gameplay]\r\nBirdGravity=-1.5\r\nPipeMoveSpeed=-3\r\nInstantRestart=true\r\n\r\n" +
            "[program]\r\nAlwaysOnTop=false\r\nSavedScoresMax=-1\r\n";
        File.WriteAllText(ProgramFile, Version1File, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

        var (config, problems) = _repository.Load();

        Assert.Empty(problems);
        Assert.Equal((Keys.W, Keys.D1, Keys.OemMinus), (config.Player1, config.Player2, config.Pause));
        Assert.Equal((-1.5f, -3f, true), (config.BirdGravity, config.PipeMoveSpeed, config.InstantRestart));
        Assert.Equal((false, -1), (config.AlwaysOnTop, config.SavedScoresMax));
        Assert.Equal(30, config.BirdFlapPower);
    }

    [Fact]
    public void ReadsCommentsBehindValues()
    {
        File.WriteAllText(ProgramFile, "[controls]\nPlayer1=Up         ; any key\n[gameplay]\nPipeGapMin=-20   ; any number\n");

        var (config, problems) = _repository.Load();

        Assert.Empty(problems);
        Assert.Equal((Keys.Up, -20), (config.Player1, config.PipeGapMin));
    }

    [Fact]
    public void ReportsInvalidValuesAndKeepsTheOthers()
    {
        File.WriteAllText(ProgramFile, "[controls]\nPlayer1=Spcae\n[gameplay]\nBirdGravity=heavy\nPipeGapMin=300\n");

        var (config, problems) = _repository.Load();

        Assert.Equal(["Player1=Spcae", "BirdGravity=heavy"], problems);
        Assert.Equal((Keys.Space, 1f, 300), (config.Player1, config.BirdGravity, config.PipeGapMin));
    }

    [Fact]
    public void ReportsValuesInBracesAsInvalid()
    {
        File.WriteAllText(ProgramFile, "[controls]\nPlayer1={Space}\nPlayer2=W\n");

        var (config, problems) = _repository.Load();

        Assert.Equal(["Player1={Space}"], problems);
        Assert.Equal((Keys.Space, Keys.W), (config.Player1, config.Player2));
    }

    [Theory]
    [InlineData("[gameplay\nBirdGravity=3\n")]
    [InlineData("[]\nBirdGravity=3\n")]
    [InlineData("[gameplay]\nBirdGravity\n")]
    public void ReportsUnreadableFiles(string content)
    {
        File.WriteAllText(ProgramFile, content);

        var (config, problems) = _repository.Load();

        Assert.Single(problems);
        Assert.Equal(1, config.BirdGravity);
    }

    [Fact]
    public void LoadsWhatItSaved()
    {
        var saved = new GameConfig { Player1 = Keys.Delete, Player2 = Keys.D1, BirdGravity = -0.25f, PipeSpawnDelay = 0, TapToStart = false };

        _repository.Save(saved);
        var (loaded, problems) = _repository.Load();

        Assert.Empty(problems);
        Assert.Equivalent(saved, loaded, strict: true);
    }

    [Fact]
    public void SavesToTheUserFolderWhenTheProgramFolderIsNotWritable()
    {
        Directory.CreateDirectory(ProgramFile);

        _repository.Save(new GameConfig { PipeGapMin = 400 });

        Assert.True(File.Exists(UserFile));
        Assert.Equal(400, _repository.Load().Config.PipeGapMin);
    }

    [Fact]
    public void SavesToTheUserFolderWhenTheProgramFileIsLocked()
    {
        using (File.Open(ProgramFile, FileMode.Create, FileAccess.Write, FileShare.None))
            _repository.Save(new GameConfig { PipeGapMin = 400 });

        Assert.True(File.Exists(UserFile));
    }

    [Theory]
    [InlineData(1, 300)]
    [InlineData(-1, 400)]
    public void LoadsTheMostRecentlySavedFile(int programFileAgeDifferenceInDays, int expected)
    {
        Directory.CreateDirectory(_temporary.Folders.UserData);
        File.WriteAllText(ProgramFile, "[gameplay]\nPipeGapMin=300\n");
        File.WriteAllText(UserFile, "[gameplay]\nPipeGapMin=400\n");
        File.SetLastWriteTimeUtc(ProgramFile, File.GetLastWriteTimeUtc(UserFile).AddDays(programFileAgeDifferenceInDays));

        Assert.Equal(expected, _repository.Load().Config.PipeGapMin);
    }
}
