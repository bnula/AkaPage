namespace AkaPage.Models;

public class SharedLink
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string SharedBy { get; set; } = string.Empty;
    public DateTime SharedAt { get; set; } = DateTime.UtcNow;
    public int Votes { get; set; }
    public List<string> Tags { get; set; } = new();
}