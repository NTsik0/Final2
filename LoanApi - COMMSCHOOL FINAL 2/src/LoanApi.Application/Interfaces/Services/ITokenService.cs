namespace LoanApi.Application.Interfaces.Services;

using LoanApi.Domain.Enums;

public interface ITokenService
{
    /// <summary>Issues a signed JWT carrying the user's id, username and role claims.</summary>
    (string Token, DateTime ExpiresAtUtc) GenerateToken(int userId, string username, UserRole role);
}
