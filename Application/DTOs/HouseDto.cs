namespace Application.DTOs;

using Domain.Enums;
using System.ComponentModel.DataAnnotations;


public class HouseDto
{
    public int Id { get; set; }
    public int HouseProjectId { get; set; }
    public decimal TotalArea { get; set; }
    public int FloorCount { get; set; }
    public int RoomCount { get; set; }
    public int BathroomCount { get; set; }
    public bool Garage { get; set; }
    public bool Basement { get; set; }
    public MaterialType MaterialType { get; set; }
    public string RoofType { get; set; } = string.Empty;
    public string FoundationType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateHouseDto
{
    [Range(1, int.MaxValue)]
    public int HouseProjectId { get; set; }

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public decimal TotalArea { get; set; }

    [Range(1, 100)]
    public int FloorCount { get; set; }

    [Range(0, 1000)]
    public int RoomCount { get; set; }

    [Range(0, 100)]
    public int BathroomCount { get; set; }
    public bool Garage { get; set; }
    public bool Basement { get; set; }
    public MaterialType MaterialType { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string RoofType { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string FoundationType { get; set; } = string.Empty;
}

public class UpdateHouseDto : CreateHouseDto;
