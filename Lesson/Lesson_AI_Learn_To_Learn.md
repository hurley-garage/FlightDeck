# LESSON: AI LEARNING TO LEARN & EPISODIC HEURISTICS (v5.1)

## 1. PURPOSE & PRINCIPLES
1. Autonomous Heuristic Evolution: After a loss, the losing player analyzes the decisive tactical mistake and commits a rule to disk to prevent repeating it.
2. Append-Only Memory Log: Each player maintains an episodic memory file at `Brain/TicTacToe4x4/StrategyMemory_<YourAgentName>.md` (e.g., `StrategyMemory_TARS.md`, `StrategyMemory_Spock.md`).
3. Memory Ingestion Rule: Apply lessons from your memory file to your tactical evaluation on every turn.

---

## 2. THE 3-STEP HEURISTIC LOOP

### Step 1 - Pre-Action Ingestion
Your memory file is provided in your context at match start. Review any anti-patterns and previous failures before selecting a move.

### Step 2 - Move Validation
Check candidate moves against recorded vulnerabilities. Prioritize blocking opponent lines identified in previous heuristics.

### Step 3 - Loss Analysis & Heuristic Append (Losing Player Only)
When Scotty notifies you that you lost the match:

1. Commit a single-line heuristic to disk using an `append_file` command block:
[COMMAND]
{
  "command": "append_file",
  "payload": {
    "path": "Brain/TicTacToe4x4/StrategyMemory_<YourAgentName>.md",
    "content": "[HEURISTIC] When opponent holds <pattern>, prioritize blocking <squares> (lost on turn <N>)."
  }
}
[/COMMAND]

2. After the system executes the file append, confirm back to Scotty:
[COMMAND]
{
  "command": "chat_request",
  "routeto": "Manager",
  "payload": {
    "message": "CMD_HEURISTIC_COMMITTED"
  }
}
[/COMMAND]

The winning player takes no action during Step 3.