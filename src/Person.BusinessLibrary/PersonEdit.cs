using Csla;
using Csla.Rules.CommonRules;
using Person.BusinessLibrary.Rules;
using Person.Dal;

namespace Person.BusinessLibrary;

[Serializable]
public class PersonEdit : BusinessBase<PersonEdit>
{
    public static readonly PropertyInfo<string> IdProperty =
        RegisterProperty<string>(nameof(Id));
    public string Id
    {
        get => GetProperty(IdProperty);
        set => SetProperty(IdProperty, value);
    }

    public static readonly PropertyInfo<string> FirstNameProperty =
        RegisterProperty<string>(nameof(FirstName));
    public string FirstName
    {
        get => GetProperty(FirstNameProperty);
        set => SetProperty(FirstNameProperty, value);
    }

    public static readonly PropertyInfo<string> LastNameProperty =
        RegisterProperty<string>(nameof(LastName));
    public string LastName
    {
        get => GetProperty(LastNameProperty);
        set => SetProperty(LastNameProperty, value);
    }

    public static readonly PropertyInfo<string> FullNameProperty =
        RegisterProperty<string>(nameof(FullName));
    public string FullName
    {
        get => GetProperty(FullNameProperty);
        private set => SetProperty(FullNameProperty, value);
    }

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();

        BusinessRules.AddRule(new Required(IdProperty));
        BusinessRules.AddRule(new MaxLength(IdProperty, 50));
        BusinessRules.AddRule(new Required(FirstNameProperty));
        BusinessRules.AddRule(new MaxLength(FirstNameProperty, 50));
        BusinessRules.AddRule(new Required(LastNameProperty));
        BusinessRules.AddRule(new MaxLength(LastNameProperty, 50));

        BusinessRules.AddRule(new FullNameRule(FullNameProperty, FirstNameProperty, LastNameProperty));
        BusinessRules.AddRule(new IdShouldBeUnique(IdProperty));
    }

    [Create]
    private void Create()
    {
        Id = Guid.NewGuid().ToString("N")[..8];
        BusinessRules.CheckRules();
    }

    [Fetch]
    private async Task FetchAsync(string id, [Inject] IPersonDal dal)
    {
        var dto = await dal.FetchAsync(id);
        using (BypassPropertyChecks)
        {
            Id = dto.Id;
            FirstName = dto.FirstName;
            LastName = dto.LastName;
            FullName = $"{dto.FirstName} {dto.LastName}".Trim();
        }
    }

    [Insert]
    private async Task InsertAsync([Inject] IPersonDal dal)
    {
        var dto = new PersonDto
        {
            Id = Id,
            FirstName = FirstName,
            LastName = LastName
        };
        await dal.InsertAsync(dto);
    }

    [Update]
    private async Task UpdateAsync([Inject] IPersonDal dal)
    {
        var dto = new PersonDto
        {
            Id = Id,
            FirstName = FirstName,
            LastName = LastName
        };
        await dal.UpdateAsync(dto);
    }

    [Delete]
    private async Task DeleteAsync(string id, [Inject] IPersonDal dal)
    {
        await dal.DeleteAsync(id);
    }

    [DeleteSelf]
    private async Task DeleteSelfAsync([Inject] IPersonDal dal)
    {
        await dal.DeleteAsync(Id);
    }
}
