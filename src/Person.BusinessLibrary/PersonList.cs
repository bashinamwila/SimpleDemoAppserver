using Csla;
using Person.Dal;

namespace Person.BusinessLibrary;

[Serializable]
public class PersonList : ReadOnlyListBase<PersonList, PersonInfo>
{
    [Fetch]
    private async Task FetchAsync([Inject] IPersonDal dal, [Inject] IChildDataPortal<PersonInfo> childPortal)
    {
        var list = await dal.FetchAsync();
        using (LoadListMode)
        {
            foreach (var dto in list)
            {
                Add(childPortal.FetchChild(dto));
            }
        }
    }
}
