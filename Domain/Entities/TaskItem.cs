using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public class TaskItem : BaseEntity
{
    public int HouseProjectId { get; set; }
    public int? ManagerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;
    public DateTime? DueDate { get; set; }

    public HouseProject? HouseProject { get; set; }
    public Manager? Manager { get; set; }
}
