using Csla.Core;
using Csla.Rules;

namespace Person.BusinessLibrary.Rules;

public class IdShouldBeUnique : BusinessRule
{
    private readonly IPropertyInfo _idProperty;

    public IdShouldBeUnique(IPropertyInfo idProperty)
        : base(idProperty)
    {
        _idProperty = idProperty;
        InputProperties.Add(idProperty);
    }

    protected override void Execute(IRuleContext context)
    {
        // Note: Full uniqueness validation requires DAL access
        // For now, this rule validates format only
        var id = (string?)context.InputPropertyValues[_idProperty];
        if (string.IsNullOrEmpty(id))
            return;

        // Basic format validation - Id should be alphanumeric
        if (!id.All(c => char.IsLetterOrDigit(c)))
        {
            context.AddErrorResult("Id must contain only letters and digits.");
        }
    }
}
