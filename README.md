# Gym Management System

An ASP.NET Core MVC application for running a gym: members, plans, trainers and training sessions.

## What it does

Staff sign in and work from a dashboard. The app covers member registration and profiles, membership plans and subscriptions, trainer records, and session scheduling. It is split the usual Clean-ish way: `GymMangementSystem.Domain` holds the entities, view models and service interfaces, `GymManagementSysytem.InfraStructure` holds the EF Core context, repositories, services and migrations, and `GymMAngmentSystem.ui2` is the MVC web project with one controller per area (`Account`, `Member`, `Plan`, `Session`, `Trainer`, `Home`).

## Stack

C# / ASP.NET Core MVC, Entity Framework Core with migrations, Razor views, SQL Server (LocalDB by default).

## Run it

```bash
cd GymMAngmentSystem2/GymMAngmentSystem.ui2
dotnet restore
dotnet ef database update --project ../GymManagementSysytem.InfraStructure
dotnet run
```

The connection string lives in `appsettings.json`. The solution builds with `dotnet build GymMAngmentSystem2.sln`.

## Implementation note

Domain services are defined as interfaces in `Domain` and implemented in `Infrastructure`, so the controllers never touch `DbContext` directly. That separation is what lets the membership and session rules be unit-tested without a database, and it is the pattern the rest of the solution follows.

## Before you deploy this

The seeded default admin credentials in the account controller are committed in source. Change them, move them to configuration or user secrets, and rotate them before this runs anywhere public.
