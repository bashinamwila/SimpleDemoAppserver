using Csla.Core;
using Csla.Rules;

namespace Person.BusinessLibrary.Rules;

public class FullNameRule : BusinessRule
{
    private readonly IPropertyInfo _firstNameProperty;
    private readonly IPropertyInfo _lastNameProperty;

    public FullNameRule(IPropertyInfo fullNameProperty, IPropertyInfo firstNameProperty, IPropertyInfo lastNameProperty)
        : base(fullNameProperty)
    {
        _firstNameProperty = firstNameProperty;
        _lastNameProperty = lastNameProperty;

        InputProperties.Add(firstNameProperty);
        InputProperties.Add(lastNameProperty);
        AffectedProperties.Add(fullNameProperty);
    }

    protected override void Execute(IRuleContext context)
    {
        var firstName = (string?)context.InputPropertyValues[_firstNameProperty] ?? string.Empty;
        var lastName = (string?)context.InputPropertyValues[_lastNameProperty] ?? string.Empty;
        var fullName = $"{firstName} {lastName}".Trim();
        context.AddOutValue(PrimaryProperty, fullName);
    }
}
