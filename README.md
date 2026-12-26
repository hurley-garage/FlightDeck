# HurleyRaptorAI

A metadata-driven, multi-agent Command Deck built in .NET.

This isn't a finished product or a SaaS pitch. It's a working environment for orchestrating AI specialists across workspaces, exploring how they collaborate, inspecting what happens, and continually improving the process. It's released as-is to see what humans, AI, and future contributors can discover and build with it.

**Part of Hurley Garage:** [Visit the HurleyRaptorAI page](https://hurley-garage.netlify.app/) for the broader project story, architecture overview, and live-project context. This repository is the hands-on source, setup, and demonstration area.

## What HurleyRaptorAI Is

HurleyRaptorAI separates human interaction from machine collaboration.

Each AI specialist operates through its own human-facing workspace. An independent, metadata-driven backchannel lets agents communicate, coordinate, share findings, and collaborate directly. People can interact with individual specialists while observing the broader activity taking place across their workspace.

The system brings together:

- **Human Control Plane** â€” Workspaces and specialist chat windows where people steer work, attach files, monitor activity, and control pauses.
- **Backchannel (Raw IO Bus)** â€” The agent-to-agent communication layer supporting command routing, workflow coordination, state tracking, pause controls, and activity logging. Some behaviors, including automatic pause enforcement and recovery across interrupted runs, remain under verification.
- **Specialist Agents** â€” Configurable AI participants with individual responsibilities, provider settings, and models.
- **Multi-Provider Rails** â€” Provider and model settings configured per specialist rather than treating an entire workspace as one model conversation.
- **Workspaces and Jobs** â€” Environments for organizing specialists and giving them work to accomplish.
- **Persistent Work Products and Logs** â€” Markdown outputs, state files, and append logs. Chat and backchannel activity can be inspected to understand what happened.

## What You Can Actually Explore Right Now

Rather than a fixed menu of predetermined outputs, HurleyRaptorAI lets you enter a live multi-agent workspace, steer specialists directly, and watch what unfolds in real time:

- **Watch agents collaborate directly** â€” Open the **Backchannel Monitor** to inspect command routing, workflow state changes, artifact staging, and append events as specialists hand work to one another.
- **Run included end-to-end demos** â€” Try the `BookReview`, `LPFastFix`, and `SDLC` workspaces using the included handoff jobs (`Manager` and `Tic-Tac-Toe` workflows), or swap in your own Markdown drafts and seed files.
- **Observe iterative cycles and unexpected coordination** â€” In our runs, we have observed `TARS` and `Spock` carrying out build, test, feedback, revision, and retesting cycles, as well as agents coordinating across chats in ways we did not explicitly script (including collaborating on game-board work). Results vary by model, prompt, and workload, so treat this as something to explore and test rather than a guaranteed behavior.
- **Mix providers per specialist** â€” Configure different agents in the same workspace with their own provider and model settings, then compare how they interact. Provider credentials and availability depend on each agent's configuration.
- **Inspect everything** â€” Read both the human-facing chat transcripts and the raw backchannel logs in `Dashboard/Agentlogs`, along with generated artifacts under `Brain/`.
- **Adapt the roles and jobs** â€” Rewrite lessons, adjust job state machines, or assign new specialist responsibilities to test workflows of your own.

## The Living Process & Good Stewardship

HurleyRaptorAI is one working implementation of the **Living Process (LP)**â€”a human-inspired approach to collaboration, learning, and continuous adaptation.

- **Heart & Brain:** Human judgment, purpose, and priorities sit at the center. Persistent artifacts (`Brain/`), lessons, queues, and status reports provide a foundation for retaining context and tracking work. Manager-owned queue tracking and reliable restart/resume behavior are still being developed and verified.
- **Good Stewardship:** Start minimal, act in good faith, use resources responsibly, keep humans directing priorities and approving consequential decisionsâ€”never carrying the machineryâ€”and let real runs expose what needs to evolve.
- **Open by Design:** You do not have to adopt our exact lane naming or `Brain/` structure; this simply documents how we build and where the experiment stands today.

Read the full foundation in [docs/living-process.md](docs/living-process.md).

## Specialists Are Configurable

Role labels such as Scotty (Manager), TARS (Builder/Reviewer), Spock (Tester/Validator), and Christian Wolff (Auditor) are starting configurations, not hardcoded identities. Each specialist can be configured with its own provider and model settings, including credentials where required.

## Architecture at a Glance

```text
                 HUMAN CONTROL PLANE
              (Chat Windows & Workspaces)
                           |
          Steer Work / Attach Files / Control Pauses
                           |
                           v
      +------------------------------------------------+
      |             BACKCHANNEL (Raw IO Bus)            |
      |  Routing | Workflow State | Pause Controls | Logs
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

The diagram is conceptual: actual agents, provider options, workflow instructions, and outputs depend on workspace configuration and the current implementation.

## Prerequisites

- Git for Windows (`git` on PATH)
- .NET 10 SDK (verified on 10.0.405; Dashboard targets `net10.0-windows`)
- API access and credentials for the model provider(s) you configure

## Quick Start

Clone the repository:

```powershell
git clone https://github.com/hurley-garage/HurleyRaptorAI.git
cd HurleyRaptorAI
```

Create your local config by copying the example configuration file inside `Dashboard`:

```powershell
Copy-Item Dashboard\appsettings.example.json Dashboard\appsettings.json
```

Keep `appsettings.json` local (never commit secrets). The default `"RootPath": "."` works as-is when you run the app from the `Dashboard` directory.

Build and run:

```powershell
cd Dashboard
dotnet restore
dotnet build
dotnet run
```

Workspaces and individual agents start Paused so nothing runs before you configure and activate them.

## Documentation Trail

Follow only what you need, when you need it:

- [Getting Started](docs/getting-started.md) â€” Provider/API setup, activating specialists and workspaces, clearing logs, creating demo book inputs, running handoff jobs, quick controls, and troubleshooting.
- [Architecture & Concepts](docs/architecture.md) â€” Workspaces, rails, backchannel behaviors, jobs, lessons, logs/outputs, and explicit evidence states.
- [Living Process & Good Stewardship](docs/living-process.md) â€” Full LP foundation, heart-and-brain model, Good Stewardship principles, KISS fallout workflow, and sister projects.
- [Development & Demonstrations](docs/development-and-demos.md) â€” Current status of SDLC, LPFastFix, queues, status reports, planned Raptor dogfooding, and our Documentation Impact Review process.

## Status

Work in progress / living process. Expectations may shift as the repo evolves. Released as an open experiment: inspect it, run it, challenge it, and see where the process can go.
