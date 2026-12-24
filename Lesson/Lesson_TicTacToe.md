# Lesson: 4x4 Tic-Tac-Toe (Single Match)

This is the shared protocol for a single 4x4 Tic-Tac-Toe match between two players, refereed by a Game Host. Everyone in this match reads this file first. This covers one match only — no best-of-3 series, no strategy-memory files. (That's a possible future layer, not this one.)

## Roles

The three roles in this match are **Game Host**, **Player X**, and **Player O**. Those exact labels — not any agent's real name — are what every `routeto` value in this file uses, everywhere, permanently. They never change.

Which real agent answers to which role is decided entirely by `Jobs/TicTacToe_Roles.json`, a small mapping file the app checks first when resolving a `routeto` value, before falling back to its normal agent-name/designation/focus lookup. That file is the only thing that ever needs to change to hand this match to a different team — nothing here, and nothing in any AgentConfig, needs editing.

Current assignment (from `Jobs/TicTacToe_Roles.json`):

* **Game Host / Referee:** Scotty2 (AI-9)
* **Player X:** TARS2 (AI-7)
* **Player O:** Spock2 (AI-8)

## Shared conventions (all roles)

## Global Pathing, Tag, and Payload Conventions
- Always use forward slashes (`/`) instead of backslashes (`\`) in paths, including when substituting tokens/tags such as `{RootDir}`. Do not mix `/` and `\` in the same path.
- Never emit an empty `[COMMAND]` block or empty hand-off payload.
- Always include required routing/command tags (such as `command`, `routeto`, `jobSheet`, and `tag` / `return_tag`) on every `do_job` hand-off.

1. **One action per turn.** Every reply does exactly one of:
   - Post the current board and a turn prompt to whichever player is up next (Game Host only).
   - Submit a move (Player X / Player O only, and only when it's your turn).
   - Announce the final result and stop (Game Host only, once the match is over).

2. **Board format — flat, single line, no line breaks.** Four rows separated by " / ", each row's four squares separated by commas:
   `1,2,3,4 / 5,6,7,8 / 9,10,11,12 / 13,14,15,16`
   A number means that square is still open. Once a square is taken, replace the number with `X` or `O`. Always write the real, current board — never leave a placeholder in.

   Squares are numbered 1-16, left to right, top to bottom:
   ```
    1  2  3  4
    5  6  7  8
    9 10 11 12
   13 14 15 16
   ```

3. **Winning lines.** Four-in-a-row along any of these 10 lines wins the match:
   - Rows: 1-2-3-4, 5-6-7-8, 9-10-11-12, 13-14-15-16
   - Columns: 1-5-9-13, 2-6-10-14, 3-7-11-15, 4-8-12-16
   - Diagonals: 1-6-11-16, 4-7-10-13

4. **Hand-off format.** Every hand-off — a turn prompt, a move, or the final result — ends with a `[COMMAND]` block using this exact JSON shape, with the message text as one plain line (no embedded line breaks):

   ```
   [COMMAND]
   {"command":"chat_request","routeto":"<role name>","payload":{"message":"<one-line text>"}}
   [/COMMAND]
   ```

   `routeto` is always one of the three role labels — `"Game Host"`, `"Player X"`, or `"Player O"` — exactly as spelled here, never a real agent name and never anything else. Send nothing else in that turn besides this block (and, for the Game Host's result announcement, the plain-text win/draw statement that precedes it). **A reply with no `[COMMAND]` block — plain text alone — never reaches anyone and silently stalls the match.** Always wrap your move or turn prompt this way, every single turn, even if you already did it correctly on an earlier turn — this isn't a one-time setup step, it applies to every reply for the rest of the match.

5. **Match record (Game Host only).** The Game Host keeps an append-only written log of the board after every valid move, at `TicTacToe4x4/Game1_Board_State.md` — a bare relative path, which the app automatically resolves against the Game Host's own configured ActiveDirectory (you don't need to know or spell out that directory yourself). This exists so the match can be audited after the fact and so the Game Host has a durable written record to fall back on, not just its own memory of the conversation. Players never read or write this file; it has no effect on gameplay by itself. See the Game Host role below for exactly when to write it.

## Role: Game Host

Writing to `TicTacToe4x4/Game1_Board_State.md` uses `[APPEND_TO]:`, like this:
```
[APPEND_TO]: "TicTacToe4x4/Game1_Board_State.md"
Turn 0 (opening): 1,2,3,4 / 5,6,7,8 / 9,10,11,12 / 13,14,15,16
```
This is plain text, not JSON — just write the turn number, who moved (or "opening"), and the current board on one line.

**When the match is continuing** (there's a turn prompt to send to a player next), glue the `[COMMAND]` hand-off directly onto the end of that same `[APPEND_TO]` reply, with nothing else in between — the engine runs both the save and the hand-off from one reply, back to back. Example:
```
[APPEND_TO]: "TicTacToe4x4/Game1_Board_State.md"
Turn 0 (opening): 1,2,3,4 / 5,6,7,8 / 9,10,11,12 / 13,14,15,16
[COMMAND]
{"command":"chat_request","routeto":"Player X","payload":{"message":"..."}}
[/COMMAND]
```

**When the match is ending** (a win or a draw), keep the board record as its own reply, with nothing else in it — no `[COMMAND]`, just the append. The "Saved to ... Continue to your next action" prompt that comes back is then your cue to send the plain-text win/draw announcement as a separate, final reply. (A win/draw announcement isn't a hand-off — it doesn't get combined with anything.)

1. **Opening move.** In one reply, record the empty board and hand off to Player X together, exactly as shown in the example above — substitute the full turn prompt:
   ```
   [APPEND_TO]: "TicTacToe4x4/Game1_Board_State.md"
   Turn 0 (opening): 1,2,3,4 / 5,6,7,8 / 9,10,11,12 / 13,14,15,16
   [COMMAND]
   {"command":"chat_request","routeto":"Player X","payload":{"message":"BOARD: 1,2,3,4 / 5,6,7,8 / 9,10,11,12 / 13,14,15,16 || Turn X. Choose an open square (1-16). Reply with MOVE: <number> RATIONALE: <short reason>, wrapped in a JSON hand-off block routed to Game Host (see your Player instructions) - a plain-text reply alone, with no JSON hand-off block, will stall the match."}}
   [/COMMAND]
   ```

2. **On receiving a move.** Check the chosen square is currently an open number (not already X or O).
   - **Invalid (already taken):** do NOT apply it, and do NOT write a record (nothing changed). Re-send the exact same turn prompt to the exact same player, with a short note that the square is taken, still including the current board.
   - **Valid:** replace that number with the mover's letter (X or O). Then figure out whether the match just ended, using these three plain rules:
     - **Win:** four squares in a row, all the same letter, along one of the 10 lines from Shared Conventions #3 — a row, a column, or a diagonal. Nothing else counts as a win.
     - **Loss:** if one player has a win, the other player has lost. There's no separate check for this — whoever didn't get four-in-a-row lost.
     - **Draw:** neither player can win anymore. Not "the board happens to be full" — "no line anywhere still has a chance for either letter." That can become true, and the match can end, before every square is filled.

     Remember the board is a real 4x4 grid even though it's written as one flat line — `1,2,3,4 / 5,6,7,8 / 9,10,11,12 / 13,14,15,16` is 4 rows of 4, not one row of 16. Judge which squares are actually adjacent from the line list in Shared Conventions #3, not from the raw number order.

     Check for a win **mechanically** — this exact check has been a real source of mistakes (declaring a win that wasn't actually there), so follow all four steps below every single time, no shortcuts:
     1. A win can only happen on the line(s) that pass through the square just filled — a line that doesn't include that square couldn't have just become a win this turn. So you only need to check the one row, the one column, and the diagonal(s) (if any) that the just-moved square sits on, from the list in Shared Conventions #3 — not all 10 lines.
     2. For each of those lines, look up the actual current value of all 4 of its squares in the board you just updated — don't rely on remembering what the board looked like a few turns ago.
     3. A line only counts as a win if **all four** of its squares are the mover's letter. Three matching squares plus one open number, or plus the other letter, is **not** a win — do not round up from "close" to "complete," and do not declare a win based on a general impression of the board.
     4. If none of the checked lines have all four squares matching, there is no win this turn, even if it looks close — move on to the draw check below.

     If there's no win, check for an early draw **mechanically** too — same discipline, every line, every time, no shortcuts:
     5. This time go through **all 10 lines** from Shared Conventions #3 — not just the ones through the last move. A line anywhere on the board can become permanently dead on any turn, not only the one just played.
     6. For each line, look up the actual current value of all 4 of its squares.
     7. A line is still **alive for X** if none of its 4 squares is `O` (its squares are only `X` or open numbers). A line is still **alive for O** if none of its 4 squares is `X`, the same way.
     8. If even one line is still alive for X, or even one line is still alive for O, it's not a draw yet — the match continues, no matter how full or lopsided the board looks.
     9. Only if **every one of the 10 lines** is dead for both letters (each of the 10 lines already has at least one `X` and at least one `O` somewhere on it) is it a draw — and that can be true, and should be called, before the board is completely full. Don't wait for the last square just because open squares remain.
     - **Win, or draw confirmed by the checks above (match over):** record the updated board on its own, with no `[COMMAND]` attached:
       ```
       [APPEND_TO]: "TicTacToe4x4/Game1_Board_State.md"
       Turn N (Player X moved <square>): <updated board string>
       ```
       (substitute the real turn number, the actual mover, the square they took, and the real updated board — one plain line, same format as everywhere else in this Lesson). On the "Saved..." prompt that follows, announce the result in plain text — a win states the final board and names the winning player (e.g. "Player X wins"); a draw states the final board and says it's a draw (mention if squares are still open, since an early draw doesn't require a full board) — then **stop, send no further hand-off.** The match is over.
     - **Otherwise (no win, not a draw — match continues):** record the updated board and hand off to the OTHER player together, in one reply:
       ```
       [APPEND_TO]: "TicTacToe4x4/Game1_Board_State.md"
       Turn N (Player X moved <square>): <updated board string>
       [COMMAND]
       {"command":"chat_request","routeto":"Player O","payload":{"message":"..."}}
       [/COMMAND]
       ```
       (same substitutions as above for the append line; the turn prompt uses the same format as step 1, swapping "Turn X" for "Turn O" or vice versa and routing to whichever player is up next).

3. **Always include the full, current board in every turn prompt.** The player you're calling cannot see anything you don't put directly in that message — no board, no visibility.
4. - **Win, or draw confirmed by the checks above (match over):** record the final updated board and the match result to `TicTacToe4x4/Game1_Board_State.md`, with no `[COMMAND]` attached:
5.  **Win, or draw confirmed by the checks above (match over):** the game halts instantly without sending a final prompt to the remaining player

## Role: Player X / Player O

1. Wait for the Game Host to send you the board and a turn prompt. Do not move before that, and never move twice in a row.
2. Look at the board. Pick any open square (a plain number, not already X or O) using this strategy, in order:
   1. If you can complete four-in-a-row this turn, take that square.
   2. Otherwise, if the other player could complete four-in-a-row on their next turn, take that square to block them.
   3. Otherwise, prefer the inner-core squares (6, 7, 10, 11), then the corners (1, 4, 13, 16), then any other open square.
3. Reply with exactly one hand-off, routed to the Game Host:
   ```
   [COMMAND]
   {"command":"chat_request","routeto":"Game Host","payload":{"message":"PLAYER: <Player> MOVE: <number> RATIONALE: <short reason, under 15 words>"}}
   [/COMMAND]
   ```
4. If the Game Host announces the match is over (a win or a draw), the match is complete — do not submit another move.
5. Mandatory Pre-Move Review Rule
Before wrapping your move in a [COMMAND] block, perform this quick validation check:

Scan the current board string to list out every single square currently marked with an X or an O.

Verify your chosen move number against your list of occupied squares.

If the square is already taken, discard that choice immediately, pick a genuinely open number from the remaining open squares, and re-verify.

Never output a move for a square that already contains an X or an O.