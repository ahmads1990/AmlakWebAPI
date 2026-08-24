using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Tenants;

public class ListTenantsDto : BasePaginatedDto
{
    public TenantStatus? Status { get; set; }
}
