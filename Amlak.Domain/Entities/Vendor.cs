using Amlak.Domain.Common;

namespace Amlak.Domain.Entities;

public class Vendor : BaseModel
{
    public string CompanyName { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public VendorSpecialty Specialty { get; set; } = VendorSpecialty.GeneralContractor;
    public decimal Rating { get; set; } = 5.0m;
    public bool IsActive { get; set; } = true;
    public string? Address { get; set; }
    public string? TaxNumber { get; set; }
    public string? Notes { get; set; }
}
