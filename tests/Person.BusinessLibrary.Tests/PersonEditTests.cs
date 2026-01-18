

using Csla;
using Csla.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Person.BusinessLibrary;
using Person.Dal;
using Person.DalMock;

namespace Person.BusinessLibrary.Tests;

public class PersonEditTests : IDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private readonly IServiceScope _scope;

    public PersonEditTests()
    {
        var services = new ServiceCollection();
        services.AddCsla();
        services.AddDalMock();
        _serviceProvider = services.BuildServiceProvider();
        _scope = _serviceProvider.CreateScope();
    }

    public void Dispose()
    {
        _scope.Dispose();
        _serviceProvider.Dispose();
    }

    [Fact]
    public async Task Create_ShouldGenerateId()
    {
        var portal = _scope.ServiceProvider.GetRequiredService<IDataPortal<PersonEdit>>();
        var person = await portal.CreateAsync();

        Assert.NotNull(person.Id);
        Assert.True(person.Id.Length == 8);
        Assert.True(person.IsNew);
        Assert.True(person.IsDirty);
    }

    [Fact]
    public async Task Create_ShouldComputeFullName()
    {
        var portal = _scope.ServiceProvider.GetRequiredService<IDataPortal<PersonEdit>>();
        var person = await portal.CreateAsync();

        person.FirstName = "John";
        person.LastName = "Doe";

        Assert.Equal("John Doe", person.FullName);
    }

    [Fact]
    public async Task Create_ShouldRequireFirstName()
    {
        var portal = _scope.ServiceProvider.GetRequiredService<IDataPortal<PersonEdit>>();
        var person = await portal.CreateAsync();

        person.LastName = "Doe";

        Assert.False(person.IsValid);
        Assert.False(person.IsSavable);
    }

    [Fact]
    public async Task Create_ShouldRequireLastName()
    {
        var portal = _scope.ServiceProvider.GetRequiredService<IDataPortal<PersonEdit>>();
        var person = await portal.CreateAsync();

        person.FirstName = "John";

        Assert.False(person.IsValid);
        Assert.False(person.IsSavable);
    }

    [Fact]
    public async Task Create_ShouldBeSavableWithValidData()
    {
        var portal = _scope.ServiceProvider.GetRequiredService<IDataPortal<PersonEdit>>();
        var person = await portal.CreateAsync();

        person.FirstName = "Test";
        person.LastName = "User";

        Assert.True(person.IsValid);
        Assert.True(person.IsSavable);
    }

    [Fact]
    public async Task Fetch_ShouldLoadExistingPerson()
    {
        var portal = _scope.ServiceProvider.GetRequiredService<IDataPortal<PersonEdit>>();
        var person = await portal.FetchAsync("2");

        Assert.Equal("2", person.Id);
        Assert.Equal("Jane", person.FirstName);
        Assert.Equal("Smith", person.LastName);
        Assert.Equal("Jane Smith", person.FullName);
        Assert.False(person.IsNew);
        Assert.False(person.IsDirty);
    }

    [Fact]
    public async Task Fetch_ShouldThrowForNonExistentPerson()
    {
        var portal = _scope.ServiceProvider.GetRequiredService<IDataPortal<PersonEdit>>();

        await Assert.ThrowsAsync<DataPortalException>(
            async () => await portal.FetchAsync("nonexistent"));
    }

    [Fact]
    public async Task Insert_ShouldSaveNewPerson()
    {
        var portal = _scope.ServiceProvider.GetRequiredService<IDataPortal<PersonEdit>>();
        var person = await portal.CreateAsync();

        var originalId = person.Id;
        person.FirstName = "New";
        person.LastName = "Person";

        var saved = await person.SaveAsync();

        Assert.Equal(originalId, saved.Id);
        Assert.False(saved.IsNew);
        Assert.False(saved.IsDirty);
    }

    [Fact]
    public async Task Update_ShouldSaveExistingPerson()
    {
        var portal = _scope.ServiceProvider.GetRequiredService<IDataPortal<PersonEdit>>();
        var person = await portal.FetchAsync("1");

        person.FirstName = "Johnny";
        var saved = await person.SaveAsync();

        Assert.Equal("Johnny", saved.FirstName);
        Assert.False(saved.IsDirty);
    }

    [Fact]
    public async Task FullName_ShouldUpdateWhenFirstNameChanges()
    {
        var portal = _scope.ServiceProvider.GetRequiredService<IDataPortal<PersonEdit>>();
        var person = await portal.CreateAsync();

        person.FirstName = "John";
        person.LastName = "Doe";
        Assert.Equal("John Doe", person.FullName);

        person.FirstName = "Jane";
        Assert.Equal("Jane Doe", person.FullName);
    }

    [Fact]
    public async Task FullName_ShouldUpdateWhenLastNameChanges()
    {
        var portal = _scope.ServiceProvider.GetRequiredService<IDataPortal<PersonEdit>>();
        var person = await portal.CreateAsync();

        person.FirstName = "John";
        person.LastName = "Doe";
        Assert.Equal("John Doe", person.FullName);

        person.LastName = "Smith";
        Assert.Equal("John Smith", person.FullName);
    }
}
