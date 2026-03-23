using AkaPage.Models;

namespace AkaPage.Components.Pages;

public partial class Home
{
    private int _articleCount;
    private int _linkCount;
    private int _totalLikes;
    private int _totalVotes;
    private List<NewsArticle>? _latestArticles;
    private List<SharedLink>? _topLinks;

    protected override async Task OnInitializedAsync()
    {
        var articles = await NewsService.GetArticlesAsync();
        var links = await LinkService.GetLinksAsync("votes");

        _articleCount = articles.Count;
        _linkCount = links.Count;
        _totalLikes = articles.Sum(a => a.Likes);
        _totalVotes = links.Sum(l => l.Votes);
        _latestArticles = articles.Take(3).ToList();
        _topLinks = links.Take(3).ToList();
    }
}