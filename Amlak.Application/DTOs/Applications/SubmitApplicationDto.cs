using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Applications;

public class SubmitApplicationDto
{
    public int PropertyId { get; set; }
    public int UnitId { get; set; }

    public string ApplicantFirstName { get; set; } = string.Empty;
    public string ApplicantLastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;

    public EmploymentStatus EmploymentStatus { get; set; } = EmploymentStatus.Employed;
    public string? EmployerName { get; set; }
    public string? JobTitle { get; set; }
    public decimal AnnualIncome { get; set; }

    public DateTime PreferredMoveInDate { get; set; } = DateTime.UtcNow.AddDays(14);
    public int LeaseTermMonths { get; set; } = 12;
}
