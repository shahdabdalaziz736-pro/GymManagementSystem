# Gym Management System

A web application for managing gym members, memberships, trainers, and group sessions, built with ASP.NET Core MVC.

> Built during the MVC training at Route Academy.

## Features
- **Members & Plans:** full CRUD for members, with profile photos stored on disk (only the file name is saved in the database)
- **Memberships:** assign a plan to a member, view remaining days, cancel anytime
- **Trainers:** manage trainers and their specialties
- **Sessions:** schedule group classes with a trainer and capacity (1-25); status (Upcoming / Ongoing / Completed) is calculated, not stored
- **Business rules:** no overlapping sessions for a trainer, only upcoming sessions can be edited, ongoing sessions can't be deleted

## Architecture
Controllers → Services → Repositories → EF Core
- Generic Repository to avoid repeating CRUD code
- AutoMapper for mapping entities to ViewModels
- Validation on ViewModels and database check constraints

## Tech Stack
C#, ASP.NET Core MVC, Entity Framework Core, SQL Server, AutoMapper

## How to Run
1. Clone the repo:
   `git clone https://github.com/shahdabdalaziz736-pro/GymManagementSystem.git`
2. Open `GymManagementSystem.sln` in Visual Studio.
3. Update the connection string in `appsettings.Development.json` if needed (default: local SQL Server, database `GymDb`).
4. Run the migrations: `Update-Database` (in Package Manager Console).
5. Run the project (F5).
