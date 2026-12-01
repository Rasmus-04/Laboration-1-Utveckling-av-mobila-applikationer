using Laboration_1_Rasmus_Serrestam.Data;
using Laboration_1_Rasmus_Serrestam.Enums;

namespace Laboration_1_Rasmus_Serrestam;

public partial class App : Application
{
    private readonly DatabaseInitializer _databaseInitializer;
    private readonly AppShell _appShell;

    public App(DatabaseInitializer databaseInitializer, AppShell appShell)
    {
        InitializeComponent();

        _databaseInitializer = databaseInitializer;
        _appShell = appShell;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Visa en laddningsindikator medan databasen initieras.
        var window = new Window(new ContentPage
        {
            Content = new ActivityIndicator
            {
                IsRunning = true,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center
            }
        });

        InitializeDatabaseAsync(window);

        return window;
    }

    private async void InitializeDatabaseAsync(Window window)
    {
        try
        {
            await _databaseInitializer.InitializeAsync();

            // Återställ användarens temainställning.
            LoadThemePreference();

            // Visa appens startsida när databasen är klar.
            window.Page = _appShell;
        }
        catch (Exception ex)
        {
            window.Page = new ContentPage
            {
                Content = new Label
                {
                    Text = $"Could not initialize database: {ex.Message}",
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center
                }
            };
        }
    }

    private void LoadThemePreference()
    {
        string savedTheme = Preferences.Get("SelectedTheme", "System");

        if (!Enum.TryParse(savedTheme, out ThemeMode theme) || !Enum.IsDefined(theme))
            theme = ThemeMode.System;
        

        UserAppTheme = theme switch
        {
            ThemeMode.Dark => AppTheme.Dark,
            ThemeMode.Light => AppTheme.Light,
            ThemeMode.System => AppTheme.Unspecified,
            _ => AppTheme.Unspecified
        };
    }
}
