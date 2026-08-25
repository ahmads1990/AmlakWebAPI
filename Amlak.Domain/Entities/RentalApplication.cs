using Amlak.Domain.Common;

namespace Amlak.Domain.Entities;

public class RentalApplication : BaseModel
{
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;

    public int UnitId { get; set; }
    public Unit Unit { get; set; } = null!;

    public string ApplicantFirstName { get; set; } = string.Empty;
    public string ApplicantLastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;

    public EmploymentStatus EmploymentStatus { get; set; } = EmploymentStatus.Employed;
    public string? EmployerName { get; set; }
    public string? JobTitle { get; set; }
    public decimal AnnualIncome { get; set; }

    public DateTime PreferredMoveInDate { get; set; }
    public int LeaseTermMonths { get; set; } = 12;

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public string? ReviewNotes { get; set; }
    public string? RejectionReason { get; set; }
    public int? ReviewedByUserId { get; set; }
    public DateTime? ReviewedDate { get; set; }

    public int? GeneratedTenantId { get; set; }
    public Tenant? GeneratedTenant { get; set; }

    public int? GeneratedLeaseId { get; set; }
    public Lease? GeneratedLease { get; set; }
}
