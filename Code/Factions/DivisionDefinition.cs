namespace Valorprojectrp_ww2.Factions
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;
    using Sandbox;

    public enum DivisionId
    {
        None,
        Standard // Extensible later (e.g., Armored, Airborne, etc.)
    }

    public class DivisionDefinition
    {
        [JsonPropertyName("factionId")]
        public FactionId FactionId { get; set; } = FactionId.None;

        // String-based faction ID for data-driven approach
        [JsonPropertyName("stringFactionId")]
        public string StringFactionId { get; set; } = "";

        [JsonPropertyName("id")]
        public DivisionId Id { get; set; } = DivisionId.None;

        // String-based ID for data-driven approach
        [JsonPropertyName("stringId")]
        public string StringId { get; set; } = "";

        [JsonPropertyName("name")]
        public string Name { get; set; } = "Unknown Division";

        [JsonPropertyName("description")]
        public string Description { get; set; } = "";

        [JsonPropertyName("colorHex")]
        public string ColorHex { get; set; } = "#808080";

        [JsonPropertyName("icon")]
        public string Icon { get; set; } = "🛡️";

        [JsonPropertyName("defaultSpawnPoints")]
        public List<string> DefaultSpawnPoints { get; set; } = new(); // map‑specific names

        [JsonPropertyName("availableJobs")]
        public List<string> AvailableJobIds { get; set; } = new(); // references JobDefinition.Id

        [JsonIgnore]
        public Color Color => Color.Parse(ColorHex) ?? Color.White;

        // Helper methods for backward compatibility
        public string GetStringFactionId()
        {
            return !string.IsNullOrEmpty(StringFactionId) ? StringFactionId : FactionId.ToString();
        }

        public string GetStringId()
        {
            return !string.IsNullOrEmpty(StringId) ? StringId : Id.ToString();
        }
    }
}