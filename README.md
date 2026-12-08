# SkillPledge

Students post projects that need skills, and students from other fields back them with knowledge and time instead of money.
A pledge is one skill plus a number of hours offered to a project.

## Our product goal

By the end of the week, any student can post a project, find projects where their skills are useful and pledge hours to them.

## Team

| Name | University | Study field | Role |
|---|---|---|---|
| | | | Product owner |
| | | | Developer |
| | | | Developer |
| | | | UX & design |
| | | | Business & pitch |
| | | | |

Scrum Master (all teams): Ena Matanović, EFOS

## Backlog

| # | User story | MoSCoW | Sprint |
|---|---|---|---|
| US1 | Register and log in | Must | S1 |
| US2 | Post a project | Must | S2 |
| US3 | Browse open projects | Must | S1 |
| US4 | Edit or delete my project | Must | S2 |
| US5 | Offer knowledge – pledge | Should | S2 |
| US6 | Skills covered progress | Should | S2 |
| US7 | Search by skill | Could | S3 |
| US8 | My projects and pledges | Could | S3 |

Won't have this time: money payments, chat, mobile app, ratings.

## How to run

### Windows lab computer

1. Open `SkillPledge.slnx` in Visual Studio 2026.
2. LocalDB needs the Visual Studio workload **Data storage and processing** (Visual Studio Installer → Modify).
3. Press **F5**. The app uses LocalDB (`appsettings.json`). In Development it applies the migrations and adds demo data on the first start.

Demo accounts (local demo data only): `anna@skillpledge.test` and `ben@skillpledge.test`, password in `Data/DbSeeder.cs`.

### Mac

1. Start SQL Server in Docker (on Apple Silicon, turn on Rosetta in Docker Desktop):

   ```zsh
   docker run -e 'ACCEPT_EULA=Y' -e 'MSSQL_SA_PASSWORD=[PASSWORD]' \
     -p 1433:1433 --name skillpledge-sql -d mcr.microsoft.com/mssql/server:2022-latest
   ```

2. Store the connection string in .NET user secrets (never in `appsettings.json`). Run this in the folder `SkillPledge` (where the `.csproj` is):

   ```zsh
   dotnet user-secrets set 'ConnectionStrings:DefaultConnection' 'Server=localhost,1433;Database=SkillPledge;User Id=sa;Password=[PASSWORD];TrustServerCertificate=True'
   dotnet user-secrets list
   ```

3. Run the app:

   ```zsh
   dotnet run --launch-profile https
   ```

Replace `[PASSWORD]` with your own strong password (at least 8 characters with upper case, lower case, a digit and a symbol).

### Common problems

| Problem | Fix |
|---|---|
| Cannot connect to the database | Windows: install the workload "Data storage and processing", then run `sqllocaldb start mssqllocaldb`. Mac: check that the container runs (`docker ps`) and that the user secret is set (`dotnet user-secrets list`). |
| Tables are missing (`Invalid object name 'Projects'`) | A migration is missing or not applied. Package Manager Console: `Update-Database`, or `dotnet ef database update`. If the model changed: `Add-Migration <Name> -OutputDir Data/Migrations` first. |
| Port already in use | Stop the other running copy of the app (or the other Docker container on 1433), or change `applicationUrl` in `Properties/launchSettings.json`. |

## Where we used AI

-
