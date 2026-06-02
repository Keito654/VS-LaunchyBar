using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Forms;
using Microsoft.VisualStudio.Shell;

namespace CodingWithCalvin.LaunchyBar.Options;

/// <summary>
/// Tools > Options page for editing LaunchyBar configuration JSON.
/// </summary>
[Guid("6E8F45AF-7A6A-409F-9DB0-9DF9D7482B54")]
[ComVisible(true)]
public sealed class LaunchyBarOptionsPage : DialogPage
{
    private LaunchyBarOptionsControl? _control;
    private string _configurationJson = string.Empty;

    /// <summary>
    /// Gets or sets the editable configuration JSON.
    /// </summary>
    public string ConfigurationJson
    {
        get => _control?.ConfigurationJson ?? _configurationJson;
        set
        {
            _configurationJson = value;
            if (_control != null)
            {
                _control.ConfigurationJson = value;
            }
        }
    }

    /// <inheritdoc/>
    protected override IWin32Window Window
    {
        get
        {
            if (_control == null)
            {
                _control = new LaunchyBarOptionsControl();
                RefreshConfigurationJson();
            }

            return _control;
        }
    }

    /// <inheritdoc/>
    protected override void OnActivate(System.ComponentModel.CancelEventArgs e)
    {
        base.OnActivate(e);
        RefreshConfigurationJson();
    }

    /// <inheritdoc/>
    protected override void OnApply(PageApplyEventArgs e)
    {
        try
        {
            _configurationJson = ConfigurationJson;
            var configurationService = LaunchyBarPackage.Instance?.ConfigurationService;
            if (configurationService == null)
            {
                throw new InvalidOperationException("The LaunchyBar configuration service is not available.");
            }

            ThreadHelper.JoinableTaskFactory.Run(async () => await configurationService.SaveJsonAsync(_configurationJson));
        }
        catch (Exception ex) when (ex is JsonException || ex is InvalidOperationException || ex is IOException)
        {
            e.ApplyBehavior = ApplyKind.CancelNoNavigate;
            MessageBox.Show(
                $"LaunchyBar configuration JSON could not be saved.\r\n\r\n{ex.Message}",
                "LaunchyBar",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void RefreshConfigurationJson()
    {
        var configurationService = LaunchyBarPackage.Instance?.ConfigurationService;
        ConfigurationJson = configurationService?.GetJson() ?? _configurationJson;
    }
}

internal sealed class LaunchyBarOptionsControl : UserControl
{
    private readonly TextBox _jsonTextBox;

    public LaunchyBarOptionsControl()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(8)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var description = new Label
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            Text = "Edit LaunchyBar button configuration as JSON. Changes apply when you click OK or Apply."
        };

        _jsonTextBox = new TextBox
        {
            AcceptsReturn = true,
            AcceptsTab = true,
            Dock = DockStyle.Fill,
            Font = new Font(FontFamily.GenericMonospace, 9F),
            Multiline = true,
            ScrollBars = ScrollBars.Both,
            WordWrap = false
        };

        layout.Controls.Add(description, 0, 0);
        layout.Controls.Add(_jsonTextBox, 0, 1);
        Controls.Add(layout);
    }

    public string ConfigurationJson
    {
        get => _jsonTextBox.Text;
        set => _jsonTextBox.Text = value;
    }
}
