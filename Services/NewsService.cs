using AkaPage.Models;

namespace AkaPage.Services;

public class NewsService
{
    private readonly List<NewsArticle> _articles =
    [
        new()
        {
            Id = 1,
            Title =
                "SF Aprobace",
            Content =
                @"
                    Tento vikend mame na HM aprobace, teste sa, stavte sa, tieto veci!
                ",
            Author = "Jane Smith",
            PublishedAt = DateTime.UtcNow.AddHours(-2),
            Category = "Technology",
            ImageUrl =
                "https://picsum.photos/seed/blazor/800/400",
            Likes = 42,
        },

        new()
        {
            Id = 2,
            Title =
                "MudBlazor 8.0 Introduces New Data Grid "
                + "Features",
            Content =
                "The popular MudBlazor component library has "
                + "released version 8.0 featuring a completely "
                + "rewritten DataGrid with virtual scrolling, "
                + "column resizing, and built-in export.",
            Author = "John Doe",
            PublishedAt = DateTime.UtcNow.AddHours(-5),
            Category = "Open Source",
            ImageUrl =
                "https://picsum.photos/seed/mudblazor/800/400",
            Likes = 28,
        },

        new()
        {
            Id = 3,
            Title =
                "C# 13 Pattern Matching Enhancements Deep Dive",
            Content =
                "A comprehensive look at the new pattern matching "
                + "capabilities in C# 13, including list patterns, "
                + "slice patterns, and the new combinators that "
                + "make complex matching more readable.",
            Author = "Alice Johnson",
            PublishedAt = DateTime.UtcNow.AddDays(-1),
            Category = "Programming",
            Likes = 35,
        },

        new()
        {
            Id = 4,
            Title =
                "WebAssembly Gains Traction in Enterprise Apps",
            Content =
                "More Fortune 500 companies are adopting "
                + "WebAssembly for internal tools and "
                + "customer-facing applications. Blazor WASM "
                + "leads the charge in the .NET ecosystem.",
            Author = "Bob Williams",
            PublishedAt = DateTime.UtcNow.AddDays(-2),
            Category = "Industry",
            Likes = 19,
        }

    ];
    private int _nextId = 5;
    private readonly Lock _lock = new();

    public Task<List<NewsArticle>> GetArticlesAsync(
        string? category = null
    )
    {
        lock (_lock)
        {
            var query = _articles.AsEnumerable();

            if (
                !string.IsNullOrEmpty(category)
                && category != "All"
            )
            {
                query = query.Where(a => a.Category == category);
            }

            return Task.FromResult(
                query
                    .OrderByDescending(a => a.PublishedAt)
                    .ToList()
            );
        }
    }

    public Task<NewsArticle> CreateArticleAsync(
        NewsArticle article
    )
    {
        lock (_lock)
        {
            article.Id = _nextId++;
            article.PublishedAt = DateTime.UtcNow;
            _articles.Add(article);
            return Task.FromResult(article);
        }
    }

    public Task<bool> LikeArticleAsync(int id)
    {
        lock (_lock)
        {
            var article = _articles.FirstOrDefault(
                a => a.Id == id
            );
            if (article is null) return Task.FromResult(false);
            article.Likes++;
            return Task.FromResult(true);
        }
    }

    public Task<bool> DeleteArticleAsync(int id)
    {
        lock (_lock)
        {
            var article = _articles.FirstOrDefault(
                a => a.Id == id
            );
            if (article is null) return Task.FromResult(false);
            _articles.Remove(article);
            return Task.FromResult(true);
        }
    }

    public Task<List<string>> GetCategoriesAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(
                _articles
                    .Select(a => a.Category)
                    .Distinct()
                    .ToList()
            );
        }
    }
}