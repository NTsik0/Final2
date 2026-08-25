namespace LoanApi.Application.Services;

using FluentValidation;
using LoanApi.Application.Common;
using LoanApi.Application.Common.Exceptions;
using LoanApi.Application.DTOs.User;
using LoanApi.Application.Interfaces;
using LoanApi.Application.Interfaces.Repositories;
using LoanApi.Application.Interfaces.Services;
using LoanApi.Application.Mappings;
using LoanApi.Domain.Enums;

public class UserService : IUserService
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUser;
    private readonly IAppLogger _logger;
    private readonly IValidator<UpdateUserDto> _updateValidator;
    private readonly IValidator<SetUserBlockedDto> _blockValidator;

    public UserService(
        IUnitOfWork uow,
        ICurrentUserService currentUser,
        IAppLogger logger,
        IValidator<UpdateUserDto> updateValidator,
        IValidator<SetUserBlockedDto> blockValidator)
    {
        _uow = uow;
        _currentUser = currentUser;
        _logger = logger;
        _updateValidator = updateValidator;
        _blockValidator = blockValidator;
    }

    public async Task<UserResponseDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        EnsureCanAccessUser(id);

        var user = await _uow.Users.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.User), id);

        return user.ToResponseDto();
    }

    public async Task<IReadOnlyList<UserResponseDto>> GetAllAsync(CancellationToken ct = default)
    {
        if (_currentUser.Role != UserRole.Accountant)
        {
            throw new ForbiddenAppException("Only an Accountant may list all users.");
        }

        var users = await _uow.Users.GetAllAsync(ct);
        return users.Select(u => u.ToResponseDto()).ToList();
    }

    public async Task<UserResponseDto> UpdateAsync(int targetUserId, UpdateUserDto dto, CancellationToken ct = default)
    {
        if (_currentUser.Role != UserRole.User || _currentUser.UserId != targetUserId)
        {
            throw new ForbiddenAppException("You may only update your own profile.");
        }

        await _updateValidator.ValidateAndThrowAppExceptionAsync(dto, ct);

        var user = await _uow.Users.GetByIdAsync(targetUserId, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.User), targetUserId);

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.Age = dto.Age;
        user.Email = dto.Email;
        user.MonthlyIncome = dto.MonthlyIncome;
        user.UpdatedAtUtc = DateTime.UtcNow;

        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(ct);

        await _logger.LogInformationAsync($"User '{user.Username}' updated their profile.", user.Id, "User", nameof(UserService));

        return user.ToResponseDto();
    }

    public async Task<UserResponseDto> SetBlockedAsync(int targetUserId, SetUserBlockedDto dto, CancellationToken ct = default)
    {
        if (_currentUser.Role != UserRole.Accountant)
        {
            throw new ForbiddenAppException("Only an Accountant may block or unblock a user.");
        }

        await _blockValidator.ValidateAndThrowAppExceptionAsync(dto, ct);

        var user = await _uow.Users.GetByIdAsync(targetUserId, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.User), targetUserId);

        user.IsBlocked = dto.IsBlocked;
        user.BlockedUntilUtc = dto.IsBlocked && dto.BlockDurationHours.HasValue
            ? DateTime.UtcNow.AddHours(dto.BlockDurationHours.Value)
            : null;
        user.UpdatedAtUtc = DateTime.UtcNow;

        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(ct);

        var action = dto.IsBlocked ? "blocked" : "unblocked";
        await _logger.LogInformationAsync(
            $"Accountant (id {_currentUser.UserId}) {action} user '{user.Username}' (id {user.Id}).",
            _currentUser.UserId, "Accountant", nameof(UserService));

        return user.ToResponseDto();
    }

    private void EnsureCanAccessUser(int targetUserId)
    {
        if (_currentUser.Role == UserRole.Accountant)
        {
            return;
        }

        if (_currentUser.Role == UserRole.User && _currentUser.UserId == targetUserId)
        {
            return;
        }

        throw new ForbiddenAppException("You do not have permission to access this user's data.");
    }
}
