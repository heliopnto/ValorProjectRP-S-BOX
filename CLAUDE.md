# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Valorprojectrp_ww2 is a s&box addon that implements a WW2 roleplay framework. It provides a modular foundation for factions, divisions, jobs, player state, spawning, and a basic UI for job selection. The architecture is intentionally extensible to support future systems such as weapons, vehicles, territory capture, economy, etc.

## Setup & Build

- **Development environment**: The addon is built with .NET 10 (SDK style) and uses Razor components for UI.
- **Building**: Launch s&box and load the addon from *Addons → Local Addons → valorprojectrp_ww2*. s&box will automatically compile the addon when the server starts or when code changes are detected (hot-reload).
- **Manual build**: You can also run `dotnet build` in the repository root; the output is copied to s&box's managed output folder as specified in the csproj.
- **Running**: Start a listen server or dedicated server from within s&box, then join as a player to see the job selection UI.
- **Dependencies**: The addon references the base s&box libraries and a custom `sboxskinsgg.claudebridge` library (for potential future extensions). No external NuGet packages are required.

## Code Architecture

The code is split into logical folders under `Code/`:

```
Code/
├── Core/                 # GameMode bootstrap
├── Factions/             # Faction & division definitions and managers
├── Player/               # Player state component
├── Jobs/                 # Job definitions, manager, networking, component
├── Spawning/             # Division‑based spawn point manager
├── UI/                   # Razor components for job selection menu
�└── (other folders for future systems)
```

### Key Conventions

- **Networking**: Uses s&box RPC attributes (`[Rpc.Host]`, `[Rpc.Broadcast]`, `[Rpc.User]`). Server‑authoritative validation is performed before applying changes.
- **State synchronization**: Fields marked with `[Sync]` are automatically replicated between server and clients (e.g., `PlayerState.SelectedFaction`).
- **Component pattern**: Gameplay logic is encapsulated in `Component` subclasses (e.g., `JobComponent`, `PlayerState`). Components are retrieved via `GameObject.Components.GetOrCreate<T>()`.
- **Data‑driven**: Factions, divisions, and jobs are defined as plain data classes (`FactionDefinition`, `DivisionDefinition`, `JobDefinition`) and registered at startup via manager singletons.
- **Extensibility**: New systems should follow the same pattern: create definition classes, a manager singleton for registration/lookup, and integrate via the existing player state or job system.

### UI Conventions
- All user interfaces must be implemented using Razor components (.razor files) only
- When creating or modifying UI components, reference:
  - Microsoft Razor documentation: https://learn.microsoft.com/aspnet/core/blazor/components/
  - s&box UI wiki: https://wiki.sbox.dev/UI/

## Core Systems

### WW2RPGameMode (`Code/Core/WW2RPGameMode.cs`)
- Entry point that initializes managers on `OnAwake`.
- Handles player connection/disconnection events via `INetworkListener`.
- Ensures the `JobMenu` UI component is added to the player’s GameObject and opened by default.

### Faction & Division Managers (`Code/Factions/`)
- **FactionManager**: Holds `FactionDefinition` objects (US Army, Germany). Provides lookup by `FactionId`.
- **DivisionManager**: Holds `DivisionDefinition` objects (e.g., Standard Infantry Division for each faction). Each division references its faction, default spawn points, and a list of allowed job IDs.
- Both managers expose `Initialize()` methods called from `JobManager.Initialize()` to load default data.
- Helper methods: `GetFaction(FactionId)`, `GetDivision(DivisionId)`, `GetDivisionsByFaction(FactionId)`.

### PlayerState (`Code/Player/PlayerState.cs`)
- Synchronized component stored on the player’s GameObject.
- Fields:
  - `SelectedFaction` (`FactionId`)
  - `SelectedDivision` (`DivisionId`)
  - `SelectedJobId` (string)
- Methods:
  - `SetSelection(faction, division, jobId)` – called from UI when player makes choices.
  - `GetFactionName()` / `GetDivisionName()` – return human‑readable names for logging/UI.
  - `IsFaction(FactionId)` / `IsDivision(DivisionId)` – quick checks used by other systems.

### Job System (`Code/Jobs/`)
- **JobDefinition**: Data class describing a job/métier. Important fields:
  - `Id` (string)
  - `Name`, `Description`, `Icon`, `ColorHex`, `Model`
  - `FactionId` & `DivisionId` – restrict which faction/division can take the job.
  - `MaxPlayers`, `Health`, `Weapons` (list of weapon IDs – placeholder for future weapon system)
  - Methods: `IsAvailable()`, `CanPlayerJoin(connection)`, `IsAvailableForPlayer(PlayerState)`.
- **JobManager**: Singleton that manages job registration, lookup, and assignment.
  - `Initialize()` loads jobs from `jobs.json` (persisted via `FileSystem.Data`) and creates default WW2 jobs if none exist.
  - `AssignJob(connection, jobId)` – validates permissions, checks faction/division match via `PlayerState`, assigns the job, updates `JobComponent` on the player, and triggers division‑based spawning.
  - `RemovePlayer(connection)` – clears job on disconnect.
- **JobNetworking**: Static class with RPCs:
  - `RequestJob(jobId)` – `[Rpc.Host]` called by UI; delegates to `JobManager.AssignJob`.
  - `CreateJob(jsonData)` – `[Rpc.Host]` admin‑only tool to create jobs at runtime.
  - `RefreshJobList()` – `[Rpc.Broadcast]` notifies clients to rebuild UI.
- **JobComponent**: `[Sync]`‑enabled component on the player’s GameObject that stores the current job’s ID, name, color, and provides helper methods (`CanArrest()`, `GetJobColor()`, etc.). Also handles applying the job’s model via `SkinnedModelRenderer`.

### Spawning (`Code/Spawning/SpawnManager.cs`)
- Simple lookup table mapping spawn point names (e.g., `"us_spawn_point"`) to world `Vector3` positions.
- `GetSpawnPointForDivision(divisionId)` returns the first spawn point listed in the division’s `DefaultSpawnPoints`.
- `ApplyDivisionSpawn(playerGo, divisionId)` moves the player GameObject to that position (used by `JobManager.AssignJob`).

### UI (`Code/UI/`)
- **JobMenu.razor**: Razor panel component that drives the selection flow:
  1. **Faction selection** – shows all factions (except `None`).
  2. **Division selection** – shows divisions belonging to the chosen faction.
  3. **Job selection** – lists jobs matching the selected faction and division.
- Uses `@onclick` callbacks to update internal state and call `JobNetworking.RequestJob(jobId)`.
- The component is added to the player automatically in `WW2RPGameMode.OnActive`.
- Styling is minimal; feel free to extend with custom CSS or HTML.

## Development Workflow

### Adding a New Faction/Division
1. Create a new `FactionDefinition` instance in `FactionManager.Initialize()` (or load from a config file later).
2. Add one or more `DivisionDefinition` entries for that faction in `DivisionManager.Initialize()`, specifying:
   - `DefaultSpawnPoints` (names that must exist in `SpawnManager._spawnPoints` – adjust coordinates to match your map).
   - `AvailableJobIds` – list of job IDs that belong to this division.
3. Ensure the new faction/division IDs are added to the respective enums (`FactionId`, `DivisionId`) if you prefer static IDs; otherwise, rely on string/lookup.

### Adding a New Job
1. Define a new `JobDefinition` (preferably in `Code/Jobs/` or a dedicated folder). Set:
   - `FactionId` and `DivisionId` to restrict availability.
   - `Id` (unique string), `Name`, `Description`, `Icon`, `Model`, `Weapons` (list of weapon IDs – leave empty for now).
   - Any additional fields (health, weapons, etc.).
2. Register the job by calling `JobManager.RegisterJob(jobDefinition)` somewhere during startup (e.g., extend `JobManager.CreateDefaultJobs()` or load from a JSON file).
3. The UI will automatically show the job in the appropriate faction/division list because `FilteredJobs` filters by those IDs.
4. No further code changes are needed; the job will be assignable via the UI.

### Extending the UI (e.g., adding a new menu step)
- Edit `JobMenu.razor` to add new states in `MenuState`.
- Update the conditional rendering blocks to show the new step.
- Implement the selection logic (similar to `SelectFaction`/`SelectDivision`) that stores the choice in the component’s fields and advances the state.
- Ensure the final step calls `JobNetworking.RequestJob(jobId)` with the selected job ID.

### Adding a New System that Queries Player Faction/Division
- Retrieve the player’s `PlayerState` via `connection.GetPlayerGameObject().GetComponent<PlayerState>()`.
- Use `state.GetFactionName()`, `state.GetDivisionName()`, or the enum values directly (`state.SelectedFaction`, `state.SelectedDivision`) to make decisions.
- Example: a future zone‑capture system could check `state.SelectedFaction == FactionId.UsArmy` to determine which flag zones a player can capture.

### Persistence
- The job list is persisted to `jobs.json` in the addon’s data folder via `JobManager.SaveJobsToFile()` (called on registration/unregistration).  
- Player faction/division/job selections are currently *not* persisted across sessions (they reset on reconnect). To persist, store the selections in `PlayerState` and save/load them using `FileSystem.Data` (similar to the job list).

## Testing

- The solution does not currently contain a dedicated test project for the main addon.  
- Unit tests can be added under a new `Tests/` folder referencing the main project and using a framework like xUnit or NUnit.  
- For manual testing: start a listen server, join with multiple clients, verify that job assignments respect faction/division restrictions, and check that spawn points are correct via the console command `pos`.

## Common Commands & Tips

| Action | How to perform |
|--------|----------------|
| **Rebuild code** | `dotnet build` (or rely on s&box hot‑reload). |
| **View logs** | Open s&box console (`~`) and look for lines prefixed with `[JobManager]`, `[FactionManager]`, `[SpawnManager]`, etc. |
| **Force UI rebuild** | After changing `.razor` files, re‑join the server or trigger a full reload via the s&box developer menu. |
| **Add a debug command** | Create a static method with `[ConCmd("mycmd")]` in any class to call from the console. |
| **Check entity components** | In console: `ent_dump` to find your player entity ID, then `ent_info <ID>` to see attached components (PlayerState, JobMenu, JobComponent, etc.). |
| **Modify spawn points** | Edit `SpawnManager._spawn_points` dictionary keys/values to match entities or locations in your map. |

## Extending for Capture‑the‑Flag / Zone Systems

With the current foundation, implementing a flag/zone capture system is straightforward:
1. Define zone entities (or simple positions) with an associated faction (e.g., `"us_flag_zone"` belongs to US Army).
2. When a player enters a zone trigger, read their `PlayerState.SelectedFaction`.
3. If the faction matches the zone’s owning faction, consider the zone “controlled” or progress capture.
4. Broadcast zone state changes via `[Rpc.Broadcast]` so all clients can update UI.
5. Persist control states to disk if needed (using `FileSystem.Data`).

## Final Notes

- Keep the separation of concerns: UI only requests changes; server validates and applies state.
- Prefer data‑driven definitions over hardcoding values in code.
- When adding new features, first check if an existing manager or component can be reused (e.g., `JobManager` pattern for other registries).
- Regularly run the addon in s&box to ensure hot‑reload works and that no compile errors are introduced.

This guide should enable you to understand the existing codebase, make targeted changes, and extend the project in a clean, maintainable way.