namespace Amlak.Application.DTOs;

public class BasePaginatedDto
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public string? OrderBy { get; set; }
    public SortingDirection SortDirection { get; set; } = SortingDirection.Ascending;
}
