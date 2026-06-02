using System;
using CodingWithCalvin.LaunchyBar.Services;
using Microsoft.VisualStudio;
using NUnit.Framework;

namespace CodingWithCalvin.LaunchyBar.Tests.Services;

[TestFixture]
public sealed class ToolWindowTargetResolverTests
{
    [Test]
    public void TryResolve_WhenTargetIsKnownCommand_ReturnsMappedGuid()
    {
        var resolved = ToolWindowTargetResolver.TryResolve("View.SolutionExplorer", out var guid);

        Assert.That(resolved, Is.True);
        Assert.That(guid, Is.Not.EqualTo(Guid.Empty));
    }

    [TestCase("View.TeamExplorer")]
    [TestCase("View.TfsTeamExplorer")]
    public void TryResolve_WhenTargetIsTeamExplorerCommand_ReturnsTeamExplorerGuid(string target)
    {
        var resolved = ToolWindowTargetResolver.TryResolve(target, out var guid);

        Assert.That(resolved, Is.True);
        Assert.That(guid, Is.EqualTo(VSConstants.StandardToolWindows.TeamExplorer));
    }

    [TestCase("View.SourceControlExplorer")]
    [TestCase("View.TfsSourceControlExplorer")]
    public void TryResolve_WhenTargetIsSourceControlExplorerCommand_ReturnsSourceControlExplorerGuid(string target)
    {
        var resolved = ToolWindowTargetResolver.TryResolve(target, out var guid);

        Assert.That(resolved, Is.True);
        Assert.That(guid, Is.EqualTo(VSConstants.StandardToolWindows.SourceControlExplorer));
    }

    [Test]
    public void TryResolve_WhenTargetIsGuid_ReturnsParsedGuid()
    {
        var expectedGuid = new Guid("11111111-2222-3333-4444-555555555555");

        var resolved = ToolWindowTargetResolver.TryResolve(expectedGuid.ToString("D"), out var guid);

        Assert.That(resolved, Is.True);
        Assert.That(guid, Is.EqualTo(expectedGuid));
    }

    [Test]
    public void TryResolve_WhenTargetIsUnknown_ReturnsFalse()
    {
        var resolved = ToolWindowTargetResolver.TryResolve("View.DoesNotExist", out var guid);

        Assert.That(resolved, Is.False);
        Assert.That(guid, Is.EqualTo(Guid.Empty));
    }
}
