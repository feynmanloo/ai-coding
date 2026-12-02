namespace AdminCli.Core.Paging;

/// <summary>Result of following a cursor: collected items and the cursor to resume from (null when exhausted).</summary>
public sealed record PagedResult<TItem>(List<TItem> Items, string? NextToken);

/// <summary>Follows <c>nextToken</c>-style cursors (Qoder). AutoSDK does not generate paging loops for these APIs.</summary>
public static class CursorPager
{
    /// <summary>Hard stop against servers that keep returning cursors.</summary>
    public const int MaxPages = 10_000;

    /// <summary>
    /// Fetches pages until the cursor is exhausted. With <paramref name="maxItems"/>, stops at the end of the page on
    /// which the limit is reached (a cursor cannot resume mid-page), so the result may slightly exceed the limit but
    /// the returned <see cref="PagedResult{TItem}.NextToken"/> is always exact.
    /// </summary>
    public static async Task<PagedResult<TItem>> CollectAsync<TPage, TItem>(
        Func<string?, CancellationToken, Task<TPage>> fetchPage,
        Func<TPage, IEnumerable<TItem>?> getItems,
        Func<TPage, string?> getNextToken,
        string? startToken = null,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        if (maxItems is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxItems), "--max-items 必须为正整数。");
        }

        var items = new List<TItem>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var token = startToken;
        for (var page = 0; page < MaxPages; page++)
        {
            var response = await fetchPage(token, cancellationToken).ConfigureAwait(false);
            items.AddRange(getItems(response) ?? []);

            var next = getNextToken(response);
            if (string.IsNullOrEmpty(next) || !seen.Add(next))
            {
                return new PagedResult<TItem>(items, null);
            }
            if (maxItems is { } max && items.Count >= max)
            {
                return new PagedResult<TItem>(items, next);
            }
            token = next;
        }
        throw new InvalidOperationException($"分页超过 {MaxPages} 页仍未结束，已停止。");
    }
}
