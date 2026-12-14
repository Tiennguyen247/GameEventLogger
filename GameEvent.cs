using System;
using System.Text.Json.Serialization;

namespace GameEventLogger
{
    public enum GameEventType
    {
        PlayerDamage,
        EnemyDefeated,
        ItemCollected,
        SceneChanged
    }

    public class GameEvent
    {
        public DateTime Timestamp { get; set; }
        public GameEventType EventType { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Detail { get; set; } = string.Empty;

        public GameEvent()
        {
            Timestamp = DateTime.Now;
        }

        public GameEvent(GameEventType eventType, string description, string detail, DateTime? timestamp = null)
        {
            EventType = eventType;
            Description = description;
            Detail = detail;
            Timestamp = timestamp ?? DateTime.Now;
        }

        public override string ToString()
        {
            string formattedTime = Timestamp.ToString("yyyy-MM-dd HH:mm:ss");
            return $"[{formattedTime}] [{EventType}] {Description} ({Detail})";
        }
    }
}