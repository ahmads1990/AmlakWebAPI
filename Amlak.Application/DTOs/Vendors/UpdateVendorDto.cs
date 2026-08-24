using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Vendors;

public class UpdateVendorDto
{
    public string CompanyName { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public VendorSpecialty Specialty { get; set; }
    public decimal Rating { get; set; }
    public bool IsActive { get; set; }
    public string? Address { get; set; }
    public string? TaxNumber { get; set; }
    public string? Notes { get; set; }
}
