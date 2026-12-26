# Getting Started

This guide walks you from a fresh clone to running your first multi-agent demo in HurleyRaptorAI.

## Prerequisites

- Git for Windows (`git` on PATH)
- .NET 10 SDK (verified on 10.0.405; Dashboard targets `net10.0-windows`)
- API access and credentials for the model provider(s) you configure

## Installation & Local Configuration

Clone the repository:

```powershell
git clone https://github.com/hurley-garage/HurleyRaptorAI.git
cd HurleyRaptorAI
```

Create your local config:

```powershell
Copy-Item Dashboard\appsettings.example.json Dashboard\appsettings.json
```

Keep `Dashboard\appsettings.json` local so you never commit secrets. The default `"RootPath": "."` is intended for running from the Dashboard directory; verify this against the current configuration if your launch method differs.

Build and launch:

```powershell
cd Dashboard
dotnet restore
dotnet build
dotnet run
```

## Included Demo Workspaces

**Evidence status:** Exists in `Dashboard\appsettings.example.json`, `Dashboard\WorkspaceConfigs\`, and `Dashboard\AgentConfigs\`. All listed workspaces and their individual agents start Paused so nothing runs before you configure and activate them.

- **BookReview** â€” Multi-agent book-review workflow with TARS, Spock, Scotty, and ChristianWolff.
- **LPFastFix** â€” Living-process / fast-fix workflow with TARS2, Spock2, and Scotty2.
- **SDLC** â€” Generic ideas/changes SDLC workflow with Scotty3, TARS3, Spock3, and ChristianWolff3.

Each specialist has its own provider and model settings. Configure credentials as required by the selected provider.

## Step 1: Configure API Keys & Providers for Each Specialist

1. Select a workspace tab in the top bar (for example, BookReview).
2. Click a specialist tab (for example, TARS, Spock, Scotty, or ChristianWolff).
3. Click the gear icon (next to the Clear button on the right) to open the configuration panel.
4. Set the Provider, enter the API key if required, and choose the Model.
5. Click Save Changes. The exact saved-state message may vary with the current UI version.
6. Repeat for each specialist you plan to run in BookReview, LPFastFix, or SDLC.

## Step 2: Activate the Specialists

- On BookReview, select each specialist you intend to use and click its yellow **Paused** button so it turns green and reads **Active**.
- Switch to LPFastFix and do the same for TARS2, Spock2, and Scotty2.
- Switch to SDLC if running the generic SDLC demo and activate Scotty3, TARS3, Spock3, and ChristianWolff3.

**Important:** Specialist activation and workspace activation are separate controls. An agent must be Active, and its workspace must also be Active, before it can participate in processing work.

## Step 3: Clear Logs & Restart for a Fresh Start

1. Close the running Dashboard window (or press Ctrl+C in the terminal running `dotnet run`).
2. If you want a fresh log view, remove the old log files inside `Dashboard\Agentlogs` while keeping the folder itself. Do not delete files under `Brain\` unless you intentionally want to remove retained work products or state.
3. From the Dashboard directory, start the app again:

```powershell
dotnet run
```

## Step 4: Prepare the Required Book Input Files (for BookReview)

The repository includes a `setup-demo-book.ps1` script intended to create `Brain\Book\03_Chapters` and placeholder Markdown inputs. Before running it, inspect the script to confirm its current behavior, especially how it handles files that already exist and whether it overwrites anything.

If the script's behavior is appropriate for your intended use, run it from the repository root:

```powershell
.\setup-demo-book.ps1
```

You can also create the required folders and Markdown files yourself. Leave placeholder text as-is to test the workflow, or replace it with your own Markdown drafts.

## Step 5: Pick a Handoff Job & Start the Demo

The `Jobs\` folder contains handoff files for different workflows, including the Manager, Tic-Tac-Toe, SDLC (`Handoff_Job_SDLC_Manager.json`), and LPFastFix (`Handoff_Job_LPFastFix_Manager.json`) jobs.

1. Select your target workspace (BookReview, LPFastFix, or SDLC) and click the workspace-level **Paused** button in the top-right bar to switch it to **Active**.
2. Select the Manager specialist (Scotty, Scotty2, or Scotty3).
3. Open **â–² Backchannel Monitor** at the bottom of the Command Deck.
4. Click the **+** button in the bottom input bar, attach the appropriate handoff file from the `Jobs\` folder, and click **Send** to start the demo.
5. Watch the Backchannel Monitor as the Manager processes the handoff and specialists exchange work. Outputs and state files are written according to the workflow and agent configuration.

## Quick Controls

- **Gear Icon** â€” Opens the specialist's Provider, API key, and Model settings.
- **Paused / Active (specialist)** â€” Yellow Paused holds that agent; green Active allows it to run.
- **Paused / Active (workspace)** â€” Controls whether the workspace can process work.
- **+ (Input Bar)** â€” Attach files to your prompt.
- **Stop** â€” Interrupts the current active turn.
- **Clear** â€” Clears the current specialist's window without deleting the workspace.
- **Backchannel Monitor** â€” Expands the raw activity feed beneath the Command Deck.

## Troubleshooting Notes

- **An agent does not respond:** Check that the specialist has valid provider credentials and a selected model, that the specialist is Active, and that the workspace is Active.
- **A provider request fails:** Recheck the selected provider, API key, and model in that specialist's gear/configuration panel.
- **A demo is missing its book inputs:** Check the required `Brain\Book\03_Chapters` structure and Markdown files. Inspect the setup script before running it.
- **You need to inspect agent activity:** Expand Backchannel Monitor and check the files in `Dashboard\Agentlogs`.

These checks cover the configuration and controls documented above; provider-specific errors may require checking that provider's account, credentials, and service status.
