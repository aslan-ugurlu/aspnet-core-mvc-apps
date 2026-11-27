# ASP.NET Core MVC Apps

Two server-rendered web applications built with **ASP.NET Core 8 MVC**, **Entity Framework Core** and **ASP.NET Core Identity**. Each one follows the standard MVC layout: model, EF Core migrations, controller and Razor views, with full create / read / update / delete flows and user registration and login.

| App | Folder | Domain model |
|---|---|---|
| **Camp Booking** | [`camp-booking/`](camp-booking) | Camps with name, capacity and fee |
| **School Registry** | [`school-registry/`](school-registry) | Schools with name, category, city and student count |

## Stack

- .NET 8, ASP.NET Core MVC, Razor views
- Entity Framework Core 8 with SQL Server (LocalDB by default) and code-first migrations
- ASP.NET Core Identity (default UI) for registration and login
- Bootstrap

## Running an app

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download) and SQL Server LocalDB (installed with Visual Studio).

```bash
cd camp-booking/CampBooking          # or school-registry/SchoolRegistry
dotnet tool install --global dotnet-ef   # once
dotnet ef database update            # create the database from migrations
dotnet run
```

Each app also opens directly in Visual Studio through its `.sln` file. The connection string is in `appsettings.json`.

## Layout

```
camp-booking/
  CampBooking.sln
  CampBooking/
    Models/        kamp entity
    Data/          DbContext and migrations
    Controllers/   kampsController (CRUD)
    Views/kamps/   Index, Create, Edit, Details, Delete
school-registry/
  SchoolRegistry.sln
  SchoolRegistry/  same structure, okul entity
```
