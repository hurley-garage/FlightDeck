# FlightDeck

A metadata-driven, multi-agent Command Deck built in .NET.

This isn't a finished product or a SaaS pitch—it's a working lab for orchestrating AI specialists across workspaces, inspecting where they fail, and iterating on the process in the open. It's released as-is to see if humans, AI, or future contributors want to give it legs.

## Prerequisites

* **Git for Windows** (`git` available on `PATH`)
* **.NET 8 SDK** (verified on `8.0.424`)
* API access/credentials for whichever model provider you configure (e.g., Vertex AI / Gemini)

## Quick Start

1. **Clone the repository:**
   ```powershell
   git clone [https://github.com/hurley-garage/FlightDeck](https://github.com/hurley-garage/FlightDeck)
   cd FlightDeck
   ```

2. **Create your local config:**
   Copy the example configuration file inside `Dashboard`:
   ```powershell
   Copy-Item Dashboard\appsettings.example.json Dashboard\appsettings.json
   ```
   The default `"RootPath": "."` works as-is when you run the app from the `Dashboard` directory.

3. **Build and run:**
   ```powershell
   cd Dashboard
   dotnet build
   dotnet run
   ```

## Included Demo Workspaces

When the Command Deck opens, two workspaces are preconfigured in `appsettings.json` (both start **Paused**):

* **BookReview** — Multi-agent review workflow workspace.
* **LPFastFix** — Living-process / fast-fix workflow workspace.

To run either demo:
1. Select the workspace tab (`BookReview` or `LPFastFix`) in the top bar.
2. Pick a specialist (`TARS`, `Spock`, `Scotty`, or `ChristianWolff`), confirm the model dropdown and your API settings (gear icon), and switch the status from **Paused** when you're ready to send prompts.
3. Expand **Backchannel Monitor** at the bottom if you want to watch agent activity underneath the main view.

## Running the Included Demos

FlightDeck ships with two preconfigured workspaces in `appsettings.json`: **BookReview** (`TARS`, `Spock`, `Scotty`, `ChristianWolff`) and **LPFastFix** (`TARS2`, `Spock2`, `Scotty2`). Both the workspaces and individual agents start in a **Paused** state so nothing fires until you configure your keys and turn them on.

### Step 1: Configure API Keys & Providers for Each Specialist
1. Select a workspace tab in the top bar (start with **`BookReview`**).
2. Click a specialist tab (`TARS`, `Spock`, `Scotty`, `ChristianWolff`).
3. Click the **gear icon** (next to the `Clear` button on the right) to open the configuration panel.
4. Set the **Provider**, paste your API key, and choose the **Model**.
5. Click **Save Changes**. *(Once saved, the field shows `Saved ✓ — leave blank to keep`.)*
6. Repeat for every specialist in both **`BookReview`** and **`LPFastFix`**.

### Step 2: Set All Agents to Active
1. On **`BookReview`**, select each specialist tab and click its yellow **Paused** button so it turns green and reads **Active**.
2. Switch to the **`LPFastFix`** tab and do the same for **`TARS2`**, **`Spock2`**, and **`Scotty2`**.

### Step 3: Clear Logs & Restart for a Fresh Start
1. Close the running **Dashboard** window (or press `Ctrl + C` in the terminal running `dotnet run`).
2. Delete any old log files inside `Dashboard\Agentlogs` (keep the folder itself). Output directories and files are created automatically at runtime when the demo runs.
3. From the `Dashboard` directory, start the app fresh:
   ```powershell
   dotnet run
   ```

### Step 4: Create the Required Book Input Files
From the `FlightDeck` repo root, run the setup script to create `Brain\Book\03_Chapters` and the four placeholder markdown files (safe to re-run; it skips files that already exist):

```powershell
.\setup-demo-book.ps1
```

*(Leave the placeholder text as-is to test the workflow, or replace it with your own markdown drafts.)*

### Step 5: Pick a Handoff Job & Start the Demo
There are two handoff jobs inside the `Jobs` folder: the **Manager** job and the **Tic-Tac-Toe** job.

1. Select either workspace (**`BookReview`** or **`LPFastFix`**) and click the workspace-level **Paused** button in the top-right bar to switch it to **Active**.
2. Select **`Scotty`** (or **`Scotty2`** in `LPFastFix`).
3. Open **▲ Backchannel Monitor** at the bottom of the Command Deck.
4. Click the **`+`** button in the bottom input bar, attach either the **Manager** or **Tic-Tac-Toe** handoff file from the `Jobs` folder, and click **Send** to kick off the demo.
5. Watch the **Backchannel Monitor** as Scotty routes the handoff to the other specialists and creates the output directories and files dynamically.

### Quick Controls
* **Gear Icon** — Opens the specialist's Provider, API key, and Model settings.
* **Paused / Active** — Yellow `Paused` holds the agent or workspace; green `Active` allows it to run.
* **`+` (Input Bar)** — Attach files to your prompt.
* **Stop** — Interrupts the current active turn.
* **Clear** — Clears the current specialist's window without deleting the workspace.
* **Backchannel Monitor** — Expands the raw activity feed beneath the Command Deck.

## Status

Work in progress / living process. Expectations may shift as the repo evolves.
