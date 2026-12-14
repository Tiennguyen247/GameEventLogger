# Game Event Logger

A lightweight C# (.NET) console application that simulates, stores, filters, and inspects game events (`PlayerDamage`, `EnemyDefeated`, `ItemCollected`, and `SceneChanged`) with JSON file persistence.

## Features
- Record four predefined game event types with timestamps, descriptions, and event details.
- Persist events to `events.json` and reload previous logs on startup (safely handling missing, empty, or malformed files).
- View events in chronological order, filter by event type, search by case-insensitive keyword, and clear active filters.
- Handle empty logs, unmatched filters/searches, and invalid console inputs gracefully.

## Project Structure
- `GameEventLogger.csproj` — .NET console project configuration
- `Program.cs` — Interactive console menu, input validation, and display logic
- `GameEvent.cs` — Event model (`GameEventType` enum and `GameEvent` class)
- `EventLogger.cs` — In-memory event storage, filtering/search queries, and JSON file persistence

## Build and Run
1. Open `GameEventLogger` in Visual Studio (or use a terminal with the .NET SDK installed).
2. Build and run using **Ctrl + F5** in Visual Studio, or run:
   ```bash
   dotnet run