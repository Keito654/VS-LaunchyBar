using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CodingWithCalvin.LaunchyBar.Services;
using NUnit.Framework;

namespace CodingWithCalvin.LaunchyBar.Tests.Services;

[TestFixture]
public sealed class ConfigurationServiceTests
{
    [Test]
    public async Task LoadAsync_WhenConfigMissing_CreatesDefaultConfigFileAsync()
    {
        using var temp = new TemporaryDirectory();
        var service = new ConfigurationService(temp.Path);

        await service.LoadAsync();

        Assert.That(File.Exists(Path.Combine(temp.Path, "config.json")), Is.True);
        Assert.That(service.Configuration.Items.Any(item => item.Id == "solution-explorer"), Is.True);
    }

    [Test]
    public async Task LoadAsync_WhenConfigExists_LoadsCustomItemsAsync()
    {
        using var temp = new TemporaryDirectory();
        var json = """
        {
          "version": 1,
          "barWidth": 52,
          "items": [
            {
              "id": "team-explorer",
              "name": "Team Explorer",
              "iconPath": "KnownMonikers.TeamProject",
              "type": "VsCommand",
              "target": "View.TeamExplorer",
              "position": "Top",
              "order": 10,
              "isEnabled": true
            }
          ]
        }
        """;
        Directory.CreateDirectory(temp.Path);
        File.WriteAllText(Path.Combine(temp.Path, "config.json"), json);
        var service = new ConfigurationService(temp.Path);

        await service.LoadAsync();

        Assert.That(service.Configuration.BarWidth, Is.EqualTo(52));
        Assert.That(service.Configuration.Items, Has.Count.EqualTo(1));
        Assert.That(service.Configuration.Items[0].Id, Is.EqualTo("team-explorer"));
    }

    [Test]
    public async Task LoadAsync_WhenConfigInvalid_FallsBackToDefaultsAndBacksUpInvalidFileAsync()
    {
        using var temp = new TemporaryDirectory();
        Directory.CreateDirectory(temp.Path);
        File.WriteAllText(Path.Combine(temp.Path, "config.json"), "{ nope");
        var service = new ConfigurationService(temp.Path);

        await service.LoadAsync();

        Assert.That(service.Configuration.Items.Any(item => item.Id == "solution-explorer"), Is.True);
        Assert.That(Directory.EnumerateFiles(temp.Path, "config.invalid-*.json").Any(), Is.True);
    }

    [Test]
    public async Task SaveJsonAsync_WhenJsonValid_SavesFormattedConfigurationAndRaisesChangedAsync()
    {
        using var temp = new TemporaryDirectory();
        var service = new ConfigurationService(temp.Path);
        var changedCount = 0;
        service.ConfigurationChanged += (_, _) => changedCount++;

        await service.SaveJsonAsync("""{"version":1,"items":[{"id":"custom","name":"Custom","iconPath":"KnownMonikers.Star","type":"VsCommand","target":"View.TeamExplorer","position":"Bottom","order":3,"isEnabled":true}],"barWidth":48}""");

        var saved = File.ReadAllText(Path.Combine(temp.Path, "config.json"));
        Assert.That(saved, Does.Contain("\"type\": \"VsCommand\""));
        Assert.That(service.Configuration.Items[0].Id, Is.EqualTo("custom"));
        Assert.That(changedCount, Is.EqualTo(1));
    }

    [Test]
    public void SaveJsonAsync_WhenWriteFails_DoesNotPublishInMemoryConfiguration()
    {
        using var temp = new TemporaryDirectory();
        Directory.CreateDirectory(temp.Path);
        var blockedDirectory = Path.Combine(temp.Path, "blocked");
        File.WriteAllText(blockedDirectory, "This file intentionally blocks directory creation.");
        var service = new ConfigurationService(blockedDirectory);
        var originalFirstItemId = service.Configuration.Items[0].Id;

        Assert.ThrowsAsync<IOException>(async () => await service.SaveJsonAsync(CreateConfigurationJson(id: "after-failure")));

        Assert.That(service.Configuration.Items[0].Id, Is.EqualTo(originalFirstItemId));
        Assert.That(service.Configuration.Items.Any(item => item.Id == "after-failure"), Is.False);
    }

    [TestCase("id", "null")]
    [TestCase("name", "\"\"")]
    [TestCase("iconPath", "\"   \"")]
    [TestCase("target", "null")]
    public void SaveJsonAsync_WhenRequiredItemStringInvalid_RejectsConfiguration(string propertyName, string valueLiteral)
    {
        using var temp = new TemporaryDirectory();
        var service = new ConfigurationService(temp.Path);
        var changedCount = 0;
        service.ConfigurationChanged += (_, _) => changedCount++;

        var ex = Assert.ThrowsAsync<InvalidOperationException>(
            async () => await service.SaveJsonAsync(CreateConfigurationJson(propertyName, valueLiteral)));

        Assert.That(ex!.Message, Does.Contain(propertyName));
        Assert.That(changedCount, Is.Zero);
        Assert.That(File.Exists(Path.Combine(temp.Path, "config.json")), Is.False);
    }

    private static string CreateConfigurationJson(string id)
    {
        return CreateConfigurationJson("id", $"\"{id}\"");
    }

    private static string CreateConfigurationJson(string propertyName, string valueLiteral)
    {
        var properties = new Dictionary<string, string>
        {
            ["id"] = "\"custom\"",
            ["name"] = "\"Custom\"",
            ["iconPath"] = "\"KnownMonikers.Star\"",
            ["target"] = "\"View.TeamExplorer\"",
        };
        properties[propertyName] = valueLiteral;

        return $$"""
        {
          "version": 1,
          "items": [
            {
              "id": {{properties["id"]}},
              "name": {{properties["name"]}},
              "iconPath": {{properties["iconPath"]}},
              "type": "VsCommand",
              "target": {{properties["target"]}},
              "position": "Bottom",
              "order": 3,
              "isEnabled": true
            }
          ],
          "barWidth": 48
        }
        """;
    }
}

internal sealed class TemporaryDirectory : IDisposable
{
    public TemporaryDirectory()
    {
        Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "LaunchyBarTests", Guid.NewGuid().ToString("N"));
    }

    public string Path { get; }

    public void Dispose()
    {
        if (Directory.Exists(Path))
        {
            Directory.Delete(Path, recursive: true);
        }
    }
}
