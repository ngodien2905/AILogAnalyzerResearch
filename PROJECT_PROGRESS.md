# AI Coding Research Log Analyzer Progress

## Milestone 1 Database Code First

- [x] Define the eight research entities from the conceptual ERD
- [x] Configure PostgreSQL with Npgsql and EF Core
- [x] Use snake case table column index and constraint names
- [x] Add unique indexes and rubric score constraints
- [x] Add a PostgreSQL design time context factory
- [x] Create `InitialResearchSchema` migration
- [x] Add `AddParticipantAccounts` migration with unique email login and legacy-account backfill
- [x] Generate an idempotent Supabase SQL script
- [x] Build with zero warnings and zero errors
- [x] Verify that the EF model has no changes missing from the migration

## Milestone 2 Application Services

- [x] Participant task and assignment services
- [x] AI log JSON CSV and TXT import validation
- [x] Source file storage abstraction
- [x] Research metrics queries
- [x] Remove participant/course seed data so accounts start from real survey respondents
- [x] Automated service tests

## Milestone 3 Researcher Interface

- [x] Research dashboard
- [x] Registered participant and coding task management
- [x] Full-width researcher layout on desktop
- [x] AI log review and manual classification
- [x] Source submission review and rubric assessment

## Milestone 4 Student Interface

- [x] Participant first-login provisioning with generated GUID key and sequential research ID (`P001`, `P002`, ...)
- [x] Email/password participant login and participant-scoped data access
- [x] Approved information technology subject dropdown with code-first support for 12-character codes
- [x] Assigned-task selection without a cross-participant selector
- [x] Manual AI interaction submission
- [x] JSON CSV and TXT import
- [x] Source code upload
- [x] Separate participant and researcher workspaces
- [ ] Research pre test and post test workflow pending scope confirmation

## Milestone 5 Metrics and Export

- [x] Participant research summary
- [x] Missing value and zero value distinction
- [x] Anonymized CSV export
- [x] XLSX export for SPSS preparation

## Milestone 6 Supabase and Deployment

- [x] Local PostgreSQL 17 connection and migration verification
- [x] Supabase PostgreSQL connection and account migration
- [ ] Private Supabase Storage bucket
- [x] Container deployment configuration with Render main-branch auto-deploy
- [x] Production secrets and migration runbook

## Milestone 7 End to End Verification

- [ ] Test the three workflows described in the research document
- [x] Validate researcher full-width layout and Participant email/shared-password sign-in constraints
- [ ] Run production build and deployment smoke test
