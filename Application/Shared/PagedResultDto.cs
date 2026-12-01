namespace Application.Shared;

public sealed record PagedResultDto<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int Size)
{
    private int TotalPages => (int)Math.Ceiling((double)TotalCount / Size);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}
