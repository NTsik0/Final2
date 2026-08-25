namespace LoanApi.Application.Interfaces.Services;

using LoanApi.Domain.Enums;

/// <summary>Reads the caller's identity out of the current HTTP context / JWT claims.</summary>
public interface ICurrentUserService
{
    bool IsAuthenticated { get; }
    int? UserId { get; }
    UserRole? Role { get; }
}
