<p align="center">
  <img src="https://raw.githubusercontent.com/CodingWithCalvin/VS-LaunchyBar/main/resources/logo.png" alt="LaunchyBar Logo" width="128" height="128">
</p>

<h1 align="center">LaunchyBar</h1>

<p align="center">
  <strong>🚀 A narrow icon launcher bar for Visual Studio, similar to VS Code's Activity Bar</strong>
</p>

<p align="center">
  <a href="https://github.com/CodingWithCalvin/VS-LaunchyBar/blob/main/LICENSE">
    <img src="https://img.shields.io/github/license/CodingWithCalvin/VS-LaunchyBar?style=for-the-badge" alt="License">
  </a>
  <a href="https://github.com/CodingWithCalvin/VS-LaunchyBar/actions/workflows/build.yml">
    <img src="https://img.shields.io/github/actions/workflow/status/CodingWithCalvin/VS-LaunchyBar/build.yml?style=for-the-badge" alt="Build Status">
  </a>
</p>

---

## 🤔 Why?

If you've used VS Code or JetBrains IDEs, you're probably familiar with the Activity Bar - a narrow vertical strip of icons that gives you quick access to common tools. LaunchyBar brings that same convenience to Visual Studio!

## ✨ Features

- 🎯 **Quick Access** - Launch frequently used tools with a single click
- 🪟 **Tool Windows** - Toggle tool windows like Solution Explorer, Terminal, and Git Changes (click again to hide)
- 🐞 **Smart Debug Button** - Automatically switches between Start and Stop based on debugger state
- 🧩 **Custom JSON Configuration** - Add, remove, reorder, and disable buttons from Tools > Options
- 🎨 **Native Look** - Seamlessly integrates with Visual Studio's theme

## 🖼️ Screenshots

<p align="center">
  <img src="https://raw.githubusercontent.com/CodingWithCalvin/VS-LaunchyBar/main/resources/1-launchy-bar.png" alt="LaunchyBar in Visual Studio">
</p>

## 🛠️ Installation

### Visual Studio Marketplace

1. Open Visual Studio 2022 or 2026
2. Go to **Extensions** > **Manage Extensions**
3. Search for "**LaunchyBar**"
4. Click **Download** and restart Visual Studio

### Manual Installation

Download the latest `.vsix` file from the [Releases](https://github.com/CodingWithCalvin/VS-LaunchyBar/releases) page and double-click to install.

## 🚀 Usage

1. After installation, LaunchyBar automatically appears docked to the left side of Visual Studio
2. Click any icon to execute its associated action
3. Tool windows (Solution Explorer, Terminal, Git Changes) toggle on each click - click once to show, click again to hide
4. The Debug button automatically shows "Start Debugging" or "Stop Debugging" based on the current debugger state
5. Edit custom buttons from **Tools** > **Options** > **LaunchyBar** > **Configuration**
6. Enjoy quick access to your favorite tools! 🎉

## 📋 Default Items

LaunchyBar comes preconfigured with these items:

**Top Section:**
- 📂 Solution Explorer
- 🔍 Find in Files
- 🔀 Git Changes
- ▶️ Debug (Start/Stop)

**Bottom Section:**
- 💻 Terminal
- ⚙️ Settings

## ⚙️ Custom Configuration

LaunchyBar saves configuration as JSON at:

```
%LOCALAPPDATA%\CodingWithCalvin\LaunchyBar\config.json
```

You can also edit the same JSON from **Tools** > **Options** > **LaunchyBar** > **Configuration**.

Example toggle item for Team Explorer:

```json
{
  "id": "tfs-team-explorer",
  "name": "TFS Team Explorer",
  "iconPath": "KnownMonikers.TeamProject",
  "type": "ToolWindow",
  "target": "View.TeamExplorer",
  "position": "Top",
  "order": 5,
  "isEnabled": true
}
```

Example toggle item for TFVC Source Control Explorer, if that command is available in your Visual Studio installation:

```json
{
  "id": "tfvc-source-control-explorer",
  "name": "Source Control Explorer",
  "iconPath": "KnownMonikers.SourceControl",
  "type": "ToolWindow",
  "target": "View.TfsSourceControlExplorer",
  "position": "Top",
  "order": 6,
  "isEnabled": true
}
```

Use `type: "ToolWindow"` for buttons that should close when clicked again. `VsCommand` buttons execute a Visual Studio command but do not track the window for toggle state. LaunchyBar maps common targets like `View.TeamExplorer`, `View.TfsTeamExplorer`, `View.SourceControlExplorer`, and `View.TfsSourceControlExplorer` to Visual Studio tool window IDs. These mapped tool-window aliases do not have to match Visual Studio's keyboard command names. For tool-window toggle support beyond built-in mappings, set `type` to `ToolWindow` and set `target` to the tool window persistence GUID. Use **Tools** > **Options** > **Environment** > **Keyboard** to confirm command IDs available on your machine.

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

### Development Setup

1. Clone the repository
   ```
   git clone https://github.com/CodingWithCalvin/VS-LaunchyBar.git
   ```
2. Open `src/CodingWithCalvin.VS-LaunchyBar.slnx` in Visual Studio 2022
3. Build the solution (`Ctrl+Shift+B`)
4. Press `F5` to launch the experimental instance
5. Make your changes and submit a PR

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 👥 Contributors

<!-- readme: contributors -start -->
<a href="https://github.com/CalvinAllen"><img src="https://avatars.githubusercontent.com/u/41448698?v=4&s=64" width="64" height="64" align="left" alt="CalvinAllen"></a> <a href="https://github.com/iAmBipinPaul"><img src="https://avatars.githubusercontent.com/u/9201481?v=4&s=64" width="64" height="64" align="left" alt="iAmBipinPaul"></a> <a href="https://github.com/timheuer"><img src="https://avatars.githubusercontent.com/u/4821?v=4&s=64" width="64" height="64" align="left" alt="timheuer"></a> <br clear="all">
<!-- readme: contributors -end -->

---

<p align="center">
  Made with ❤️ by <a href="https://codingwithcalvin.net">Coding With Calvin</a>
</p>
