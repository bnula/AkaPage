using AkaPage.Models;

namespace AkaPage.Services;

public class LinkService
{
    private readonly List<SharedLink> _links =
    [
        new()
        {
            Id = 1,
            Title = "Awesome Blazor - Curated Resource List",
            Url =
                "https://github.com/AdrienTorris/awesome-blazor",
            Description =
                "A collection of awesome Blazor resources, "
                + "libraries, and tools curated by the community.",
            SharedBy = "DevUser42",
            SharedAt = DateTime.UtcNow.AddHours(-1),
            Votes = 15,
            Tags = new() { "blazor", "resources" },
        },

        new()
        {
            Id = 2,
            Title = "MudBlazor Documentation",
            Url = "https://mudblazor.com/docs/overview",
            Description =
                "Official MudBlazor docs with live examples "
                + "for every component.",
            SharedBy = "UIFanatic",
            SharedAt = DateTime.UtcNow.AddHours(-3),
            Votes = 22,
            Tags = new()
            {
                "mudblazor",
                "docs",
                "components",
            },
        },

        new()
        {
            Id = 3,
            Title = "Learn Blazor - Microsoft Learn Path",
            Url =
                "https://learn.microsoft.com/aspnet/core/blazor/",
            Description =
                "Free official Microsoft learning path for "
                + "Blazor development.",
            SharedBy = "LearnDaily",
            SharedAt = DateTime.UtcNow.AddDays(-1),
            Votes = 31,
            Tags = new()
            {
                "learning",
                "microsoft",
                "tutorial",
            },
        },

        new()
        {
            Id = 4,
            Title = ".NET Blog - Latest Announcements",
            Url = "https://devblogs.microsoft.com/dotnet/",
            Description =
                "Stay up to date with the latest .NET news.",
            SharedBy = "DotNetFan",
            SharedAt = DateTime.UtcNow.AddDays(-2),
            Votes = 18,
            Tags = ["dotnet", "blog", "news"],
        }

    ];
    private int _nextId = 5;
    private readonly Lock _lock = new();

    public Task<List<SharedLink>> GetLinksAsync(
        string? sortBy = null
    )
    {
        lock (_lock)
        {
            var query = _links.AsEnumerable();

            query = sortBy switch
            {
                "votes"
                    => query.OrderByDescending(l => l.Votes),
                "oldest" => query.OrderBy(l => l.SharedAt),
                _ => query.OrderByDescending(l => l.SharedAt),
            };

            return Task.FromResult(query.ToList());
        }
    }

    public Task<SharedLink> CreateLinkAsync(SharedLink link)
    {
        lock (_lock)
        {
            link.Id = _nextId++;
            link.SharedAt = DateTime.UtcNow;
            _links.Add(link);
            return Task.FromResult(link);
        }
    }

    public Task<bool> VoteLinkAsync(int id, int direction)
    {
        lock (_lock)
        {
            var link = _links.FirstOrDefault(l => l.Id == id);
            if (link is null) return Task.FromResult(false);
            link.Votes += direction;
            return Task.FromResult(true);
        }
    }

    public Task<bool> DeleteLinkAsync(int id)
    {
        lock (_lock)
        {
            var link = _links.FirstOrDefault(l => l.Id == id);
            if (link is null) return Task.FromResult(false);
            _links.Remove(link);
            return Task.FromResult(true);
        }
    }
}