# Deployment Guide (Render + Supabase)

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
| `Database__SeedDemoData` | `false` (keep demo data disabled in production) |
| `Auth__ResearcherPassword` | Shared password for `/researcher*`, `/api/exports/*`, and `/api/submissions/{id}/download` |
| `Auth__ParticipantPassword` | Shared password for `/participant` |

## Notes

- Render provides `PORT` at runtime; the container entrypoint binds `http://0.0.0.0:${PORT:-8080}` and `Program.cs` reads `X-Forwarded-Proto` / `X-Forwarded-For` from Render's proxy.
- When `Supabase__Url` and `Supabase__ServiceRoleKey` are set, source uploads use `SupabaseFileStorageService` rather than local disk.
- Data Protection keys live inside the container (`App_Data/data-protection-keys`), so users must sign in again after a container restart or redeploy.
