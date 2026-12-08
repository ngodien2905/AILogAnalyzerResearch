# AI Coding Research Log Analyzer

A lightweight research-support web application for collecting and reviewing how students use AI coding assistants during programming tasks. The application links anonymized AI interaction logs and source-code submissions to coding assessments and research outcomes.

## Current status

| Milestone | Status | Summary |
| --- | --- | --- |
| 1. Database Code First | Complete | Eight-entity EF Core model, participant-account migration and snake-case PostgreSQL schema |
| 2. Application services | Complete | Email/shared-password sign-in, catalog, log import, storage, review, submission, assessment and metrics |
| 3. Researcher interface | Complete | Full-width dashboard, registered-participant/task management, review and rubric assessment |
| 4. Participant interface | Complete | Individual account, assignment-scoped logs and source upload |
| 5. Metrics and export | Complete | Participant summary, research outcomes, CSV/XLSX export and explicit missing-value handling |
| 6. PostgreSQL, Supabase and deployment | In progress | Supabase schema is migrated; Render Docker and main-branch auto-deploy are configured; production smoke test remains |
| 7. End-to-end verification | Not started | Full workflow, responsive, PostgreSQL and production smoke tests |

Detailed checklist: [PROJECT_PROGRESS.md](PROJECT_PROGRESS.md)

## Role workspaces

- `/` — choose Participant or Researcher workspace.
- `/participant/login` — sign in with a valid email, select an approved IT subject and use the shared participant password. The first successful sign-in assigns `P001`, `P002`, ... automatically and immediately assigns the default `CHECKING` task.
- `/participant` — view only the signed-in participant's assigned tasks, record/import AI interactions and upload source code.
- `/researcher` — view collection and review progress.
- `/researcher/participants` — manage participants, coding tasks and assignments.
- `/researcher/review` — validate and classify AI interactions.
- `/researcher/assessments` — download source submissions and save the 10-point rubric.
- `/researcher/summary` — compare AI-usage metrics, coding scores and outcomes, then export the research dataset.

Participant accounts use a generated GUID as the internal database key. A normalized valid email is the unique login identifier, while an automatically generated sequential code (`P001`, `P002`, ...) is used in the research workflow. Participant email and authentication markers are excluded from research exports. Participant and Researcher access use separate configured shared passwords.

## Implemented research workflow

1. The study team emails the survey, `/participant/login` link and shared participant password to students.
2. A student enters a valid email address, selects an approved IT subject and uses the shared participant password. Gmail, university `.edu` addresses and other valid domains are accepted. On the first successful sign-in, the system generates the internal GUID and the next participant code (`P001`, `P002`, ...).
3. Every participant receives the default `CHECKING` task automatically on first sign-in. Researchers can also create and assign additional tasks.
4. The participant signs in, records/imports AI interactions and uploads `.java`, `.cs`, `.js`, `.py` or `.zip` source files.
5. The researcher checks validity, assigns an AI-usage category and records the coding rubric.
6. Metrics include only interactions that are both valid and reviewed.

## Technology

- .NET 8 and Blazor Interactive Server
- Entity Framework Core Code First
- PostgreSQL through Npgsql
- In-memory database for zero-configuration development (starts empty; no course or participant seed data)
- Local file storage with an optional private Supabase Storage implementation
- xUnit service tests
- ClosedXML for the SPSS-preparation XLSX export and data dictionary

## Run locally

Prerequisites: .NET 8 SDK or a newer SDK capable of targeting .NET 8.

```powershell
git clone https://github.com/ngodien2905/AILogAnalyzerResearch.git
cd AILogAnalyzerResearch
dotnet restore
dotnet run --project AILogAnalyzerResearch/AILogAnalyzerResearch.csproj --launch-profile https
```

Open `https://localhost:7141`. Without a PostgreSQL connection string, the application starts with an empty in-memory database. It does not seed courses or participants; the default `CHECKING` task is created on first participant sign-in and assigned immediately.

## Use PostgreSQL

Configure the connection string with user secrets or an environment variable; do not commit database passwords.

This repository includes a setup script for a project-isolated PostgreSQL 17 cluster. It uses port `55432`, so it does not modify or conflict with an existing server on port `5432`.

```powershell
.\scripts\Initialize-LocalPostgres.ps1
dotnet run --project AILogAnalyzerResearch/AILogAnalyzerResearch.csproj --launch-profile https
```

The setup script creates `ai_log_analyzer`, stores the generated connection string in .NET User Secrets, and applies the EF Core migration. Use the accompanying `Start-LocalPostgres.ps1` and `Stop-LocalPostgres.ps1` scripts after restarting Windows.

To use an existing PostgreSQL server instead:

```powershell
dotnet user-secrets --project AILogAnalyzerResearch/AILogAnalyzerResearch.csproj set "ConnectionStrings:ResearchDb" "Host=localhost;Port=5432;Database=ai_log_analyzer;Username=postgres;Password=YOUR_PASSWORD"
dotnet ef database update --project AILogAnalyzerResearch/AILogAnalyzerResearch.csproj
```

Without `ConnectionStrings:ResearchDb`, the application intentionally falls back to the in-memory demo database.

For Supabase setup, migration choices and secret names, see [Database Code First](docs/DATABASE_CODE_FIRST.md).

## Verify the project

```powershell
dotnet build AILogAnalyzerResearch.sln -c Release
dotnet test AILogAnalyzerResearch.sln -c Release --no-build
dotnet ef migrations has-pending-model-changes --project AILogAnalyzerResearch/AILogAnalyzerResearch.csproj
```

Current local verification:

- Release build: 0 warnings, 0 errors
- Automated tests: 14 passed
- EF model: no changes missing from the migration

## Documentation

- [Database and migrations](docs/DATABASE_CODE_FIRST.md)
- [Application services](docs/APPLICATION_SERVICES.md)
- [Researcher interface](docs/RESEARCHER_UI.md)
- [Role workflows](docs/ROLE_WORKFLOWS.md)
- [Metrics and research export](docs/METRICS_EXPORT.md)
- [Render deployment](docs/DEPLOYMENT.md)
- [Student guide Word document](AILogAnalyzerResearch/wwwroot/guides/Huong_Dan_Dang_Ky_Va_Su_Dung_Web_Cho_Sinh_Vien.docx)

## Remaining MVP work

- Private Supabase Storage bucket verification
- Render production deployment and end-to-end smoke test

The project intentionally does not implement an AI assistant, automatic AI-usage classification, background monitoring of AI websites, an online IDE, or automatic code execution.
