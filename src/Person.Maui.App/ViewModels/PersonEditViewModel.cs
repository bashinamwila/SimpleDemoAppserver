using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Csla;
using Person.BusinessLibrary;

namespace Person.Maui.App.ViewModels;

[QueryProperty(nameof(PersonId), "id")]
public partial class PersonEditViewModel : ObservableObject
{
    private readonly IDataPortal<PersonEdit> _personEditPortal;

    public PersonEditViewModel(IDataPortal<PersonEdit> personEditPortal)
    {
        _personEditPortal = personEditPortal;
    }

    private string? _personId;
    public string? PersonId
    {
        get => _personId;
        set
        {
            _personId = value;
            _ = LoadPersonAsync();
        }
    }

    [ObservableProperty]
    private PersonEdit? _person;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private bool _isNew;

    public bool CanSave => Person?.IsSavable ?? false;

    public async Task LoadPersonAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;

            if (string.IsNullOrEmpty(PersonId))
            {
                Person = await _personEditPortal.CreateAsync();
                IsNew = true;
            }
            else
            {
                Person = await _personEditPortal.FetchAsync(PersonId);
                IsNew = false;
            }

            Person.PropertyChanged += (s, e) => OnPropertyChanged(nameof(CanSave));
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
    private async Task SaveAsync()
    {
        if (Person == null || !Person.IsSavable)
            return;

        try
        {
            IsLoading = true;
            ErrorMessage = null;
            Person = await Person.SaveAsync();
            await Shell.Current.GoToAsync("..");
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
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
