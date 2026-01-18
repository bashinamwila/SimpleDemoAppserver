using Person.Maui.App.ViewModels;

namespace Person.Maui.App.Views;

public partial class PersonEditPage : ContentPage
{
    private readonly PersonEditViewModel _viewModel;

    public PersonEditPage(PersonEditViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        // Load person if not already loaded (handles case when no id parameter is passed)
        if (_viewModel.Person == null)
        {
            await _viewModel.LoadPersonAsync();
        }
    }
}
