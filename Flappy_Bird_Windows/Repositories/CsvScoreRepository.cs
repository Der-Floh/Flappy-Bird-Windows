using System.Diagnostics;
using System.Globalization;

using Csv;

using Flappy_Bird_Windows.Models;

namespace Flappy_Bird_Windows.Repositories;

internal sealed class CsvScoreRepository(GameFolders folders) : IScoreRepository
{
    private const string ScoresFile = "scores.csv";
    private const string BestScoresFile = "bestscores.csv";
    private const int ValueColumn = 1;

    private static readonly string[] Columns = ["Username", "ScoreValue", "Time"];

    public int GetBestValue() => ReadRows(BestScoresFile)
        .Select(row => int.TryParse(row.ElementAtOrDefault(ValueColumn), out var value) ? value : 0)
        .DefaultIfEmpty()
        .Max();

    public void Save(Score score, int maxEntries) => Prepend(ScoresFile, score, maxEntries);

    public void SaveBest(Score score, int maxEntries) => Prepend(BestScoresFile, score, maxEntries);

    private void Prepend(string fileName, Score score, int maxEntries)
    {
        string[] newRow =
        [
            score.Username,
            score.Value.ToString(CultureInfo.InvariantCulture),
            score.Time.ToString(CultureInfo.InvariantCulture),
        ];
        var rows = ReadRows(fileName).Prepend(newRow).Take(maxEntries);

        try
        {
            Directory.CreateDirectory(folders.UserData);
            File.WriteAllText(Path.Combine(folders.UserData, fileName), CsvWriter.WriteToText(Columns, rows, ','));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Trace.TraceError($"Could not save {fileName}: {ex}");
        }
    }

    private List<string[]> ReadRows(string fileName)
    {
        try
        {
            var path = Path.Combine(folders.UserData, fileName);
            return File.Exists(path)
                ? [.. CsvReader.ReadFromText(File.ReadAllText(path)).Select(line => line.Values)]
                : [];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            Trace.TraceError($"Could not read {fileName}: {ex}");
            return [];
        }
    }
}
