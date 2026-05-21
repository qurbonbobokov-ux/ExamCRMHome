namespace Application.Models;

using Domain.Enums;
using System.ComponentModel.DataAnnotations;

public class ClientFilter : IValidatableObject
{
    public ClientStatus? Status { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CreatedDateFrom.HasValue && CreatedDateTo.HasValue && CreatedDateTo < CreatedDateFrom)
        {
            yield return new ValidationResult(
                "CreatedDateTo must be greater than or equal to CreatedDateFrom.",
                [nameof(CreatedDateTo)]);
        }
    }
}

public class HouseProjectFilter : IValidatableObject
{
    public HouseProjectStatus? Status { get; set; }

    [Range(1, int.MaxValue)]
    public int? ManagerId { get; set; }

    [Range(1, int.MaxValue)]
    public int? ClientId { get; set; }
    public HouseType? HouseType { get; set; }
    public decimal? MinBudget { get; set; }
    public decimal? MaxBudget { get; set; }
    public DateTime? StartDateFrom { get; set; }
    public DateTime? StartDateTo { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MinBudget.HasValue && MaxBudget.HasValue && MaxBudget < MinBudget)
        {
            yield return new ValidationResult(
                "MaxBudget must be greater than or equal to MinBudget.",
                [nameof(MaxBudget)]);
        }

        if (StartDateFrom.HasValue && StartDateTo.HasValue && StartDateTo < StartDateFrom)
        {
            yield return new ValidationResult(
                "StartDateTo must be greater than or equal to StartDateFrom.",
                [nameof(StartDateTo)]);
        }
    }
}

public class PaymentFilter : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int? ProjectId { get; set; }
    public PaymentStatus? Status { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateFrom.HasValue && DateTo.HasValue && DateTo < DateFrom)
        {
            yield return new ValidationResult(
                "DateTo must be greater than or equal to DateFrom.",
                [nameof(DateTo)]);
        }

        if (MinAmount.HasValue && MaxAmount.HasValue && MaxAmount < MinAmount)
        {
            yield return new ValidationResult(
                "MaxAmount must be greater than or equal to MinAmount.",
                [nameof(MaxAmount)]);
        }
    }
}
