using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Vendors;

public class ListVendorsDto : BasePaginatedDto
{
    public VendorSpecialty? Specialty { get; set; }
    public bool? IsActive { get; set; }
    public decimal? MinRating { get; set; }
}
