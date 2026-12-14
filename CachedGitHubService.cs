using CvSite.Service;
using CvSite.Service.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CvSite.Api;

public class CachedGitHubService : IGitHubService
{
    private const string PortfolioCacheKey = "portfolio";

    private readonly IGitHubService _inner;
    private readonly IMemoryCache _cache;

    public CachedGitHubService(IGitHubService inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    // מעטפת לנתונים ב-Cache: הנתונים + זמן השליפה
    private class CachedPortfolio
    {
        public List<RepositoryInfo> Data { get; init; } = new();
        public DateTimeOffset FetchedAt { get; init; }
    }

    public async Task<List<RepositoryInfo>> GetPortfolioAsync()
    {
        // 1. מתי הייתה הפעולה האחרונה ב-GitHub
        var lastActivity = await _inner.GetLastUserActivityAsync();

        if (_cache.TryGetValue(PortfolioCacheKey, out CachedPortfolio? cached) && cached is not null)
        {
            bool noNewActivity = lastActivity is null
                              || lastActivity <= cached.FetchedAt;

            if (noNewActivity)
            {
                return cached.Data; // המידע טרי - מחזירים מה-Cache
            }

            _cache.Remove(PortfolioCacheKey); // היה עדכון - מנקים
        }

        var portfolio = await _inner.GetPortfolioAsync();

        _cache.Set(PortfolioCacheKey, new CachedPortfolio
        {
            Data = portfolio,
            FetchedAt = DateTimeOffset.UtcNow
        },
        new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromHours(1))); // רשת ביטחון

        return portfolio;
    }

    public Task<List<RepositoryInfo>> SearchRepositoriesAsync(
        string? repoName, string? language, string? userName)
        => _inner.SearchRepositoriesAsync(repoName, language, userName);

    public Task<DateTimeOffset?> GetLastUserActivityAsync()
        => _inner.GetLastUserActivityAsync();
}
