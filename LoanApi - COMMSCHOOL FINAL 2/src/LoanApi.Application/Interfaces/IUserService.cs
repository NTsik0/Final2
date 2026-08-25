namespace LoanApi.Application.Interfaces;

using LoanApi.Application.DTOs.User;

public interface IUserService
{
    /// <summary>Return info for a given user id. Accountants may look up anyone; a User may only look up themselves.</summary>
    Task<UserResponseDto> GetByIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<UserResponseDto>> GetAllAsync(CancellationToken ct = default);

    Task<UserResponseDto> UpdateAsync(int targetUserId, UpdateUserDto dto, CancellationToken ct = default);

    /// <summary>Accountant-only: block or unblock a user, optionally for a fixed duration.</summary>
    Task<UserResponseDto> SetBlockedAsync(int targetUserId, SetUserBlockedDto dto, CancellationToken ct = default);
}
