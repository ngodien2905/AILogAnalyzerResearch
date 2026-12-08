# Role Workflows

The application separates the two actors described by the research design.

## Participant workspace

Route: `/participant`

The study team sends a survey email containing the participant login link and shared participant password. The student enters a valid email address, selects an approved information technology subject and submits the shared password. Gmail, university `.edu` addresses and other valid domains are accepted. On the first valid sign-in, the database generates a GUID `Participant.Id`, assigns the next research-facing code (`P001`, `P002`, ...), and uses normalized email as the unique login identifier. The system immediately assigns the default active `CHECKING` task. Later sign-ins reuse the same participant record and ensure the default task assignment exists without creating duplicates; the selected subject must match the account.

The participant sees only assignments linked to the GUID stored in the authentication claim. They can record a prompt and AI response manually, import JSON CSV or TXT logs, and upload a final or draft source file. New interactions enter the researcher review queue with Pending status.

The MVP stores testing evidence and source files but does not compile or execute submitted code. A pre test or post test module requires a separate question and attempt model and remains pending scope confirmation.

## Researcher workspace

Routes use the `/researcher` prefix.

Researchers view participant accounts created on first sign-in, manage the shared default `CHECKING` task, and create and assign any additional tasks through assignments. The default task is created automatically the first time a participant signs in if it does not already exist. Researchers review and classify AI interactions, download source submissions and save rubric assessments. Only reviewed and valid interactions are included in research metrics. Participant email is visible only in the protected account registry and is not included in CSV/XLSX research exports.

## Identity model

- Internal identity: generated `Participant.Id` GUID.
- Login identity: normalized unique valid email address.
- Research-facing identity: automatically generated sequential `ParticipantCode` (`P001`, `P002`, ...).
- Authorization: the Participant GUID is stored in the signed authentication cookie and all participant reads/writes are scoped to that GUID.
- Researcher identity: configured researcher password and `Researcher` role.
