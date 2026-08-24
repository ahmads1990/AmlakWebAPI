using Amlak.Domain.Common;

namespace Amlak.Domain.Entities;

public class Tenant : BaseModel
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    public TenantStatus Status { get; set; } = TenantStatus.Active;
    public string? Notes { get; set; }

    public ICollection<Lease> Leases { get; set; } = new List<Lease>();
}
