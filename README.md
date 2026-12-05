<div align="center">

# SchoolAppCoreRazor

**A school management web application built with ASP.NET Core Razor Pages and Entity Framework Core.**

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Razor%20Pages-512BD4?logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core/razor-pages/)
[![Database](https://img.shields.io/badge/Database-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)

</div>

---

## Overview

`SchoolAppCoreRazor` is a school information management application with a Razor Pages interface. The application uses Entity Framework Core to work with SQL Server and organizes data around entities such as students, instructors, courses, departments, and enrollments.

## Features

- Management pages for students, instructors, courses, departments, and enrollments.
- SQL Server integration through Entity Framework Core.
- User interface built with ASP.NET Core Razor Pages.
- Automatic database creation when the application starts for the first time and the database does not exist.

## Technology Stack

- C# and ASP.NET Core Razor Pages
- .NET 10
- Entity Framework Core 10
- SQL Server
- HTML, CSS, and JavaScript

## Getting Started

### Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server or SQL Server LocalDB

### Installation and Running

```bash
git clone https://github.com/PhamMinh-777/Lab8_SE_524K0023.git
cd Lab8_SE_524K0023
dotnet restore
dotnet run
```

Open the address displayed in the terminal (usually `https://localhost:xxxx`) in a browser.

### Database Configuration

The `SchoolDBConnectionString` connection string is declared in `appsettings.json`. The current configuration uses SQL Server LocalDB:

```json
{
  "ConnectionStrings": {
    "SchoolDBConnectionString": "Server=(localdb)\\MSSQLLocalDB;Database=SchoolDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

If you use another SQL Server instance, update the connection string accordingly. Do not commit credentials or deployment secrets to Git; use User Secrets or environment variables instead.

> The application calls `EnsureCreatedAsync()` during startup to create the database if it does not exist. For projects that require long-term schema change management, consider using Entity Framework Core migrations.

## Project Structure

```text
.
├── Models/          # Domain models and SchoolContext
├── Pages/           # Razor Pages for application features
│   ├── Courses/
│   ├── Departments/
│   ├── Enrollments/
│   ├── Instructors/
│   └── Students/
├── wwwroot/         # Static assets
├── Program.cs       # Service registration and application configuration
└── appsettings.json # Application configuration and connection string
```

## Contributing

You can create an issue to report bugs or suggest features. When submitting a pull request, please describe the changes and how they were tested.

## License

This repository does not currently specify a license. Add a `LICENSE` file if the project should be distributed under a specific license.
