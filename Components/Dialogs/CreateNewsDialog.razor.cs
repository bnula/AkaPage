using AkaPage.Models;
using AkaPage.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AkaPage.Components.Dialogs;

public partial class CreateNewsDialog : ComponentBase
{
    [Inject] private NewsService NewsService { get; set; } = null!;
    [CascadingParameter]
    private IMudDialogInstance MudDialog { get; set; } = null!;

    private MudForm _form = null!;
    private bool _isValid;
    private NewsArticle _model = new() { Category = "General" };

    private void Cancel() => MudDialog.Cancel();

    private async Task Submit()
    {
        await _form.ValidateAsync();
        if (_isValid)
        {
            await NewsService.CreateArticleAsync(_model);
            MudDialog.Close(DialogResult.Ok(true));
        }
    }
}