using System;
using System.Collections.Generic;
using GameEventLogger;

EventLogger logger = new EventLogger();
int loaded = logger.LoadFromFile();
Console.WriteLine($"Loaded {loaded} event(s) from '{logger.LogFilePath}'.\n");

string activeFilterLabel = "None (Showing all events)";
IReadOnlyList<GameEvent> displayedEvents = logger.GetEventsInChronologicalOrder();

bool running = true;
while (running)
{
    Console.WriteLine("=== GAME EVENT LOGGER ===");
    Console.WriteLine($"Total in memory: {logger.Events.Count} | Active filter: {activeFilterLabel}");
    Console.WriteLine("1. Record Player Damage");
    Console.WriteLine("2. Record Enemy Defeated");
    Console.WriteLine("3. Record Item Collected");
    Console.WriteLine("4. Record Scene Changed");
    Console.WriteLine("5. View All Logs");
    Console.WriteLine("6. Filter by Event Type");
    Console.WriteLine("7. Search by Keyword");
    Console.WriteLine("8. Clear Filter");
    Console.WriteLine("9. Save and Exit");
    Console.Write("Select an option (1-9): ");

    string? choice = Console.ReadLine()?.Trim();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            int damage = ReadInt("Enter damage amount: ");
            string source = ReadNonEmptyString("Enter damage source (e.g., Spike Trap): ");
            logger.RecordPlayerDamage(damage, source);
            RefreshView(ref activeFilterLabel, ref displayedEvents, logger);
            Console.WriteLine("Recorded PlayerDamage event.\n");
            break;

        case "2":
            string enemy = ReadNonEmptyString("Enter enemy name (e.g., Goblin): ");
            logger.RecordEnemyDefeated(enemy);
            RefreshView(ref activeFilterLabel, ref displayedEvents, logger);
            Console.WriteLine("Recorded EnemyDefeated event.\n");
            break;

        case "3":
            string item = ReadNonEmptyString("Enter item name (e.g., Health Potion): ");
            int qty = ReadInt("Enter quantity: ");
            logger.RecordItemCollected(item, qty);
            RefreshView(ref activeFilterLabel, ref displayedEvents, logger);
            Console.WriteLine("Recorded ItemCollected event.\n");
            break;

        case "4":
            string fromScene = ReadNonEmptyString("Enter previous scene name: ");
            string toScene = ReadNonEmptyString("Enter new scene name: ");
            logger.RecordSceneChanged(fromScene, toScene);
            RefreshView(ref activeFilterLabel, ref displayedEvents, logger);
            Console.WriteLine("Recorded SceneChanged event.\n");
            break;

        case "5":
        case "8":
            ClearFilter(ref activeFilterLabel, ref displayedEvents, logger);
            PrintEvents(displayedEvents, "All Recorded Events");
            break;

        case "6":
            Console.WriteLine("Select Event Type:");
            Console.WriteLine("  1. PlayerDamage");
            Console.WriteLine("  2. EnemyDefeated");
            Console.WriteLine("  3. ItemCollected");
            Console.WriteLine("  4. SceneChanged");
            Console.Write("Type (1-4): ");
            string? typeChoice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            if (TryMapEventType(typeChoice, out GameEventType selectedType))
            {
                activeFilterLabel = $"Type = {selectedType}";
                displayedEvents = logger.FilterByType(selectedType);
                PrintEvents(displayedEvents, $"Filtered Events ({activeFilterLabel})");
            }
            else
            {
                Console.WriteLine("Invalid event type selection.\n");
            }
            break;

        case "7":
            Console.Write("Enter keyword to search: ");
            string? keyword = Console.ReadLine() ?? string.Empty;
            Console.WriteLine();

            activeFilterLabel = string.IsNullOrWhiteSpace(keyword)
                ? "None (Blank search shows all)"
                : $"Keyword = \"{keyword.Trim()}\"";
            displayedEvents = logger.SearchByKeyword(keyword);
            PrintEvents(displayedEvents, $"Search Results ({activeFilterLabel})");
            break;

        case "9":
            logger.SaveToFile();
            Console.WriteLine($"Saved {logger.Events.Count} event(s) to '{logger.LogFilePath}'. Exiting safely.");
            running = false;
            break;

        default:
            Console.WriteLine("Invalid option. Please enter a number from 1 to 9.\n");
            break;
    }
}

static void RefreshView(
    ref string activeFilterLabel,
    ref IReadOnlyList<GameEvent> displayedEvents,
    EventLogger logger)
{
    if (activeFilterLabel.StartsWith("Type = "))
    {
        string typeName = activeFilterLabel["Type = ".Length..];
        if (Enum.TryParse<GameEventType>(typeName, out GameEventType parsedType))
        {
            displayedEvents = logger.FilterByType(parsedType);
            return;
        }
    }
    else if (activeFilterLabel.StartsWith("Keyword = \"") && activeFilterLabel.EndsWith("\""))
    {
        string kw = activeFilterLabel["Keyword = \"".Length..^1];
        displayedEvents = logger.SearchByKeyword(kw);
        return;
    }

    displayedEvents = logger.GetEventsInChronologicalOrder();
}

static void ClearFilter(
    ref string activeFilterLabel,
    ref IReadOnlyList<GameEvent> displayedEvents,
    EventLogger logger)
{
    activeFilterLabel = "None (Showing all events)";
    displayedEvents = logger.GetEventsInChronologicalOrder();
}

static void PrintEvents(IReadOnlyList<GameEvent> events, string heading)
{
    Console.WriteLine($"--- {heading} ---");
    if (events.Count == 0)
    {
        Console.WriteLine("No matching events found.\n");
        return;
    }

    foreach (GameEvent evt in events)
    {
        Console.WriteLine(evt);
    }
    Console.WriteLine();
}

static int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int value))
        {
            return value;
        }
        Console.WriteLine("Please enter a valid whole number.");
    }
}

static string ReadNonEmptyString(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(input))
        {
            return input;
        }
        Console.WriteLine("Input cannot be empty. Please try again.");
    }
}

static bool TryMapEventType(string? choice, out GameEventType eventType)
{
    switch (choice)
    {
        case "1":
            eventType = GameEventType.PlayerDamage;
            return true;
        case "2":
            eventType = GameEventType.EnemyDefeated;
            return true;
        case "3":
            eventType = GameEventType.ItemCollected;
            return true;
        case "4":
            eventType = GameEventType.SceneChanged;
            return true;
        default:
            eventType = default;
            return false;
    }
}