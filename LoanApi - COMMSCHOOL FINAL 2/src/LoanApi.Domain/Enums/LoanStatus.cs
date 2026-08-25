namespace LoanApi.Domain.Enums;

/// <summary>
/// სტატუსი: დამუშავების პროცესში, დამტკიცებული, უარყოფილი
/// </summary>
public enum LoanStatus
{
    Processing = 0,
    Approved = 1,
    Rejected = 2
}
