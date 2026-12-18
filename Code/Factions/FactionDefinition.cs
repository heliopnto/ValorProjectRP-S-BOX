namespace Valorprojectrp_ww2.Factions
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;
    using Sandbox;

    public enum FactionId
    {
        None,
        UsArmy,
        Germany
    }

    public class FactionDefinition
    {
        [JsonPropertyName("id")]
        public FactionId Id { get; set; } = FactionId.None;

        // String-based ID for data-driven approach (backward compatibility during transition)
        [JsonPropertyName("stringId")]
        public string StringId { get; set; } = "";

        [JsonPropertyName("name")]
        public string Name { get; set; } = "Unknown Faction";

        [JsonPropertyName("description")]
        public string Description { get; set; } = "";

        [JsonPropertyName("colorHex")]
        public string ColorHex { get; set; } = "#808080";

        [JsonPropertyName("icon")]
        public string Icon { get; set; } = "🏛️";

        [JsonPropertyName("divisions")]
        public List<DivisionId> AvailableDivisions { get; set; } = new();

        // String-based division IDs for data-driven approach
        [JsonPropertyName("stringDivisions")]
        public List<string> StringDivisions { get; set; } = new();

        [JsonIgnore]
        public Color Color => Color.Parse(ColorHex) ?? Color.White;

        // Helper methods for backward compatibility
        public string GetStringId()
        {
            return !string.IsNullOrEmpty(StringId) ? StringId : Id.ToString();
        }

        public List<string> GetStringDivisions()
        {
            if (StringDivisions != null && StringDivisions.Count > 0)
                return StringDivisions;

            return AvailableDivisions.Select(d => d.ToString()).ToList();
        }
    }
}