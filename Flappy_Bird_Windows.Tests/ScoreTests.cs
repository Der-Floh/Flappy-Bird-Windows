using Flappy_Bird_Windows.Configuration;
using Flappy_Bird_Windows.Models;
using Flappy_Bird_Windows.Repositories;
using Flappy_Bird_Windows.Services;

namespace Flappy_Bird_Windows.Tests;

public sealed class ScoreTests : IDisposable
{
    private const string Version1File =
        "Username,ScoreValue,Time\r\n\"Flo, der Vogel\",12,05/01/2026 18:22:59\r\nflo,7,04/30/2026 08:00:00\r\n";

    private readonly TemporaryFolders _temporary = new();
    private readonly CsvScoreRepository _repository;

    public ScoreTests()
    {
        Directory.CreateDirectory(_temporary.Folders.UserData);
        _repository = new CsvScoreRepository(_temporary.Folders);
    }

    public void Dispose() => _temporary.Dispose();

    [Fact]
    public void ReadsTheBestScoreOfVersion1()
    {
        File.WriteAllText(GetPath("bestscores.csv"), Version1File);

        Assert.Equal(12, _repository.GetBestValue());
    }

    [Fact]
    public void HasNoBestScoreWithoutFile() => Assert.Equal(0, _repository.GetBestValue());

    [Fact]
    public void AddsNewScoresOnTopAndKeepsTheFormatOfVersion1()
    {
        File.WriteAllText(GetPath("scores.csv"), Version1File);

        _repository.Save(new Score("new", 3, new DateTime(2026, 12, 24, 13, 5, 6)), maxEntries: 2);

        Assert.Equal(
            ["Username,ScoreValue,Time", "new,3,12/24/2026 13:05:06", "\"Flo, der Vogel\",12,05/01/2026 18:22:59"],
            File.ReadAllLines(GetPath("scores.csv")));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void KeepsNoScoresWhenTheMaximumIsNotPositive(int maxEntries)
    {
        _repository.Save(new Score("new", 3, DateTime.Now), maxEntries);

        Assert.Single(File.ReadAllLines(GetPath("scores.csv")));
    }

    [Fact]
    public void ReportsANewBestOnlyWhenTheScoreIsHigher()
    {
        var repository = new FakeScoreRepository();
        repository.BestScores.Add(new Score("flo", 5, DateTime.Now));
        var scores = new ScoreService(new GameConfig(), repository);

        Assert.Equal(new RoundResult(5, 5, false), Play(scores, 5));
        Assert.Equal(new RoundResult(6, 6, true), Play(scores, 6));
        Assert.Equal(new RoundResult(2, 6, false), Play(scores, 2));
        Assert.Equal(new RoundResult(0, 6, false), Play(scores, 0));

        Assert.Equal([5, 6, 2], repository.Scores.Select(score => score.Value));
        Assert.Equal([5, 6], repository.BestScores.Select(score => score.Value));
    }

    [Fact]
    public void SavesNothingWhenDisabled()
    {
        var repository = new FakeScoreRepository();
        var scores = new ScoreService(new GameConfig { SaveScore = false }, repository);

        Assert.Equal(new RoundResult(9, 9, true), Play(scores, 9));

        Assert.Empty(repository.Scores);
        Assert.Empty(repository.BestScores);
    }

    private static RoundResult Play(ScoreService scores, int points)
    {
        scores.Reset();
        scores.Add(points);
        return scores.FinishRound();
    }

    private string GetPath(string fileName) => Path.Combine(_temporary.Folders.UserData, fileName);
}
