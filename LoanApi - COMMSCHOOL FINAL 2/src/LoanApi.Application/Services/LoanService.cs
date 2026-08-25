namespace LoanApi.Application.Services;

using FluentValidation;
using LoanApi.Application.Common;
using LoanApi.Application.Common.Exceptions;
using LoanApi.Application.DTOs.Loan;
using LoanApi.Application.Interfaces;
using LoanApi.Application.Interfaces.Repositories;
using LoanApi.Application.Interfaces.Services;
using LoanApi.Application.Mappings;
using LoanApi.Domain.Entities;
using LoanApi.Domain.Enums;

public class LoanService : ILoanService
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUser;
    private readonly IAppLogger _logger;
    private readonly IValidator<CreateLoanDto> _createValidator;
    private readonly IValidator<UpdateLoanDto> _updateValidator;
    private readonly IValidator<UpdateLoanStatusDto> _statusValidator;

    public LoanService(
        IUnitOfWork uow,
        ICurrentUserService currentUser,
        IAppLogger logger,
        IValidator<CreateLoanDto> createValidator,
        IValidator<UpdateLoanDto> updateValidator,
        IValidator<UpdateLoanStatusDto> statusValidator)
    {
        _uow = uow;
        _currentUser = currentUser;
        _logger = logger;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _statusValidator = statusValidator;
    }

    public async Task<LoanResponseDto> CreateAsync(CreateLoanDto dto, CancellationToken ct = default)
    {
        RequireUserRole();
        await _createValidator.ValidateAndThrowAppExceptionAsync(dto, ct);

        var userId = _currentUser.UserId!.Value;
        var user = await _uow.Users.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException(nameof(User), userId);

        // Auto-lift an expired temporary block before checking.
        if (user.IsBlocked && user.BlockedUntilUtc.HasValue && user.BlockedUntilUtc.Value <= DateTime.UtcNow)
        {
            user.IsBlocked = false;
            user.BlockedUntilUtc = null;
            _uow.Users.Update(user);
        }

        if (user.IsBlocked)
        {
            throw new ForbiddenAppException("Your account is currently blocked and cannot request loans.");
        }

        var loan = new Loan
        {
            UserId = userId,
            LoanType = dto.LoanType,
            Amount = dto.Amount,
            Currency = dto.Currency,
            LoanPeriodMonths = dto.LoanPeriodMonths,
            Status = LoanStatus.Processing
        };

        await _uow.Loans.AddAsync(loan, ct);
        await _uow.SaveChangesAsync(ct);

        await _logger.LogInformationAsync($"User (id {userId}) created loan (id {loan.Id}).", userId, "User", nameof(LoanService));

        return loan.ToResponseDto();
    }

    public async Task<LoanResponseDto> GetByIdAsync(int loanId, CancellationToken ct = default)
    {
        var loan = await _uow.Loans.GetByIdAsync(loanId, ct)
            ?? throw new NotFoundException(nameof(Loan), loanId);

        EnsureCanAccessLoan(loan);
        return loan.ToResponseDto();
    }

    public async Task<IReadOnlyList<LoanResponseDto>> GetAllAsync(CancellationToken ct = default)
    {
        if (_currentUser.Role != UserRole.Accountant)
        {
            throw new ForbiddenAppException("Only an Accountant may list all loans.");
        }

        var loans = await _uow.Loans.GetAllAsync(ct);
        return loans.Select(l => l.ToResponseDto()).ToList();
    }

    public async Task<IReadOnlyList<LoanResponseDto>> GetMineAsync(CancellationToken ct = default)
    {
        RequireUserRole();
        var loans = await _uow.Loans.GetByUserIdAsync(_currentUser.UserId!.Value, ct);
        return loans.Select(l => l.ToResponseDto()).ToList();
    }

    public async Task<LoanResponseDto> UpdateAsync(int loanId, UpdateLoanDto dto, CancellationToken ct = default)
    {
        await _updateValidator.ValidateAndThrowAppExceptionAsync(dto, ct);

        var loan = await _uow.Loans.GetByIdAsync(loanId, ct)
            ?? throw new NotFoundException(nameof(Loan), loanId);

        if (_currentUser.Role == UserRole.Accountant)
        {
            // Accountant may edit any loan, regardless of status.
        }
        else if (_currentUser.Role == UserRole.User && _currentUser.UserId == loan.UserId)
        {
            if (loan.Status != LoanStatus.Processing)
            {
                throw new ForbiddenAppException("A loan can only be edited while its status is 'Processing'.");
            }
        }
        else
        {
            throw new ForbiddenAppException("You do not have permission to edit this loan.");
        }

        loan.LoanType = dto.LoanType;
        loan.Amount = dto.Amount;
        loan.Currency = dto.Currency;
        loan.LoanPeriodMonths = dto.LoanPeriodMonths;
        loan.UpdatedAtUtc = DateTime.UtcNow;

        _uow.Loans.Update(loan);
        await _uow.SaveChangesAsync(ct);

        await _logger.LogInformationAsync(
            $"Loan (id {loan.Id}) updated by {_currentUser.Role} (id {_currentUser.UserId}).",
            _currentUser.UserId, _currentUser.Role?.ToString(), nameof(LoanService));

        return loan.ToResponseDto();
    }

    public async Task DeleteAsync(int loanId, CancellationToken ct = default)
    {
        var loan = await _uow.Loans.GetByIdAsync(loanId, ct)
            ?? throw new NotFoundException(nameof(Loan), loanId);

        if (_currentUser.Role == UserRole.Accountant)
        {
            // Accountant may delete any loan, regardless of status.
        }
        else if (_currentUser.Role == UserRole.User && _currentUser.UserId == loan.UserId)
        {
            if (loan.Status != LoanStatus.Processing)
            {
                throw new ForbiddenAppException("A loan can only be deleted while its status is 'Processing'.");
            }
        }
        else
        {
            throw new ForbiddenAppException("You do not have permission to delete this loan.");
        }

        _uow.Loans.Remove(loan);
        await _uow.SaveChangesAsync(ct);

        await _logger.LogInformationAsync(
            $"Loan (id {loanId}) deleted by {_currentUser.Role} (id {_currentUser.UserId}).",
            _currentUser.UserId, _currentUser.Role?.ToString(), nameof(LoanService));
    }

    public async Task<LoanResponseDto> UpdateStatusAsync(int loanId, UpdateLoanStatusDto dto, CancellationToken ct = default)
    {
        if (_currentUser.Role != UserRole.Accountant)
        {
            throw new ForbiddenAppException("Only an Accountant may change a loan's status.");
        }

        await _statusValidator.ValidateAndThrowAppExceptionAsync(dto, ct);

        var loan = await _uow.Loans.GetByIdAsync(loanId, ct)
            ?? throw new NotFoundException(nameof(Loan), loanId);

        loan.Status = dto.Status;
        loan.UpdatedAtUtc = DateTime.UtcNow;

        _uow.Loans.Update(loan);
        await _uow.SaveChangesAsync(ct);

        await _logger.LogInformationAsync(
            $"Accountant (id {_currentUser.UserId}) set loan (id {loan.Id}) status to '{dto.Status}'.",
            _currentUser.UserId, "Accountant", nameof(LoanService));

        return loan.ToResponseDto();
    }

    private void RequireUserRole()
    {
        if (_currentUser.Role != UserRole.User || _currentUser.UserId is null)
        {
            throw new ForbiddenAppException("Only a registered User may perform this action.");
        }
    }

    private void EnsureCanAccessLoan(Loan loan)
    {
        if (_currentUser.Role == UserRole.Accountant)
        {
            return;
        }

        if (_currentUser.Role == UserRole.User && _currentUser.UserId == loan.UserId)
        {
            return;
        }

        throw new ForbiddenAppException("You do not have permission to access this loan.");
    }
}
