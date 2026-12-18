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

        // Job ID (actual job ID from JobManager - e.g., "us_rifleman", "us_medic", etc.)
        // This is now set directly when creating/editing a character, not auto-generated
        [JsonPropertyName("jobId")]
        public string JobId { get; set; } = "";

        // Helper method to get full name
        [JsonIgnore]
        public string FullName => $"{FirstName} {LastName}".Trim();

        /// <summary>
        /// Updates the JobId to a default job for the current faction/division if not set.
        /// This is a fallback for backwards compatibility.
        /// </summary>
        public void EnsureJobId()
        {
            if (string.IsNullOrEmpty(JobId) && !string.IsNullOrEmpty(FactionStringId) && !string.IsNullOrEmpty(DivisionStringId))
            {
                // Try to find a default job for this faction/division
                // The actual job selection should be done in the UI
                JobId = $"{FactionStringId}_{DivisionStringId}_rifleman";
            }
        }
    }
}