# TaskFlow

TaskFlow is a team task-management web application built with ASP.NET Core MVC. It helps small teams organize work in shared teams and projects, assign tasks, discuss work, and follow project activity.

## Features

- ASP.NET Core Identity registration and sign-in with `User` and `Administrator` roles.
- Teams with owner, manager, and member roles. Owners and managers can add registered users.
- Projects associated with teams and visible to team members.
- Tasks with status, priority, due date, and optional assignee.
- Task comments and subtasks.
- Status and priority filters, plus pagination for project and task lists.
- Project activity history.
- An administrator area with dashboard, user list, and project list.
- Custom HTTP status-code error pages.
- Development-only sample accounts and a sample team, project, and tasks.

## Screenshots

### Home page
![TaskFlow home page](docs/screenshots/home.png)

### Teams
![Teams page](docs/screenshots/teams.png)

### Project tasks
![Project tasks page](docs/screenshots/projects.png)

### Task details
![Task details page](docs/screenshots/task-details.png)

### Admin dashboard
![Admin dashboard](docs/screenshots/admin-dashboard.png)

## Architecture

The solution separates persistence, business logic, presentation models, and the web application:

| Project | Responsibility |
| --- | --- |
| `TaskFlow.Data.Models` | EF Core entity models, enums, and validation constants. |
| `TaskFlow.Data` | `ApplicationDbContext`, repositories, SQL Server configuration, and migrations. |
| `TaskFlow.Services` | Team, project, task, comment, subtask, activity-log, and admin business logic. |
| `TaskFlow.Web.ViewModels` | Input models and view models used by MVC pages. |
| `TaskFlow.Web` | MVC controllers and Razor views, Identity pages, authorization, and dependency injection. |
| `TaskFlow.Tests` | NUnit unit tests for the service layer using Moq and MockQueryable. |

Services depend on repository interfaces. Controllers use services and view models instead of accessing entity models directly.

## Requirements

- .NET 10 SDK
- Microsoft SQL Server
- Visual Studio 2022, JetBrains Rider, or the .NET CLI

## Setup

1. Clone the repository and open `TaskFlow.slnx`.
2. Configure a SQL Server connection string without committing credentials:

   ```powershell
   dotnet user-secrets init --project TaskFlow.Web
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=TaskFlow;Trusted_Connection=True;TrustServerCertificate=True" --project TaskFlow.Web
   ```

3. Apply the EF Core migrations from Visual Studio's Package Manager Console:

   ```powershell
   Update-Database -Project TaskFlow.Data -StartupProject TaskFlow.Web
   ```

   The `TaskFlow.Data` project contains the migrations; `TaskFlow.Web` is the startup project that supplies the database configuration.

4. Run the application:

   ```powershell
   dotnet run --project TaskFlow.Web
   ```

   The HTTPS launch profile uses `https://localhost:7087`.

## Development demo accounts and data

When the application runs in the `Development` environment, it creates the following accounts if they do not already exist:

| Email | Role |
| --- | --- |
| `admin@taskflow.local` | User, Administrator |
| `maria@taskflow.local` | User |
| `ivan@taskflow.local` | User |

The development-only password for these accounts is `TaskFlow123!`. Development startup also seeds a sample team owned by Maria, a project, seven tasks, subtasks, a comment, and an activity entry. This sample data is created once and is not seeded in other environments.

## Validation and security

- Input view models use server-side data-annotation validation; Razor forms also use client-side validation where applicable.
- Team and project access is checked in the service layer before returning or changing data.
- Administrator routes require the Administrator role.
- State-changing forms use antiforgery validation.
- Razor's normal HTML encoding is used when rendering user-provided text.
- Demo accounts and their password are for local development only. Do not deploy the application with the Development environment enabled.

## Tests

Run the unit tests with:

```powershell
dotnet test TaskFlow.Tests/TaskFlow.Tests.csproj
```

The tests use NUnit fixtures, strict Moq repository mocks, and MockQueryable for asynchronous EF Core LINQ operations. They cover service behavior such as access rules, input handling, role checks, and task/project operations.

## Demonstration video

https://drive.google.com/file/d/1iitAGhJc1h_8Bl_wXum7fI4RoYbTVMsh/view?usp=sharing
