#nullable enable
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Sandbox;

namespace Valorprojectrp_ww2.Factions
{
    public static class FactionManager
    {
        private static Dictionary<FactionId, FactionDefinition> _factionsByEnum = new();
        private static Dictionary<string, FactionDefinition> _factionsByStringId = new();
        private static bool _initialized = false;
        private static readonly object _lock = new();

        public static IReadOnlyDictionary<FactionId, FactionDefinition> AllFactionsByEnum
        {
            get
            {
                // Lazy initialization with double-check locking for thread safety
                if (!_initialized)
                {
                    lock (_lock)
                    {
                        if (!_initialized)
                        {
                            Initialize();
                        }
                    }
                }

                return _factionsByEnum;
            }
        }

        public static IReadOnlyDictionary<string, FactionDefinition> AllFactionsByStringId
        {
            get
            {
                // Lazy initialization with double-check locking for thread safety
                if (!_initialized)
                {
                    lock (_lock)
                    {
                        if (!_initialized)
                        {
                            Initialize();
                        }
                    }
                }

                return _factionsByStringId;
            }
        }

        // Track if static constructor was called
        public static bool WasStaticConstructorCalled { get; private set; } = false;

        static FactionManager()
        {
            WasStaticConstructorCalled = true;
            Log.Info("[FactionManager] Static constructor called");
            // Initialization will be handled lazily via AllFactions property
        }

        public static void Initialize()
        {
            Log.Info("[FactionManager] Initialize called");

            // Try to load factions from JSON configuration files
            bool loadedFromJson = false;
            try
            {
                var factionsFolder = "Configs/Factions";
                if (FileSystem.Data.DirectoryExists(factionsFolder))
                {
                    foreach (var file in FileSystem.Data.FindFile(factionsFolder, "*.json", true))
                    {
                        try
                        {
                            var json = FileSystem.Data.ReadAllText(file);
                            var faction = JsonSerializer.Deserialize<FactionDefinition>(json);
                            if (faction != null)
                            {
                                RegisterFaction(faction);
                                loadedFromJson = true;
                                Log.Info($"[FactionManager] Loaded faction from {file}: {faction.Name}");
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error($"[FactionManager] Failed to load faction from {file}: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"[FactionManager] Error accessing faction configuration folder: {ex.Message}");
            }

            // If no factions were loaded from JSON, fall back to hardcoded defaults
            if (!loadedFromJson || _factionsByEnum.Count == 0)
            {
                Log.Info("[FactionManager] Loading hardcoded default factions");
                // Register factions (safe to call multiple times - won't create duplicates)
                Log.Info("[FactionManager] Registering US Army faction");
                var usArmyFaction = new FactionDefinition
                {
                    Id = FactionId.UsArmy,
                    Name = "US Army",
                    Description = "United States Armed Forces",
                    ColorHex = "#004080",
                    Icon = "🇺🇸",
                    AvailableDivisions = new List<DivisionId> { DivisionId.Standard },
                    StringId = "us_army",
                    StringDivisions = new List<string> { "standard" }
                };
                RegisterFaction(usArmyFaction);

                // Germany Faction
                Log.Info("[FactionManager] Registering Germany faction");
                var germanyFaction = new FactionDefinition
                {
                    Id = FactionId.Germany,
                    Name = "Germany",
                    Description = "German Wehrmacht",
                    ColorHex = "#8B0000",
                    Icon = "🇩🇪",
                    AvailableDivisions = new List<DivisionId> { DivisionId.Standard },
                    StringId = "germany",
                    StringDivisions = new List<string> { "standard" }
                };
                RegisterFaction(germanyFaction);
            }

            Log.Info($"[FactionManager] {_factionsByEnum.Count} factions loaded");
            // Set initialized flag to true
            _initialized = true;

            // Verification
            Log.Info($"[FactionManager] Verification: AllFactions.Any() = {_factionsByEnum.Any()}, Count = {_factionsByEnum.Count}");
            foreach (var kvp in _factionsByEnum)
            {
                Log.Info($"[FactionManager] Verification: Faction {kvp.Key} = {kvp.Value.Name}");
            }
        }

        public static void RegisterFaction(FactionDefinition faction)
        {
            // Register by enum ID (backward compatibility)
            if (_factionsByEnum.ContainsKey(faction.Id))
            {
                Log.Warning($"[FactionManager] Faction {faction.Name} already exists");
                return;
            }

            _factionsByEnum[faction.Id] = faction;

            // Register by string ID (new data-driven approach)
            string stringId = faction.GetStringId();
            if (!string.IsNullOrEmpty(stringId) && !_factionsByStringId.ContainsKey(stringId))
            {
                _factionsByStringId[stringId] = faction;
            }

            Log.Info($"[FactionManager] Faction {faction.Name} registered");
        }

        public static FactionDefinition? GetFaction(FactionId id)
            => _factionsByEnum.GetValueOrDefault(id);

        // New method for string ID-based lookup
        public static FactionDefinition? GetFaction(string stringId)
        {
            if (string.IsNullOrEmpty(stringId))
                return null;

            return _factionsByStringId.GetValueOrDefault(stringId);
        }

        // Helper method to get faction ID from string
        public static bool TryGetFactionId(string stringId, out FactionId factionId)
        {
            factionId = FactionId.None;
            if (string.IsNullOrEmpty(stringId))
                return false;

            var faction = GetFaction(stringId);
            if (faction != null)
            {
                factionId = faction.Id;
                return true;
            }

            return false;
        }
    }
}