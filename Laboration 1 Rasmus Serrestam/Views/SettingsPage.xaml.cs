using Laboration_1_Rasmus_Serrestam.ViewModels;

namespace Laboration_1_Rasmus_Serrestam.Views;

public partial class SettingsPage : ContentPage
{
	public SettingsPage(SettingsPageViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}