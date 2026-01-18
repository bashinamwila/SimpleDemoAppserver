# Product Requirements Document

## CSLA.NET Person Management Application
### A Multi-Platform Demonstration Application

**Version:** 1.0  
**Date:** January 2026  
**Status:** Draft

---

## 1. Document Information

| Field | Value |
|-------|-------|
| Document Title | CSLA.NET Person Management Application PRD |
| Version | 1.0 |
| Status | Draft |
| Target Framework | .NET 10 |
| CSLA.NET Version | 10.0.0-beta-0022-gbd53196668 |
| Architecture Pattern | N-Tier with Remote Data Portal |

---

## 2. Executive Summary

This document defines the requirements for a demonstration application showcasing the CSLA.NET framework capabilities. The application implements a simple Person management system with full CRUD operations across multiple UI platforms including Blazor Web and .NET MAUI Android. The architecture demonstrates proper separation of concerns using CSLA.NET business objects, data access layer abstraction, and remote application server communication.

### 2.1 Key Objectives

- Demonstrate CSLA.NET business object patterns with `BusinessBase<T>`, `ReadOnlyBase<T>`, and `ReadOnlyListBase<T,C>`
- Implement custom business rules including computed properties and cross-record validation
- Showcase the Data Portal pattern with remote application server deployment
- Provide cross-platform UI implementations using Blazor (Auto render mode) and MAUI
- Enable easy extensibility through DAL interface abstraction

---

## 3. Solution Architecture

### 3.1 Architecture Overview

The solution follows a clean N-tier architecture with clear separation between presentation, business logic, and data access layers. CSLA.NET provides the framework for business object management, validation, and data portal operations.

| Layer | Project(s) | Responsibility |
|-------|-----------|----------------|
| Presentation | Person.Blazor.App, Person.Maui.App | User interface and interaction |
| Application Server | Person.AppServer | Remote data portal hosting |
| Business Logic | Person.BusinessLibrary | Business objects, rules, and validation |
| Data Access Interface | Person.Dal | DAL contracts and DTOs |
| Data Access Implementation | Person.DalMock | In-memory data persistence |

### 3.2 Project Dependencies

```
Person.Blazor.App
├── Person.BusinessLibrary
└── (HTTP connection to Person.AppServer)

Person.Maui.App
├── Person.BusinessLibrary
└── (HTTP connection to Person.AppServer)

Person.AppServer
├── Person.BusinessLibrary
├── Person.Dal
└── Person.DalMock

Person.BusinessLibrary
└── Person.Dal (interfaces only)

Person.DalMock
└── Person.Dal
```

---

## 4. Project Specifications

### 4.1 Person.BusinessLibrary

This project contains all CSLA.NET business objects, business rules, and data portal methods. It serves as the core business logic layer shared across all UI applications.

#### 4.1.1 Person Class

The `Person` class inherits from `BusinessBase<Person>` and represents an editable person entity.

**Properties:**

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| Id | string | get; set; | Unique identifier for the person (GUID format recommended) |
| FirstName | string | get; set; | Person's first name (required, max 50 characters) |
| LastName | string | get; set; | Person's last name (required, max 50 characters) |
| FullName | string | get; | Computed property: FirstName + " " + LastName |

**Business Rules:**

| Rule Name | Type | Description |
|-----------|------|-------------|
| FullNameRule | Computed | Automatically computes FullName when FirstName or LastName changes. Implements `IBusinessRule` or derives from `BusinessRule`. |
| IdShouldBeUnique | Validation | Validates that the Id property value is unique across all Person records. Should query the DAL to verify uniqueness during insert operations. |

**Implementation:**

```csharp
using Csla;

[Serializable]
public class Person : BusinessBase<Person>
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
    }

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();
        
        // Required field rules
        BusinessRules.AddRule(new Required(FirstNameProperty));
        BusinessRules.AddRule(new Required(LastNameProperty));
        BusinessRules.AddRule(new MaxLength(FirstNameProperty, 50));
        BusinessRules.AddRule(new MaxLength(LastNameProperty, 50));
        
        // Custom rules
        BusinessRules.AddRule(new FullNameRule(
            FullNameProperty, FirstNameProperty, LastNameProperty));
        BusinessRules.AddRule(new IdShouldBeUnique(IdProperty));
    }

    // Data Portal methods
    [Create]
    private void Create() 
    { 
        Id = Guid.NewGuid().ToString();
    }

    [Fetch]
    private async Task FetchAsync(string id, [Inject] IPersonDal dal)
    {
        var data = await dal.FetchAsync(id);
        if (data == null)
            throw new DataNotFoundException($"Person with Id '{id}' not found.");
        
        using (BypassPropertyChecks)
        {
            Id = data.Id;
            FirstName = data.FirstName;
            LastName = data.LastName;
        }
        BusinessRules.CheckRules();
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

    [DeleteSelf]
    private async Task DeleteSelfAsync([Inject] IPersonDal dal)
    {
        await dal.DeleteAsync(Id);
    }

    [Delete]
    private static async Task DeleteAsync(string id, [Inject] IPersonDal dal)
    {
        await dal.DeleteAsync(id);
    }
}
```

#### 4.1.2 PersonInfo Class

The `PersonInfo` class inherits from `ReadOnlyBase<PersonInfo>` and provides a lightweight, read-only view of person data. It serves as the child item type for `PersonList`.

**Properties (all read-only):**

| Property | Type | Description |
|----------|------|-------------|
| Id | string | Unique identifier (read-only) |
| FirstName | string | Person's first name (read-only) |
| LastName | string | Person's last name (read-only) |
| FullName | string | Computed full name (read-only) |

**Implementation:**

```csharp
using Csla;

[Serializable]
public class PersonInfo : ReadOnlyBase<PersonInfo>
{
    public static readonly PropertyInfo<string> IdProperty = 
        RegisterProperty<string>(nameof(Id));
    public string Id => GetProperty(IdProperty);

    public static readonly PropertyInfo<string> FirstNameProperty = 
        RegisterProperty<string>(nameof(FirstName));
    public string FirstName => GetProperty(FirstNameProperty);

    public static readonly PropertyInfo<string> LastNameProperty = 
        RegisterProperty<string>(nameof(LastName));
    public string LastName => GetProperty(LastNameProperty);

    public static readonly PropertyInfo<string> FullNameProperty = 
        RegisterProperty<string>(nameof(FullName));
    public string FullName => GetProperty(FullNameProperty);

    [FetchChild]
    private void Fetch(PersonDto dto)
    {
        using (BypassPropertyChecks)
        {
            LoadProperty(IdProperty, dto.Id);
            LoadProperty(FirstNameProperty, dto.FirstName);
            LoadProperty(LastNameProperty, dto.LastName);
            LoadProperty(FullNameProperty, $"{dto.FirstName} {dto.LastName}");
        }
    }
}
```

#### 4.1.3 PersonList Class

The `PersonList` class inherits from `ReadOnlyListBase<PersonList, PersonInfo>` and provides a collection of `PersonInfo` objects for display purposes.

**Implementation:**

```csharp
using Csla;

[Serializable]
public class PersonList : ReadOnlyListBase<PersonList, PersonInfo>
{
    [Fetch]
    private async Task FetchAsync([Inject] IPersonDal dal, [Inject] IChildDataPortal<PersonInfo> childPortal)
    {
        using (LoadListMode)
        {
            var data = await dal.FetchAsync();
            foreach (var dto in data)
            {
                Add(childPortal.FetchChild(dto));
            }
        }
    }
}
```

#### 4.1.4 Business Rules Implementation

**FullNameRule:**

```csharp
using Csla.Rules;

public class FullNameRule : BusinessRule
{
    private IPropertyInfo _firstNameProperty;
    private IPropertyInfo _lastNameProperty;

    public FullNameRule(
        IPropertyInfo fullNameProperty,
        IPropertyInfo firstNameProperty,
        IPropertyInfo lastNameProperty)
        : base(fullNameProperty)
    {
        _firstNameProperty = firstNameProperty;
        _lastNameProperty = lastNameProperty;
        
        InputProperties.Add(firstNameProperty);
        InputProperties.Add(lastNameProperty);
        
        // This rule affects a property value
        AffectedProperties.Add(fullNameProperty);
    }

    protected override void Execute(IRuleContext context)
    {
        var firstName = (string)context.InputPropertyValues[_firstNameProperty] ?? string.Empty;
        var lastName = (string)context.InputPropertyValues[_lastNameProperty] ?? string.Empty;
        
        context.AddOutValue(PrimaryProperty, $"{firstName} {lastName}".Trim());
    }
}
```

**IdShouldBeUnique Rule:**

```csharp
using Csla.Rules;

public class IdShouldBeUnique : BusinessRuleAsync
{
    public IdShouldBeUnique(IPropertyInfo primaryProperty)
        : base(primaryProperty)
    {
        IsAsync = true;
        InputProperties.Add(primaryProperty);
    }

    protected override async Task ExecuteAsync(IRuleContext context)
    {
        var target = (Person)context.Target;
        
        // Only validate on new records
        if (!target.IsNew) return;
        
        var id = (string)context.InputPropertyValues[PrimaryProperty];
        if (string.IsNullOrEmpty(id)) return;
        
        var dal = context.GetService<IPersonDal>();
        var existing = await dal.FetchAsync(id);
        
        if (existing != null)
        {
            context.AddErrorResult($"A person with Id '{id}' already exists.");
        }
    }
}
```

---

### 4.2 Person.Dal

This project defines the data access layer interface and the DTO (Data Transfer Object) used for data exchange between the business and data layers.

#### 4.2.1 IPersonDal Interface

```csharp
namespace Person.Dal;

public interface IPersonDal
{
    /// <summary>
    /// Inserts a new person record.
    /// </summary>
    /// <param name="data">The person data to insert.</param>
    /// <returns>The inserted person data with any generated values.</returns>
    Task<PersonDto> InsertAsync(PersonDto data);

    /// <summary>
    /// Updates an existing person record.
    /// </summary>
    /// <param name="data">The person data to update.</param>
    /// <returns>The updated person data.</returns>
    Task<PersonDto> UpdateAsync(PersonDto data);

    /// <summary>
    /// Deletes a person record by ID.
    /// </summary>
    /// <param name="id">The ID of the person to delete.</param>
    /// <returns>True if deleted, false if not found.</returns>
    Task<bool> DeleteAsync(string id);

    /// <summary>
    /// Fetches all person records.
    /// </summary>
    /// <returns>A list of all person records.</returns>
    Task<List<PersonDto>> FetchAsync();

    /// <summary>
    /// Fetches a single person record by ID.
    /// </summary>
    /// <param name="id">The ID of the person to fetch.</param>
    /// <returns>The person data, or null if not found.</returns>
    Task<PersonDto?> FetchAsync(string id);
}
```

#### 4.2.2 PersonDto Class

```csharp
namespace Person.Dal;

public class PersonDto
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}
```

---

### 4.3 Person.DalMock

This project provides an in-memory implementation of `IPersonDal` for demonstration and testing purposes. Data is stored in a static collection and persists for the lifetime of the application.

**Implementation:**

```csharp
namespace Person.DalMock;

public class PersonDalMock : IPersonDal
{
    private static readonly List<PersonDto> _data = new()
    {
        new PersonDto { Id = "1", FirstName = "John", LastName = "Doe" },
        new PersonDto { Id = "2", FirstName = "Jane", LastName = "Smith" }
    };
    
    private static readonly object _lock = new();

    public Task<PersonDto> InsertAsync(PersonDto data)
    {
        lock (_lock)
        {
            if (string.IsNullOrEmpty(data.Id))
                data.Id = Guid.NewGuid().ToString();
            
            _data.Add(new PersonDto
            {
                Id = data.Id,
                FirstName = data.FirstName,
                LastName = data.LastName
            });
            
            return Task.FromResult(data);
        }
    }

    public Task<PersonDto> UpdateAsync(PersonDto data)
    {
        lock (_lock)
        {
            var existing = _data.FirstOrDefault(p => p.Id == data.Id);
            if (existing == null)
                throw new InvalidOperationException($"Person with Id '{data.Id}' not found.");
            
            existing.FirstName = data.FirstName;
            existing.LastName = data.LastName;
            
            return Task.FromResult(data);
        }
    }

    public Task<bool> DeleteAsync(string id)
    {
        lock (_lock)
        {
            var existing = _data.FirstOrDefault(p => p.Id == id);
            if (existing == null)
                return Task.FromResult(false);
            
            _data.Remove(existing);
            return Task.FromResult(true);
        }
    }

    public Task<List<PersonDto>> FetchAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_data.Select(p => new PersonDto
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName
            }).ToList());
        }
    }

    public Task<PersonDto?> FetchAsync(string id)
    {
        lock (_lock)
        {
            var person = _data.FirstOrDefault(p => p.Id == id);
            if (person == null)
                return Task.FromResult<PersonDto?>(null);
            
            return Task.FromResult<PersonDto?>(new PersonDto
            {
                Id = person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName
            });
        }
    }
}
```

---

### 4.4 Person.AppServer

The application server hosts the CSLA.NET Data Portal endpoint, providing remote data access for client applications. This enables the business logic to execute on the server while clients remain lightweight.

#### 4.4.1 Project Configuration

- **Project Type:** ASP.NET Core Web API
- **Framework:** .NET 10
- **CSLA Configuration:** Remote Data Portal Server

**Required NuGet Packages:**

| Package | Version |
|---------|---------|
| Csla | 10.0.0-beta-0022-gbd53196668 |
| Csla.AspNetCore | 10.0.0-beta-0022-gbd53196668 |

#### 4.4.2 Program.cs Configuration

```csharp
using Csla.Configuration;
using Person.Dal;
using Person.DalMock;

var builder = WebApplication.CreateBuilder(args);

// Add CSLA
builder.Services.AddCsla(o => o
    .AddAspNetCore());

// Register DAL
builder.Services.AddTransient<IPersonDal, PersonDalMock>();

// Add controllers for Data Portal endpoint
builder.Services.AddControllers();

// Configure CORS for Blazor and MAUI clients
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors();
app.UseRouting();

app.MapControllers();

app.Run();
```

#### 4.4.3 Data Portal Controller

```csharp
using Csla;
using Csla.Server;
using Microsoft.AspNetCore.Mvc;

namespace Person.AppServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DataPortalController : ControllerBase
{
    private readonly ApplicationContext _applicationContext;

    public DataPortalController(ApplicationContext applicationContext)
    {
        _applicationContext = applicationContext;
    }

    [HttpPost]
    public async Task<DataPortalResponse> Post([FromBody] CriteriaRequest request)
    {
        var portal = _applicationContext.CreateDataPortal();
        return await portal.ProcessAsync(request);
    }
}
```

---

### 4.5 Person.Blazor.App

The Blazor application provides a web-based user interface for managing Person records. It uses the Auto interactivity mode, which enables both Server and WebAssembly rendering as appropriate.

#### 4.5.1 Project Setup

```bash
# Create project using .NET CLI
dotnet new blazor --interactivity Auto -n Person.Blazor.App
```

**Required NuGet Packages:**

| Package | Version | Purpose |
|---------|---------|---------|
| Csla | 10.0.0-beta-0022-gbd53196668 | Core CSLA framework |
| Csla.Blazor | 10.0.0-beta-0022-gbd53196668 | Blazor-specific components and helpers |
| Csla.Channels.Http | 10.0.0-beta-0022-gbd53196668 | HTTP channel for remote data portal |

#### 4.5.2 CSLA Client Configuration

**Server Project (Program.cs):**

```csharp
using Csla.Configuration;

builder.Services.AddCsla(o => o
    .AddBlazorServerSupport());
```

**Client Project (Program.cs):**

```csharp
using Csla.Configuration;

builder.Services.AddCsla(o => o
    .AddBlazorWebAssembly()
    .DataPortal(dp => dp
        .UseHttpProxy(new Uri("https://localhost:5001/api/DataPortal"))));
```

#### 4.5.3 Required UI Components

| Component | Route | Functionality |
|-----------|-------|---------------|
| PersonListPage | /persons | Displays list of all persons using PersonList; provides navigation to Add/Edit/Delete |
| PersonEditPage | /person/{id?} | Add new person (no id) or Edit existing person; form validation display |
| PersonDeleteConfirm | (modal/inline) | Confirmation dialog before deleting a person |

#### 4.5.4 Sample Page Implementations

**PersonListPage.razor:**

```razor
@page "/persons"
@using Csla
@using Person.BusinessLibrary
@inject IDataPortal<PersonList> PersonListPortal
@inject IDataPortal<Person.BusinessLibrary.Person> PersonPortal
@inject NavigationManager Navigation

<h1>Person Management</h1>

<button class="btn btn-primary mb-3" @onclick="AddPerson">
    Add New Person
</button>

@if (_persons == null)
{
    <p><em>Loading...</em></p>
}
else if (!_persons.Any())
{
    <p>No persons found. Click "Add New Person" to create one.</p>
}
else
{
    <table class="table table-striped">
        <thead>
            <tr>
                <th>ID</th>
                <th>First Name</th>
                <th>Last Name</th>
                <th>Full Name</th>
                <th>Actions</th>
            </tr>
        </thead>
        <tbody>
            @foreach (var person in _persons)
            {
                <tr>
                    <td>@person.Id</td>
                    <td>@person.FirstName</td>
                    <td>@person.LastName</td>
                    <td>@person.FullName</td>
                    <td>
                        <button class="btn btn-sm btn-secondary" 
                                @onclick="() => EditPerson(person.Id)">
                            Edit
                        </button>
                        <button class="btn btn-sm btn-danger" 
                                @onclick="() => DeletePerson(person.Id)">
                            Delete
                        </button>
                    </td>
                </tr>
            }
        </tbody>
    </table>
}

@code {
    private PersonList? _persons;

    protected override async Task OnInitializedAsync()
    {
        await LoadPersons();
    }

    private async Task LoadPersons()
    {
        _persons = await PersonListPortal.FetchAsync();
    }

    private void AddPerson()
    {
        Navigation.NavigateTo("/person");
    }
    
    private void EditPerson(string id)
    {
        Navigation.NavigateTo($"/person/{id}");
    }
    
    private async Task DeletePerson(string id)
    {
        if (await ConfirmDelete())
        {
            await PersonPortal.DeleteAsync(id);
            await LoadPersons();
        }
    }

    private Task<bool> ConfirmDelete()
    {
        // Implement confirmation dialog
        return Task.FromResult(true);
    }
}
```

**PersonEditPage.razor:**

```razor
@page "/person"
@page "/person/{Id}"
@using Csla
@using Person.BusinessLibrary
@inject IDataPortal<Person.BusinessLibrary.Person> PersonPortal
@inject NavigationManager Navigation

<h1>@(_isNew ? "Add Person" : "Edit Person")</h1>

@if (_person == null)
{
    <p><em>Loading...</em></p>
}
else
{
    <EditForm Model="@_person" OnValidSubmit="SavePerson">
        <div class="mb-3">
            <label class="form-label">ID</label>
            <input type="text" class="form-control" @bind="_person.Id" 
                   readonly="@(!_isNew)" />
        </div>
        
        <div class="mb-3">
            <label class="form-label">First Name</label>
            <input type="text" class="form-control" @bind="_person.FirstName" />
            <ValidationMessage For="@(() => _person.FirstName)" />
        </div>
        
        <div class="mb-3">
            <label class="form-label">Last Name</label>
            <input type="text" class="form-control" @bind="_person.LastName" />
            <ValidationMessage For="@(() => _person.LastName)" />
        </div>
        
        <div class="mb-3">
            <label class="form-label">Full Name (Computed)</label>
            <input type="text" class="form-control" value="@_person.FullName" readonly />
        </div>
        
        @if (!_person.IsValid)
        {
            <div class="alert alert-danger">
                @foreach (var rule in _person.BrokenRulesCollection)
                {
                    <p>@rule.Description</p>
                }
            </div>
        }
        
        <button type="submit" class="btn btn-primary" disabled="@(!_person.IsSavable)">
            Save
        </button>
        <button type="button" class="btn btn-secondary" @onclick="Cancel">
            Cancel
        </button>
    </EditForm>
}

@code {
    [Parameter]
    public string? Id { get; set; }
    
    private Person.BusinessLibrary.Person? _person;
    private bool _isNew => string.IsNullOrEmpty(Id);

    protected override async Task OnInitializedAsync()
    {
        if (_isNew)
        {
            _person = await PersonPortal.CreateAsync();
        }
        else
        {
            _person = await PersonPortal.FetchAsync(Id!);
        }
    }

    private async Task SavePerson()
    {
        if (_person != null && _person.IsSavable)
        {
            _person = await _person.SaveAsync();
            Navigation.NavigateTo("/persons");
        }
    }

    private void Cancel()
    {
        Navigation.NavigateTo("/persons");
    }
}
```

---

### 4.6 Person.Maui.App

The MAUI application provides a native Android user interface for managing Person records, demonstrating CSLA.NET's cross-platform capabilities.

#### 4.6.1 Project Setup

```bash
# Create project using .NET CLI
dotnet new maui -n Person.Maui.App
```

**Required NuGet Packages:**

| Package | Version |
|---------|---------|
| Csla | 10.0.0-beta-0022-gbd53196668 |
| Csla.Xaml | 10.0.0-beta-0022-gbd53196668 |

#### 4.6.2 CSLA Client Configuration

**MauiProgram.cs:**

```csharp
using Csla.Configuration;
using Microsoft.Extensions.Logging;

namespace Person.Maui.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        
        builder.UseMauiApp<App>()
               .ConfigureFonts(fonts =>
               {
                   fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                   fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
               });

        // Configure CSLA
        builder.Services.AddCsla(o => o
            .DataPortal(dp => dp
                .UseHttpProxy(new Uri("https://your-server-url/api/DataPortal"))));

        // Register ViewModels
        builder.Services.AddTransient<PersonListViewModel>();
        builder.Services.AddTransient<PersonDetailViewModel>();

        // Register Pages
        builder.Services.AddTransient<PersonListPage>();
        builder.Services.AddTransient<PersonDetailPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
```

#### 4.6.3 Required Views and ViewModels

| View | ViewModel | Functionality |
|------|-----------|---------------|
| PersonListPage | PersonListViewModel | CollectionView displaying all persons; navigation to detail views |
| PersonDetailPage | PersonDetailViewModel | Form for viewing/editing person details with validation display |
| MainPage | — | Navigation shell with menu/tab access to person management |

#### 4.6.4 Sample ViewModel Implementation

**PersonListViewModel.cs:**

```csharp
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Csla;

namespace Person.Maui.App.ViewModels;

public partial class PersonListViewModel : ObservableObject
{
    private readonly IDataPortal<PersonList> _personListPortal;
    private readonly IDataPortal<Person.BusinessLibrary.Person> _personPortal;

    [ObservableProperty]
    private PersonList? _persons;

    [ObservableProperty]
    private bool _isLoading;

    public PersonListViewModel(
        IDataPortal<PersonList> personListPortal,
        IDataPortal<Person.BusinessLibrary.Person> personPortal)
    {
        _personListPortal = personListPortal;
        _personPortal = personPortal;
    }

    [RelayCommand]
    private async Task LoadPersonsAsync()
    {
        try
        {
            IsLoading = true;
            Persons = await _personListPortal.FetchAsync();
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AddPersonAsync()
    {
        await Shell.Current.GoToAsync("persondetail");
    }

    [RelayCommand]
    private async Task EditPersonAsync(string id)
    {
        await Shell.Current.GoToAsync($"persondetail?id={id}");
    }

    [RelayCommand]
    private async Task DeletePersonAsync(string id)
    {
        bool confirm = await Shell.Current.DisplayAlert(
            "Confirm Delete",
            "Are you sure you want to delete this person?",
            "Yes", "No");

        if (confirm)
        {
            await _personPortal.DeleteAsync(id);
            await LoadPersonsAsync();
        }
    }
}
```

#### 4.6.5 Sample Page Implementation

**PersonListPage.xaml:**

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:Person.Maui.App.ViewModels"
             x:Class="Person.Maui.App.Views.PersonListPage"
             Title="Person Management">

    <Grid RowDefinitions="Auto, *">
        <Button Grid.Row="0" 
                Text="Add New Person" 
                Command="{Binding AddPersonCommand}"
                Margin="10" />

        <RefreshView Grid.Row="1" 
                     IsRefreshing="{Binding IsLoading}"
                     Command="{Binding LoadPersonsCommand}">
            <CollectionView ItemsSource="{Binding Persons}">
                <CollectionView.ItemTemplate>
                    <DataTemplate>
                        <SwipeView>
                            <SwipeView.RightItems>
                                <SwipeItems>
                                    <SwipeItem Text="Edit"
                                               BackgroundColor="Blue"
                                               Command="{Binding Source={RelativeSource AncestorType={x:Type vm:PersonListViewModel}}, Path=EditPersonCommand}"
                                               CommandParameter="{Binding Id}" />
                                    <SwipeItem Text="Delete"
                                               BackgroundColor="Red"
                                               Command="{Binding Source={RelativeSource AncestorType={x:Type vm:PersonListViewModel}}, Path=DeletePersonCommand}"
                                               CommandParameter="{Binding Id}" />
                                </SwipeItems>
                            </SwipeView.RightItems>
                            <Grid Padding="10" ColumnDefinitions="*, Auto">
                                <VerticalStackLayout Grid.Column="0">
                                    <Label Text="{Binding FullName}" 
                                           FontSize="18" 
                                           FontAttributes="Bold" />
                                    <Label Text="{Binding Id}" 
                                           FontSize="12" 
                                           TextColor="Gray" />
                                </VerticalStackLayout>
                            </Grid>
                        </SwipeView>
                    </DataTemplate>
                </CollectionView.ItemTemplate>
            </CollectionView>
        </RefreshView>
    </Grid>
</ContentPage>
```

#### 4.6.6 Android-Specific Configuration

- **Minimum Android SDK:** 21 (Android 5.0 Lollipop)
- **Target Android SDK:** 34 (Android 14)
- **Required Permission:** INTERNET (for Data Portal communication)

**AndroidManifest.xml:**

```xml
<?xml version="1.0" encoding="utf-8"?>
<manifest xmlns:android="http://schemas.android.com/apk/res/android">
    <application android:allowBackup="true" 
                 android:icon="@mipmap/appicon" 
                 android:roundIcon="@mipmap/appicon_round" 
                 android:supportsRtl="true">
    </application>
    <uses-permission android:name="android.permission.ACCESS_NETWORK_STATE" />
    <uses-permission android:name="android.permission.INTERNET" />
</manifest>
```

---

## 5. Technical Requirements

### 5.1 Development Environment

| Requirement | Specification |
|-------------|---------------|
| .NET SDK | .NET 10 (latest preview/release) |
| IDE | Visual Studio 2022 17.8+ or VS Code with C# Dev Kit |
| CSLA.NET | 10.0.0-beta-0022-gbd53196668 |
| Android SDK | API Level 34 (for MAUI development) |
| Android Emulator | Pixel 5 or similar (API 34) |

### 5.2 Solution Structure

```
PersonManagement.sln
│
├── src/
│   ├── Person.BusinessLibrary/
│   │   ├── Person.BusinessLibrary.csproj
│   │   ├── Person.cs
│   │   ├── PersonInfo.cs
│   │   ├── PersonList.cs
│   │   └── Rules/
│   │       ├── FullNameRule.cs
│   │       └── IdShouldBeUnique.cs
│   │
│   ├── Person.Dal/
│   │   ├── Person.Dal.csproj
│   │   ├── IPersonDal.cs
│   │   └── PersonDto.cs
│   │
│   ├── Person.DalMock/
│   │   ├── Person.DalMock.csproj
│   │   └── PersonDalMock.cs
│   │
│   ├── Person.AppServer/
│   │   ├── Person.AppServer.csproj
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   └── Controllers/
│   │       └── DataPortalController.cs
│   │
│   ├── Person.Blazor.App/
│   │   ├── Person.Blazor.App/              (Server project)
│   │   │   ├── Person.Blazor.App.csproj
│   │   │   ├── Program.cs
│   │   │   └── Components/
│   │   └── Person.Blazor.App.Client/       (WASM project)
│   │       ├── Person.Blazor.App.Client.csproj
│   │       ├── Program.cs
│   │       └── Pages/
│   │           ├── PersonListPage.razor
│   │           └── PersonEditPage.razor
│   │
│   └── Person.Maui.App/
│       ├── Person.Maui.App.csproj
│       ├── MauiProgram.cs
│       ├── App.xaml
│       ├── AppShell.xaml
│       ├── Views/
│       │   ├── PersonListPage.xaml
│       │   └── PersonDetailPage.xaml
│       ├── ViewModels/
│       │   ├── PersonListViewModel.cs
│       │   └── PersonDetailViewModel.cs
│       └── Platforms/
│           └── Android/
│               └── AndroidManifest.xml
│
└── tests/
    └── Person.BusinessLibrary.Tests/
        ├── Person.BusinessLibrary.Tests.csproj
        ├── PersonTests.cs
        └── PersonListTests.cs
```

### 5.3 Project File Templates

**Person.BusinessLibrary.csproj:**

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Csla" Version="10.0.0-beta-0022-gbd53196668" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\Person.Dal\Person.Dal.csproj" />
  </ItemGroup>
</Project>
```

**Person.AppServer.csproj:**

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Csla.AspNetCore" Version="10.0.0-beta-0022-gbd53196668" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\Person.BusinessLibrary\Person.BusinessLibrary.csproj" />
    <ProjectReference Include="..\Person.DalMock\Person.DalMock.csproj" />
  </ItemGroup>
</Project>
```

---

## 6. Non-Functional Requirements

### 6.1 Performance

- Person list should load within 2 seconds for up to 1000 records
- Save operations should complete within 1 second
- UI should remain responsive during data portal operations
- Use async/await patterns throughout to prevent blocking

### 6.2 Reliability

- Graceful error handling for network failures
- Clear error messages for validation failures
- Data consistency ensured through CSLA business rules
- Proper exception handling in Data Portal operations

### 6.3 Maintainability

- Code should follow CSLA.NET best practices and patterns
- Clear separation of concerns between layers
- Comprehensive XML documentation on public APIs
- Consistent naming conventions across all projects

### 6.4 Security

- No sensitive data stored in client applications
- HTTPS required for all Data Portal communications
- Input validation through CSLA business rules
- CORS configuration limited to known client origins in production

---

## 7. Acceptance Criteria

### 7.1 Functional Acceptance

| # | Criteria | Verification Method |
|---|----------|---------------------|
| AC-1 | User can view list of all persons | Manual testing in Blazor and MAUI apps |
| AC-2 | User can add a new person with valid data | Manual testing; verify in list |
| AC-3 | User can edit an existing person | Manual testing; verify changes persist |
| AC-4 | User can delete a person with confirmation | Manual testing; verify removal from list |
| AC-5 | FullName is automatically computed | Observe FullName updates on name change |
| AC-6 | Duplicate ID validation prevents duplicates | Attempt to create person with existing ID |
| AC-7 | Required field validation shows errors | Submit form with empty required fields |
| AC-8 | Remote data portal operations work correctly | Test with AppServer running separately |

### 7.2 Technical Acceptance

- Solution builds without errors on .NET 10
- All CSLA.NET business objects properly implement required patterns
- DAL interface properly abstracts data access
- Both Blazor and MAUI clients successfully communicate with AppServer
- All business rules execute correctly on both client and server
- Dependency injection properly configured in all projects

---

## 8. Appendix

### 8.1 CSLA.NET Resources

- **Official Documentation:** https://cslanet.com/docs
- **GitHub Repository:** https://github.com/MarimerLLC/csla
- **NuGet Packages:** https://www.nuget.org/packages/Csla
- **CSLA.NET Book:** "Using CSLA: Developing Business Objects" by Rockford Lhotka

### 8.2 Glossary

| Term | Definition |
|------|------------|
| BusinessBase<T> | CSLA base class for editable business objects with full CRUD support |
| ReadOnlyBase<T> | CSLA base class for read-only business objects |
| ReadOnlyListBase<T,C> | CSLA base class for read-only collections of business objects |
| Data Portal | CSLA mechanism for managing object persistence and remote communication |
| DAL | Data Access Layer - abstraction for data storage operations |
| DTO | Data Transfer Object - simple object for transferring data between layers |
| PropertyInfo<T> | CSLA metadata class that defines managed properties |
| BusinessRule | CSLA base class for implementing business validation and calculation rules |

### 8.3 Command Reference

```bash
# Create the solution
dotnet new sln -n PersonManagement

# Create projects
dotnet new classlib -n Person.BusinessLibrary -f net10.0
dotnet new classlib -n Person.Dal -f net10.0
dotnet new classlib -n Person.DalMock -f net10.0
dotnet new webapi -n Person.AppServer -f net10.0
dotnet new blazor --interactivity Auto -n Person.Blazor.App -f net10.0
dotnet new maui -n Person.Maui.App -f net10.0

# Add projects to solution
dotnet sln add src/Person.BusinessLibrary
dotnet sln add src/Person.Dal
dotnet sln add src/Person.DalMock
dotnet sln add src/Person.AppServer
dotnet sln add src/Person.Blazor.App
dotnet sln add src/Person.Maui.App

# Add CSLA NuGet packages
dotnet add src/Person.BusinessLibrary package Csla --version 10.0.0-beta-0022-gbd53196668
dotnet add src/Person.AppServer package Csla.AspNetCore --version 10.0.0-beta-0022-gbd53196668
dotnet add src/Person.Blazor.App package Csla.Blazor --version 10.0.0-beta-0022-gbd53196668
dotnet add src/Person.Maui.App package Csla.Xaml --version 10.0.0-beta-0022-gbd53196668

# Run the AppServer
cd src/Person.AppServer
dotnet run

# Run the Blazor app
cd src/Person.Blazor.App
dotnet run
```

### 8.4 Version History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | January 2026 | — | Initial document creation |

---

## 9. Sign-Off

| Role | Name | Signature | Date |
|------|------|-----------|------|
| Project Manager | | | |
| Technical Lead | | | |
| Business Analyst | | | |
| QA Lead | | | |
