namespace Domain.Responses;

public class PaginatedResponse<T>
{
    public List<T> Data { get; set; } = default!;
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public bool HasNextPage => Page * PageSize < Total;
    public bool HasPreviousPage => Page > 1;


    public static PaginatedResponse<T> Create(IQueryable<T> query, int page, int pageSize)
    {
        var total = query.Count();
        return new PaginatedResponse<T>
        {
            Data = [.. query.Skip((page - 1) * pageSize).Take(pageSize)],
            Total = total,
            Page = page,
            PageSize = pageSize
        };
    }
}
