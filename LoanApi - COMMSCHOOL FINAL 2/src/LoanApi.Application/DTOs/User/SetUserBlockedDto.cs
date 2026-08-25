namespace LoanApi.Application.DTOs.User;

/// <summary>Used by the Accountant to block/unblock a user for a given duration (or indefinitely).</summary>
public class SetUserBlockedDto
{
    public bool IsBlocked { get; set; }

    /// <summary>Optional: if provided while blocking, the user is auto-unblocked after this many hours.</summary>
    public int? BlockDurationHours { get; set; }
}
