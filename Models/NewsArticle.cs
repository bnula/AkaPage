namespace AkaPage.Models;

public class NewsArticle
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
    public string? ImageUrl { get; set; }
    public string Category { get; set; } = "General";
    public int Likes { get; set; }
}