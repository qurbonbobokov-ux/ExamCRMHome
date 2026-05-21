namespace Domain.Entities;

using Domain.Common;
using Domain.Enums;


public class ConstructionStage : BaseEntity
{
    public int HouseProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Order { get; set; }
    public ConstructionStageStatus Status { get; set; } = ConstructionStageStatus.NotStarted;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int ProgressPercent { get; set; }

    public HouseProject? HouseProject { get; set; }
}
