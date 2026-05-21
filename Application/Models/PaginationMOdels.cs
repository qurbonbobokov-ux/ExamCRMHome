using System.ComponentModel.DataAnnotations;

namespace Application.Models;


public class PaginationParams
{
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 200)]
    public int PageSize { get; set; } = 10;

    [StringLength(200)]
    public string? Search { get; set; }

    [StringLength(100)]
    public string? SortBy { get; set; }
    public bool IsDescending { get; set; }
}

public class PagedResponse<T>
{
    public List<T> Items { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public bool HasPrevious => PageNumber > 1;
    public bool HasNext => PageNumber < TotalPages;
}
