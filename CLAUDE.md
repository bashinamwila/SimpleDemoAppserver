# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a CSLA.NET Person Management Application - a multi-platform demonstration app showcasing the CSLA.NET framework. The application implements a Person management system with CRUD operations across Blazor Web and .NET MAUI Android platforms.

## Technology Stack

- **.NET Version:** .NET 10
- **CSLA.NET Version:** 10.0.0-beta-0022-gbd53196668
- **Architecture:** N-Tier with Remote Data Portal

## Solution Architecture

```
PersonManagement.sln
├── src/
│   ├── Person.BusinessLibrary/    # CSLA business objects, rules, data portal methods
│   ├── Person.Dal/                # DAL interface (IPersonDal) and DTOs
│   ├── Person.DalMock/            # In-memory DAL implementation
│   ├── Person.AppServer/          # ASP.NET Core API hosting CSLA Data Portal
│   ├── Person.Blazor.App/         # Blazor server project (Auto interactivity)
│   │   └── Person.Blazor.App.Client/  # Blazor WebAssembly client
│   └── Person.Maui.App/           # .NET MAUI Android app
└── tests/
    └── Person.BusinessLibrary.Tests/
```

## Project Dependencies

- UI clients (Blazor, MAUI) → Person.BusinessLibrary → HTTP → Person.AppServer
- Person.AppServer → Person.BusinessLibrary + Person.Dal + Person.DalMock
- Person.BusinessLibrary → Person.Dal (interfaces only)
- Person.DalMock → Person.Dal

## Build and Run Commands

```bash
# Build entire solution
dotnet build PersonManagement.sln

# Run the AppServer (required for client apps)
dotnet run --project src/Person.AppServer

# Run Blazor app (separate terminal, requires AppServer running)
dotnet run --project src/Person.Blazor.App

# Run tests
dotnet test

# Run a single test
dotnet test --filter "FullyQualifiedName~TestMethodName"
```

## CSLA.NET Patterns

### Business Object Pattern
Business objects inherit from CSLA base classes:
- `BusinessBase<T>` - editable objects with CRUD
- `ReadOnlyBase<T>` - read-only info objects
- `ReadOnlyListBase<T,C>` - read-only collections

### Property Registration
```csharp
public static readonly PropertyInfo<string> NameProperty =
    RegisterProperty<string>(nameof(Name));
public string Name
{
    get => GetProperty(NameProperty);
    set => SetProperty(NameProperty, value);
}
```

### Data Portal Methods
Use attributes: `[Create]`, `[Fetch]`, `[Insert]`, `[Update]`, `[Delete]`, `[DeleteSelf]`, `[FetchChild]`

DAL injection via `[Inject]` attribute:
```csharp
[Fetch]
private async Task FetchAsync(string id, [Inject] IPersonDal dal)
```

### Business Rules
- Add rules in `AddBusinessRules()` override
- Derive from `BusinessRule` for sync rules, `BusinessRuleAsync` for async
- Use `InputProperties` and `AffectedProperties` for computed values

## Key Implementation Notes

### Data Portal Controller
Inherit from `Csla.Server.Hosts.HttpPortalController`:
```csharp
[Route("api/[controller]")]
[ApiController]
public class DataPortalController(ApplicationContext applicationContext)
    : Csla.Server.Hosts.HttpPortalController(applicationContext)
```

### CSLA Service Registration
AppServer:
```csharp
builder.Services.AddCsla(o => o.AddAspNetCore());
builder.Services.AddTransient<IPersonDal, PersonDalMock>();
```

Blazor Client (WebAssembly):
```csharp
builder.Services.AddCsla(_ => _
    .AddBlazorWebAssembly(_ => _.SyncContextWithServer = true)
    .DataPortal(_ => _.AddClientSideDataPortal(_ => _
        .UseHttpProxy(_ => _.DataPortalUrl = "/api/dataportal"))));
```

### Blazor State Management
Every Blazor page must initialize the state manager:
```csharp
@inject Csla.Blazor.State.StateManager StateManager

protected override async Task OnInitializedAsync()
{
    await StateManager.InitializeAsync();
}
```

## Reference Materials

- PRD: `CSLA-Person-Management-PRD.md` - Complete requirements and code samples
- Sample: `Sample CSLA.NET ProjectTracker.txt` - Reference implementation patterns
