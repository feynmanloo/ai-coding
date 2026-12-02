namespace AdminCli.Core.Paging;

/// <summary>Follows page-number pagination (page / page_size). Stops on an empty or short page, or at totalPages.</summary>
public static class PageNumberPager
{
    public const int MaxPages = 10_000;

    /// <summary>
    /// Fetches pages starting at <paramref name="startPage"/>. With <paramref name="maxItems"/>, stops at the end of
    /// the page on which the limit is reached (whole pages only, consistent with <see cref="CursorPager"/>).
    /// </summary>
    public static async Task<List<TItem>> CollectAsync<TPage, TItem>(
        Func<int, CancellationToken, Task<TPage>> fetchPage,
        Func<TPage, IEnumerable<TItem>?> getItems,
        int pageSize,
        Func<TPage, int?>? getTotalPages = null,
        int startPage = 1,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        if (maxItems is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxItems), "--max-items 必须为正整数。");
        }

        var items = new List<TItem>();
        for (var page = startPage; page < startPage + MaxPages; page++)
        {
            var response = await fetchPage(page, cancellationToken).ConfigureAwait(false);
            var pageItems = (getItems(response) ?? []).ToList();
            items.AddRange(pageItems);

            var totalPages = getTotalPages?.Invoke(response);
            var lastPage = pageItems.Count == 0 || (totalPages is { } total ? page >= total : pageItems.Count < pageSize);
            if (lastPage || (maxItems is { } max && items.Count >= max))
            {
                return items;
            }
        }
        throw new InvalidOperationException($"分页超过 {MaxPages} 页仍未结束，已停止。");
    }
}
