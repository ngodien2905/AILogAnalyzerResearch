# Researcher Interface

The Blazor researcher workspace covers the administrative workflow in Milestone 3.

## Pages

- `/` is the role-selection entry point.
- `/researcher` shows participant, interaction, review, submission, and assessment progress.
- `/researcher/participants` lists participant accounts created on first sign-in, creates coding tasks and links participants to tasks.
- `/researcher/review` displays every AI interaction and supports category, validity, status, and reviewer notes.
- `/researcher/assessments` lists source submissions and records the five-part 10-point coding rubric.
- `/researcher/summary` compares reviewed AI-usage metrics, coding scores, and optional research outcomes. It also provides CSV and XLSX exports.
- `/participant/login` accepts a valid email, an approved IT subject and the shared participant password; the first valid sign-in creates the participant account.
- `/participant` uses the authenticated Participant GUID to show only that participant's tasks, logs and source submissions.

The desktop researcher layout uses the full width remaining beside the fixed navigation sidebar; all researcher pages inherit this behavior from `ResearcherLayout`.

The source download route is `/api/submissions/{submissionId}/download`. It uses the configured file storage service, so the same UI works with local storage and private Supabase Storage.

## Research metric rule

Only interactions marked valid with a `Reviewed` status contribute to participant research metrics. A saved assessment may contain zero scores; the absence of an assessment remains a separate database state.

The summary page makes that distinction visible: an assessed score of zero is shown as `0.0 / 10`, while an assignment without an assessment is shown as `Missing`.
