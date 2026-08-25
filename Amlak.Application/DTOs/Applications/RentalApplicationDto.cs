using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Applications;

public class RentalApplicationDto
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public string PropertyCode { get; set; } = string.Empty;
    public string NativeCurrency { get; set; } = string.Empty;

    public int UnitId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public string UnitType { get; set; } = string.Empty;
    public decimal AskingRent { get; set; }

    public string ApplicantFirstName { get; set; } = string.Empty;
    public string ApplicantLastName { get; set; } = string.Empty;
    public string ApplicantFullName => $"{ApplicantFirstName} {ApplicantLastName}".Trim();
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;

    public EmploymentStatus EmploymentStatus { get; set; }
    public string? EmployerName { get; set; }
    public string? JobTitle { get; set; }
    public decimal AnnualIncome { get; set; }

    public DateTime PreferredMoveInDate { get; set; }
    public int LeaseTermMonths { get; set; }

    public ApplicationStatus Status { get; set; }
    public string? ReviewNotes { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime? ReviewedDate { get; set; }

    public int? GeneratedTenantId { get; set; }
    public int? GeneratedLeaseId { get; set; }
    public DateTime CreatedDate { get; set; }
}
