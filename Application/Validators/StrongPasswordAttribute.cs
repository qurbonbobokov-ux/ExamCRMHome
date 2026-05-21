using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Application.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed partial class StrongPasswordAttribute : ValidationAttribute
{
    public StrongPasswordAttribute()
        : base("Password must be at least 8 characters and contain upper, lower, number, and special character.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is not string password)
        {
            return false;
        }

        return PasswordRegex().IsMatch(password);
    }

    [GeneratedRegex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\w\s]).{8,}$")]
    private static partial Regex PasswordRegex();
}
