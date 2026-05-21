namespace Application.DTOs;


public class DashboardStatsDto
{
    public int TotalClients { get; set; }
    public int ActiveClients { get; set; }
    public int TotalProjects { get; set; }
    public int ActiveProjects { get; set; }
    public int CompletedProjects { get; set; }
    public decimal TotalEstimatedBudget { get; set; }
    public decimal TotalActualCost { get; set; }
    public decimal TotalPaidPayments { get; set; }
    public decimal PendingPayments { get; set; }
    public int DelayedStagesCount { get; set; }
    public int TasksDueSoon { get; set; }
}

