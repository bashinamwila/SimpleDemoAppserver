using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Csla;
using Person.BusinessLibrary;

namespace Person.Maui.App.ViewModels;

public partial class PersonListViewModel : ObservableObject
{
    private readonly IDataPortal<PersonList> _personListPortal;
    private readonly IDataPortal<PersonEdit> _personEditPortal;

    public PersonListViewModel(IDataPortal<PersonList> personListPortal, IDataPortal<PersonEdit> personEditPortal)
    {
        _personListPortal = personListPortal;
        _personEditPortal = personEditPortal;
    }

    [ObservableProperty]
    private PersonList? _persons;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string? _errorMessage;

    [RelayCommand]
    private async Task LoadPersonsAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;
            Persons = await _personListPortal.FetchAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task DeletePersonAsync(string id)
    {
        try
        {
            ErrorMessage = null;
            await _personEditPortal.DeleteAsync(id);
            await LoadPersonsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task NavigateToAddAsync()
    {
        await Shell.Current.GoToAsync("PersonEditPage");
    }

    [RelayCommand]
    private async Task NavigateToEditAsync(string id)
    {
        await Shell.Current.GoToAsync($"PersonEditPage?id={id}");
    }
}
