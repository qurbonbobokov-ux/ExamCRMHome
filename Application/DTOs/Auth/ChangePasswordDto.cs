using Application.Validation;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Auth;

public class ChangePasswordDto : IValidatableObject
{
    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [StrongPassword]
    public string NewPassword { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.Equals(CurrentPassword, NewPassword, StringComparison.Ordinal))
        {
            yield return new ValidationResult(
                "New password must be different from current password.",
                [nameof(NewPassword)]);
        }
    }
}
