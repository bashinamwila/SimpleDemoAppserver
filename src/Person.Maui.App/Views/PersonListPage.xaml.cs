using Person.Maui.App.ViewModels;

namespace Person.Maui.App.Views;

public partial class PersonListPage : ContentPage
{
    private readonly PersonListViewModel _viewModel;

    public PersonListPage(PersonListViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadPersonsCommand.ExecuteAsync(null);
    }
}
