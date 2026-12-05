# TimeZone – E-Commerce Watch Store

## About the Project

TimeZone is an E-Commerce Watch Store developed using ASP.NET Core. The platform is designed to allow customers to explore watches and accessories and purchase products online.

The project follows **Clean Architecture** to maintain separation of concerns, improve maintainability, and keep the application organized into independent layers.

## Technologies Used

- C#
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- Visual Studio 2026
- Git & GitHub

## Project Structure

```text
TimeZone/
│
├── TimeZone.Domain/
├── TimeZone.Application/
├── TimeZone.Infrastructure/
├── TimeZone.Web/
│
├── TimeZone.sln
└── README.md
```

## Getting Started

### Prerequisites

- Visual Studio 2026
- .NET SDK compatible with the project
- SQL Server

### Setup Instructions

1. Clone this repository:

   ```bash
   git clone <[repository-url](https://github.com/msubhan-cyber/TimeZone)>
   ```

2. Open `TimeZone.sln` in Visual Studio.

3. Configure the database connection string in the appropriate configuration file.

4. Restore NuGet packages.

5. Build and run the application.
