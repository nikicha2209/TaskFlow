using Microsoft.AspNetCore.Identity;
using Moq;
using TaskFlow.Data.Models;

namespace TaskFlow.Tests.TestSupport;

internal static class UserManagerMock
{
    public static Mock<UserManager<ApplicationUser>> Create()
    {
        return new Mock<UserManager<ApplicationUser>>(
            Mock.Of<IUserStore<ApplicationUser>>(),
            null!, null!, null!, null!, null!, null!, null!, null!);
    }
}
