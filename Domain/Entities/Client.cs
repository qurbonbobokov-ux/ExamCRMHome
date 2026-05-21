namespace Domain.Entities;

using Domain.Common;
using Domain.Enums;


public class Client : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? Notes { get; set; }
    public ClientStatus Status { get; set; } = ClientStatus.New;

    public ICollection<HouseProject> HouseProjects { get; set; } = new List<HouseProject>();
}
