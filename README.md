# GymTrack – Workout Plan Management System

## Project Description

GymTrack is a C# Windows Forms application that allows users to manage workout plans. It uses SQL Server LocalDB to store workout plan records.

## Features

- Add workout plans.
- View saved workout plans.
- Update selected workout plans.
- Delete selected workout plans.
- Validate workout goals, experience levels, and workout days.
- Use parameterized SQL queries for database operations.

## Technologies Used

- C#
- .NET 10 Windows Forms
- Microsoft SQL Server LocalDB
- Microsoft.Data.SqlClient
- Visual Studio Community

## Requirements

- Visual Studio Community with the .NET 10 Windows Forms development workload.
- .NET 10 SDK.
- SQL Server LocalDB.
- Microsoft.Data.SqlClient NuGet package.

## Database Setup

1. Open SQL Server Management Studio.
2. Connect to `(localdb)\MSSQLLocalDB`.
3. Open `Week3_Prototype/Database/GymTrackDB_Setup.sql`.
4. Execute the SQL script to create the `GymTrackDB` database and `WorkoutPlans` table.

## How to Run

1. Clone or download this repository.
2. Open `Week3_Prototype/Week3_Prototype.csproj` in Visual Studio.
3. Restore the NuGet packages.
4. Make sure the database setup script has been executed.
5. Check the connection string in `DatabaseHelper.cs`.
6. Build and run the application.

## Database Connection

The application uses Windows Authentication with SQL Server LocalDB. No database password is required in the project.

## Project Structure

- `Week3_Prototype/Form1.cs` – Windows Forms interface and event handlers.
- `Week3_Prototype/WorkoutPlan.cs` – Workout plan class and validation.
- `Week3_Prototype/DatabaseHelper.cs` – Database CRUD operations.
- `Week3_Prototype/Database/GymTrackDB_Setup.sql` – Database setup script.

## Author

Developed as part of the C# Language course, BSIT.