namespace Amlak.API.Models.Responses;

public class PaginatedResponse<T> : ApiResponse<IReadOnlyList<T>>
{
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;

    public PaginatedResponse(IReadOnlyList<T> items, int totalCount, int pageIndex, int pageSize)
    {
        Data = items;
        TotalCount = totalCount;
        PageIndex = pageIndex;
        PageSize = pageSize;
        Success = true;
        Message = "Success";
        ErrorCode = ApiErrorCode.None;
    }
}
