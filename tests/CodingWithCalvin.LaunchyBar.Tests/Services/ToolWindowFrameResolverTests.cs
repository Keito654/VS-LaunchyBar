using System;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.Shell.Interop;
using NUnit.Framework;
using CodingWithCalvin.LaunchyBar.Services;

namespace CodingWithCalvin.LaunchyBar.Tests.Services;

[TestFixture]
public sealed class ToolWindowFrameResolverTests
{
    [Test]
    public void TryFindOrCreate_WhenToolWindowExists_UsesForceCreateAndReturnsFrame()
    {
        var expectedGuid = VSConstants.StandardToolWindows.TeamExplorer;
        var expectedFrame = InterfaceProxy<IVsWindowFrame>.Create((_, _) => throw new NotImplementedException());
        uint? actualFlags = null;
        Guid? actualGuid = null;

        var shell = InterfaceProxy<IVsUIShell>.Create((methodName, args) =>
        {
            if (methodName != nameof(IVsUIShell.FindToolWindow))
            {
                throw new NotImplementedException(methodName);
            }

            actualFlags = (uint)args[0]!;
            actualGuid = (Guid)args[1]!;
            args[2] = expectedFrame;
            return VSConstants.S_OK;
        });

        var resolved = ToolWindowFrameResolver.TryFindOrCreate(shell, expectedGuid, out var frame);

        Assert.That(resolved, Is.True);
        Assert.That(frame, Is.SameAs(expectedFrame));
        Assert.That(actualFlags, Is.EqualTo((uint)__VSFINDTOOLWIN.FTW_fForceCreate));
        Assert.That(actualGuid, Is.EqualTo(expectedGuid));
    }

    private sealed class InterfaceProxy<T> : RealProxy
        where T : class
    {
        private readonly Func<string, object?[], object?> _handler;

        private InterfaceProxy(Func<string, object?[], object?> handler)
            : base(typeof(T))
        {
            _handler = handler;
        }

        public static T Create(Func<string, object?[], object?> handler)
        {
            return (T)new InterfaceProxy<T>(handler).GetTransparentProxy();
        }

        public override IMessage Invoke(IMessage msg)
        {
            var call = (IMethodCallMessage)msg;
            var args = call.Args;
            var result = _handler(call.MethodName, args);
            return new ReturnMessage(result, args, args.Length, call.LogicalCallContext, call);
        }
    }
}
