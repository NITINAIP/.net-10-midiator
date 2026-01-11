using top.carservices.Application.Common.Requests;

namespace top.carservices.Application.Common.Response;

public class PaginationResult
{
    public int Page { get; set; } = 1;
    public int Limit { get; set; } = 50;
    public int Offset => (Page - 1) * Limit;
}
public class SearchResult<T> : PaginationResult, ITotalSearch
where T : class, new()
{
    public int Total { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)Total / Limit);
    public T[] Data { get; set; } = [];

}