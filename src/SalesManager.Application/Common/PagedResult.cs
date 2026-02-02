namespace SalesManager.Application.Common;

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => CurrentPage > 1;
    public bool HasNext => CurrentPage < TotalPages;

    public PagedResult()
    {
    }

    public PagedResult(IEnumerable<T> items, int count, int currentPage, int pageSize)
    {
        Items = items;
        TotalCount = count;
        CurrentPage = currentPage;
        PageSize = pageSize;
    }
}
