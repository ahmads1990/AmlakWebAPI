using Amlak.Application.DTOs.Properties;

namespace Amlak.Application.Interfaces;

public interface IPropertyService
{
    Task<(IEnumerable<PropertyDto> Data, int TotalCount)> GetPropertiesAsync(ListPropertiesDto dto, CancellationToken cancellationToken = default);
    Task<(PropertyOperationResult Result, PropertyDto? Data)> GetPropertyByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(PropertyOperationResult Result, int Id)> CreatePropertyAsync(CreatePropertyDto dto, CancellationToken cancellationToken = default);
    Task<PropertyOperationResult> UpdatePropertyAsync(UpdatePropertyDto dto, CancellationToken cancellationToken = default);
    Task<PropertyOperationResult> DeletePropertyAsync(int id, CancellationToken cancellationToken = default);
    Task<(PropertyOperationResult Result, PropertySummaryDto? Data)> GetPropertySummaryAsync(int id, CancellationToken cancellationToken = default);
}
