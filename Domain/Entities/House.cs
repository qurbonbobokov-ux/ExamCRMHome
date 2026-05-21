using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public class House : BaseEntity
{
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

    public HouseProject? HouseProject { get; set; }
}
