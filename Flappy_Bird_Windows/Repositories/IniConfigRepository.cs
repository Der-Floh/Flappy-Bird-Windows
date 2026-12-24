using System.ComponentModel;

using Flappy_Bird_Windows.Configuration;

using SharpConfig;

namespace Flappy_Bird_Windows.Repositories;

internal sealed class IniConfigRepository : IConfigRepository
{
    private const string FileName = "config.ini";

    private readonly GameFolders _folders;
    private readonly string _programPath;
    private readonly string _userDataPath;

    public IniConfigRepository(GameFolders folders)
    {
        SharpConfig.Configuration.PreferredCommentChar = ';';

        _folders = folders;
        _programPath = Path.Combine(folders.Program, FileName);
        _userDataPath = Path.Combine(folders.UserData, FileName);
    }

    public ConfigLoadResult Load()
    {
        var config = new GameConfig();
        try
        {
            var path = FindLatestFile();
            var problems = path is null ? [] : ReadInto(config, SharpConfig.Configuration.LoadFromFile(path));
            return new(config, problems);
        }
        catch (Exception ex)
        {
            return new(config, [ex.Message]);
        }
    }

    public void Save(GameConfig config)
    {
        var ini = CreateIni(config);
        try
        {
            ini.SaveToFile(_programPath);
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            Directory.CreateDirectory(_folders.UserData);
            ini.SaveToFile(_userDataPath);
        }
    }

    private string? FindLatestFile() => new[] { _programPath, _userDataPath }
        .Where(File.Exists)
        .OrderByDescending(File.GetLastWriteTimeUtc)
        .FirstOrDefault();

    private static List<string> ReadInto(GameConfig config, SharpConfig.Configuration ini)
    {
        var problems = new List<string>();
        foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(config))
        {
            if (!ini.Contains(property.Category, property.Name))
                continue;

            var setting = ini[property.Category][property.Name];
            var text = setting.IsArray ? setting.RawValue : setting.StringValue;
            if (property.Converter.IsValid(text))
                property.SetValue(config, property.Converter.ConvertFromInvariantString(text));
            else
                problems.Add($"{property.Name}={text}");
        }
        return problems;
    }

    private static SharpConfig.Configuration CreateIni(GameConfig config)
    {
        var ini = new SharpConfig.Configuration();
        foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(config))
        {
            ini[property.Category].Add(new Setting(property.Name, property.GetValue(config))
            {
                PreComment = property.Description,
            });
        }
        return ini;
    }
}
