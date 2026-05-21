using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Users;

public class UpdateUserDto
{
    [StringLength(150, MinimumLength = 3)]
    public string? FullName { get; set; }

    [StringLength(100, MinimumLength = 3)]
    public string? UserName { get; set; }

    [EmailAddress]
    [StringLength(256)]
    public string? Email { get; set; }
}
