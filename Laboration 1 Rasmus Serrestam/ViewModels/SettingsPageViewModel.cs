using Laboration_1_Rasmus_Serrestam.Enums;

namespace Laboration_1_Rasmus_Serrestam.ViewModels
{
    public class SettingsPageViewModel : BaseViewModel
    {
        private const string ThemePreferenceKey = "SelectedTheme";

        public ThemeMode[] Themes { get; } = Enum.GetValues<ThemeMode>();

        private ThemeMode _selectedTheme;

        public ThemeMode SelectedTheme
        {
            get => _selectedTheme;
            set
            {
                if (SetProperty(ref _selectedTheme, value))
                {
                    ApplyTheme();
                    SaveTheme();
                }
            }
        }

        public SettingsPageViewModel()
        {
            string savedTheme = Preferences.Get(ThemePreferenceKey, ThemeMode.System.ToString());

            if (!Enum.TryParse(savedTheme, out ThemeMode theme) || !Enum.IsDefined(theme))
                theme = ThemeMode.System;

            _selectedTheme = theme;
        }

        private void ApplyTheme()
        {
            if (Application.Current == null)
                return;

            Application.Current.UserAppTheme = SelectedTheme switch
            {
                ThemeMode.Dark => AppTheme.Dark,
                ThemeMode.Light => AppTheme.Light,
                ThemeMode.System => AppTheme.Unspecified,
                _ => AppTheme.Unspecified
            };
        }

        private void SaveTheme()
        {
            Preferences.Set(ThemePreferenceKey, SelectedTheme.ToString());
        }
    }
}