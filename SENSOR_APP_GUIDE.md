# Sensor Management Application - User Guide

## Features Implemented

### ✅ Complete CRUD Operations
- **Create** - Add new sensors
- **Read** - View all sensors in a list
- **Update** - Edit existing sensors
- **Delete** - Remove sensors (with confirmation)

### ✅ Database Integration
- Entity Framework Core with SQL Server
- LocalDB connection (NobleDB)
- Automatic migrations on startup

### ✅ Modern UI
- Clean WPF interface with MVVM pattern
- Blue theme (#2196F3)
- DataGrid for sensor list
- Form view for add/edit operations

## How to Use

### 1. Starting the Application
- The app automatically runs database migrations on startup
- Sensors are loaded automatically when the main window opens

### 2. Viewing Sensors
- All sensors are displayed in the DataGrid
- Shows: ID, Name, Type, and Location
- Click "Load Sensors" to refresh the list

### 3. Adding a Sensor
1. Click the **"Add Sensor"** button
2. Fill in the form:
   - Name (required)
   - Sensor Type (required)
   - Location (required)
3. Click **"Save"** to add the sensor
4. Click **"Cancel"** to go back without saving

### 4. Editing a Sensor
1. Select a sensor from the list
2. Click the **"Edit Sensor"** button
3. Modify the fields as needed
4. Click **"Save"** to update
5. Click **"Cancel"** to discard changes

### 5. Deleting a Sensor
1. Select a sensor from the list
2. Click the **"Delete Sensor"** button
3. Confirm the deletion in the popup dialog
4. The sensor will be removed from the database

## Technical Details

### Services Implemented
- **SensorQueryService** - Handles all read operations
- **SensorCommandService** - Handles create, update, delete operations

### Navigation
- MainViewModel manages view navigation
- Seamless switching between list and form views
- Automatic refresh after save operations

### Database
- **Table**: Sensors
- **Columns**: Id (PK), Name, SensorType, Location
- **Connection**: LocalDB (NobleDB)

## Troubleshooting

### Can't Add Sensor?
- Make sure all fields are filled in (Name, Type, Location)
- Check that the database connection is working
- Verify LocalDB is installed and running

### Sensors Not Loading?
- Click the "Load Sensors" button
- Check the connection string in appsettings.json
- Ensure migrations have run successfully

### Edit/Delete Buttons Disabled?
- You must select a sensor from the list first
- Click on a row in the DataGrid to select it

## Next Steps

You can now:
1. Run the application
2. Add sensors to test the functionality
3. Edit and delete sensors as needed
4. The data persists in the NobleDB database
