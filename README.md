# CSLA.NET Person Management Application

A multi-platform demonstration application showcasing the CSLA.NET framework with a Person management system implementing CRUD operations across Blazor Web and .NET MAUI Android platforms.

## Technology Stack

- **.NET 10**
- **CSLA.NET 10.0.0-beta-0022**
- **Blazor Auto** (Server + WebAssembly interactivity)
- **.NET MAUI** (Android)
- **Marimer.Blazor.RenderMode** for render mode detection

## Architecture

```
┌─────────────────────┐     ┌─────────────────────┐
│   Blazor Web App    │     │   MAUI Android App  │
│  (Server + WASM)    │     │                     │
└─────────┬───────────┘     └──────────┬──────────┘
          │                            │
          │         HTTP/HTTPS         │
          └──────────────┬─────────────┘
                         │
                         ▼
              ┌─────────────────────┐
              │   Person.AppServer  │
              │   (Data Portal API) │
              └──────────┬──────────┘
                         │
                         ▼
              ┌─────────────────────┐
              │ Person.BusinessLib  │
              │  (CSLA Objects)     │
              └──────────┬──────────┘
                         │
                         ▼
              ┌─────────────────────┐
              │   Person.DalMock    │
              │  (In-Memory Data)   │
              └─────────────────────┘
```

## Solution Structure

```
PersonManagement.sln
├── src/
│   ├── Person.Dal/                    # DAL interfaces and DTOs
│   ├── Person.DalMock/                # In-memory DAL implementation
│   ├── Person.BusinessLibrary/        # CSLA business objects and rules
│   ├── Person.AppServer/              # ASP.NET Core API (Data Portal host)
│   ├── Person.Blazor.App/             # Blazor Server project
│   │   └── Person.Blazor.App.Client/  # Blazor WebAssembly client
│   └── Person.Maui.App/               # .NET MAUI Android app
└── tests/
    └── Person.BusinessLibrary.Tests/  # Unit tests
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- For MAUI development:
  - .NET MAUI workload: `dotnet workload install maui-android`
  - Android SDK (API 35+)
  - Android emulator or physical device

## Getting Started

### 1. Clone and Build

```bash
git clone <repository-url>
cd Person
dotnet build PersonManagement.sln
```

### 2. Run Tests

```bash
dotnet test
```

### 3. Run the Application

#### Start the AppServer (required for both clients)

```bash
dotnet run --project src/Person.AppServer
```

The server runs on `https://localhost:5001`.

#### Run Blazor Web App (in a separate terminal)

```bash
dotnet run --project src/Person.Blazor.App/Person.Blazor.App
```

Navigate to `https://localhost:5031` in your browser.

#### Run MAUI Android App

For Android emulator:
```bash
dotnet build src/Person.Maui.App -f net10.0-android -t:Run
```

For physical device:
1. Enable USB debugging on your Android device
2. Connect via USB
3. Start AppServer with mobile profile:
   ```bash
   dotnet run --project src/Person.AppServer --launch-profile https-mobile
   ```
4. Deploy the app:
   ```bash
   dotnet build src/Person.Maui.App -f net10.0-android -t:Run
   ```

**Note:** Update the IP address in `src/Person.Maui.App/MauiProgram.cs` to match your development machine's IP.

## Features

- **Person List**: View all persons with edit and delete options
- **Add Person**: Create new person with auto-generated ID
- **Edit Person**: Modify existing person details
- **Delete Person**: Remove person from the system
- **Computed Properties**: Full name automatically computed from first and last name
- **Validation**: Required fields, max length, and unique ID validation

## CSLA.NET Patterns Used

### Business Objects
- `BusinessBase<T>` - Editable objects (PersonEdit)
- `ReadOnlyBase<T>` - Read-only info objects (PersonInfo)
- `ReadOnlyListBase<T,C>` - Read-only collections (PersonList)

### Data Portal
- Remote data portal via HTTP proxy
- Server-side data portal hosting
- Attribute-based data portal methods: `[Create]`, `[Fetch]`, `[Insert]`, `[Update]`, `[Delete]`

### Business Rules
- Built-in rules: `Required`, `MaxLength`
- Custom rules: `FullNameRule` (computed property), `IdShouldBeUnique`

## Project Dependencies

| Project | References |
|---------|------------|
| Person.BusinessLibrary | Person.Dal |
| Person.DalMock | Person.Dal |
| Person.AppServer | Person.BusinessLibrary, Person.DalMock |
| Person.Blazor.App | Person.BusinessLibrary |
| Person.Blazor.App.Client | Person.BusinessLibrary |
| Person.Maui.App | Person.BusinessLibrary |

## Configuration

### AppServer URLs
- Default: `https://localhost:5001` (localhost only)
- Mobile: `https://0.0.0.0:5001` (all interfaces)

### MAUI Network Configuration
The MAUI app is configured to:
- Use `10.0.2.2` for Android emulator (maps to host localhost)
- Use configurable IP for physical devices
- Accept self-signed development certificates

## Seed Data

The mock DAL includes seed data:
- John Doe
- Jane Smith

## License

This project is provided as a demonstration of CSLA.NET capabilities.
