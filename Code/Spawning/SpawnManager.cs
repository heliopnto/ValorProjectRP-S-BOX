#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Sandbox;
using Valorprojectrp_ww2.Factions;

namespace Valorprojectrp_ww2.Spawning
{
    public class SpawnPointConfiguration
    {
        public string MapName { get; set; } = "";
        public Dictionary<string, SpawnPoint> SpawnPoints { get; set; } = new();
    }

    public class SpawnPoint
    {
        public Vector3 Position { get; set; }
        public string Description { get; set; } = "";
    }

    public static class SpawnManager
    {
        private static readonly Dictionary<string, Vector3> _spawnPoints = new();
        private static bool _initialized = false;
        private static readonly object _lock = new();

        static SpawnManager()
        {
            InitializeDefaultSpawnPoints();
        }

        public static void Initialize()
        {
            if (_initialized)
                return;

            lock (_lock)
            {
                if (_initialized)
                    return;

                _spawnPoints.Clear();

                bool loadedFromJson = false;
                try
                {
                    var spawnPointsFolder = "Configs/SpawnPoints";
                    if (FileSystem.Data.DirectoryExists(spawnPointsFolder))
                    {
                        foreach (var file in FileSystem.Data.FindFile(spawnPointsFolder, "*.json", true))
                        {
                            try
                            {
                                var json = FileSystem.Data.ReadAllText(file);
                                var spawnConfig = JsonSerializer.Deserialize<SpawnPointConfiguration>(json);
                                if (spawnConfig != null && spawnConfig.SpawnPoints != null)
                                {
                                    foreach (var kvp in spawnConfig.SpawnPoints)
                                    {
                                        if (!string.IsNullOrEmpty(kvp.Key) && kvp.Value.Position != null)
                                        {
                                            _spawnPoints[kvp.Key] = new Vector3(
                                                (float)kvp.Value.Position.x,
                                                (float)kvp.Value.Position.y,
                                                (float)kvp.Value.Position.z);
                                        }
                                    }

                                    if (_spawnPoints.Count > 0)
                                    {
                                        loadedFromJson = true;
                                        Log.Info($"[SpawnManager] Loaded {_spawnPoints.Count} spawn points from {file}");
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Log.Error($"[SpawnManager] Failed to load spawn points from {file}: {ex.Message}");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error($"[SpawnManager] Error accessing spawn points configuration folder: {ex.Message}");
                }

                if (!loadedFromJson || _spawnPoints.Count == 0)
                {
                    Log.Info("[SpawnManager] Loading hardcoded default spawn points");
                    InitializeDefaultSpawnPoints();
                }

                _initialized = true;

                Log.Info($"[SpawnManager] Initialized with {_spawnPoints.Count} spawn points");
                foreach (var kvp in _spawnPoints)
                {
                    Log.Info($"[SpawnManager] {kvp.Key} => {kvp.Value}");
                }
            }
        }

        private static void InitializeDefaultSpawnPoints()
        {
            _spawnPoints["us_spawn_point"] = new Vector3(-1000f, 0f, 100f);
            _spawnPoints["germany_spawn_point"] = new Vector3(1000f, 0f, 100f);
            _spawnPoints["us_flag_zone"] = new Vector3(-500f, 0f, 50f);
            _spawnPoints["germany_flag_zone"] = new Vector3(500f, 0f, 50f);
        }

        /// <summary>
        /// Gets the spawn point for a division using string ID (data-driven approach).
        /// </summary>
        public static Vector3 GetSpawnPointForDivision(string divisionStringId)
        {
            if (!_initialized)
                Initialize();

            var division = DivisionManager.GetDivision(divisionStringId);
            if (division == null || division.DefaultSpawnPoints.Count == 0)
            {
                Log.Warning($"[SpawnManager Debug] Division '{divisionStringId}' non trouvée ou sans points de spawn définis");
                return Vector3.Zero;
            }

            var spawnPointName = division.DefaultSpawnPoints.First();
            Vector3 spawnPoint = _spawnPoints.GetValueOrDefault(spawnPointName, Vector3.Zero);

            if (spawnPoint == Vector3.Zero)
            {
                Log.Warning($"[SpawnManager Debug] Point de spawn '{spawnPointName}' non trouvé dans la configuration pour la division '{divisionStringId}'");
            }
            else
            {
                Log.Info($"[SpawnManager Debug] Point de spawn sélectionné pour division '{divisionStringId}': '{spawnPointName}' à {spawnPoint}");
            }

            return spawnPoint;
        }

        /// <summary>
        /// Applies division-based spawn using string ID (data-driven approach).
        /// </summary>
        public static void ApplyDivisionSpawn(GameObject playerGo, string divisionStringId)
        {
            if (!_initialized)
                Initialize();

            var spawnPoint = GetSpawnPointForDivision(divisionStringId);
            if (spawnPoint != Vector3.Zero)
            {
                Vector3 oldPos = playerGo.WorldPosition;
                playerGo.WorldPosition = spawnPoint;
                Log.Info($"[SpawnManager] Joueur téléporté de {oldPos} à {spawnPoint} pour division '{divisionStringId}'");
            }
            else
            {
                Log.Warning("[SpawnManager] Aucun point de spawn valide trouvé pour la division, position non modifiée");
            }
        }

        /// <summary>
        /// Backward compatibility: Gets spawn point for division using enum ID.
        /// </summary>
        public static Vector3 GetSpawnPointForDivision(DivisionId divisionId)
        {
            // Convert enum to string and use the new method
            return GetSpawnPointForDivision(divisionId.ToString().ToLower());
        }

        /// <summary>
        /// Backward compatibility: Applies division spawn using enum ID.
        /// </summary>
        public static void ApplyDivisionSpawn(GameObject playerGo, DivisionId divisionId)
        {
            ApplyDivisionSpawn(playerGo, divisionId.ToString().ToLower());
        }

        public static void DebugDumpSpawnPoints()
        {
            if (!_initialized)
                Initialize();

            Log.Info("===== DEBUG SPAWN POINTS - Configuration =====");
            foreach (var kvp in _spawnPoints)
            {
                Log.Info($"[SPAWN POINT] {kvp.Key} => {kvp.Value}");
            }
            Log.Info("===== FIN DEBUG SPAWN POINTS =====");
        }

        public static void DebugShowDivisionSpawnPoints()
        {
            if (!_initialized)
                Initialize();

            Log.Info("===== DEBUG DIVISION SPAWN POINTS =====");
            foreach (var division in DivisionManager.AllDivisionsByStringId.Values)
            {
                var spawnPoint = GetSpawnPointForDivision(division.Id);
                Log.Info($"[DIVISION SPAWN] {division.Name} ({division.GetStringId()}): {spawnPoint}");
            }
            Log.Info("===== FIN DEBUG DIVISION SPAWN POINTS =====");
        }
    }
}