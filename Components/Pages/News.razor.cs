using AkaPage.Components.Dialogs;
using AkaPage.Models;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AkaPage.Components.Pages;

public partial class News : ComponentBase
{
    private List<NewsArticle>? _articles;
    private List<string> _categories = new();
    private string _selectedCategory = "All";

    protected override async Task OnInitializedAsync()
    {
        _categories = await NewsService.GetCategoriesAsync();
        await LoadArticles();
    }

    private async Task LoadArticles()
    {
        _articles = await NewsService.GetArticlesAsync(
            _selectedCategory
        );
    }

    private async Task OnCategoryChanged(string value)
    {
        _selectedCategory = value ?? "All";
        await LoadArticles();
    }

    private async Task LikeArticle(int id)
    {
        await NewsService.LikeArticleAsync(id);
        await LoadArticles();
    }

    private async Task DeleteArticle(int id)
    {
        var confirm = await DialogService.ShowMessageBoxAsync(
            "Confirm",
            "Delete this article?",
            yesText: "Delete",
            cancelText: "Cancel"
        );
        if (confirm == true)
        {
            await NewsService.DeleteArticleAsync(id);
            Snackbar.Add("Article deleted", Severity.Success);
            await LoadArticles();
        }
    }

    private async Task OpenCreateDialog()
    {
        var options = new DialogOptions
        {
            MaxWidth = MaxWidth.Medium,
            FullWidth = true,
        };
        var dialog = await DialogService.ShowAsync<
            CreateNewsDialog
        >("New Article", options);
        var result = await dialog.Result;
        if (result is not null && !result.Canceled)
        {
            _categories = await NewsService.GetCategoriesAsync();
            await LoadArticles();
            Snackbar.Add(
                "Article published!", Severity.Success
            );
        }
    }

    private static string FormatTimeAgo(DateTime dt)
    {
        var span = DateTime.UtcNow - dt;
        if (span.TotalMinutes < 1) return "just now";
        if (span.TotalMinutes < 60)
            return $"{(int)span.TotalMinutes}m ago";
        if (span.TotalHours < 24)
            return $"{(int)span.TotalHours}h ago";
        return $"{(int)span.TotalDays}d ago";
    }
}