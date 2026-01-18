using Csla;

namespace Person.BusinessLibrary;

[Serializable]
public class PersonInfo : ReadOnlyBase<PersonInfo>
{
    public static readonly PropertyInfo<string> IdProperty =
        RegisterProperty<string>(nameof(Id));
    public string Id
    {
        get => GetProperty(IdProperty);
        private set => LoadProperty(IdProperty, value);
    }

    public static readonly PropertyInfo<string> FirstNameProperty =
        RegisterProperty<string>(nameof(FirstName));
    public string FirstName
    {
        get => GetProperty(FirstNameProperty);
        private set => LoadProperty(FirstNameProperty, value);
    }

    public static readonly PropertyInfo<string> LastNameProperty =
        RegisterProperty<string>(nameof(LastName));
    public string LastName
    {
        get => GetProperty(LastNameProperty);
        private set => LoadProperty(LastNameProperty, value);
    }

    public static readonly PropertyInfo<string> FullNameProperty =
        RegisterProperty<string>(nameof(FullName));
    public string FullName
    {
        get => GetProperty(FullNameProperty);
        private set => LoadProperty(FullNameProperty, value);
    }

    [FetchChild]
    private void FetchChild(Person.Dal.PersonDto dto)
    {
        Id = dto.Id;
        FirstName = dto.FirstName;
        LastName = dto.LastName;
        FullName = $"{dto.FirstName} {dto.LastName}".Trim();
    }
}
