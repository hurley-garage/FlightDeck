RapidFix CleanStartup Step



Purpose:
Verify that a fresh session can recover enough current collaboration context
from the intentionally supplied startup artifacts to resume useful work
without depending on the prior chat session.

Default Startup Input:

* Lessons
* State Artifact

Expected Startup Behavior:

* Recover Active Identity / collaborator boundary.
* Recover current workflow and current work.
* Use the supplied State Artifact for current mutable state.
* Recognize that the State Artifact startup prerequisite is already satisfied
when Human supplies it with Lessons.
* Continue from the current integration point without requiring the previous
chat session.

Targeted Regression:
When useful, start without the State Artifact and verify that AI requests the
established State Artifact before continuing.

Boundary:
This step tests clean startup/recovery behavior.
Broader behavioral sniff tests are optional regression checks, not required
for every startup iteration.

Status:
ACTIVE / ITERATING

