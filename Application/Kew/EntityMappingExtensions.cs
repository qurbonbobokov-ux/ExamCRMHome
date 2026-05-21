namespace Application.Kew;
using Application.DTOs;
using Domain.Entities;

public static class EntityMappingExtensions
{
    
    public static ClientDto ToDto(this Client entity) =>
        new()
        {
            Id = entity.Id,
            FullName = entity.FullName,
            Phone = entity.Phone,
            Email = entity.Email,
            Address = entity.Address,
            Notes = entity.Notes,
            Status = entity.Status,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };

    public static ManagerDto ToDto(this Manager entity) =>
        new()
        {
            Id = entity.Id,
            ApplicationUserId = entity.ApplicationUserId,
            FullName = entity.FullName,
            Phone = entity.Phone,
            Email = entity.Email,
            Position = entity.Position,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };

    public static HouseProjectDto ToDto(this HouseProject entity) =>
        new()
        {
            Id = entity.Id,
            ClientId = entity.ClientId,
            ManagerId = entity.ManagerId,
            Title = entity.Title,
            Description = entity.Description,
            Location = entity.Location,
            HouseType = entity.HouseType,
            Status = entity.Status,
            StartDate = entity.StartDate,
            Deadline = entity.Deadline,
            CompletedDate = entity.CompletedDate,
            EstimatedBudget = entity.EstimatedBudget,
            ActualCost = entity.ActualCost,
            ClientName = entity.Client?.FullName ?? string.Empty,
            ManagerName = entity.Manager?.FullName,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };

    public static HouseProjectDetailsDto ToDetailsDto(this HouseProject entity) =>
        new()
        {
            Id = entity.Id,
            ClientId = entity.ClientId,
            ManagerId = entity.ManagerId,
            Title = entity.Title,
            Description = entity.Description,
            Location = entity.Location,
            HouseType = entity.HouseType,
            Status = entity.Status,
            StartDate = entity.StartDate,
            Deadline = entity.Deadline,
            CompletedDate = entity.CompletedDate,
            EstimatedBudget = entity.EstimatedBudget,
            ActualCost = entity.ActualCost,
            ClientName = entity.Client?.FullName ?? string.Empty,
            ManagerName = entity.Manager?.FullName,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            Houses = entity.Houses.Select(ToDto).ToList(),
            ConstructionStages = entity.ConstructionStages.OrderBy(x => x.Order).Select(ToDto).ToList(),
            TaskItems = entity.TaskItems.Select(ToDto).ToList(),
            Payments = entity.Payments.Select(ToDto).ToList(),
            Documents = entity.Documents.Select(ToDto).ToList()
        };

    public static HouseDto ToDto(this House entity) =>
        new()
        {
            Id = entity.Id,
            HouseProjectId = entity.HouseProjectId,
            TotalArea = entity.TotalArea,
            FloorCount = entity.FloorCount,
            RoomCount = entity.RoomCount,
            BathroomCount = entity.BathroomCount,
            Garage = entity.Garage,
            Basement = entity.Basement,
            MaterialType = entity.MaterialType,
            RoofType = entity.RoofType,
            FoundationType = entity.FoundationType,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };

    public static ConstructionStageDto ToDto(this ConstructionStage entity) =>
        new()
        {
            Id = entity.Id,
            HouseProjectId = entity.HouseProjectId,
            Name = entity.Name,
            Description = entity.Description,
            Order = entity.Order,
            Status = entity.Status,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            ProgressPercent = entity.ProgressPercent,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };

    public static TaskItemDto ToDto(this TaskItem entity) =>
        new()
        {
            Id = entity.Id,
            HouseProjectId = entity.HouseProjectId,
            ManagerId = entity.ManagerId,
            Title = entity.Title,
            Description = entity.Description,
            Priority = entity.Priority,
            Status = entity.Status,
            DueDate = entity.DueDate,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };

    public static PaymentDto ToDto(this Payment entity) =>
        new()
        {
            Id = entity.Id,
            HouseProjectId = entity.HouseProjectId,
            Amount = entity.Amount,
            PaymentDate = entity.PaymentDate,
            PaymentMethod = entity.PaymentMethod,
            Status = entity.Status,
            Comment = entity.Comment,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };

    public static DocumentDto ToDto(this Document entity) =>
        new()
        {
            Id = entity.Id,
            HouseProjectId = entity.HouseProjectId,
            FileName = entity.FileName,
            FilePath = entity.FilePath,
            DocumentType = entity.DocumentType,
            UploadedAt = entity.UploadedAt,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
}
