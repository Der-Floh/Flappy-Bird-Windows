using System.ComponentModel;

using Flappy_Bird_Windows.Configuration;

using SharpConfig;

namespace Flappy_Bird_Windows.Repositories;

internal sealed class IniConfigRepository(GameFolders folders) : IConfigRepository
{
    private const string FileName = "config.ini";

    private readonly string _path = Path.Combine(folders.UserData, FileName);
    private readonly string _version1Path = Path.Combine(folders.Program, FileName);

    static IniConfigRepository() => SharpConfig.Configuration.PreferredCommentChar = ';';

    public ConfigLoadResult Load()
    {
        var config = new GameConfig();
        try
        {
            var path = new[] { _path, _version1Path }.FirstOrDefault(File.Exists);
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
        Directory.CreateDirectory(folders.UserData);
        CreateIni(config).SaveToFile(_path);
    }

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
