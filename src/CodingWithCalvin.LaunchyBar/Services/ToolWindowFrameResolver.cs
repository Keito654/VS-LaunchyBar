using System;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.Shell.Interop;

namespace CodingWithCalvin.LaunchyBar.Services;

public static class ToolWindowFrameResolver
{
    public static bool TryFindOrCreate(IVsUIShell shell, Guid persistenceGuid, out IVsWindowFrame? frame)
    {
        var guid = persistenceGuid;
#pragma warning disable VSTHRD010 // Caller must switch to the UI thread before resolving Visual Studio tool windows.
        var hr = shell.FindToolWindow((uint)__VSFINDTOOLWIN.FTW_fForceCreate, ref guid, out var foundFrame);
#pragma warning restore VSTHRD010

        if (ErrorHandler.Succeeded(hr) && foundFrame != null)
        {
            frame = foundFrame;
            return true;
        }

        frame = null;
        return false;
    }
}
