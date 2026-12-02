using AdminCli.Core.Paging;

namespace AdminCli.Core.Tests;

public sealed class CursorPagerTests
{
    private sealed record Page(int[] Items, string? Next);

    private static Func<string?, CancellationToken, Task<Page>> Server(Dictionary<string, Page> pages, List<string?> calls) =>
        (token, _) => { calls.Add(token); return Task.FromResult(pages[token ?? ""]); };

    private static readonly Dictionary<string, Page> ThreePages = new()
    {
        [""] = new([1, 2], "t2"),
        ["t2"] = new([3, 4], "t3"),
        ["t3"] = new([5], null),
    };

    [Fact]
    public async Task FollowsCursorUntilExhausted()
    {
        var calls = new List<string?>();
        var result = await CursorPager.CollectAsync(Server(ThreePages, calls), p => p.Items, p => p.Next,
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal([1, 2, 3, 4, 5], result.Items);
        Assert.Null(result.NextToken);
        Assert.Equal([null, "t2", "t3"], calls);
    }

    [Fact]
    public async Task MaxItemsStopsAtPageBoundaryWithExactToken()
    {
        var calls = new List<string?>();
        var result = await CursorPager.CollectAsync(Server(ThreePages, calls), p => p.Items, p => p.Next, maxItems: 3,
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal([1, 2, 3, 4], result.Items);
        Assert.Equal("t3", result.NextToken);
    }

    [Fact]
    public async Task StartsFromGivenToken()
    {
        var calls = new List<string?>();
        var result = await CursorPager.CollectAsync(Server(ThreePages, calls), p => p.Items, p => p.Next, startToken: "t3",
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal([5], result.Items);
        Assert.Equal(["t3"], calls);
    }

    [Fact]
    public async Task StopsOnRepeatedToken()
    {
        var pages = new Dictionary<string, Page> { [""] = new([1], "loop"), ["loop"] = new([2], "loop") };
        var result = await CursorPager.CollectAsync(Server(pages, []), p => p.Items, p => p.Next,
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal([1, 2], result.Items);
        Assert.Null(result.NextToken);
    }

    [Fact]
    public async Task NullItemsAndEmptyTokenTreatedAsEnd()
    {
        var pages = new Dictionary<string, Page> { [""] = new(null!, "") };
        var result = await CursorPager.CollectAsync(Server(pages, []), p => p.Items, p => p.Next,
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.Empty(result.Items);
        Assert.Null(result.NextToken);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task RejectsNonPositiveMaxItems(int maxItems) =>
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            CursorPager.CollectAsync(Server(ThreePages, []), p => p.Items, p => p.Next, maxItems: maxItems,
                cancellationToken: TestContext.Current.CancellationToken));
}

public sealed class PageNumberPagerTests
{
    private static Func<int, CancellationToken, Task<int[]>> Server(int total, int pageSize, List<int> calls) =>
        (page, _) =>
        {
            calls.Add(page);
            return Task.FromResult(Enumerable.Range((page - 1) * pageSize + 1, pageSize).Where(i => i <= total).ToArray());
        };

    [Fact]
    public async Task StopsOnShortPage()
    {
        var calls = new List<int>();
        var items = await PageNumberPager.CollectAsync(Server(5, 2, calls), p => p, pageSize: 2,
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal([1, 2, 3, 4, 5], items);
        Assert.Equal([1, 2, 3], calls);
    }

    [Fact]
    public async Task StopsOnEmptyPageWhenTotalIsMultipleOfPageSize()
    {
        var calls = new List<int>();
        var items = await PageNumberPager.CollectAsync(Server(4, 2, calls), p => p, pageSize: 2,
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal([1, 2, 3, 4], items);
        Assert.Equal([1, 2, 3], calls);
    }

    [Fact]
    public async Task TotalPagesAvoidsExtraRequest()
    {
        var calls = new List<int>();
        var items = await PageNumberPager.CollectAsync(Server(4, 2, calls), p => p, pageSize: 2, getTotalPages: _ => 2,
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal([1, 2, 3, 4], items);
        Assert.Equal([1, 2], calls);
    }

    [Fact]
    public async Task MaxItemsAndStartPage()
    {
        var calls = new List<int>();
        var items = await PageNumberPager.CollectAsync(Server(10, 2, calls), p => p, pageSize: 2, startPage: 2, maxItems: 3,
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal([3, 4, 5, 6], items);
        Assert.Equal([2, 3], calls);
    }
}
