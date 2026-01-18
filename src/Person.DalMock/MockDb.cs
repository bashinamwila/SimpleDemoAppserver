using Person.Dal;

namespace Person.DalMock;

internal static class MockDb
{
    private static readonly object _lock = new();
    private static readonly List<PersonDto> _persons = new()
    {
        new PersonDto { Id = "1", FirstName = "John", LastName = "Doe" },
        new PersonDto { Id = "2", FirstName = "Jane", LastName = "Smith" }
    };

    public static List<PersonDto> GetAll()
    {
        lock (_lock)
        {
            return _persons.Select(p => new PersonDto
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName
            }).ToList();
        }
    }

    public static PersonDto? GetById(string id)
    {
        lock (_lock)
        {
            var person = _persons.FirstOrDefault(p => p.Id == id);
            if (person == null)
                return null;

            return new PersonDto
            {
                Id = person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName
            };
        }
    }

    public static void Add(PersonDto person)
    {
        lock (_lock)
        {
            _persons.Add(new PersonDto
            {
                Id = person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName
            });
        }
    }

    public static void Update(PersonDto person)
    {
        lock (_lock)
        {
            var existing = _persons.FirstOrDefault(p => p.Id == person.Id);
            if (existing != null)
            {
                existing.FirstName = person.FirstName;
                existing.LastName = person.LastName;
            }
        }
    }

    public static void Delete(string id)
    {
        lock (_lock)
        {
            var person = _persons.FirstOrDefault(p => p.Id == id);
            if (person != null)
            {
                _persons.Remove(person);
            }
        }
    }

    public static bool Exists(string id)
    {
        lock (_lock)
        {
            return _persons.Any(p => p.Id == id);
        }
    }
}
