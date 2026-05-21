namespace Application.DTOs;

using Domain.Enums;
using System.ComponentModel.DataAnnotations;


public class DocumentDto
{
    public int Id { get; set; }
    public int HouseProjectId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public DocumentType DocumentType { get; set; }
    public DateTime UploadedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateDocumentDto
{
    [Range(1, int.MaxValue)]
    public int HouseProjectId { get; set; }

    [Required]
    [StringLength(255, MinimumLength = 1)]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [StringLength(1024, MinimumLength = 1)]
    public string FilePath { get; set; } = string.Empty;
    public DocumentType DocumentType { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}

public class UpdateDocumentDto : CreateDocumentDto;
