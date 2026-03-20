using MudBlazor;

namespace AkaPage.Components;

public partial class Routes
{
    private readonly MudTheme _theme = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#1976d2",
            Secondary = "#ff9800",
            AppbarBackground = "#1565c0",
        },
        PaletteDark = new PaletteDark
        {
            Primary = "#42a5f5",
            Secondary = "#ffb74d",
            AppbarBackground = "#1e1e2d",
            Background = "#121212",
            Surface = "#1e1e2e",
        },
    };
}