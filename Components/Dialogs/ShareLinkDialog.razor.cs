using AkaPage.Models;
using AkaPage.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AkaPage.Components.Dialogs;

public partial class ShareLinkDialog : ComponentBase
{
    [Inject] private LinkService LinkService { get; set; } = null!;
    [CascadingParameter]
    private IMudDialogInstance MudDialog { get; set; } = null!;

    private MudForm _form = null!;
    private bool _isValid;
    private SharedLink _model = new();
    private string _tagsInput = string.Empty;

    private void Cancel() => MudDialog.Cancel();

    private async Task Submit()
    {
        await _form.ValidateAsync();
        if (_isValid)
        {
            _model.Tags = _tagsInput
                .Split(
                    ',',
                    StringSplitOptions.RemoveEmptyEntries
                )
                .Select(t => t.Trim().ToLowerInvariant())
                .Where(t => t.Length > 0)
                .ToList();

            await LinkService.CreateLinkAsync(_model);
            MudDialog.Close(DialogResult.Ok(true));
        }
    }
}