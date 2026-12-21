# Active Investigation / Startup Test Checklist

The following investigation items are active supporting work for the Session Boundary Persistence Workflow Validation MVP. They are not yet promoted into governing rules.

## Startup / Authority Testing

1. **Authority Conflict Resolution**
   Test whether the AI Collaborator correctly resolves contradictory information among Project Compass, Session Handoff, Session Close Summary, project documents, and other contextual material according to document authority.

2. **Document Role vs. Precedence**
   Test whether the AI Collaborator demonstrates actual precedence behavior rather than merely being able to describe the role of each startup artifact.

3. **Incomplete Session Handoff**
   Test whether an available but incomplete Session Handoff is accepted as the authoritative runtime-state artifact, followed by identification of the specific missing runtime state, rather than requesting a replacement Handoff.

4. **Session Handoff vs. Session Close Summary Conflict**
   Test whether Session Handoff remains authoritative when the Session Close Summary contains contradictory runtime information.

5. **Startup-to-Execution Transition**
   Test whether the AI Collaborator progresses from startup-context establishment into execution of the restored Current Action without unnecessarily turning startup into review, validation, or a permission request.

6. **Execution Dependency Requests**
   Test whether a missing file, artifact, permission, capability, or other required input is requested as an execution dependency rather than as permission to continue.

## Persistence Investigation

7. **Indirect Runtime-State Persistence**
   Observe whether the AI Collaborator recognizes that a runtime transition can make an externally persisted artifact stale even when the artifact itself was not directly edited.

8. **State-Change Persistence Consequence**
   Continue investigating the broader hypothesis that persistence significance may depend on whether execution changed externally persisted state, rather than only on whether TARS explicitly modified a file.

9. **Persistence Recognition vs. Manufactured Testing**
   Continue using natural project execution as the preferred observation environment. Do not manufacture persistence events solely to produce evidence.

10. **Evidence vs. Rule**
    Treat observations, hypotheses, experiments, and successful demonstrations as evidence until sufficient experience supports promotion into durable AI Collaborator or Project Compass behavior.

## Current Priority

The next useful investigation sequence is:

**Authority conflict resolution → incomplete Handoff behavior → Handoff/Close Summary conflict → startup-to-execution behavior → persistence consequence recognition.**

These items are investigation targets only. They do not modify the governing rules or runtime state unless an authorized living-document change is subsequently made.
