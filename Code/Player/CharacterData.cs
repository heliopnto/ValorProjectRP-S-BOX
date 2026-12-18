#nullable enable
using System;
using System.Text.Json.Serialization;

namespace Valorprojectrp_ww2.Player
{
    public class CharacterData
    {
        // Unique ID for the character (could be GUID or string)
        [JsonPropertyName("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        // Owner's Steam ID
        [JsonPropertyName("steamId")]
        public string SteamId { get; set; } = "";

        // Identity
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; } = "";

        [JsonPropertyName("lastName")]
        public string LastName { get; set; } = "";

        [JsonPropertyName("ageRP")]
        public int AgeRP { get; set; } = 18;

        [JsonPropertyName("description")]
        public string Description { get; set; } = "";

        [JsonPropertyName("sex")]
        public string Sex { get; set; } = ""; // Could be "Male", "Female", "Other", etc.

        [JsonPropertyName("heightCm")]
        public int HeightCm { get; set; } = 170; // in centimeters

        // Appearance (placeholder for future extension)
        [JsonPropertyName("appearance")]
        public string Appearance { get; set; } = ""; // JSON string or structured data later

        // Faction (string ID for data-driven approach)
        [JsonPropertyName("factionStringId")]
        public string FactionStringId { get; set; } = "";

        // Division (string ID for data-driven approach)
        [JsonPropertyName("divisionStringId")]
        public string DivisionStringId { get; set; } = "";

        // Rank (string ID, e.g., "private", "pfc", etc.)
        [JsonPropertyName("rankStringId")]
        public string RankStringId { get; set; } = "private";

        // Job ID (derived from faction, division, rank; stored for convenience and performance)
        [JsonPropertyName("jobId")]
        public string JobId { get; set; } = "";

        // Update the JobId based on current faction, division, and rank.
        // This method should be called whenever FactionStringId, DivisionStringId, or RankStringId changes.
        public void UpdateJobId()
        {
            // Convention: jobId = factionStringId + "_" + divisionStringId + "_" + rankStringId
            // But we must ensure the job exists in JobManager. If not, we can try to fall back or log warning.
            if (!string.IsNullOrEmpty(FactionStringId) &&
                !string.IsNullOrEmpty(DivisionStringId) &&
                !string.IsNullOrEmpty(RankStringId))
            {
                JobId = $"{FactionStringId}_{DivisionStringId}_{RankStringId}";
            }
            else
            {
                JobId = "";
            }
        }

        // Helper method to get full name
        [JsonIgnore]
        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}