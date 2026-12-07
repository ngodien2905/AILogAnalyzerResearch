# Deployment Guide Render and Supabase

This application is packaged with the root `Dockerfile` and runs behind Render's HTTPS proxy using Supabase PostgreSQL and private Supabase Storage.

## Render environment variables

Set these environment variables in the Render service settings (never commit real values to GitHub):

| Variable | Value / notes |
| --- | --- |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__ResearchDb` | Supabase PostgreSQL connection string from the Supabase Connect dialog |
| `Supabase__Url` | `https://YOUR_PROJECT_REF.supabase.co` |
| `Supabase__ServiceRoleKey` | Server-only Supabase service-role key |
| `Supabase__StorageBucket` | Private bucket name (default `source-code`) |
| `Database__ApplyMigrationsOnStartup` | `false` (schema is applied separately via EF migrations or `supabase/schema.sql`) |
| `Auth__ResearcherPassword` | Shared password for `/researcher*`, `/api/exports/*`, and `/api/submissions/{id}/download` |
| `Auth__ParticipantPassword` | Shared password sent to survey participants for `/participant/login` |

Participants use the configured shared participant password. A valid email address and approved IT subject are still required; Gmail, university `.edu` addresses and other valid domains are accepted. The first valid sign-in creates the participant account and sequential P-number.

## Keep the deployed site on the latest code

The repository includes `render.yaml` at the root. It links the Docker web service to the `main` branch and uses `autoDeployTrigger: commit`, so every pushed commit to `main` starts a new Render deployment.

For an existing Render service created manually:

1. Open the service in Render and select **Settings**.
2. Confirm the connected repository is `ngodien2905/AILogAnalyzerResearch` and the branch is `main`.
3. Set **Auto-Deploy** to **On Commit**.
4. Set the health check path to `/healthz`.
5. Keep the environment variables above in the Render dashboard.

To publish a verified local version:

```powershell
dotnet build AILogAnalyzerResearch.sln -c Release
dotnet test AILogAnalyzerResearch.sln -c Release --no-build
git push origin main
```

Render builds the root `Dockerfile` after the push. The deploy is complete only when the Render event shows **Live** and `/healthz` returns HTTP 200.

## Notes

- Render provides `PORT` at runtime; the container entrypoint binds `http://0.0.0.0:${PORT:-8080}` and `Program.cs` reads `X-Forwarded-Proto` / `X-Forwarded-For` from Render's proxy.
- When `Supabase__Url` and `Supabase__ServiceRoleKey` are set, source uploads use `SupabaseFileStorageService` rather than local disk.
- Data Protection keys live inside the container (`App_Data/data-protection-keys`), so users must sign in again after a container restart or redeploy.
- Run EF migrations against Supabase before deploying code that requires new database columns. Keep automatic startup migration disabled in production.
