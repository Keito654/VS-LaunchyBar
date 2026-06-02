# Custom Launch Items Design

## Goal

Allow LaunchyBar users to add, remove, reorder, and disable launcher buttons by editing a JSON configuration from Visual Studio's Tools > Options UI.

## Current State

LaunchyBar already renders buttons from `LaunchyBarConfiguration.Items`. The current `ConfigurationService` always returns the built-in default configuration and does not persist changes, even though the project documentation describes JSON configuration.

## Selected Approach

Add a minimal JSON editor under Tools > Options > LaunchyBar. The options page exposes the full configuration JSON as editable text. When the user applies changes, LaunchyBar validates and saves the JSON to `%LOCALAPPDATA%\CodingWithCalvin\LaunchyBar\config.json`, then raises `ConfigurationChanged` so the existing ViewModel refreshes the visible buttons.

This is the smallest implementation that gives users complete control. A richer add/remove form can be added later without changing the underlying configuration file format.

## Alternatives Considered

1. Full graphical item editor.
   This is more approachable but larger in scope, because it needs item forms, validation states, ordering controls, and icon pickers.

2. External JSON file only.
   This is the smallest code change, but users would need to discover and edit a file outside Visual Studio.

3. JSON editor in Tools > Options.
   This balances scope and usability. It uses Visual Studio's existing settings surface while keeping the implementation compact.

## Configuration Shape

The persisted JSON uses the existing model:

```json
{
  "version": 1,
  "barWidth": 48,
  "items": [
    {
      "id": "team-explorer",
      "name": "Team Explorer",
      "iconPath": "KnownMonikers.TeamProject",
      "type": "VsCommand",
      "target": "View.TeamExplorer",
      "position": "Top",
      "order": 5,
      "isEnabled": true
    }
  ]
}
```

Supported `type` values remain `ToolWindow`, `VsCommand`, `ExternalProgram`, and `CustomAction`. `ToolWindow` uses toggle behavior when the target can be mapped to a known tool window frame. `VsCommand` executes any Visual Studio command ID, which lets users target commands available in their own Visual Studio installation.

## Runtime Behavior

On startup, `ConfigurationService.LoadAsync` reads `config.json`. If it is missing, the service creates the default configuration file. If JSON is invalid, the service falls back to defaults and preserves the invalid file as a backup so the extension still loads.

When settings are saved from the options page, the service validates the JSON, writes formatted JSON, updates the in-memory configuration, and raises `ConfigurationChanged`.

## Tool Window Toggle Extensibility

The current tool window toggle code maps a small set of command IDs to persistence GUIDs. The feature will keep that behavior and add support for GUID-style `target` values for users who know the tool window persistence GUID. This keeps TFS and third-party tool window support possible even when a command ID cannot be mapped statically.

## Error Handling

Invalid JSON is rejected from the options page with a clear error message. Startup errors should not prevent Visual Studio from loading; LaunchyBar should use defaults and preserve the bad file.

## Testing

Add a focused test project for configuration behavior:

- Missing config creates and loads defaults.
- Valid config round-trips custom items.
- Invalid config falls back to defaults and creates a backup.
- JSON serialization uses string enum values and camel-case property names.

Build verification remains `dotnet build src/CodingWithCalvin.LaunchyBar.slnx`.
