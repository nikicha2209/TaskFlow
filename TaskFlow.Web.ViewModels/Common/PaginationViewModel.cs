using TaskFlow.Web.ViewModels.Common.Constants;

namespace TaskFlow.Web.ViewModels.Common;

public class PaginationViewModel
{
    public int CurrentPage { get; init; } = 1;

    public int PageSize { get; init; } = PaginationConstants.DefaultPageSize;

    public int TotalItems { get; init; }

    public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);

    public bool HasPreviousPage => CurrentPage > 1;

    public bool HasNextPage => CurrentPage < TotalPages;

    public int FirstItemNumber => TotalItems == 0 ? 0 : ((CurrentPage - 1) * PageSize) + 1;

    public int LastItemNumber => Math.Min(CurrentPage * PageSize, TotalItems);

    public static PaginationViewModel Create(int totalItems, int requestedPage)
    {
        int totalPages = (int)Math.Ceiling(totalItems / (double)PaginationConstants.DefaultPageSize);
        int currentPage = totalPages == 0 ? 1 : Math.Clamp(requestedPage, 1, totalPages);

        return new PaginationViewModel
        {
            CurrentPage = currentPage,
            TotalItems = totalItems
        };
    }
}
