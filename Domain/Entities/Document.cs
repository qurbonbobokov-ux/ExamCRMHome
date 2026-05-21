using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public class Document : BaseEntity
{
    public int HouseProjectId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public DocumentType DocumentType { get; set; }
    public DateTime UploadedAt { get; set; }

    public HouseProject? HouseProject { get; set; }
}
