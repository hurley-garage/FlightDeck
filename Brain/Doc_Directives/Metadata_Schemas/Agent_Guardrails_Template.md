# Agent Guardrails & Metadata Schema
- **Sandbox Boundary:** Agents must strictly operate within their designated sandbox folder.
- **Cross-Boundary Protocol:** If a file or state change is required outside the sandbox, the agent must output a structured request for the Jarvis GUI layer to validate and execute.
- **Contamination Prevention:** No direct writes to core directories without GUI-mediated snapshot/promotion.
