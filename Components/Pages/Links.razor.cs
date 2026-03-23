using AkaPage.Components.Dialogs;
using AkaPage.Models;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AkaPage.Components.Pages;

public partial class Links : ComponentBase
{
    private List<SharedLink>? _links;
    private string _sortBy = "newest";

    protected override async Task OnInitializedAsync()
    {
        await LoadLinks();
    }

    private async Task OnSortChanged(string value)
    {
        _sortBy = value;
        await LoadLinks();
    }

    private async Task LoadLinks()
    {
        _links = await LinkService.GetLinksAsync(_sortBy);
    }

    private async Task Vote(int id, int direction)
    {
        await LinkService.VoteLinkAsync(id, direction);
        await LoadLinks();
    }

    private async Task DeleteLink(int id)
    {
        var confirm = await DialogService.ShowMessageBoxAsync(
            "Confirm",
            "Delete this link?",
            yesText: "Delete",
            cancelText: "Cancel"
        );
        if (confirm == true)
        {
            await LinkService.DeleteLinkAsync(id);
            Snackbar.Add("Link deleted", Severity.Success);
            await LoadLinks();
        }
    }

    private async Task OpenShareDialog()
    {
        var options = new DialogOptions
        {
            MaxWidth = MaxWidth.Medium,
            FullWidth = true,
        };
        var dialog = await DialogService.ShowAsync<
            ShareLinkDialog
        >("Share a Link", options);
        var result = await dialog.Result;
        if (result is not null && !result.Canceled)
        {
            await LoadLinks();
            Snackbar.Add("Link shared!", Severity.Success);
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