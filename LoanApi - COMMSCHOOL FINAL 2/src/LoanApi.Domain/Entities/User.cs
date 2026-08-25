namespace LoanApi.Domain.Entities;

using LoanApi.Domain.Common;

/// <summary>
///  msesxebeli borroweris acc. tavis tableshi inaxeba loanisgan gancalkevebit rom schema ar arios da duplikacia ar moxdes profile datasi.
/// </summary>
public class User : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Email { get; set; } = string.Empty;
    public decimal MonthlyIncome { get; set; }

    /// <summary>Defaults to false. When true, the user cannot submit new loan requests.</summary>
    public bool IsBlocked { get; set; } = false;

    /// <summary>
    /// Optional expiry time-boxed blockebistvis Accountant-is mier aris gansazgvruli
    /// აქვს უფლება გარკვეული დროით დაბლოკოს მომხმარებელი. Null === indefinite/no block.
    /// </summary>
    public DateTime? BlockedUntilUtc { get; set; }

    /// <summary> arasdros vinaxavt parolebs plaint textad yoveltvis vinaxavs hashebs.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
