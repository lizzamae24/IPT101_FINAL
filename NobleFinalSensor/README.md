# NobleFinalSensor - Sensor Management System

## Overview
A WPF application for managing sensors using MVVM architecture pattern.

## Project Structure

### ViewModels
- **ViewModelBase.cs** - Base class with INotifyPropertyChanged implementation
- **MainViewModel.cs** - Main application view model with navigation
- **SensorListViewModel.cs** - Manages sensor list display and operations
- **SensorFormViewModel.cs** - Handles add/edit sensor forms

### Views
- **MainWindow.xaml** - Main application window with header and content area
- **SensorListView.xaml** - DataGrid displaying sensors with action buttons
- **SensorFormView.xaml** - Form for adding/editing sensor details

### Commands
- **RelayCommand.cs** - ICommand implementation for binding UI actions

### Converters
- **EditModeConverter.cs** - Converts boolean to "Add"/"Edit" text

### Stores
- **SensorStore.cs** - Manages sensor data with ObservableCollection

## Features

### Sensor List View
- Load sensors from database
- Display sensors in a DataGrid (ID, Name, Type, Location)
- Add new sensor
- Edit existing sensor
- Delete sensor
- Loading indicator

### Sensor Form View
- Add new sensor with Name, Type, and Location
- Edit existing sensor details
- Form validation
- Save and Cancel actions

## UI Design
- Modern blue theme (#2196F3)
- Styled buttons with hover effects
- Clean DataGrid with alternating row colors
- Responsive layout

## Dependencies
- .NET 9.0
- WPF
- Entity Framework Core SQL Server
- Microsoft.Extensions.Configuration.Json
- Microsoft.Extensions.DependencyInjection
- NobleFinalDomain (Domain models)
- NobleFinalFramework (Commands, Queries, DTOs)

## Configuration

### appsettings.json
The application uses `appsettings.json` for configuration:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=NobleDB;..."
  }
}
```

### Dependency Injection
The application is configured with DI in `App.xaml.cs`:
- Configuration is loaded from appsettings.json
- Services are registered in ConfigureServices method
- MainWindow receives MainViewModel via constructor injection

### Configuration Helper
Use `ConfigurationHelper.GetConnectionString()` to access the connection string from anywhere in the application.

## Usage
The application uses dependency injection pattern. To fully integrate:
1. Implement ISensorQueryService and ISensorCommandService
2. Register implementations in App.xaml.cs ConfigureServices method
3. Services will be automatically injected into ViewModels
