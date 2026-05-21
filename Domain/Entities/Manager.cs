using Domain.Common;

namespace Domain.Entities;

public class Manager : BaseEntity
{
    public int ApplicationUserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ApplicationUser? ApplicationUser { get; set; }
    public ICollection<HouseProject> HouseProjects { get; set; } = new List<HouseProject>();
    public ICollection<TaskItem> TaskItems { get; set; } = new List<TaskItem>();
}
