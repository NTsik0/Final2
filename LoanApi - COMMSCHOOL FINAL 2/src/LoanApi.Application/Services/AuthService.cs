namespace LoanApi.Application.Services;

using FluentValidation;
using LoanApi.Application.Common;
using LoanApi.Application.Common.Exceptions;
using LoanApi.Application.DTOs.Auth;
using LoanApi.Application.Interfaces;
using LoanApi.Application.Interfaces.Repositories;
using LoanApi.Application.Interfaces.Services;
using LoanApi.Domain.Entities;
using LoanApi.Domain.Enums;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IAppLogger _logger;
    private readonly IValidator<RegisterUserDto> _registerValidator;
    private readonly IValidator<LoginDto> _loginValidator;

    public AuthService(
        IUnitOfWork uow,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IAppLogger logger,
        IValidator<RegisterUserDto> registerValidator,
        IValidator<LoginDto> loginValidator)
    {
        _uow = uow;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _logger = logger;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterUserDto dto, CancellationToken ct = default)
    {
        await _registerValidator.ValidateAndThrowAppExceptionAsync(dto, ct);

        if (await _uow.Users.UsernameExistsAsync(dto.Username, ct))
        {
            throw new ConflictAppException($"Username '{dto.Username}' is already taken.");
        }

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Username = dto.Username,
            Age = dto.Age,
            Email = dto.Email,
            MonthlyIncome = dto.MonthlyIncome,
            IsBlocked = false,
            PasswordHash = _passwordHasher.Hash(dto.Password)
        };

        await _uow.Users.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        await _logger.LogInformationAsync($"New user registered: '{user.Username}' (id {user.Id}).", user.Id, "User", nameof(AuthService));

        var (token, expires) = _tokenService.GenerateToken(user.Id, user.Username, UserRole.User);
        return new AuthResponseDto
        {
            Token = token,
            ExpiresAtUtc = expires,
            UserId = user.Id,
            Username = user.Username,
            Role = UserRole.User.ToString()
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        await _loginValidator.ValidateAndThrowAppExceptionAsync(dto, ct);

        // Try the User table first, then the Accountant table.
        var user = await _uow.Users.GetByUsernameAsync(dto.Username, ct);
        if (user is not null)
        {
            if (!_passwordHasher.Verify(dto.Password, user.PasswordHash))
            {
                await _logger.LogWarningAsync($"Failed login attempt for username '{dto.Username}'.", source: nameof(AuthService));
                throw new UnauthorizedAppException("Invalid username or password.");
            }

            // Auto-lift an expired temporary block.
            if (user.IsBlocked && user.BlockedUntilUtc.HasValue && user.BlockedUntilUtc.Value <= DateTime.UtcNow)
            {
                user.IsBlocked = false;
                user.BlockedUntilUtc = null;
                _uow.Users.Update(user);
                await _uow.SaveChangesAsync(ct);
            }

            await _logger.LogInformationAsync($"User '{user.Username}' logged in.", user.Id, "User", nameof(AuthService));

            var (userToken, userExpires) = _tokenService.GenerateToken(user.Id, user.Username, UserRole.User);
            return new AuthResponseDto
            {
                Token = userToken,
                ExpiresAtUtc = userExpires,
                UserId = user.Id,
                Username = user.Username,
                Role = UserRole.User.ToString()
            };
        }

        var accountant = await _uow.Accountants.GetByUsernameAsync(dto.Username, ct);
        if (accountant is not null && _passwordHasher.Verify(dto.Password, accountant.PasswordHash))
        {
            await _logger.LogInformationAsync($"Accountant '{accountant.Username}' logged in.", accountant.Id, "Accountant", nameof(AuthService));

            var (accToken, accExpires) = _tokenService.GenerateToken(accountant.Id, accountant.Username, UserRole.Accountant);
            return new AuthResponseDto
            {
                Token = accToken,
                ExpiresAtUtc = accExpires,
                UserId = accountant.Id,
                Username = accountant.Username,
                Role = UserRole.Accountant.ToString()
            };
        }

        await _logger.LogWarningAsync($"Failed login attempt for username '{dto.Username}'.", source: nameof(AuthService));
        throw new UnauthorizedAppException("Invalid username or password.");
    }
}
