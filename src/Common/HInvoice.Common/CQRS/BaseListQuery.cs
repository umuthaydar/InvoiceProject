using HInvoice.Common.Pagination;

namespace HInvoice.Common.CQRS;

public abstract record BaseListQuery<TResponse> : IQuery<PaginatedList<TResponse>>
{
    private int _pageNumber = 1;
    private int _pageSize = 10;

    protected virtual int MaxPageSize => 100;

    public int PageNumber
    {
        get => _pageNumber;
        init => _pageNumber = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = value < 1 
            ? 10 
            : value > MaxPageSize ? MaxPageSize : value;
    }

    public string? SortBy { get; init; }
    public bool SortDescending { get; init; }
    public string? SearchText { get; init; }

    public int Skip => (PageNumber - 1) * PageSize;
    public int Take => PageSize;

    public bool HasSorting => !string.IsNullOrWhiteSpace(SortBy);
    public bool HasSearch => !string.IsNullOrWhiteSpace(SearchText);
}
