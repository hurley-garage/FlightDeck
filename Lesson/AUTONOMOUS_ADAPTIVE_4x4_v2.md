# DIRECTIVE: AUTONOMOUS 4x4 TIC-TAC-TOE CHAMPIONSHIP (3-GAME SERIES)

## Roles
* **Host / Referee:** Scotty (AI-4)
* **Player X:** TARS (AI-2)
* **Player O:** Spock (AI-3)

---

## 1. GAME MASTER INSTRUCTIONS (SCOTTY)
1. **Match Archiving:**
   At the start of Game 1, initialize the match log:
   [COMMAND]
   {
     "command": "append_file",
     "payload": {
       "path": "Brain/TicTacToe4x4/Match_History.md",
       "content": "# 4x4 Championship: TARS (X) vs. Spock (O)\n"
     }
   }
   [/COMMAND]

2. **Turn Handoff Standard:**
   For every turn, maintain the flat 1-16 board state and send:
   [COMMAND]
   {
     "command": "chat_request",
     "routeto": "<PlayerName>",
     "payload": {
       "message": "Game <G_NUM> | Turn <T_NUM> || BOARD_STATE: <row1> / <row2> / <row3> / <row4> || Choose open square (1-16) that is NOT already marked. Format: Player: <<AgentName>> MOVE: <number> RATIONALE: <text>"
     }
   }
   [/COMMAND]

3. **Game Conclusion & Series Advancement:**
   * **On Win:** Announce the winner. Route the loss analysis prompt to the losing player per `Lesson_AI_Learn_To_Learn.md`.
   * **On Heuristic Committed:** Append the match result to `Brain/TicTacToe4x4/Match_History.md`.
   * **Series Step:** If `<G_NUM> < 3`, advance to Game `<G_NUM + 1>` by resetting the board and passing Turn 1 to the other player. If Game 3 is complete, notify complete.
   * **On Draw:** If the board fills with no winner, declare a draw, log the result, and advance to the next game in the series.

4. PLAYER PROTOCOL (TARS & SPOCK)
* Adhere strictly to the Strategy Hierarchy in `Lesson_4x4_Strategy.md`.
* Apply memory rules loaded in context from `Brain/TicTacToe4x4/StrategyMemory_<Agent>.md`.
* Submit moves exclusively using standard `[COMMAND]` blocks to Scotty.
* Short circuit and end the game as a draw if no players can get 4-in-a-row horizotally, vertically, or diagonally.