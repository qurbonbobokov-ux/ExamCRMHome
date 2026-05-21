namespace Domain.Entities;
using Domain.Common;
using Domain.Constants;
using Microsoft.AspNetCore.Identity;

public class ApplicationUser : IdentityUser<int>, IAuditableEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = RoleConstants.User;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public Manager? ManagerProfile { get; set; }
}
