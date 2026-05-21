namespace Application.DTOs;

using Domain.Enums;
using System.ComponentModel.DataAnnotations;


public class ConstructionStageDto
{
    public int Id { get; set; }
    public int HouseProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Order { get; set; }
    public ConstructionStageStatus Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int ProgressPercent { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateConstructionStageDto : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int HouseProjectId { get; set; }

    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Range(0, int.MaxValue)]
    public int Order { get; set; }
    public ConstructionStageStatus Status { get; set; } = ConstructionStageStatus.NotStarted;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    [Range(0, 100)]
    public int ProgressPercent { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.HasValue && EndDate.HasValue && EndDate < StartDate)
        {
            yield return new ValidationResult(
                "End date must be greater than or equal to start date.",
                [nameof(EndDate)]);
        }
    }
}

public class UpdateConstructionStageDto : CreateConstructionStageDto;
