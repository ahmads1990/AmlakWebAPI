namespace Amlak.Application.DTOs.Applications;

public class ApproveApplicationDto
{
    public decimal? MonthlyRent { get; set; }
    public decimal? SecurityDeposit { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int PaymentDueDay { get; set; } = 1;
    public string? Terms { get; set; }
    public string? ReviewNotes { get; set; }
}
