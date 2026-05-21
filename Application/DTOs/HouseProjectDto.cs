namespace Application.DTOs;

using Domain.Enums;
using System.ComponentModel.DataAnnotations;


public class HouseProjectDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int? ManagerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Location { get; set; } = string.Empty;
    public HouseType HouseType { get; set; }
    public HouseProjectStatus Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? Deadline { get; set; }
    public DateTime? CompletedDate { get; set; }
    public decimal EstimatedBudget { get; set; }
    public decimal ActualCost { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string? ManagerName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class HouseProjectDetailsDto : HouseProjectDto
{
    public List<HouseDto> Houses { get; set; } = new();
    public List<ConstructionStageDto> ConstructionStages { get; set; } = new();
    public List<TaskItemDto> TaskItems { get; set; } = new();
    public List<PaymentDto> Payments { get; set; } = new();
    public List<DocumentDto> Documents { get; set; } = new();
}

public class CreateHouseProjectDto : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int ClientId { get; set; }

    [Range(1, int.MaxValue)]
    public int? ManagerId { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? Description { get; set; }

    [Required]
    [StringLength(300, MinimumLength = 3)]
    public string Location { get; set; } = string.Empty;
    public HouseType HouseType { get; set; }
    public HouseProjectStatus Status { get; set; } = HouseProjectStatus.Planning;
    public DateTime? StartDate { get; set; }
    public DateTime? Deadline { get; set; }
    public DateTime? CompletedDate { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal EstimatedBudget { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal ActualCost { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Deadline.HasValue && StartDate.HasValue && Deadline < StartDate)
        {
            yield return new ValidationResult(
                "Deadline must be greater than or equal to start date.",
                [nameof(Deadline)]);
        }

        if (CompletedDate.HasValue && StartDate.HasValue && CompletedDate < StartDate)
        {
            yield return new ValidationResult(
                "Completed date must be greater than or equal to start date.",
                [nameof(CompletedDate)]);
        }
    }
}

public class UpdateHouseProjectDto : CreateHouseProjectDto;
