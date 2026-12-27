# GymFlow: Gym Management System
 
A web application for managing a gym: members, memberships, plans, trainers, and group sessions with bookings. Built with ASP.NET Core MVC and Entity Framework Core during Route's .NET track.
 
## Features
 
- **Dashboard** with live numbers: members, active memberships, trainers, active plans, and sessions by status.
- **Members**: create, edit, view, and delete members with profile pictures.
- **Plans**: view, edit, and activate or deactivate membership plans.
- **Memberships**: assign a plan to a member, cancel a membership, and track Active, Upcoming, and Expired status.
- **Trainers**: full CRUD with specialties.
- **Sessions**: schedule sessions with a trainer, with overlap checks and a status calculated from the date and time.
- **Bookings**: book members into sessions and cancel bookings. The last seat is protected against simultaneous bookings.
- **Authentication and roles**: login, password reset by email, and `Admin` and `SuperAdmin` roles.
 
## Tech stack
 
| Area | Technology |
| --- | --- |
| Framework | ASP.NET Core MVC (.NET 10), Razor views |
| Data | Entity Framework Core, SQL Server |
| Auth | ASP.NET Core Identity |
| Mapping | AutoMapper |
| Email | MailKit |
| UI | Custom CSS design system, Bootstrap Icons |
 
## Architecture
 
```
Controllers  ->  Services  ->  Repositories  ->  GymDbContext (SQL Server)
     |              |
 ViewModels     Business rules
```
 
- **Controllers** handle HTTP and return views.
- **Services** hold the business rules (validation, overlap checks, membership rules).
- **Repositories** wrap EF Core, with a generic repository plus specific ones.
- **ViewModels and AutoMapper** keep entities out of the views.
 
## Concurrency and reliability
 
Booking the last seat of a session is safe even when two people try at the same moment:
 
- A `RowVersion` concurrency token on every entity.
- The booking and the seat counter are saved in one transaction.
- A database `CHECK` constraint (`BookedCount <= Capacity`).
- A unique index on `(SessionId, MemberId)` so a member can't be booked twice.
- Automatic retry when another request wins the race.
 
A global filter turns concurrency conflicts into a friendly message instead of an error page.
 
## Security
 
- Authentication required on every page unless marked `[AllowAnonymous]`.
- Role-based authorization.
- Anti-forgery tokens on all POST requests.
- Login lockout and rate limiting on login and password reset.
- Safe return URLs, and reset links built from a configured base URL.
- Hardened cookies and basic security headers.
- Uploaded pictures checked by their real file signature.
- Secrets kept out of the source code with user-secrets.
 
## Getting started
 
### Requirements
 
- .NET 10 SDK
- SQL Server (LocalDB or a full instance)
- Visual Studio 2022 or later, or the `dotnet` CLI
 
### Setup
 
1. Clone the repository:
   ```
   git clone https://github.com/shahdabdalaziz736-pro/GymManagementSystem.git
   ```
2. Set the connection string in `GymManagementSystem/appsettings.Development.json` (`ConnectionStrings:DefaultConnection`).
3. Apply the migrations:
   ```
   dotnet ef database update --project GymManagementSystem
   ```
   In Visual Studio you can use `Update-Database` in the Package Manager Console instead. The app also applies pending migrations and seeds plans and users when it starts.
4. Configure secrets (never commit these). From the `GymManagementSystem` folder:
   ```
   dotnet user-secrets set "MailSettings:Email" "your-address@gmail.com"
   dotnet user-secrets set "MailSettings:Password" "your-app-password"
   dotnet user-secrets set "Seed:DefaultPassword" "a-strong-password"
   ```
   For Gmail, use an App Password. The mail settings are only needed for the password reset email.
5. Run the app:
   ```
   dotnet run --project GymManagementSystem
   ```
 
### Default accounts
 
On the first run in the Development environment the app seeds these users:
 
| Role | Email |
| --- | --- |
| SuperAdmin | `admin@gym.com` |
| Admin | `desk@gym.com` |
 
The password is the value of `Seed:DefaultPassword`. If it isn't set, Development uses a built-in demo password. In any other environment, no users are seeded without it.
 
### Configuration
 
| Key | Purpose |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | SQL Server connection |
| `MailSettings:*` | SMTP settings for the password reset email |
| `App:PublicBaseUrl` | Public site URL used in reset links (set it in production) |
| `Seed:DefaultPassword` | Password for the seeded users |
| `Seed:ExtraAdminEmail` | Optional extra admin, handy for testing real email |
 
## Project structure
 
```
GymManagementSystem/
├── Configurations/   EF Core entity configurations
├── Contexts/         DbContext
├── Controllers/
├── DataSeeding/      Plans and Identity seeding
├── Entities/
├── Filters/          Global exception filter
├── MailHelpers/      Email settings and templates
├── Migrations/
├── Profiles/         AutoMapper mappings
├── Repositories/     Interfaces and implementations
├── Services/         Interfaces and implementations
├── ViewModels/
├── Views/
└── wwwroot/          CSS, JS, images, seed data
```
 
## Roadmap
 
- Member self-service booking with a member login.
- Pagination and server-side search.
- Automated tests for the services.
- Booking reminders by email.
 
