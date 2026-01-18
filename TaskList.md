# Implementation Task List

## Phase 1: Solution and Project Setup
- [ ] Create solution and directories
- [ ] Create Person.Dal project
- [ ] Create Person.DalMock project
- [ ] Create Person.BusinessLibrary project
- [ ] Create Person.AppServer project
- [ ] Create Person.Blazor.App project (with Client)
- [ ] Create Person.Maui.App project
- [ ] Create Person.BusinessLibrary.Tests project
- [ ] Add all projects to solution
- [ ] Add NuGet packages
- [ ] Add project references

## Phase 2: Data Access Layer (Person.Dal)
- [ ] Create PersonDto.cs
- [ ] Create IPersonDal.cs
- [ ] Create DataNotFoundException.cs

## Phase 3: Mock Data Access Layer (Person.DalMock)
- [ ] Create MockDb.cs
- [ ] Create PersonDalMock.cs
- [ ] Create ConfigurationExtensions.cs

## Phase 4: Business Library (Person.BusinessLibrary)
- [ ] Create Rules/FullNameRule.cs
- [ ] Create Rules/IdShouldBeUnique.cs
- [ ] Create PersonEdit.cs
- [ ] Create PersonInfo.cs
- [ ] Create PersonList.cs

## Phase 5: AppServer Configuration
- [ ] Configure Program.cs
- [ ] Create Controllers/DataPortalController.cs
- [ ] Configure appsettings.json

## Phase 6: Blazor Server Configuration
- [ ] Configure Program.cs
- [ ] Create Controllers/DataPortalController.cs
- [ ] Create Controllers/CslaStateController.cs
- [ ] Update Components/_Imports.razor

## Phase 7: Blazor Client Configuration
- [ ] Configure Program.cs
- [ ] Update _Imports.razor

## Phase 8: Blazor UI Components
- [ ] Create Components/TextInput.razor
- [ ] Create Components/TextInputRow.razor
- [ ] Create Components/LabelRow.razor

## Phase 9: Blazor UI Pages
- [ ] Create Pages/PersonListPage.razor
- [ ] Create Pages/PersonEditPage.razor
- [ ] Update NavMenu.razor

## Phase 10: MAUI App Configuration
- [ ] Configure MauiProgram.cs
- [ ] Configure AppShell.xaml

## Phase 11: MAUI ViewModels
- [ ] Create ViewModels/PersonListViewModel.cs
- [ ] Create ViewModels/PersonEditViewModel.cs

## Phase 12: MAUI Views
- [ ] Create Views/PersonListPage.xaml
- [ ] Create Views/PersonEditPage.xaml
- [ ] Configure AndroidManifest.xml

## Phase 13: Tests
- [ ] Create PersonEditTests.cs

## Final Verification
- [ ] Build solution
- [ ] Run tests
- [ ] Test Blazor app
- [ ] Test MAUI app
