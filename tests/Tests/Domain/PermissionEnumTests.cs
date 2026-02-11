using OigAssessment.Domain.Enums;
using Xunit;

namespace OigAssessment.Tests.Domain;

public class PermissionEnumTests
{
    [Fact]
    public void Permission_ShouldHaveExpectedValues()
    {
        Assert.Equal(1, (int)Permission.ViewUserList);
        Assert.Equal(3, (int)Permission.AddUser);
        Assert.Equal(10, (int)Permission.ViewRoleList);
        Assert.Equal(12, (int)Permission.AddRole);
        Assert.Equal(20, (int)Permission.ViewOrganization);
        Assert.Equal(23, (int)Permission.DeleteOrganization);
    }

    [Fact]
    public void Permission_ShouldHaveAllExpectedValues()
    {
        var values = Enum.GetValues<Permission>();
        Assert.Equal(14, values.Length);
    }

    [Theory]
    [InlineData(Permission.ViewUserList)]
    [InlineData(Permission.AddUser)]
    [InlineData(Permission.ViewRoleList)]
    [InlineData(Permission.EditOrganization)]
    public void Permission_ToString_ReturnsName(Permission permission)
    {
        var str = permission.ToString();
        Assert.False(string.IsNullOrEmpty(str));
        Assert.DoesNotContain(" ", str);
    }
}
