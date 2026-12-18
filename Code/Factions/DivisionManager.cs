#nullable enable
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Sandbox;

namespace Valorprojectrp_ww2.Factions
{
    public static class DivisionManager
    {
        private static Dictionary<DivisionId, DivisionDefinition> _divisionsByEnum = new();
        private static Dictionary<string, DivisionDefinition> _divisionsByStringId = new();
        private static bool _initialized = false;
        private static readonly object _lock = new();

        public static IReadOnlyDictionary<DivisionId, DivisionDefinition> AllDivisionsByEnum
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

                return _divisionsByEnum;
            }
        }

        public static IReadOnlyDictionary<string, DivisionDefinition> AllDivisionsByStringId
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

                return _divisionsByStringId;
            }
        }

        static DivisionManager()
        {
            // Initialization will be handled lazily via AllDivisions property
        }

        public static void Initialize()
        {
            Log.Info("[DivisionManager] Initialize called");

            // Try to load divisions from JSON configuration files
            bool loadedFromJson = false;
            try
            {
                var divisionsFolder = "Configs/Divisions";
                if (FileSystem.Data.DirectoryExists(divisionsFolder))
                {
                    foreach (var file in FileSystem.Data.FindFile(divisionsFolder, "*.json", true))
                        {
                            try
                            {
                                var json = FileSystem.Data.ReadAllText(file);
                                var division = JsonSerializer.Deserialize<DivisionDefinition>(json);
                                if (division != null)
                                {
                                    RegisterDivision(division);
                                    loadedFromJson = true;
                                    Log.Info($"[DivisionManager] Loaded division from {file}: {division.Name}");
                                }
                            }
                            catch (Exception ex)
                            {
                                Log.Error($"[DivisionManager] Failed to load division from {file}: {ex.Message}");
                            }
                        }
                    }
                }
            catch (Exception ex)
            {
                Log.Error($"[DivisionManager] Error accessing division configuration folder: {ex.Message}");
            }

            // If no divisions were loaded from JSON, fall back to hardcoded defaults
            if (!loadedFromJson || _divisionsByEnum.Count == 0)
            {
                Log.Info("[DivisionManager] Loading hardcoded default divisions");
                // Register divisions (safe to call multiple times - won't create duplicates)
                var usStandardDivision = new DivisionDefinition
                {
                    FactionId = FactionId.UsArmy,
                    Id = DivisionId.Standard,
                    Name = "Infantry Division",
                    Description = "Standard US Army Infantry Unit",
                    ColorHex = "#004080",
                    Icon = "👢",
                    DefaultSpawnPoints = new List<string> { "us_spawn_point" },
                    AvailableJobIds = new List<string> { "us_rifleman", "us_officer", "us_medic" },
                    StringFactionId = "us_army",
                    StringId = "us_standard"
                };
                RegisterDivision(usStandardDivision);

                // Germany Standard Division
                var germanyStandardDivision = new DivisionDefinition
                {
                    FactionId = FactionId.Germany,
                    Id = DivisionId.Standard,
                    Name = "Infanterie Division",
                    Description = "Standard German Infantry Unit",
                    ColorHex = "#8B0000",
                    Icon = "👢",
                    DefaultSpawnPoints = new List<string> { "germany_spawn_point" },
                    AvailableJobIds = new List<string> { "germany_rifleman", "germany_officer", "germany_medic" },
                    StringFactionId = "germany",
                    StringId = "germany_standard"
                };
                RegisterDivision(germanyStandardDivision);
            }

            Log.Info($"[DivisionManager] {_divisionsByEnum.Count} divisions loaded");
            // Set initialized flag to true
            _initialized = true;
        }

        public static void RegisterDivision(DivisionDefinition division)
        {
            // Register by string ID (primary approach for data-driven system)
            string stringId = division.GetStringId();
            if (_divisionsByStringId.ContainsKey(stringId))
            {
                Log.Warning($"[DivisionManager] Division {division.Name} already exists");
                return;
            }

            _divisionsByStringId[stringId] = division;

            // Also register by enum ID for backward compatibility (if not already set by another division with same enum)
            // Note: This means only the last registered division with a given enum ID will be accessible via enum lookup
            var enumKey = division.Id;
            if (!_divisionsByEnum.ContainsKey(enumKey))
            {
                _divisionsByEnum[enumKey] = division;
            }
            else
            {
                Log.Warning($"[DivisionManager] Division {division.Name} shares enum ID {enumKey} with another division. Enum-based access may be ambiguous.");
            }

            Log.Info($"[DivisionManager] Division {division.Name} registered");
        }

        public static DivisionDefinition? GetDivision(DivisionId id)
            => _divisionsByEnum.GetValueOrDefault(id);

        // New method for string ID-based lookup
        public static DivisionDefinition? GetDivision(string stringId)
        {
            if (string.IsNullOrEmpty(stringId))
                return null;

            return _divisionsByStringId.GetValueOrDefault(stringId);
        }

        // Helper method to get division ID from string
        public static bool TryGetDivisionId(string stringId, out DivisionId divisionId)
        {
            divisionId = DivisionId.None;
            if (string.IsNullOrEmpty(stringId))
                return false;

            var division = GetDivision(stringId);
            if (division != null)
            {
                divisionId = division.Id;
                return true;
            }

            return false;
        }

        public static List<DivisionDefinition> GetDivisionsByFaction(FactionId factionId)
            => _divisionsByEnum.Values.Where(d => d.FactionId == factionId).ToList();

        // New method for string faction ID-based lookup
        public static List<DivisionDefinition> GetDivisionsByFaction(string factionStringId)
        {
            if (string.IsNullOrEmpty(factionStringId))
                return new List<DivisionDefinition>();

            return _divisionsByStringId.Values
                .Where(d => d.GetStringFactionId().Equals(factionStringId, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}