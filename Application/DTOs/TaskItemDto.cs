namespace Application.DTOs;

using Domain.Enums;
using System.ComponentModel.DataAnnotations;


public class TaskItemDto
{
    public int Id { get; set; }
    public int HouseProjectId { get; set; }
    public int? ManagerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskPriority Priority { get; set; }
    public TaskItemStatus Status { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateTaskItemDto
{
    [Range(1, int.MaxValue)]
    public int HouseProjectId { get; set; }

    [Range(1, int.MaxValue)]
    public int? ManagerId { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? Description { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;
    public DateTime? DueDate { get; set; }
}

public class UpdateTaskItemDto : CreateTaskItemDto;
