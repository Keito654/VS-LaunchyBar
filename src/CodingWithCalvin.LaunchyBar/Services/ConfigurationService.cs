using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using CodingWithCalvin.LaunchyBar.Models;

namespace CodingWithCalvin.LaunchyBar.Services;

/// <summary>
/// Service for managing LaunchyBar configuration.
/// </summary>
public sealed class ConfigurationService : IConfigurationService
{
    private const string ConfigFileName = "config.json";
    private readonly string _configurationDirectory;
    private LaunchyBarConfiguration _configuration = LaunchyBarConfiguration.CreateDefault();

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        Converters =
        {
            new JsonStringEnumConverter()
        }
    };

    /// <summary>
    /// Creates a new configuration service.
    /// </summary>
    public ConfigurationService()
        : this(GetDefaultConfigurationDirectory())
    {
    }

    /// <summary>
    /// Creates a new configuration service using the specified directory.
    /// </summary>
    public ConfigurationService(string configurationDirectory)
    {
        _configurationDirectory = configurationDirectory ?? throw new ArgumentNullException(nameof(configurationDirectory));
    }

    /// <inheritdoc/>
    public LaunchyBarConfiguration Configuration => _configuration;

    /// <inheritdoc/>
    public string ConfigurationFilePath => Path.Combine(_configurationDirectory, ConfigFileName);

    /// <inheritdoc/>
    public event EventHandler? ConfigurationChanged;

    /// <inheritdoc/>
    public async Task LoadAsync()
    {
        Directory.CreateDirectory(_configurationDirectory);

        if (!File.Exists(ConfigurationFilePath))
        {
            _configuration = LaunchyBarConfiguration.CreateDefault();
            await WriteConfigurationAsync(_configuration);
            ConfigurationChanged?.Invoke(this, EventArgs.Empty);
            return;
        }

        try
        {
            var json = await ReadAllTextAsync(ConfigurationFilePath);
            _configuration = DeserializeConfiguration(json);
        }
        catch (Exception ex) when (ex is JsonException || ex is InvalidOperationException || ex is IOException)
        {
            BackupInvalidConfiguration();
            _configuration = LaunchyBarConfiguration.CreateDefault();
            await WriteConfigurationAsync(_configuration);
        }

        ConfigurationChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc/>
    public async Task SaveAsync()
    {
        await WriteConfigurationAsync(_configuration);
        ConfigurationChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc/>
    public string GetJson()
    {
        return SerializeConfiguration(_configuration);
    }

    /// <inheritdoc/>
    public async Task SaveJsonAsync(string json)
    {
        var configuration = DeserializeConfiguration(json);
        await WriteConfigurationAsync(configuration);
        _configuration = configuration;
        ConfigurationChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc/>
    public async Task ResetToDefaultsAsync()
    {
        _configuration = LaunchyBarConfiguration.CreateDefault();
        await WriteConfigurationAsync(_configuration);
        ConfigurationChanged?.Invoke(this, EventArgs.Empty);
    }

    private static string GetDefaultConfigurationDirectory()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(localAppData, "CodingWithCalvin", "LaunchyBar");
    }

    private static LaunchyBarConfiguration DeserializeConfiguration(string json)
    {
        var configuration = JsonSerializer.Deserialize<LaunchyBarConfiguration>(json, JsonOptions);
        if (configuration == null)
        {
            throw new InvalidOperationException("Configuration JSON did not contain an object.");
        }

        configuration.Items ??= new();
        ValidateConfiguration(configuration);
        return configuration;
    }

    private static void ValidateConfiguration(LaunchyBarConfiguration configuration)
    {
        for (var index = 0; index < configuration.Items.Count; index++)
        {
            var item = configuration.Items[index];
            if (item == null)
            {
                throw new InvalidOperationException($"Configuration item 'items[{index}]' must contain an object.");
            }

            ValidateRequiredString(item.Id, $"items[{index}].id");
            ValidateRequiredString(item.Name, $"items[{index}].name");
            ValidateRequiredString(item.IconPath, $"items[{index}].iconPath");
            ValidateRequiredString(item.Target, $"items[{index}].target");
        }
    }

    private static void ValidateRequiredString(string? value, string propertyPath)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"Configuration item property '{propertyPath}' is required.");
        }
    }

    private static string SerializeConfiguration(LaunchyBarConfiguration configuration)
    {
        return JsonSerializer.Serialize(configuration, JsonOptions);
    }

    private async Task WriteConfigurationAsync(LaunchyBarConfiguration configuration)
    {
        Directory.CreateDirectory(_configurationDirectory);
        await WriteAllTextAsync(ConfigurationFilePath, SerializeConfiguration(configuration));
    }

    private void BackupInvalidConfiguration()
    {
        if (!File.Exists(ConfigurationFilePath))
        {
            return;
        }

        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
        var backupPath = Path.Combine(_configurationDirectory, $"config.invalid-{timestamp}.json");
        File.Copy(ConfigurationFilePath, backupPath, overwrite: true);
    }

    private static Task<string> ReadAllTextAsync(string path)
    {
        return Task.Run(() => File.ReadAllText(path));
    }

    private static Task WriteAllTextAsync(string path, string contents)
    {
        return Task.Run(() => File.WriteAllText(path, contents));
    }
}
