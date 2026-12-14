using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace GameEventLogger
{
    public class EventLogger
    {
        private readonly List<GameEvent> _events = new List<GameEvent>();
        private readonly string _logFilePath;

        public IReadOnlyList<GameEvent> Events => _events;
        public string LogFilePath => _logFilePath;

        public EventLogger(string logFilePath = "events.json")
        {
            _logFilePath = logFilePath;
        }

        public GameEvent RecordEvent(GameEventType eventType, string description, string detail)
        {
            GameEvent gameEvent = new GameEvent(eventType, description, detail);
            _events.Add(gameEvent);
            return gameEvent;
        }

        public GameEvent RecordPlayerDamage(int damageAmount, string source = "Unknown")
        {
            string detail = $"{damageAmount} damage from {source}";
            return RecordEvent(GameEventType.PlayerDamage, "Player took damage", detail);
        }

        public GameEvent RecordEnemyDefeated(string enemyName)
        {
            string detail = $"Enemy: {enemyName}";
            return RecordEvent(GameEventType.EnemyDefeated, "Enemy defeated", detail);
        }

        public GameEvent RecordItemCollected(string itemName, int quantity = 1)
        {
            string detail = $"Item: {itemName} (x{quantity})";
            return RecordEvent(GameEventType.ItemCollected, "Item collected", detail);
        }

        public GameEvent RecordSceneChanged(string fromScene, string toScene)
        {
            string detail = $"{fromScene} -> {toScene}";
            return RecordEvent(GameEventType.SceneChanged, "Scene changed", detail);
        }

        public bool SaveToFile()
        {
            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string json = JsonSerializer.Serialize(_events, options);
                File.WriteAllText(_logFilePath, json);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Warning] Failed to save log file '{_logFilePath}': {ex.Message}");
                return false;
            }
        }

        public int LoadFromFile()
        {
            if (!File.Exists(_logFilePath))
            {
                return 0;
            }

            try
            {
                string json = File.ReadAllText(_logFilePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return 0;
                }

                List<GameEvent>? loadedEvents = JsonSerializer.Deserialize<List<GameEvent>>(json);
                if (loadedEvents == null)
                {
                    return 0;
                }

                _events.Clear();
                _events.AddRange(loadedEvents);
                return _events.Count;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Warning] Could not read '{_logFilePath}' (file may be corrupted). Starting with an empty log. Details: {ex.Message}");
                _events.Clear();
                return 0;
            }
        }

        public IReadOnlyList<GameEvent> GetEventsInChronologicalOrder()
        {
            return _events
                .OrderBy(e => e.Timestamp)
                .ToList();
        }

        public IReadOnlyList<GameEvent> FilterByType(GameEventType eventType)
        {
            return _events
                .Where(e => e.EventType == eventType)
                .OrderBy(e => e.Timestamp)
                .ToList();
        }

        public IReadOnlyList<GameEvent> SearchByKeyword(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return GetEventsInChronologicalOrder();
            }

            string trimmed = keyword.Trim();

            return _events
                .Where(e =>
                    e.Description.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ||
                    e.Detail.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ||
                    e.EventType.ToString().Contains(trimmed, StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.Timestamp)
                .ToList();
        }
    }
}