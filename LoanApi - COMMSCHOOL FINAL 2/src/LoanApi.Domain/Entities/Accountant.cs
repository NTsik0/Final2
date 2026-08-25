namespace LoanApi.Domain.Entities;

using LoanApi.Domain.Common;

/// <summary>
/// shesadzleblobebi:
/// Accountant: can view/edit/delete any user's loan (regardless of status) and
/// can block/unblock users, restricting their ability to request loans.
/// </summary>
public class Accountant : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}
