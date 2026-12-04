using DanmaobTms.Infrastructure.Identity;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class SystemCurrentUserTests
{
    [Fact]
    public void UserId_Read_ReturnsNull()
    {
        SystemCurrentUser currentUser = new SystemCurrentUser();
        Assert.Null(currentUser.UserId);
    }
}
