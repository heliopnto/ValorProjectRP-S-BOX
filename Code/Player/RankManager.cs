using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sandbox;

namespace Valorprojectrp_ww2.Player
{
    /// <summary>
    /// Manages military ranks for players
    /// </summary>
    public static class RankManager
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        // Rank definitions with hierarchy
        public static readonly List<RankDefinition> Ranks = new()
        {
            // Enlisted ranks (US Army)
            new RankDefinition { Id = "recruit", Name = "Recrue", ShortName = "RCT", FactionId = "us_army", Category = "Enlisted", Level = 0, ColorHex = "#808080", Icon = "🎖️" },
            new RankDefinition { Id = "private", Name = "Soldat", ShortName = "PVT", FactionId = "us_army", Category = "Enlisted", Level = 1, ColorHex = "#6B8E5E", Icon = "🎖️" },
            new RankDefinition { Id = "pvt2", Name = "Soldat 2e Classe", ShortName = "PV2", FactionId = "us_army", Category = "Enlisted", Level = 2, ColorHex = "#6B8E5E", Icon = "🎖️" },
            new RankDefinition { Id = "pfc", Name = "Soldat 1re Classe", ShortName = "PFC", FactionId = "us_army", Category = "Enlisted", Level = 3, ColorHex = "#6B8E5E", Icon = "🎖️" },
            new RankDefinition { Id = "specialist", Name = "Spécialiste", ShortName = "SPC", FactionId = "us_army", Category = "Enlisted", Level = 4, ColorHex = "#5A7A4E", Icon = "🎖️" },
            new RankDefinition { Id = "corporal", Name = "Caporal", ShortName = "CPL", FactionId = "us_army", Category = "NCO", Level = 5, ColorHex = "#4A6A3E", Icon = "🎖️" },
            new RankDefinition { Id = "sergeant", Name = "Sergent", ShortName = "SGT", FactionId = "us_army", Category = "NCO", Level = 6, ColorHex = "#4A6A3E", Icon = "🎖️" },
            new RankDefinition { Id = "staff_sergeant", Name = "Sergent-Chef", ShortName = "SSG", FactionId = "us_army", Category = "NCO", Level = 7, ColorHex = "#3A5A2E", Icon = "🎖️" },
            new RankDefinition { Id = "sergeant_first_class", Name = "Sergent de 1re Classe", ShortName = "SFC", FactionId = "us_army", Category = "NCO", Level = 8, ColorHex = "#3A5A2E", Icon = "🎖️" },
            new RankDefinition { Id = "master_sergeant", Name = "Sergent-Major", ShortName = "MSG", FactionId = "us_army", Category = "NCO", Level = 9, ColorHex = "#2A4A1E", Icon = "🎖️" },
            new RankDefinition { Id = "first_sergeant", Name = "Premier Sergent", ShortName = "1SG", FactionId = "us_army", Category = "NCO", Level = 10, ColorHex = "#2A4A1E", Icon = "🎖️" },
            new RankDefinition { Id = "sergeant_major", Name = "Sergent-Major de Bataillon", ShortName = "SGM", FactionId = "us_army", Category = "NCO", Level = 11, ColorHex = "#1A3A0E", Icon = "🎖️" },
            new RankDefinition { Id = "command_sergeant_major", Name = "Sergent-Major de Commandement", ShortName = "CSM", FactionId = "us_army", Category = "NCO", Level = 12, ColorHex = "#1A3A0E", Icon = "🎖️" },

            // Warrant Officers
            new RankDefinition { Id = "wo1", Name = "Adjudant 1", ShortName = "WO1", FactionId = "us_army", Category = "Warrant", Level = 13, ColorHex = "#8B4513", Icon = "🎖️" },
            new RankDefinition { Id = "cwo2", Name = "Adjudant-Chef 2", ShortName = "CW2", FactionId = "us_army", Category = "Warrant", Level = 14, ColorHex = "#8B4513", Icon = "🎖️" },
            new RankDefinition { Id = "cwo3", Name = "Adjudant-Chef 3", ShortName = "CW3", FactionId = "us_army", Category = "Warrant", Level = 15, ColorHex = "#8B4513", Icon = "🎖️" },
            new RankDefinition { Id = "cwo4", Name = "Adjudant-Chef 4", ShortName = "CW4", FactionId = "us_army", Category = "Warrant", Level = 16, ColorHex = "#8B4513", Icon = "🎖️" },
            new RankDefinition { Id = "cwo5", Name = "Adjudant-Chef 5", ShortName = "CW5", FactionId = "us_army", Category = "Warrant", Level = 17, ColorHex = "#8B4513", Icon = "🎖️" },

            // Officers
            new RankDefinition { Id = "second_lieutenant", Name = "Sous-Lieutenant", ShortName = "2LT", FactionId = "us_army", Category = "Officer", Level = 18, ColorHex = "#1A3C5E", Icon = "🎖️" },
            new RankDefinition { Id = "first_lieutenant", Name = "Lieutenant", ShortName = "1LT", FactionId = "us_army", Category = "Officer", Level = 19, ColorHex = "#1A3C5E", Icon = "🎖️" },
            new RankDefinition { Id = "captain", Name = "Capitaine", ShortName = "CPT", FactionId = "us_army", Category = "Officer", Level = 20, ColorHex = "#1A3C5E", Icon = "🎖️" },
            new RankDefinition { Id = "major", Name = "Commandant", ShortName = "MAJ", FactionId = "us_army", Category = "Officer", Level = 21, ColorHex = "#2A4C6E", Icon = "🎖️" },
            new RankDefinition { Id = "lieutenant_colonel", Name = "Lieutenant-Colonel", ShortName = "LTC", FactionId = "us_army", Category = "Officer", Level = 22, ColorHex = "#2A4C6E", Icon = "🎖️" },
            new RankDefinition { Id = "colonel", Name = "Colonel", ShortName = "COL", FactionId = "us_army", Category = "Officer", Level = 23, ColorHex = "#3A5C7E", Icon = "🎖️" },
            new RankDefinition { Id = "brigadier_general", Name = "Général de Brigade", ShortName = "BG", FactionId = "us_army", Category = "General", Level = 24, ColorHex = "#4A6C8E", Icon = "🎖️" },
            new RankDefinition { Id = "major_general", Name = "Général de Division", ShortName = "MG", FactionId = "us_army", Category = "General", Level = 25, ColorHex = "#4A6C8E", Icon = "🎖️" },
            new RankDefinition { Id = "lieutenant_general", Name = "Général de Corps d'Armée", ShortName = "LTG", FactionId = "us_army", Category = "General", Level = 26, ColorHex = "#5A7C9E", Icon = "🎖️" },
            new RankDefinition { Id = "general", Name = "Général d'Armée", ShortName = "GEN", FactionId = "us_army", Category = "General", Level = 27, ColorHex = "#5A7C9E", Icon = "🎖️" },
            new RankDefinition { Id = "general_of_army", Name = "Général des Armées", ShortName = "GA", FactionId = "us_army", Category = "General", Level = 28, ColorHex = "#6A8CAE", Icon = "🎖️" },

            // German Ranks (Wehrmacht)
            new RankDefinition { Id = "schutze", Name = "Schütze", ShortName = "Schtz", FactionId = "germany", Category = "Enlisted", Level = 1, ColorHex = "#8B0000", Icon = "🎖️" },
            new RankDefinition { Id = "oberstschutze", Name = "Oberschütze", ShortName = "OSchtz", FactionId = "germany", Category = "Enlisted", Level = 2, ColorHex = "#8B0000", Icon = "🎖️" },
            new RankDefinition { Id = "gefreiter", Name = "Gefreiter", ShortName = "Gefr", FactionId = "germany", Category = "Enlisted", Level = 3, ColorHex = "#8B0000", Icon = "🎖️" },
            new RankDefinition { Id = "obergefreiter", Name = "Obergefreiter", ShortName = "OGefr", FactionId = "germany", Category = "Enlisted", Level = 4, ColorHex = "#8B0000", Icon = "🎖️" },
            new RankDefinition { Id = "stabsgefreiter", Name = "Stabsgefreiter", ShortName = "StGefr", FactionId = "germany", Category = "Enlisted", Level = 5, ColorHex = "#8B0000", Icon = "🎖️" },
            new RankDefinition { Id = "unteroffizier", Name = "Unteroffizier", ShortName = "Uffz", FactionId = "germany", Category = "NCO", Level = 6, ColorHex = "#6B0000", Icon = "🎖️" },
            new RankDefinition { Id = "unteroffizier_v", Name = "Unteroffizier (v)", ShortName = "Uffz(v)", FactionId = "germany", Category = "NCO", Level = 7, ColorHex = "#6B0000", Icon = "🎖️" },
            new RankDefinition { Id = "feldwebel", Name = "Feldwebel", ShortName = "Fw", FactionId = "germany", Category = "NCO", Level = 8, ColorHex = "#6B0000", Icon = "🎖️" },
            new RankDefinition { Id = "oberfeldwebel", Name = "Oberfeldwebel", ShortName = "OFw", FactionId = "germany", Category = "NCO", Level = 9, ColorHex = "#5B0000", Icon = "🎖️" },
            new RankDefinition { Id = "stabsfeldwebel", Name = "Stabsfeldwebel", ShortName = "StFw", FactionId = "germany", Category = "NCO", Level = 10, ColorHex = "#5B0000", Icon = "🎖️" },
            new RankDefinition { Id = "oberstabsfeldwebel", Name = "Oberstabsfeldwebel", ShortName = "OStFw", FactionId = "germany", Category = "NCO", Level = 11, ColorHex = "#4B0000", Icon = "🎖️" },

            // German Officers
            new RankDefinition { Id = "leutnant", Name = "Leutnant", ShortName = "Lt", FactionId = "germany", Category = "Officer", Level = 18, ColorHex = "#3B0000", Icon = "🎖️" },
            new RankDefinition { Id = "oberleutnant", Name = "Oberleutnant", ShortName = "OLt", FactionId = "germany", Category = "Officer", Level = 19, ColorHex = "#3B0000", Icon = "🎖️" },
            new RankDefinition { Id = "hauptmann", Name = "Hauptmann", ShortName = "Hptm", FactionId = "germany", Category = "Officer", Level = 20, ColorHex = "#3B0000", Icon = "🎖️" },
            new RankDefinition { Id = "major_de", Name = "Major", ShortName = "Maj", FactionId = "germany", Category = "Officer", Level = 21, ColorHex = "#2B0000", Icon = "🎖️" },
            new RankDefinition { Id = "oberstleutnant", Name = "Oberstleutnant", ShortName = "OLtL", FactionId = "germany", Category = "Officer", Level = 22, ColorHex = "#2B0000", Icon = "🎖️" },
            new RankDefinition { Id = "oberst", Name = "Oberst", ShortName = "Obst", FactionId = "germany", Category = "Officer", Level = 23, ColorHex = "#1B0000", Icon = "🎖️" },
            new RankDefinition { Id = "generalmajor", Name = "Generalmajor", ShortName = "GenMaj", FactionId = "germany", Category = "General", Level = 24, ColorHex = "#1B0000", Icon = "🎖️" },
            new RankDefinition { Id = "generalleutnant", Name = "Generalleutnant", ShortName = "GenLt", FactionId = "germany", Category = "General", Level = 25, ColorHex = "#1B0000", Icon = "🎖️" },
            new RankDefinition { Id = "general_de", Name = "General", ShortName = "Gen", FactionId = "germany", Category = "General", Level = 26, ColorHex = "#1B0000", Icon = "🎖️" },
            new RankDefinition { Id = "generaloberst", Name = "Generaloberst", ShortName = "GenObst", FactionId = "germany", Category = "General", Level = 27, ColorHex = "#1B0000", Icon = "🎖️" },
            new RankDefinition { Id = "generalfeldmarschall", Name = "Generalfeldmarschall", ShortName = "GFM", FactionId = "germany", Category = "General", Level = 28, ColorHex = "#0B0000", Icon = "🎖️" },
        };

        /// <summary>
        /// Gets a rank by its ID
        /// </summary>
        public static RankDefinition GetRank(string rankId)
        {
            return Ranks.FirstOrDefault(r => r.Id.Equals(rankId, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Gets all ranks for a specific faction
        /// </summary>
        public static List<RankDefinition> GetRanksForFaction(string factionId)
        {
            return Ranks.Where(r => r.FactionId.Equals(factionId, StringComparison.OrdinalIgnoreCase)).OrderBy(r => r.Level).ToList();
        }

        /// <summary>
        /// Gets the rank display name
        /// </summary>
        public static string GetRankName(string rankId)
        {
            var rank = GetRank(rankId);
            return rank?.Name ?? rankId;
        }

        /// <summary>
        /// Gets the rank short name (abbreviation)
        /// </summary>
        public static string GetRankShortName(string rankId)
        {
            var rank = GetRank(rankId);
            return rank?.ShortName ?? rankId.ToUpper();
        }

        /// <summary>
        /// Gets the rank color
        /// </summary>
        public static string GetRankColor(string rankId)
        {
            var rank = GetRank(rankId);
            return rank?.ColorHex ?? "#808080";
        }

        /// <summary>
        /// Gets the rank icon
        /// </summary>
        public static string GetRankIcon(string rankId)
        {
            var rank = GetRank(rankId);
            return rank?.Icon ?? "🎖️";
        }

        /// <summary>
        /// Gets the rank level (for hierarchy comparison)
        /// </summary>
        public static int GetRankLevel(string rankId)
        {
            var rank = GetRank(rankId);
            return rank?.Level ?? 0;
        }

        /// <summary>
        /// Checks if rank A is higher or equal to rank B
        /// </summary>
        public static bool IsRankHigherOrEqual(string rankIdA, string rankIdB)
        {
            return GetRankLevel(rankIdA) >= GetRankLevel(rankIdB);
        }

        /// <summary>
        /// Gets the next rank for a faction
        /// </summary>
        public static RankDefinition GetNextRank(string currentRankId, string factionId)
        {
            var currentRank = GetRank(currentRankId);
            if (currentRank == null) return null;

            var factionRanks = GetRanksForFaction(factionId);
            var currentIndex = factionRanks.FindIndex(r => r.Id == currentRankId);

            if (currentIndex >= 0 && currentIndex < factionRanks.Count - 1)
                return factionRanks[currentIndex + 1];

            return null;
        }

        /// <summary>
        /// Gets the previous rank for a faction
        /// </summary>
        public static RankDefinition GetPreviousRank(string currentRankId, string factionId)
        {
            var currentRank = GetRank(currentRankId);
            if (currentRank == null) return null;

            var factionRanks = GetRanksForFaction(factionId);
            var currentIndex = factionRanks.FindIndex(r => r.Id == currentRankId);

            if (currentIndex > 0)
                return factionRanks[currentIndex - 1];

            return null;
        }

        /// <summary>
        /// Gets default rank for a faction (lowest enlisted)
        /// </summary>
        public static string GetDefaultRank(string factionId)
        {
            var factionRanks = GetRanksForFaction(factionId);
            return factionRanks.FirstOrDefault()?.Id ?? "private";
        }

        /// <summary>
        /// Gets ranks by category for a faction
        /// </summary>
        public static List<RankDefinition> GetRanksByCategory(string factionId, string category)
        {
            return Ranks.Where(r => r.FactionId.Equals(factionId, StringComparison.OrdinalIgnoreCase) &&
                                    r.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                       .OrderBy(r => r.Level).ToList();
        }

        /// <summary>
        /// Console command to promote a player
        /// </summary>
        [ConCmd("rank_promote")]
        public static void CmdPromote(string steamId, string factionId = "us_army")
        {
            var caller = Rpc.Caller;
            if (caller != null && !caller.IsHost)
            {
                Log.Warning($"[RankManager] {caller.DisplayName} attempted to promote without permission");
                return;
            }

            if (string.IsNullOrEmpty(steamId))
            {
                Log.Info("Usage: rank_promote <steamid> [faction]");
                return;
            }

            // This would integrate with CharacterManager to update the character's rank
            Log.Info($"[RankManager] Promote command for {steamId} in faction {factionId}");
        }

        /// <summary>
        /// Console command to demote a player
        /// </summary>
        [ConCmd("rank_demote")]
        public static void CmdDemote(string steamId, string factionId = "us_army")
        {
            var caller = Rpc.Caller;
            if (caller != null && !caller.IsHost)
            {
                Log.Warning($"[RankManager] {caller.DisplayName} attempted to demote without permission");
                return;
            }

            if (string.IsNullOrEmpty(steamId))
            {
                Log.Info("Usage: rank_demote <steamid> [faction]");
                return;
            }

            Log.Info($"[RankManager] Demote command for {steamId} in faction {factionId}");
        }

        /// <summary>
        /// Console command to set a specific rank
        /// </summary>
        [ConCmd("rank_set")]
        public static void CmdSetRank(string steamId, string rankId, string factionId = "us_army")
        {
            var caller = Rpc.Caller;
            if (caller != null && !caller.IsHost)
            {
                Log.Warning($"[RankManager] {caller.DisplayName} attempted to set rank without permission");
                return;
            }

            if (string.IsNullOrEmpty(steamId) || string.IsNullOrEmpty(rankId))
            {
                Log.Info("Usage: rank_set <steamid> <rankId> [faction]");
                return;
            }

            var rank = GetRank(rankId);
            if (rank == null)
            {
                Log.Warning($"[RankManager] Rank {rankId} not found");
                return;
            }

            Log.Info($"[RankManager] Set rank command for {steamId}: {rank.Name} ({rankId}) in faction {factionId}");
        }
    }

    /// <summary>
    /// Represents a military rank definition
    /// </summary>
    public class RankDefinition
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("shortName")]
        public string ShortName { get; set; } = "";

        [JsonPropertyName("factionId")]
        public string FactionId { get; set; } = "";

        [JsonPropertyName("category")]
        public string Category { get; set; } = ""; // Enlisted, NCO, Warrant, Officer, General

        [JsonPropertyName("level")]
        public int Level { get; set; } = 0; // Hierarchy level for comparison

        [JsonPropertyName("colorHex")]
        public string ColorHex { get; set; } = "#808080";

        [JsonPropertyName("icon")]
        public string Icon { get; set; } = "🎖️";

        [JsonIgnore]
        public Color Color => Color.Parse(ColorHex) ?? Color.Gray;
    }
}