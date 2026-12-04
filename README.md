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

## Project Architecture

The solution is divided into four main layers:

### 1. TimeZone.Domain

Contains the core business entities, enums, constants, and domain-related logic.

### 2. TimeZone.Application

Contains application services, interfaces, DTOs, and business use cases.

### 3. TimeZone.Infrastructure

Handles database operations, Entity Framework Core configurations, repositories, and Identity implementation.

### 4. TimeZone.Web

Contains the presentation layer, including MVC controllers, views, and web-related functionality.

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
   git clone <repository-url>
   ```

2. Open `TimeZone.sln` in Visual Studio.

3. Configure the database connection string in the appropriate configuration file.

4. Restore NuGet packages.

5. Build and run the application.

## Development Workflow

- The `main` branch contains the integrated project.
- New features should be developed in separate feature branches.
- Changes should be submitted through Pull Requests.
- README.md should be updated when important project changes are introduced.

## Project Status

Initial Clean Architecture project structure has been created. Application features and functionality are under development.
