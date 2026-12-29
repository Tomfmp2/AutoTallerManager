using Microsoft.EntityFrameworkCore;

namespace Application.Common;

/// <summary>Página pedida, con límites para que nadie traiga la tabla entera.</summary>
public abstract class PagedQuery
{
    private const int MaxPageSize = 100;

    private int _pageNumber = 1;
    private int _pageSize = 10;

    public int PageNumber { get => _pageNumber; set => _pageNumber = Math.Max(value, 1); }
    public int PageSize { get => _pageSize; set => _pageSize = Math.Clamp(value, 1, MaxPageSize); }
}

public static class PagedQueryExtensions
{
    /// <summary>La consulta debe venir ordenada.</summary>
    public static async Task<PagedResult<T>> ToPageAsync<T>(
        this IQueryable<T> query, PagedQuery page, CancellationToken cancellationToken)
    {
        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page.PageNumber - 1) * page.PageSize).Take(page.PageSize).ToListAsync(cancellationToken);
        return new PagedResult<T>(items, total, page.PageNumber, page.PageSize);
    }
}
