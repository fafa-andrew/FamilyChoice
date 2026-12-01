using Application.Shared;
using X.PagedList;

namespace Shared;

public static class PagedExtensions
{
    public static IPagedList<T> ToPagedList<T>(this PagedResultDto<T> r)
        => new StaticPagedList<T>(r.Items, r.Page, r.Size, r.TotalCount);
}