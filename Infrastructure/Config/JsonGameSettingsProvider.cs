using System.Text.Json;
using OtusSolid.Domain;
using OtusSolid.Domain.Contracts;

namespace OtusSolid.Infrastructure.Config;

public sealed class JsonGameSettingsProvider : IGameSettingsProvider
{
    private readonly string _settingsFilePath;

    public JsonGameSettingsProvider(string settingsFilePath)
    {
        _settingsFilePath = settingsFilePath;
    }

    public GameSettings Load()
    {
        if (!File.Exists(_settingsFilePath))
        {
            throw new FileNotFoundException($"Файл настроек не найден: {_settingsFilePath}");
        }

        var json = File.ReadAllText(_settingsFilePath);
        var settings = JsonSerializer.Deserialize<GameSettings>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (settings is null)
        {
            throw new InvalidOperationException("Не удалось десериализовать настройки игры.");
        }

        return settings;
    }
}
