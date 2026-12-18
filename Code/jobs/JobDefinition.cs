// Code/Jobs/JobDefinition.cs
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sandbox;
using Valorprojectrp_ww2.Factions;
using Valorprojectrp_ww2.Player;
using Valorprojectrp_ww2.Jobs;

namespace Valorprojectrp_ww2.Jobs
{
    /// <summary>
    /// Représente un job/métier dans le serveur WW2RP
    /// </summary>
    public class JobDefinition
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = System.Guid.NewGuid().ToString();

    [JsonPropertyName("name")]
    public string Name { get; set; } = "Soldat";

    [JsonPropertyName("description")]
    public string Description { get; set; } = "";

    [JsonPropertyName("category")]
    public string Category { get; set; } = "Militaire";

    [JsonPropertyName("colorHex")]
    public string ColorHex { get; set; } = "#00FF00";

    [JsonPropertyName("model")]
    public string Model { get; set; } = "models/citizen/citizen.vmdl";

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = "⚔️";

    [JsonPropertyName("maxPlayers")]
    public int MaxPlayers { get; set; } = 10;

    [JsonPropertyName("vipOnly")]
    public bool VipOnly { get; set; } = false;

    [JsonPropertyName("adminOnly")]
    public bool AdminOnly { get; set; } = false;

    [JsonPropertyName("requiredLevel")]
    public int RequiredLevel { get; set; } = 0;

    [JsonPropertyName("health")]
    public float Health { get; set; } = 100f;

    [JsonPropertyName("armor")]
    public float Armor { get; set; } = 0f;

    [JsonPropertyName("weapons")]
    public List<string> Weapons { get; set; } = new();

    [JsonPropertyName("canArrest")]
    public bool CanArrest { get; set; } = false;

    [JsonPropertyName("canDemote")]
    public bool CanDemote { get; set; } = false;

    [JsonPropertyName("canBuildInPublic")]
    public bool CanBuildInPublic { get; set; } = false;

    [JsonPropertyName("createdBy")]
    public string CreatedBy { get; set; } = "System";

    [JsonPropertyName("createdAt")]
    public string CreatedAt { get; set; } = System.DateTime.Now.ToString("o");

    // Enum fields for backward compatibility
    [JsonPropertyName("factionId")]
    public FactionId FactionId { get; set; } = FactionId.None;

    [JsonPropertyName("divisionId")]
    public DivisionId DivisionId { get; set; } = DivisionId.None;

    // String-based fields for data-driven approach
    [JsonPropertyName("stringFactionId")]
    public string StringFactionId { get; set; } = "";

    [JsonPropertyName("stringDivisionId")]
    public string StringDivisionId { get; set; } = "";

    [JsonIgnore]
    public Color Color => Color.Parse(ColorHex) ?? Color.Green;

    public bool IsAvailable()
    {
        int current = JobManager.GetPlayerCount(this);
        return MaxPlayers == -1 || current < MaxPlayers;
    }

    public bool CanPlayerJoin(Connection connection)
    {
        if (!IsAvailable()) return false;
        if (AdminOnly && !connection.IsHostConnection()) return false;
        if (VipOnly && !connection.IsVipConnection()) return false;
        return true;
    }

    /// <summary>
    /// Checks if the job is compatible with the player's selected faction/division.
    /// Works with both enum and string IDs.
    /// Assumes AdminOnly/VipOnly already checked by caller.
    /// </summary>
    public bool IsAvailableForPlayer(PlayerState playerState)
    {
        // Check enum IDs first (backward compatibility)
        bool enumMatch = FactionId == playerState.SelectedFaction &&
                         DivisionId == playerState.SelectedDivision;

        // Check string IDs (new data-driven approach)
        bool stringMatch = (string.IsNullOrEmpty(StringFactionId) || playerState.IsFaction(StringFactionId)) &&
                           (string.IsNullOrEmpty(StringDivisionId) || playerState.IsDivision(StringDivisionId));

        return enumMatch || stringMatch;
    }

    // Helper methods to get string IDs
    public string GetStringFactionId()
    {
        return !string.IsNullOrEmpty(StringFactionId) ? StringFactionId : FactionId.ToString();
    }

    public string GetStringDivisionId()
    {
        return !string.IsNullOrEmpty(StringDivisionId) ? StringDivisionId : DivisionId.ToString();
    }
}

/// <summary>
/// Extensions pour Connection (système de permissions)
/// </summary>
public static class ConnectionExtensions
{
    // Check si c'est l'host (admin)
    public static bool IsHostConnection(this Connection connection)
    {
        return connection.IsHost;
    }

    // Check si c'est un VIP (utilise VipManager)
    public static bool IsVipConnection(this Connection connection)
    {
        if (connection == null) return false;
        return VipManager.IsVip(connection.SteamId.ToString());
    }

    /// <summary>
    /// Gets the VIP rank for this connection
    /// </summary>
    public static string GetVipRank(this Connection connection)
    {
        if (connection == null) return "None";
        return VipManager.GetVipRank(connection.SteamId.ToString());
    }

    /// <summary>
    /// Checks if this connection has a specific VIP rank or higher
    /// </summary>
    public static bool HasVipRank(this Connection connection, string requiredRank)
    {
        if (connection == null) return false;
        return VipManager.HasVipRank(connection.SteamId.ToString(), requiredRank);
    }

    // Récupère le GameObject du joueur via PlayerState
    public static GameObject GetPlayerGameObject(this Connection connection)
    {
        // Search via PlayerState components (standard s&box approach)
        var playerStates = Game.ActiveScene.GetAllComponents<PlayerState>();
        var state = playerStates.FirstOrDefault(ps => ps.Network.Owner == connection);
        return state?.GameObject;
    }
}
}