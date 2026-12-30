using ADManager.Application.Abstractions;
using ADManager.Infrastructure.ActiveDirectory;
using Microsoft.Extensions.Options;
using Xunit;

namespace ADManager.Application.Tests.Auth;

public sealed class ConfigAdminGroupPolicyTests
{
    private static ConfigAdminGroupPolicy Build(string adminGroup, string viewerGroup) =>
        new(Options.Create(new AdSettings { AdminGroupName = adminGroup, ViewerGroupName = viewerGroup }));

    [Fact]
    public void IsAdmin_NotMember_ReturnsFalse()
    {
        var policy = Build("Corp.IT.Admin", "Corp.IT.Viewer");

        Assert.False(policy.IsAdmin(new[] { "SomeOtherGroup" }));
    }
}
