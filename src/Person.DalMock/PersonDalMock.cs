using Person.Dal;

namespace Person.DalMock;

public class PersonDalMock : IPersonDal
{
    public Task<List<PersonDto>> FetchAsync()
    {
        return Task.FromResult(MockDb.GetAll());
    }

    public Task<PersonDto> FetchAsync(string id)
    {
        var person = MockDb.GetById(id);
        if (person == null)
            throw new DataNotFoundException($"Person with Id '{id}' not found.");

        return Task.FromResult(person);
    }

    public Task InsertAsync(PersonDto person)
    {
        MockDb.Add(person);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(PersonDto person)
    {
        MockDb.Update(person);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string id)
    {
        MockDb.Delete(id);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string id)
    {
        return Task.FromResult(MockDb.Exists(id));
    }
}
