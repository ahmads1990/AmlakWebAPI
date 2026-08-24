using Amlak.Application.DTOs.Vendors;

namespace Amlak.Application.Interfaces;

public interface IVendorService
{
    Task<(IEnumerable<VendorDto> Data, int TotalCount)> GetVendorsAsync(ListVendorsDto dto, CancellationToken cancellationToken = default);
    Task<(VendorOperationResult Result, VendorDto? Data)> GetVendorByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(VendorOperationResult Result, int Id)> CreateVendorAsync(CreateVendorDto dto, CancellationToken cancellationToken = default);
    Task<VendorOperationResult> UpdateVendorAsync(int id, UpdateVendorDto dto, CancellationToken cancellationToken = default);
    Task<VendorOperationResult> DeleteVendorAsync(int id, CancellationToken cancellationToken = default);
}
