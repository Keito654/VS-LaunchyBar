using System;
using System.Collections.Generic;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.Shell.Interop;

namespace CodingWithCalvin.LaunchyBar.Services;

/// <summary>
/// Resolves configured tool window targets to Visual Studio persistence GUIDs.
/// </summary>
public static class ToolWindowTargetResolver
{
    private static readonly Dictionary<string, Guid> ToolWindowGuids = new(StringComparer.OrdinalIgnoreCase)
    {
        { "View.SolutionExplorer", new Guid(ToolWindowGuids80.SolutionExplorer) },
        { "View.Output", new Guid(ToolWindowGuids80.Outputwindow) },
        { "View.ErrorList", new Guid(ToolWindowGuids80.ErrorList) },
        { "View.TaskList", new Guid(ToolWindowGuids80.TaskList) },
        { "View.Toolbox", new Guid(ToolWindowGuids80.Toolbox) },
        { "View.PropertiesWindow", new Guid(ToolWindowGuids80.PropertiesWindow) },
        { "View.ClassView", new Guid(ToolWindowGuids80.ClassView) },
        { "View.Terminal", new Guid("d212f56b-c48a-434c-a121-1c5d80b59b9f") },
        { "View.GitWindow", new Guid("1c64b9c2-e352-428e-a56d-0ace190b99a6") },
        { "View.TeamExplorer", VSConstants.StandardToolWindows.TeamExplorer },
        { "View.TfsTeamExplorer", VSConstants.StandardToolWindows.TeamExplorer },
        { "View.SourceControlExplorer", VSConstants.StandardToolWindows.SourceControlExplorer },
        { "View.TfsSourceControlExplorer", VSConstants.StandardToolWindows.SourceControlExplorer },
    };

    /// <summary>
    /// Attempts to resolve a launch item target to a tool window persistence GUID.
    /// </summary>
    public static bool TryResolve(string target, out Guid guid)
    {
        if (ToolWindowGuids.TryGetValue(target, out guid))
        {
            return true;
        }

        return Guid.TryParse(target, out guid);
    }
}
