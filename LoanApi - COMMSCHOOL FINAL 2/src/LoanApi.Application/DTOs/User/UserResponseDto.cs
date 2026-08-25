namespace LoanApi.Application.DTOs.User;

public class UserResponseDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Email { get; set; } = string.Empty;
    public decimal MonthlyIncome { get; set; }
    public bool IsBlocked { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
