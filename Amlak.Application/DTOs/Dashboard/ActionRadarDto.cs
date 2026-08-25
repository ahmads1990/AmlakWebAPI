namespace Amlak.Application.DTOs.Dashboard;

public class ActionRadarDto
{
    public int OverduePaymentsCount { get; set; }
    public decimal OverduePaymentsTotalUSD { get; set; }
    public List<OverduePaymentRadarItemDto> OverduePayments { get; set; } = new();

    public int ExpiringLeases30DaysCount { get; set; }
    public int ExpiringLeases60DaysCount { get; set; }
    public List<ExpiringLeaseRadarItemDto> ExpiringLeases { get; set; } = new();

    public int EmergencyTicketsCount { get; set; }
    public int UnassignedTicketsCount { get; set; }
    public List<UrgentTicketRadarItemDto> UrgentTickets { get; set; } = new();

    public int TurnoverUnitsCount { get; set; }
    public int VacantUnitsCount { get; set; }
}

public class OverduePaymentRadarItemDto
{
    public int PaymentId { get; set; }
    public int LeaseId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public string UnitNumber { get; set; } = string.Empty;
    public string TenantName { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public int DaysOverdue { get; set; }
    public decimal BalanceNative { get; set; }
    public string NativeCurrency { get; set; } = string.Empty;
    public decimal BalanceUSD { get; set; }
}

public class ExpiringLeaseRadarItemDto
{
    public int LeaseId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public string UnitNumber { get; set; } = string.Empty;
    public string TenantName { get; set; } = string.Empty;
    public DateTime EndDate { get; set; }
    public int DaysRemaining { get; set; }
    public decimal MonthlyRentNative { get; set; }
    public string NativeCurrency { get; set; } = string.Empty;
}

public class UrgentTicketRadarItemDto
{
    public int TicketId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public string? UnitNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public bool IsUnassigned => string.IsNullOrEmpty(AssignedVendorName);
    public string? AssignedVendorName { get; set; }
    public DateTime CreatedDate { get; set; }
}
