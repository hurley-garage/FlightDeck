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

## Status

Work in progress / living process. Expectations may shift as the repo evolves.
