namespace LoanApi.Domain.Entities;

using LoanApi.Domain.Common;

/// <summary>
/// Application event log, persisted to the database ase iyo motxovnili
/// ("კარგი იქნება თუ ლოგებსაც ბაზაში შევინახავთ").
/// </summary>
public class LogEntry : BaseEntity
{
    public string Level { get; set; } = "Information";
    public string Message { get; set; } = string.Empty;
    public string? Source { get; set; }
    public string? Exception { get; set; }
    public int? ActorId { get; set; }
    public string? ActorRole { get; set; }
}
