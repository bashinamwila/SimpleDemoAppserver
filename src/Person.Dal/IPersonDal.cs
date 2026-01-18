namespace Person.Dal;

public interface IPersonDal
{
    Task<List<PersonDto>> FetchAsync();
    Task<PersonDto> FetchAsync(string id);
    Task InsertAsync(PersonDto person);
    Task UpdateAsync(PersonDto person);
    Task DeleteAsync(string id);
    Task<bool> ExistsAsync(string id);
}
