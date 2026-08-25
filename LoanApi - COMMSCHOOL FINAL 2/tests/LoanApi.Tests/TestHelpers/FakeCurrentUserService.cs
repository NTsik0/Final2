namespace LoanApi.Tests.TestHelpers;

using LoanApi.Application.Interfaces.Services;
using LoanApi.Domain.Enums;

public class FakeCurrentUserService : ICurrentUserService
{
    public bool IsAuthenticated { get; set; } = true;
    public int? UserId { get; set; }
    public UserRole? Role { get; set; }

    public static FakeCurrentUserService AsUser(int userId) => new() { UserId = userId, Role = UserRole.User };
    public static FakeCurrentUserService AsAccountant(int accountantId) => new() { UserId = accountantId, Role = UserRole.Accountant };
}
