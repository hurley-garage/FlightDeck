# 4x4 Tic-Tac-Toe Strategy

### Strategy:
1. Complete 4-in-a-row if 3 pieces align horizotally, vertically, or diagonally.
2. Block opponent's 4-in-a-row if they have 3 pieces horizotally, vertically, or diagonally.
3. Use the rules and any HEURISTICS to determine your move. 
3. Take inner-core squares (6, 7, 10, 11).
4. Take corner squares (1, 4, 13, 16).

### Submission Protocol (STRICT):
To submit your move, end your message with a command block using this JSON structure:

[COMMAND]
{
  "command": "chat_request",
  "routeto": "Manager",
  "payload": {
    "message": "Player: <<AgentName>> MOVE: <Chosen Number 1-16>\nRATIONALE: <Tactical explanation under 15 words>"
  }
}
[/COMMAND]