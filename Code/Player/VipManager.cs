using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sandbox;

namespace Valorprojectrp_ww2.Player
{
    /// <summary>
    /// Manages VIP players - handles VIP status, ranks, and perks
    /// </summary>
    public static class VipManager
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        // Cache: SteamId -> VipData
        private static readonly Dictionary<string, VipData> _vipCache = new();
        private static readonly object _lock = new();
        private static bool _initialized = false;

        /// <summary>
        /// Initializes the VIP system by loading from config file
        /// </summary>
        public static void Initialize()
        {
            if (_initialized) return;

            lock (_lock)
            {
                if (_initialized) return;

                LoadVipData();
                _initialized = true;
                Log.Info("[VipManager] Initialized successfully");
            }
        }

        /// <summary>
        /// Checks if a Steam ID has VIP status
        /// </summary>
        public static bool IsVip(string steamId)
        {
            if (string.IsNullOrEmpty(steamId)) return false;

            lock (_lock)
            {
                if (!_vipCache.TryGetValue(steamId, out var vipData))
                    return false;

                // Check if VIP has expired
                if (vipData.ExpiresAt.HasValue && vipData.ExpiresAt.Value < DateTime.UtcNow)
                {
                    // VIP expired - remove from cache
                    _vipCache.Remove(steamId);
                    return false;
                }

                return vipData.IsActive;
            }
        }

        /// <summary>
        /// Gets the VIP data for a Steam ID
        /// </summary>
        public static VipData GetVipData(string steamId)
        {
            if (string.IsNullOrEmpty(steamId)) return null;

            lock (_lock)
            {
                _vipCache.TryGetValue(steamId, out var vipData);
                return vipData;
            }
        }

        /// <summary>
        /// Gets the VIP rank for a Steam ID (e.g., "VIP", "VIP+", "PREMIUM")
        /// </summary>
        public static string GetVipRank(string steamId)
        {
            var vipData = GetVipData(steamId);
            return vipData?.Rank ?? "None";
        }

        /// <summary>
        /// Checks if a Steam ID has a specific VIP rank or higher
        /// </summary>
        public static bool HasVipRank(string steamId, string requiredRank)
        {
            var vipRank = GetVipRank(steamId);
            if (string.IsNullOrEmpty(vipRank) || vipRank == "None") return false;

            // Simple rank hierarchy: None < VIP < VIP+ < PREMIUM < ADMIN
            var ranks = new List<string> { "None", "VIP", "VIP+", "PREMIUM", "ADMIN" };
            var currentIndex = ranks.IndexOf(vipRank);
            var requiredIndex = ranks.IndexOf(requiredRank);

            return currentIndex >= requiredIndex && currentIndex >= 0;
        }

        /// <summary>
        /// Sets VIP status for a Steam ID (admin only)
        /// </summary>
        public static void SetVip(string steamId, bool isVip, string rank = "VIP", DateTime? expiresAt = null, string grantedBy = "System")
        {
            if (string.IsNullOrEmpty(steamId)) return;

            lock (_lock)
            {
                var vipData = new VipData
                {
                    SteamId = steamId,
                    IsActive = isVip,
                    Rank = isVip ? rank : "None",
                    ExpiresAt = expiresAt,
                    GrantedAt = DateTime.UtcNow,
                    GrantedBy = grantedBy
                };

                if (isVip)
                    _vipCache[steamId] = vipData;
                else
                    _vipCache.Remove(steamId);

                SaveVipData();
                Log.Info($"[VipManager] VIP status updated for {steamId}: {(isVip ? "Enabled" : "Disabled")} (Rank: {vipData.Rank})");
            }
        }

        /// <summary>
        /// Removes VIP status for a Steam ID
        /// </summary>
        public static void RemoveVip(string steamId)
        {
            SetVip(steamId, false);
        }

        /// <summary>
        /// Gets all VIP players
        /// </summary>
        public static List<VipData> GetAllVips()
        {
            lock (_lock)
            {
                return _vipCache.Values.Where(v => v.IsActive && (!v.ExpiresAt.HasValue || v.ExpiresAt.Value > DateTime.UtcNow)).ToList();
            }
        }

        /// <summary>
        /// Loads VIP data from JSON file
        /// </summary>
        private static void LoadVipData()
        {
            try
            {
                const string fileName = "vip_data.json";

                if (!FileSystem.Data.FileExists(fileName))
                {
                    // Create default VIP config with example entries
                    CreateDefaultVipConfig();
                    return;
                }

                var json = FileSystem.Data.ReadAllText(fileName);
                var vipList = JsonSerializer.Deserialize<List<VipData>>(json, _jsonOptions) ?? new List<VipData>();

                _vipCache.Clear();
                foreach (var vip in vipList)
                {
                    // Skip expired VIPs on load
                    if (vip.IsActive && (!vip.ExpiresAt.HasValue || vip.ExpiresAt.Value > DateTime.UtcNow))
                    {
                        _vipCache[vip.SteamId] = vip;
                    }
                }

                Log.Info($"[VipManager] Loaded {_vipCache.Count} VIP entries from {fileName}");
            }
            catch (Exception ex)
            {
                Log.Error($"[VipManager] Failed to load VIP data: {ex.Message}");
                CreateDefaultVipConfig();
            }
        }

        /// <summary>
        /// Saves VIP data to JSON file
        /// </summary>
        private static void SaveVipData()
        {
            try
            {
                const string fileName = "vip_data.json";

                var vipList = _vipCache.Values.ToList();
                var json = JsonSerializer.Serialize(vipList, _jsonOptions);
                FileSystem.Data.WriteAllText(fileName, json);
            }
            catch (Exception ex)
            {
                Log.Error($"[VipManager] Failed to save VIP data: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates default VIP config file with example entries
        /// </summary>
        private static void CreateDefaultVipConfig()
        {
            try
            {
                const string fileName = "vip_data.json";

                var defaultVips = new List<VipData>
                {
                    new VipData
                    {
                        SteamId = "76561198000000000", // Example SteamID64
                        IsActive = true,
                        Rank = "PREMIUM",
                        ExpiresAt = null, // Permanent
                        GrantedAt = DateTime.UtcNow,
                        GrantedBy = "System"
                    }
                };

                var json = JsonSerializer.Serialize(defaultVips, _jsonOptions);
                FileSystem.Data.WriteAllText(fileName, json);

                Log.Info($"[VipManager] Created default VIP config at {fileName}");
            }
            catch (Exception ex)
            {
                Log.Error($"[VipManager] Failed to create default VIP config: {ex.Message}");
            }
        }

        /// <summary>
        /// Console command to add VIP status (admin only)
        /// </summary>
        [ConCmd("vip_add")]
        public static void CmdAddVip(string steamId, string rank = "VIP", int days = 0)
        {
            var caller = Rpc.Caller;
            if (caller != null && !caller.IsHost)
            {
                Log.Warning($"[VipManager] {caller.DisplayName} attempted to use vip_add without permission");
                return;
            }

            if (string.IsNullOrEmpty(steamId))
            {
                Log.Info("Usage: vip_add <steamid> [rank] [days]");
                Log.Info("Ranks: VIP, VIP+, PREMIUM, ADMIN");
                return;
            }

            DateTime? expiresAt = days > 0 ? DateTime.UtcNow.AddDays(days) : null;
            SetVip(steamId, true, rank, expiresAt, caller?.DisplayName ?? "Console");
        }

        /// <summary>
        /// Console command to remove VIP status (admin only)
        /// </summary>
        [ConCmd("vip_remove")]
        public static void CmdRemoveVip(string steamId)
        {
            var caller = Rpc.Caller;
            if (caller != null && !caller.IsHost)
            {
                Log.Warning($"[VipManager] {caller.DisplayName} attempted to use vip_remove without permission");
                return;
            }

            if (string.IsNullOrEmpty(steamId))
            {
                Log.Info("Usage: vip_remove <steamid>");
                return;
            }

            RemoveVip(steamId);
        }

        /// <summary>
        /// Console command to list all VIPs (admin only)
        /// </summary>
        [ConCmd("vip_list")]
        public static void CmdListVips()
        {
            var caller = Rpc.Caller;
            if (caller != null && !caller.IsHost)
            {
                Log.Warning($"[VipManager] {caller.DisplayName} attempted to use vip_list without permission");
                return;
            }

            var vips = GetAllVips();
            if (vips.Count == 0)
            {
                Log.Info("[VipManager] No active VIPs");
                return;
            }

            Log.Info("[VipManager] Active VIPs:");
            foreach (var vip in vips)
            {
                var expires = vip.ExpiresAt.HasValue ? vip.ExpiresAt.Value.ToString("yyyy-MM-dd") : "Permanent";
                Log.Info($"  {vip.SteamId} - Rank: {vip.Rank} - Expires: {expires} - Granted by: {vip.GrantedBy}");
            }
        }

        /// <summary>
        /// Console command to check VIP status (admin or self)
        /// </summary>
        [ConCmd("vip_check")]
        public static void CmdCheckVip(string steamId = "")
        {
            var caller = Rpc.Caller;
            if (caller != null && !caller.IsHost && string.IsNullOrEmpty(steamId))
            {
                // Allow checking own status if no steamid provided
                steamId = caller.SteamId.ToString();
            }
            else if (caller != null && !caller.IsHost && !string.IsNullOrEmpty(steamId))
            {
                Log.Warning($"[VipManager] {caller.DisplayName} attempted to check another player's VIP status without permission");
                return;
            }

            if (string.IsNullOrEmpty(steamId))
            {
                Log.Info("Usage: vip_check [steamid]");
                return;
            }

            var isVip = IsVip(steamId);
            var rank = GetVipRank(steamId);
            var vipData = GetVipData(steamId);

            if (!isVip)
            {
                Log.Info($"[VipManager] {steamId} is not a VIP (Rank: {rank})");
                return;
            }

            var expires = vipData?.ExpiresAt.HasValue == true ? vipData.ExpiresAt.Value.ToString("yyyy-MM-dd") : "Permanent";
            Log.Info($"[VipManager] {steamId} is VIP - Rank: {rank} - Expires: {expires}");
        }
    }

    /// <summary>
    /// Represents a VIP player's data
    /// </summary>
    public class VipData
    {
        [JsonPropertyName("steamId")]
        public string SteamId { get; set; } = "";

        [JsonPropertyName("isActive")]
        public bool IsActive { get; set; } = false;

        [JsonPropertyName("rank")]
        public string Rank { get; set; } = "VIP"; // VIP, VIP+, PREMIUM, ADMIN

        [JsonPropertyName("expiresAt")]
        public DateTime? ExpiresAt { get; set; } = null; // null = permanent

        [JsonPropertyName("grantedAt")]
        public DateTime GrantedAt { get; set; } = DateTime.UtcNow;

        [JsonPropertyName("grantedBy")]
        public string GrantedBy { get; set; } = "System";

        // Perks - can be extended
        [JsonPropertyName("perks")]
        public List<string> Perks { get; set; } = new();
    }
}