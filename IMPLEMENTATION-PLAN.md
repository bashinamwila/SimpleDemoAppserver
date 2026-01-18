# CSLA.NET Person Management Application - Full Implementation Plan

## Overview
Build a Person Management Application using CSLA.NET 10 with:
- **Person.AppServer** - ASP.NET Core API hosting the CSLA Data Portal (shared backend)
- **Person.Blazor.App** - Blazor Auto render mode (Server initial, then WebAssembly)
- **Person.Maui.App** - .NET MAUI Android app

Both UI clients communicate with the AppServer via HTTP for data portal operations.

## Technology Stack
- .NET 10
- CSLA.NET 10.0.0-beta-0022-gbd53196668
- Blazor Auto interactivity mode with Marimer.Blazor.RenderMode
- .NET MAUI (Android target)

---

## Solution Architecture

```
PersonManagement.sln
├── src/
│   ├── Person.Dal/                    # DAL interfaces and DTOs
│   ├── Person.DalMock/                # In-memory DAL implementation
│   ├── Person.BusinessLibrary/        # CSLA business objects, rules
│   ├── Person.AppServer/              # ASP.NET Core API (Data Portal host)
│   ├── Person.Blazor.App/             # Blazor Server project
│   │   └── Person.Blazor.App.Client/  # Blazor WebAssembly client
│   └── Person.Maui.App/               # .NET MAUI Android app
└── tests/
    └── Person.BusinessLibrary.Tests/
```

### Project Dependencies
```
UI Clients (Blazor, MAUI) → Person.BusinessLibrary → HTTP → Person.AppServer
Person.AppServer → Person.BusinessLibrary + Person.Dal + Person.DalMock
Person.BusinessLibrary → Person.Dal (interfaces only)
Person.DalMock → Person.Dal
```

---

## Phase 1: Solution and Project Setup

### 1.1 Create Solution and Projects
```powershell
# Create solution and directories
dotnet new sln -n PersonManagement
mkdir src tests

# Create class libraries
dotnet new classlib -n Person.Dal -f net10.0 -o src/Person.Dal
dotnet new classlib -n Person.DalMock -f net10.0 -o src/Person.DalMock
dotnet new classlib -n Person.BusinessLibrary -f net10.0 -o src/Person.BusinessLibrary

# Create AppServer (ASP.NET Core Web API)
dotnet new webapi -n Person.AppServer -f net10.0 -o src/Person.AppServer

# Create Blazor App (Auto interactivity)
dotnet new blazor -n Person.Blazor.App -f net10.0 -o src/Person.Blazor.App --interactivity Auto

# Create MAUI App
dotnet new maui -n Person.Maui.App -f net10.0 -o src/Person.Maui.App

# Create test project
dotnet new xunit -n Person.BusinessLibrary.Tests -f net10.0 -o tests/Person.BusinessLibrary.Tests

# Add all projects to solution
dotnet sln add src/Person.Dal src/Person.DalMock src/Person.BusinessLibrary
dotnet sln add src/Person.AppServer
dotnet sln add src/Person.Blazor.App/Person.Blazor.App src/Person.Blazor.App/Person.Blazor.App.Client
dotnet sln add src/Person.Maui.App
dotnet sln add tests/Person.BusinessLibrary.Tests
```

### 1.2 NuGet Packages
```powershell
# BusinessLibrary
dotnet add src/Person.BusinessLibrary package Csla --version 10.0.0-beta-0022-gbd53196668

# AppServer
dotnet add src/Person.AppServer package Csla.AspNetCore --version 10.0.0-beta-0022-gbd53196668

# Blazor Server
dotnet add src/Person.Blazor.App/Person.Blazor.App package Csla.AspNetCore --version 10.0.0-beta-0022-gbd53196668
dotnet add src/Person.Blazor.App/Person.Blazor.App package Marimer.Blazor.RenderMode

# Blazor Client (WebAssembly)
dotnet add src/Person.Blazor.App/Person.Blazor.App.Client package Csla.Blazor.WebAssembly --version 10.0.0-beta-0022-gbd53196668
dotnet add src/Person.Blazor.App/Person.Blazor.App.Client package Marimer.Blazor.RenderMode.WebAssembly

# MAUI App
dotnet add src/Person.Maui.App package Csla --version 10.0.0-beta-0022-gbd53196668
dotnet add src/Person.Maui.App package CommunityToolkit.Mvvm

# Tests
dotnet add tests/Person.BusinessLibrary.Tests package Csla.TestHelpers --version 10.0.0-beta-0022-gbd53196668
```

### 1.3 Project References
```powershell
# BusinessLibrary references Dal
dotnet add src/Person.BusinessLibrary reference src/Person.Dal

# DalMock references Dal
dotnet add src/Person.DalMock reference src/Person.Dal

# AppServer references BusinessLibrary and DalMock
dotnet add src/Person.AppServer reference src/Person.BusinessLibrary src/Person.DalMock

# Blazor Server references BusinessLibrary (for server-side rendering)
dotnet add src/Person.Blazor.App/Person.Blazor.App reference src/Person.BusinessLibrary

# Blazor Client references BusinessLibrary (types needed for WebAssembly)
dotnet add src/Person.Blazor.App/Person.Blazor.App.Client reference src/Person.BusinessLibrary

# MAUI references BusinessLibrary
dotnet add src/Person.Maui.App reference src/Person.BusinessLibrary

# Tests reference BusinessLibrary and DalMock
dotnet add tests/Person.BusinessLibrary.Tests reference src/Person.BusinessLibrary src/Person.DalMock
```

---

## Phase 2: Data Access Layer (Person.Dal)

### Files to Create:
| File | Purpose |
|------|---------|
| `src/Person.Dal/PersonDto.cs` | Data transfer object (Id, FirstName, LastName) |
| `src/Person.Dal/IPersonDal.cs` | DAL interface with CRUD operations |
| `src/Person.Dal/DataNotFoundException.cs` | Exception for missing data |

### Key Implementation:
- `PersonDto` - simple POCO with Id, FirstName, LastName
- `IPersonDal` - interface with FetchAsync, InsertAsync, UpdateAsync, DeleteAsync methods
- `DataNotFoundException` - thrown when fetching non-existent person

---

## Phase 3: Mock Data Access Layer (Person.DalMock)

### Files to Create:
| File | Purpose |
|------|---------|
| `src/Person.DalMock/MockDb.cs` | Static in-memory storage with seed data |
| `src/Person.DalMock/PersonDalMock.cs` | IPersonDal implementation |
| `src/Person.DalMock/ConfigurationExtensions.cs` | `AddDalMock()` DI extension |

### MockDb Pattern:
- Static `List<PersonDto>` with thread-safe access via lock
- Seed data: John Doe, Jane Smith

---

## Phase 4: Business Library (Person.BusinessLibrary)

### Files to Create:
| File | Purpose |
|------|---------|
| `src/Person.BusinessLibrary/PersonEdit.cs` | `BusinessBase<PersonEdit>` - editable person with CRUD |
| `src/Person.BusinessLibrary/PersonInfo.cs` | `ReadOnlyBase<PersonInfo>` - read-only person for lists |
| `src/Person.BusinessLibrary/PersonList.cs` | `ReadOnlyListBase<PersonList, PersonInfo>` - collection |
| `src/Person.BusinessLibrary/Rules/FullNameRule.cs` | Computes FullName from FirstName + LastName |
| `src/Person.BusinessLibrary/Rules/IdShouldBeUnique.cs` | Async validation for unique Id |

### PersonEdit Key Features:
- Properties: Id, FirstName, LastName, FullName (computed)
- Data portal methods: `[Create]`, `[Fetch]`, `[Insert]`, `[Update]`, `[Delete]`, `[DeleteSelf]`
- DAL injection via `[Inject] IPersonDal dal`
- Business rules: Required, MaxLength, FullNameRule, IdShouldBeUnique

---

## Phase 5: AppServer Configuration

### Files to Create/Modify:
| File | Purpose |
|------|---------|
| `src/Person.AppServer/Program.cs` | CSLA server configuration + CORS |
| `src/Person.AppServer/Controllers/DataPortalController.cs` | Inherits `HttpPortalController` |
| `src/Person.AppServer/appsettings.json` | Server URL configuration |

### Program.cs Key Config:
```csharp
builder.Services.AddCsla(o => o.AddAspNetCore());
builder.Services.AddDalMock();  // Register DAL
builder.Services.AddControllers();
builder.Services.AddCors(...);  // Allow Blazor/MAUI clients

app.UseCors();
app.MapControllers();
```

### DataPortalController Pattern:
```csharp
[Route("api/[controller]")]
[ApiController]
public class DataPortalController(ApplicationContext applicationContext)
    : Csla.Server.Hosts.HttpPortalController(applicationContext)
{
    [HttpGet]
    public string Get() => "DataPortal running...";
}
```

---

## Phase 6: Blazor Server Configuration

### Files to Create/Modify:
| File | Purpose |
|------|---------|
| `src/Person.Blazor.App/Person.Blazor.App/Program.cs` | CSLA Blazor server config |
| `src/Person.Blazor.App/Person.Blazor.App/Controllers/DataPortalController.cs` | HTTP data portal endpoint |
| `src/Person.Blazor.App/Person.Blazor.App/Controllers/CslaStateController.cs` | State sync endpoint |
| `src/Person.Blazor.App/Person.Blazor.App/Components/_Imports.razor` | CSLA/BusinessLibrary usings |

### Server Program.cs Key Config:
```csharp
builder.Services.AddCsla(o => o
    .AddAspNetCore()
    .AddServerSideBlazor(ssb => ssb.UseInMemoryApplicationContextManager = false));
builder.Services.AddHttpContextAccessor();
builder.Services.AddRenderModeDetection();
builder.Services.AddControllers();

app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Person.Blazor.App.Client._Imports).Assembly);
```

---

## Phase 7: Blazor Client Configuration

### Files to Create/Modify:
| File | Purpose |
|------|---------|
| `src/Person.Blazor.App/Person.Blazor.App.Client/Program.cs` | CSLA WebAssembly config |
| `src/Person.Blazor.App/Person.Blazor.App.Client/_Imports.razor` | CSLA/BusinessLibrary usings |

### Client Program.cs Key Config:
```csharp
builder.Services.AddCsla(o => o
    .AddBlazorWebAssembly(bw => bw.SyncContextWithServer = true)
    .DataPortal(dp => dp.AddClientSideDataPortal(cp => cp
        .UseHttpProxy(hp => hp.DataPortalUrl = "/api/dataportal"))));
builder.Services.AddRenderModeDetection();
```

---

## Phase 8: Blazor UI Components

### Files to Create in `src/Person.Blazor.App/Person.Blazor.App.Client/Components/`:
| File | Purpose |
|------|---------|
| `TextInput.razor` | Input bound to `IPropertyInfo` with validation |
| `TextInputRow.razor` | Table row wrapper for TextInput |
| `LabelRow.razor` | Read-only table row display |

### Component Pattern:
```razor
@code {
    [Parameter] public Csla.Blazor.IPropertyInfo Property { get; set; }

    private string TextValue
    {
        get => (string)Property.Value;
        set => Property.Value = value;
    }
}
```

---

## Phase 9: Blazor UI Pages

### Files to Create in `src/Person.Blazor.App/Person.Blazor.App.Client/Pages/`:
| File | Route | Purpose |
|------|-------|---------|
| `PersonListPage.razor` | `/persons` | List all persons with Edit/Delete |
| `PersonEditPage.razor` | `/person` `/person/{Id}` | Create/Edit person |

### Page Pattern (using ViewModel<T>):
```razor
@page "/persons"
@rendermode InteractiveAuto

@inject ViewModel<PersonList> vm
@inject IDataPortal<PersonList> portal
@inject Csla.Blazor.State.StateManager StateManager
@inject RenderModeProvider renderModeProvider

@code {
    public bool IsInteractive { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await StateManager.InitializeAsync();  // REQUIRED on every page
        var renderMode = renderModeProvider.GetRenderMode(this);
        IsInteractive = renderMode.IsInteractive();

        if (IsInteractive)
        {
            await vm.RefreshAsync(() => portal.FetchAsync());
        }
    }
}
```

### Edit Page Key Features:
- `vm.Saved += () => NavigationManager.NavigateTo("persons");`
- `vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(StateHasChanged);`
- `vm.GetPropertyInfo(() => vm.Model.FirstName)` for component binding
- `vm.SaveAsync()` for save button
- `vm.Model.IsSavable` for button disabled state

### Update NavMenu.razor:
Add navigation link to `/persons`.

---

## Phase 10: MAUI App Configuration

### Files to Create/Modify:
| File | Purpose |
|------|---------|
| `src/Person.Maui.App/MauiProgram.cs` | CSLA + DI configuration |
| `src/Person.Maui.App/AppShell.xaml` | Navigation shell with routes |
| `src/Person.Maui.App/appsettings.json` | AppServer URL configuration |

### MauiProgram.cs Key Config:
```csharp
builder.Services.AddCsla(o => o
    .DataPortal(dp => dp.AddClientSideDataPortal(cp => cp
        .UseHttpProxy(hp => hp.DataPortalUrl = "https://localhost:5001/api/dataportal"))));

// Register ViewModels and Pages
builder.Services.AddTransient<PersonListViewModel>();
builder.Services.AddTransient<PersonEditViewModel>();
builder.Services.AddTransient<PersonListPage>();
builder.Services.AddTransient<PersonEditPage>();
```

---

## Phase 11: MAUI ViewModels

### Files to Create in `src/Person.Maui.App/ViewModels/`:
| File | Purpose |
|------|---------|
| `PersonListViewModel.cs` | List view logic with load/delete commands |
| `PersonEditViewModel.cs` | Edit view logic with load/save commands |

### ViewModel Pattern (using CommunityToolkit.Mvvm):
```csharp
public partial class PersonListViewModel : ObservableObject
{
    private readonly IDataPortal<PersonList> _personListPortal;

    [ObservableProperty]
    private PersonList? _persons;

    [RelayCommand]
    private async Task LoadPersonsAsync()
    {
        Persons = await _personListPortal.FetchAsync();
    }
}
```

---

## Phase 12: MAUI Views

### Files to Create in `src/Person.Maui.App/Views/`:
| File | Purpose |
|------|---------|
| `PersonListPage.xaml` | CollectionView of persons with swipe actions |
| `PersonEditPage.xaml` | Entry fields for person editing |

### Android Configuration:
- Target Framework: `net10.0-android`
- Required permissions in AndroidManifest.xml: `INTERNET`, `ACCESS_NETWORK_STATE`

---

## Phase 13: Tests

### File to Create:
| File | Purpose |
|------|---------|
| `tests/Person.BusinessLibrary.Tests/PersonEditTests.cs` | Test CRUD, FullName computation, validation |

### Test Pattern:
```csharp
[Fact]
public async Task Create_ShouldGenerateId()
{
    var portal = _scope.ServiceProvider.GetRequiredService<IDataPortal<PersonEdit>>();
    var person = await portal.CreateAsync();
    Assert.NotNull(person.Id);
    Assert.True(person.IsNew);
}
```

---

## Verification Steps

1. **Build Solution**: `dotnet build PersonManagement.sln`
2. **Run Tests**: `dotnet test`
3. **Start AppServer**: `dotnet run --project src/Person.AppServer` (runs on https://localhost:5001)
4. **Start Blazor App**: `dotnet run --project src/Person.Blazor.App/Person.Blazor.App` (separate terminal)
5. **Test Blazor UI**:
   - Navigate to `/persons` - see seeded data
   - Click "Add New Person" - creates with generated Id
   - Enter FirstName/LastName - FullName computes automatically
   - Save - redirects to list with new person
   - Edit existing - loads and allows updates
   - Delete - removes from list
6. **Test MAUI App** (requires Android emulator or device):
   - `dotnet build src/Person.Maui.App -f net10.0-android`
   - Deploy to emulator and verify same CRUD functionality

---

## Implementation Order

1. Phase 1: Solution setup, NuGet packages, project references
2. Phase 2: Person.Dal (DTOs, interfaces, exception)
3. Phase 3: Person.DalMock (MockDb, implementation, DI extension)
4. Phase 4: Person.BusinessLibrary (Rules, PersonEdit, PersonInfo, PersonList)
5. Phase 5: Person.AppServer (Program.cs, DataPortalController)
6. Phase 6-7: Person.Blazor.App Server & Client configuration
7. Phase 8-9: Blazor UI Components and Pages
8. Phase 10-12: Person.Maui.App (MauiProgram, ViewModels, Views)
9. Phase 13: Tests
10. Build and verify all components

---

## Critical Files Summary

| Project | Critical Files |
|---------|----------------|
| Person.Dal | `PersonDto.cs`, `IPersonDal.cs`, `DataNotFoundException.cs` |
| Person.DalMock | `MockDb.cs`, `PersonDalMock.cs`, `ConfigurationExtensions.cs` |
| Person.BusinessLibrary | `PersonEdit.cs`, `PersonInfo.cs`, `PersonList.cs`, `Rules/*.cs` |
| Person.AppServer | `Program.cs`, `Controllers/DataPortalController.cs` |
| Person.Blazor.App | `Program.cs`, `Controllers/*.cs`, `Components/_Imports.razor` |
| Person.Blazor.App.Client | `Program.cs`, `Pages/*.razor`, `Components/*.razor`, `_Imports.razor` |
| Person.Maui.App | `MauiProgram.cs`, `AppShell.xaml`, `ViewModels/*.cs`, `Views/*.xaml` |
