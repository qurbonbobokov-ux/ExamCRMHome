namespace Application.DTOs;

using Domain.Enums;
using System.ComponentModel.DataAnnotations;


public class PaymentDto
{
    public int Id { get; set; }
    public int HouseProjectId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus Status { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreatePaymentDto : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int HouseProjectId { get; set; }

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    [StringLength(2000)]
    public string? Comment { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PaymentDate == default)
        {
            yield return new ValidationResult(
                "Payment date is required.",
                [nameof(PaymentDate)]);
        }
    }
}

public class UpdatePaymentDto : CreatePaymentDto;
