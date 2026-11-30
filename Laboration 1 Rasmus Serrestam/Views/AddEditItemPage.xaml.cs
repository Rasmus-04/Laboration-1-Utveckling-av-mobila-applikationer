using Laboration_1_Rasmus_Serrestam.ViewModels;

namespace Laboration_1_Rasmus_Serrestam.Views;

public partial class AddEditItemPage : ContentPage
{
    private readonly AddEditItemViewModel _viewModel;

    public AddEditItemPage(AddEditItemViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.InitializeAsync();
    }
}
