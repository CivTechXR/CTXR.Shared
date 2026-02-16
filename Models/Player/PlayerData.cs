using CTXR.Shared.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace CTXR.Shared.Models.Player
{
    /// <summary>
    /// Core player data structure (persisted to MongoDB)
    /// </summary>
    public class PlayerData
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("discord_id")]
        public string DiscordId { get; set; }

        [BsonElement("name")]
        public string Name { get; set; }

        [BsonElement("trust_level")]
        public TrustLevel TrustLevel { get; set; } = TrustLevel.New;

        [BsonElement("playtime_minutes")]
        public int PlaytimeMinutes { get; set; } = 0;

        [BsonElement("language")]
        public PlayerLanguage Language { get; set; } = PlayerLanguage.English;

        [BsonElement("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("last_seen")]
        public DateTime LastSeen { get; set; } = DateTime.UtcNow;

        // Anti-Grief tracking
        [BsonElement("kill_count")]
        public int KillCount { get; set; } = 0;

        [BsonElement("death_count")]
        public int DeathCount { get; set; } = 0;

        [BsonElement("warnings")]
        public int Warnings { get; set; } = 0;
    }
}
