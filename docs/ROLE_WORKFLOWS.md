# Role Workflows

The application separates the two actors described by the research design.

## Participant workspace

Route: `/participant`

The study team sends a survey email containing the participant registration link. The student registers with an email address, course code and password. The course code is normalized to uppercase and limited to six characters. The database generates a GUID `Participant.Id`, assigns the next research-facing code (`P001`, `P002`, ...), and uses email as the unique login identifier.

After registration, a researcher assigns a coding task to the new participant account. The participant signs in and sees only assignments linked to the GUID stored in the authentication claim. They can record a prompt and AI response manually, import JSON CSV or TXT logs, and upload a final or draft source file. New interactions enter the researcher review queue with Pending status.

The MVP stores testing evidence and source files but does not compile or execute submitted code. A pre test or post test module requires a separate question and attempt model and remains pending scope confirmation.

## Researcher workspace

Routes use the `/researcher` prefix.

Researchers view self-registered participant accounts, create tasks and connect participants to tasks through assignments. They review and classify AI interactions, download source submissions and save rubric assessments. Only reviewed and valid interactions are included in research metrics. Participant email is visible only in the protected account registry and is not included in CSV/XLSX research exports.

## Identity model

- Internal identity: generated `Participant.Id` GUID.
- Login identity: normalized unique email address.
- Research-facing identity: automatically generated sequential `ParticipantCode` (`P001`, `P002`, ...).
- Authorization: the Participant GUID is stored in the signed authentication cookie and all participant reads/writes are scoped to that GUID.
- Researcher identity: configured researcher password and `Researcher` role.
