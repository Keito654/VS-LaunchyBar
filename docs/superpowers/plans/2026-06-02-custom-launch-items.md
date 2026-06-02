# Custom Launch Items Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Let users add, remove, reorder, and disable LaunchyBar buttons by editing JSON in Visual Studio Tools > Options.

**Architecture:** Persist `LaunchyBarConfiguration` as formatted JSON through `ConfigurationService`. Register a `DialogPage`-based LaunchyBar options page that edits the same JSON and reloads the shared configuration service after successful saves.

**Tech Stack:** C#, .NET Framework 4.8 VSIX, System.Text.Json, Visual Studio SDK `DialogPage`, NUnit test project.

---

### Task 1: Add Configuration Tests

**Files:**
- Create: `tests/CodingWithCalvin.LaunchyBar.Tests/CodingWithCalvin.LaunchyBar.Tests.csproj`
- Create: `tests/CodingWithCalvin.LaunchyBar.Tests/Services/ConfigurationServiceTests.cs`
- Modify: `src/CodingWithCalvin.LaunchyBar.slnx`

- [ ] **Step 1: Write failing tests**

```csharp
[Test]
public async Task LoadAsync_WhenConfigMissing_CreatesDefaultConfigFile()
{
    using var temp = new TemporaryDirectory();
    var service = new ConfigurationService(temp.Path);

    await service.LoadAsync();

    Assert.That(File.Exists(Path.Combine(temp.Path, "config.json")), Is.True);
    Assert.That(service.Configuration.Items.Any(item => item.Id == "solution-explorer"), Is.True);
}

[Test]
public async Task LoadAsync_WhenConfigExists_LoadsCustomItems()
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
public async Task LoadAsync_WhenConfigInvalid_FallsBackToDefaultsAndBacksUpInvalidFile()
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
public async Task SaveJsonAsync_WhenJsonValid_SavesFormattedConfigurationAndRaisesChanged()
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
```

- [ ] **Step 2: Run tests to verify red**

Run: `dotnet test tests/CodingWithCalvin.LaunchyBar.Tests/CodingWithCalvin.LaunchyBar.Tests.csproj`

Expected: FAIL because the test project and `ConfigurationService(string)` / `SaveJsonAsync` do not exist yet.

### Task 2: Implement JSON Configuration Persistence

**Files:**
- Modify: `src/CodingWithCalvin.LaunchyBar/Services/IConfigurationService.cs`
- Modify: `src/CodingWithCalvin.LaunchyBar/Services/ConfigurationService.cs`
- Modify: `src/CodingWithCalvin.LaunchyBar/Models/LaunchyBarConfiguration.cs`

- [ ] **Step 1: Add service API**

Add `ConfigurationFilePath`, `GetJson()`, and `SaveJsonAsync(string json)` to `IConfigurationService`.

- [ ] **Step 2: Implement persistence**

`ConfigurationService` should accept an optional config directory for tests, default to `%LOCALAPPDATA%\CodingWithCalvin\LaunchyBar`, create missing directories, serialize with camel-case names and string enums, and back up invalid startup JSON.

- [ ] **Step 3: Run tests to verify green**

Run: `dotnet test tests/CodingWithCalvin.LaunchyBar.Tests/CodingWithCalvin.LaunchyBar.Tests.csproj`

Expected: PASS.

### Task 3: Add Tools Options JSON Page

**Files:**
- Create: `src/CodingWithCalvin.LaunchyBar/Options/LaunchyBarOptionsPage.cs`
- Modify: `src/CodingWithCalvin.LaunchyBar/LaunchyBarPackage.cs`
- Modify: `src/CodingWithCalvin.LaunchyBar/Models/LaunchyBarConfiguration.cs`

- [ ] **Step 1: Register options page**

Add `[ProvideOptionPage(typeof(LaunchyBarOptionsPage), "LaunchyBar", "Configuration", 0, 0, true)]` to `LaunchyBarPackage`.

- [ ] **Step 2: Implement options page**

Derive from `DialogPage`, expose a multi-line `ConfigurationJson` property, load from `LaunchyBarPackage.Instance.ConfigurationService`, and override `OnApply` to call `SaveJsonAsync`.

- [ ] **Step 3: Add default examples**

Add disabled sample entries or documentation text for `View.TeamExplorer` and user-provided command IDs without forcing TFS-specific buttons into every user's default bar.

### Task 4: Build Verification

**Files:**
- Modify as needed from previous tasks.

- [ ] **Step 1: Run focused tests**

Run: `dotnet test tests/CodingWithCalvin.LaunchyBar.Tests/CodingWithCalvin.LaunchyBar.Tests.csproj`

Expected: PASS.

- [ ] **Step 2: Run VSIX build**

Run: `dotnet build src/CodingWithCalvin.LaunchyBar.slnx`

Expected: exit code 0.
