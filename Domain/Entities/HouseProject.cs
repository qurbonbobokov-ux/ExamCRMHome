namespace Domain.Entities;

using Domain.Common;
using Domain.Enums;


public class HouseProject : BaseEntity
{
    public int ClientId { get; set; }
    public int? ManagerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Location { get; set; } = string.Empty;
    public HouseType HouseType { get; set; }
    public HouseProjectStatus Status { get; set; } = HouseProjectStatus.Planning;
    public DateTime? StartDate { get; set; }
    public DateTime? Deadline { get; set; }
    public DateTime? CompletedDate { get; set; }
    public decimal EstimatedBudget { get; set; }
    public decimal ActualCost { get; set; }

    public Client? Client { get; set; }
    public Manager? Manager { get; set; }
    public ICollection<House> Houses { get; set; } = new List<House>();
    public ICollection<ConstructionStage> ConstructionStages { get; set; } = new List<ConstructionStage>();
    public ICollection<TaskItem> TaskItems { get; set; } = new List<TaskItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
