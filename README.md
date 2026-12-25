# HurleyRaptorAI

A metadata-driven, multi-agent Command Deck built in .NET.

This isn't a finished product or a SaaS pitch—it's a working lab for orchestrating AI specialists across workspaces, inspecting where they fail, and iterating on the process in the open. It's released as-is to see if humans, AI, or future contributors want to give it legs.

**Part of Hurley Garage:** [Visit the HurleyRaptorAI page](https://hurley-garage.netlify.app/) for the broader project story, architecture overview, and live-project context. This repository is the hands-on source, setup, and demonstration area.

## What HurleyRaptorAI Is

HurleyRaptorAI separates human interaction from machine collaboration.

Each AI specialist operates through its own human-facing workspace. An independent, metadata-driven backchannel lets agents communicate, coordinate, share findings, and collaborate directly. The goal is to keep people in control of the work without making the human interface the communication bottleneck.

The system brings together:

* **Human Control Plane** — Workspaces and specialist chat windows where people steer work, attach files, monitor activity, and control pauses.
* **Backchannel (Raw IO Bus)** — The agent-to-agent communication layer. The project architecture describes routing, state synchronization, auto-pauses, and telemetry logging here.
* **Specialist Agents** — Configurable AI participants that can take on different responsibilities within a workflow.
* **Multi-Provider Rails** — Provider and model settings are configured for each specialist, rather than treating the whole workspace as one model conversation.
* **Workspace and File Outputs** — Work products can include Markdown, code, state, and append logs.

The central idea is that agents can collaborate through a shared, inspectable process while a human remains able to direct and observe the work.

### Specialists Are Configurable

The names and role labels shown in the HurleyRaptorAI architecture illustration—such as Scotty (Manager), TARS (Builder), Spock (Tester), and Christian Wolff (Forensic Auditor)—are examples of specialist assignments, not a claim that those responsibilities are permanently hardcoded. Specialists can be configured for the work at hand, including their provider, API credentials, and model.

The included `BookReview` and `LPFastFix` workspaces are concrete examples of configured specialist groups. Their names and assignments are starting configurations that can be adapted.

### Architecture at a Glance

```text
                    HUMAN CONTROL PLANE
                 (Chat Windows & Workspaces)
                              |
             Steer Work / Attach Files / Control Pauses
                              |
                              v
        +------------------------------------------------+
        |             BACKCHANNEL (Raw IO Bus)            |
        |   Routing | State Sync | Auto Pauses | Logs    |
        +--------------------+---------------------------+
                             |
              +--------------+--------------+
              |              |              |
              v              v              v
          Specialist     Specialist     Specialist
            Agent          Agent          Agent
              \              |              /
               +-------------+-------------+
                             |
                             v
                    MULTI-PROVIDER RAILS
                 (Configured per specialist)
                             |
                             v
                  WORKSPACE & FILE OUTPUTS
                (Markdown, Code, State, Logs)
```

The diagram is conceptual: the actual agents, provider options, workflow instructions, and outputs depend on the workspace configuration and the current implementation.

## Prerequisites

* **Git for Windows** (`git` available on `PATH`)
* **.NET 10 SDK** (verified on `10.0.405`; `Dashboard` targets `net10.0-windows`)
* API access and credentials for the model provider(s) you configure

## Quick Start

1. **Clone the repository:**

   ```powershell
   git clone https://github.com/hurley-garage/HurleyRaptorAI.git
   cd HurleyRaptorAI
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
   dotnet restore
   dotnet build
   dotnet run
   ```

## Included Demo Workspaces

When the Command Deck opens, two workspaces are preconfigured in `appsettings.json`. Both workspaces and their individual agents start **Paused** so nothing runs before you configure and activate them.

* **BookReview** — Multi-agent book-review workflow with `TARS`, `Spock`, `Scotty`, and `ChristianWolff`.
* **LPFastFix** — Living-process / fast-fix workflow with `TARS2`, `Spock2`, and `Scotty2`.

These are example configurations. Each specialist has its own provider, API-key, and model settings.

## Running the Included Demos

HurleyRaptorAI ships with the two preconfigured workspaces described above. To run a demo, configure the specialists, activate the agents you intend to use, and activate the workspace.

### Step 1: Configure API Keys & Providers for Each Specialist

1. Select a workspace tab in the top bar (start with **`BookReview`**).
2. Click a specialist tab (for example, `TARS`, `Spock`, `Scotty`, or `ChristianWolff`).
3. Click the **gear icon** (next to the `Clear` button on the right) to open the configuration panel.
4. Set the **Provider**, enter the API key, and choose the **Model**.
5. Click **Save Changes**. Once saved, the field shows `Saved ✓ — leave blank to keep`.
6. Repeat for each specialist you plan to run in both **`BookReview`** and **`LPFastFix`**.

### Step 2: Activate the Specialists

1. On **`BookReview`**, select each specialist you intend to use and click its yellow **Paused** button so it turns green and reads **Active**.
2. Switch to **`LPFastFix`** and do the same for the specialists you intend to use there: `TARS2`, `Spock2`, and `Scotty2`.

**Important:** Specialist activation and workspace activation are separate controls. An agent must be **Active**, and its workspace must also be **Active**, before it can participate in processing work.

### Step 3: Clear Logs & Restart for a Fresh Start

1. Close the running **Dashboard** window (or press `Ctrl + C` in the terminal running `dotnet run`).

2. Delete any old log files inside `Dashboard\Agentlogs` (keep the folder itself). Output directories and files are created automatically at runtime when the demo runs.

3. From the `Dashboard` directory, start the app again:

   ```powershell
   dotnet run
   ```

### Step 4: Create the Required Book Input Files

From the `HurleyRaptorAI` repository root, run the setup script to create `Brain\Book\03_Chapters` and the four placeholder Markdown files. The script is safe to rerun; it skips files that already exist.

```powershell
.\setup-demo-book.ps1
```

Leave the placeholder text as-is to test the workflow, or replace it with your own Markdown drafts.

### Step 5: Pick a Handoff Job & Start the Demo

There are two handoff jobs inside the `Jobs` folder: the **Manager** job and the **Tic-Tac-Toe** job.

1. Select either workspace (**`BookReview`** or **`LPFastFix`**) and click the workspace-level **Paused** button in the top-right bar to switch it to **Active**.
2. Select **`Scotty`** (or **`Scotty2`** in `LPFastFix`).
3. Open **▲ Backchannel Monitor** at the bottom of the Command Deck.
4. Click the **`+`** button in the bottom input bar, attach either the **Manager** or **Tic-Tac-Toe** handoff file from the `Jobs` folder, and click **Send** to start the demo.
5. Watch the **Backchannel Monitor** as Scotty routes the handoff to the other specialists and creates output directories and files dynamically.

### Quick Controls

* **Gear Icon** — Opens the specialist's Provider, API key, and Model settings.
* **Paused / Active (specialist)** — Yellow `Paused` holds that agent; green `Active` allows it to run.
* **Paused / Active (workspace)** — Controls whether the workspace can process work.
* **`+` (Input Bar)** — Attach files to your prompt.
* **Stop** — Interrupts the current active turn.
* **Clear** — Clears the current specialist's window without deleting the workspace.
* **Backchannel Monitor** — Expands the raw activity feed beneath the Command Deck.

## Troubleshooting Notes

* **An agent does not respond:** Check that the specialist has valid provider credentials and a selected model, that the specialist is **Active**, and that the workspace is **Active**.
* **A provider request fails:** Recheck the selected provider, API key, and model in that specialist's gear/configuration panel.
* **A demo is missing its book inputs:** Run `.\setup-demo-book.ps1` from the repository root.
* **You need to inspect agent activity:** Expand **Backchannel Monitor** and check the files in `Dashboard\Agentlogs`.

These checks cover the configuration and controls documented above; provider-specific errors may require checking that provider's account, credentials, and service status.

## Project Context

HurleyRaptorAI is one part of the Hurley Garage body of work. The website provides the wider context and project story; this repository is where you can inspect the code, configure the application, and run the included workflows.

* [Hurley Garage — HurleyRaptorAI overview and architecture](https://hurley-garage.netlify.app/)
* [HurleyRaptorAI source repository](https://github.com/hurley-garage/HurleyRaptorAI)

## Status

Work in progress / living process. Expectations may shift as the repo evolves. The repository is released as an open experiment: inspect it, run it, challenge it, and see where the process can go.