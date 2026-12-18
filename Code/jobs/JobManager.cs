// Code/Jobs/JobManager.cs
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using Sandbox;
using Valorprojectrp_ww2.Factions;
using Valorprojectrp_ww2.Player;
using Valorprojectrp_ww2.Spawning;

namespace Valorprojectrp_ww2.Jobs
{
    public static class JobManager
{
    private static Dictionary<string, JobDefinition> _jobs = new();
    private static Dictionary<System.Guid, string> _playerJobs = new();
    private static bool _initialized = false;
    private static readonly object _lock = new();

    public static IReadOnlyDictionary<string, JobDefinition> AllJobs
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

            return _jobs;
        }
    }

    public static void Initialize()
    {
        // Try to load jobs from JSON configuration files first
        bool loadedFromJsonConfigs = false;
        try
        {
            var jobsFolder = "Configs/Jobs";
            if (FileSystem.Data.DirectoryExists(jobsFolder))
            {
                foreach (var file in FileSystem.Data.FindFile(jobsFolder, "*.json", true))
                {
                    try
                    {
                        var json = FileSystem.Data.ReadAllText(file);
                        var job = JsonSerializer.Deserialize<JobDefinition>(json);
                        if (job != null)
                        {
                            RegisterJob(job);
                            loadedFromJsonConfigs = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Warning($"[JobManager] Erreur lors du chargement du job depuis {file}: {ex.Message}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error($"[JobManager] Erreur lors du chargement des jobs depuis les configs JSON: {ex.Message}");
        }

        // Then try to load from the legacy jobs.json file
        bool loadedFromLegacyFile = false;
        try
        {
            if (FileSystem.Data.FileExists("jobs.json"))
            {
                LoadJobsFromFile();
                if (_jobs.Count > 0)
                {
                    loadedFromLegacyFile = true;
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error($"[JobManager] Erreur lors du chargement des jobs depuis jobs.json: {ex.Message}");
        }

        // If no jobs were loaded from either source, create default jobs
        if ((!loadedFromJsonConfigs || _jobs.Count == 0) && (!loadedFromLegacyFile || _jobs.Count == 0))
        {
            CreateDefaultJobs();
        }

        // Initialize faction and division managers (they will also load from configs)
        FactionManager.Initialize();
        DivisionManager.Initialize();

        // Set initialized flag to true
        _initialized = true;
    }

    public static void RegisterJob(JobDefinition job)
    {
        if (_jobs.ContainsKey(job.Id))
        {
            Log.Warning($"[JobManager] Job {job.Name} existe déjà");
        }

        _jobs[job.Id] = job;
        SaveJobsToFile();
    }

    public static void UnregisterJob(string jobId)
    {
        if (_jobs.Remove(jobId))
        {
            SaveJobsToFile();
        }
    }

    public static JobDefinition GetJob(string jobId)
        => _jobs.GetValueOrDefault(jobId);

    public static List<JobDefinition> GetJobsByCategory(string category)
        => _jobs.Values.Where(j => j.Category == category).ToList();

    public static void AssignJob(Connection connection, string jobId)
    {
        Log.Info($"[JobManager Debug] Demande d'attribution de job reçue: JobID={jobId}, Joueur={connection.DisplayName}");

        var job = GetJob(jobId);
        if (job == null)
        {
            Log.Warning($"[JobManager] Job {jobId} introuvable");
            return;
        }

        Log.Info($"[JobManager Debug] Job trouvé: {job.Name} (FactionID: {job.FactionId}, DivisionID: {job.DivisionId})");

        if (!job.CanPlayerJoin(connection))
        {
            Log.Warning($"[JobManager] {connection.DisplayName} ne peut pas rejoindre {job.Name} (raiison: permissions/admin/vip)");
            return;
        }

        var playerGo = connection.GetPlayerGameObject();
        if (playerGo == null)
        {
            Log.Warning($"[JobManager] Pas de GameObject trouvé pour {connection.DisplayName}");
            return;
        }

        var playerState = playerGo.GetComponent<PlayerState>();
        if (playerState == null)
        {
            Log.Warning($"[JobManager] Pas de PlayerState trouvé pour {connection.DisplayName}");
            return;
        }

        // Verify the job matches the player's selected faction and division using string IDs
        if (!job.IsAvailableForPlayer(playerState))
        {
            Log.Warning($"[JobManager] Job {job.Name} non disponible pour {connection.DisplayName} (mismatch de faction/division). " +
                       $"Job attend: Faction={job.GetStringFactionId()}, Division={job.GetStringDivisionId()} " +
                       $"Joueur a: Faction={playerState.SelectedFactionStringId}, Division={playerState.SelectedDivisionStringId}");
            return;
        }

        // Update the player's state to reflect the new job (syncs SelectedJobId)
        // Note: We already set the faction/division in RequestJobWithSelection, so we just update the job ID
        playerState.SetSelection(playerState.SelectedFactionStringId, playerState.SelectedDivisionStringId, job.Id);

        _playerJobs.Remove(connection.Id);
        _playerJobs[connection.Id] = jobId;

        // Applique au GameObject du joueur
        var jobComp = playerGo.Components.GetOrCreate<JobComponent>();
        jobComp.SetJob(job);

        // Apply division-based spawn using the player's confirmed division (string ID)
        SpawnManager.ApplyDivisionSpawn(playerGo, playerState.SelectedDivisionStringId);
    }

    public static JobDefinition GetPlayerJob(Connection connection)
    {
        if (_playerJobs.TryGetValue(connection.Id, out var jobId))
            return GetJob(jobId);
        return null;
    }

    [Rpc.Host]
    public static void RequestJobWithSelection(string factionStringId, string divisionStringId, string jobId)
    {
        var connection = Rpc.Caller as Connection;
        if (connection == null)
        {
            Log.Warning("[JobManager] RequestJobWithSelection called from non-connection");
            return;
        }

        var job = GetJob(jobId);
        if (job == null)
        {
            Log.Warning($"[JobManager] Job {jobId} introuvable");
            return;
        }

        // Validate that the job matches the selected faction and division (using string IDs)
        var validationState = new PlayerState();
        validationState.SetSelection(factionStringId, divisionStringId, string.Empty);
        if (!job.IsAvailableForPlayer(validationState))
        {
            Log.Warning($"[JobManager] Job {job.Name} requires Faction={job.GetStringFactionId()}, Division={job.GetStringDivisionId()} but got Faction={factionStringId}, Division={divisionStringId}");
            return;
        }

        var playerGo = connection.GetPlayerGameObject();
        if (playerGo == null)
        {
            Log.Warning($"[JobManager] Pas de GameObject pour {connection.DisplayName}");
            return;
        }

        var playerState = playerGo.GetComponent<PlayerState>();
        if (playerState == null)
        {
            Log.Warning($"[JobManager] Pas de PlayerState trouvé pour {connection.DisplayName}");
            return;
        }

        // Set the player state to the selected faction/division/job (using string IDs)
        playerState.SetSelection(factionStringId, divisionStringId, jobId);

        // Now assign the job (this will use the PlayerState we just set)
        AssignJob(connection, jobId);
    }

    // Backward compatibility overload for enum IDs
    [Rpc.Host]
    public static void RequestJobWithSelection(FactionId factionId, DivisionId divisionId, string jobId)
    {
        RequestJobWithSelection(factionId.ToString(), divisionId.ToString(), jobId);
    }

    public static int GetPlayerCount(JobDefinition job)
        => _playerJobs.Values.Count(id => id == job.Id);

    public static void RemovePlayer(Connection connection)
    {
        _playerJobs.Remove(connection.Id);
    }

    private static void SaveJobsToFile()
    {
        if (!Networking.IsHost) return;

        var json = JsonSerializer.Serialize(_jobs.Values.ToList(), new JsonSerializerOptions
        {
            WriteIndented = true
        });

        FileSystem.Data.WriteAllText("jobs.json", json);
    }

    private static void LoadJobsFromFile()
    {
        if (!FileSystem.Data.FileExists("jobs.json")) return;

        var json = FileSystem.Data.ReadAllText("jobs.json");
        var jobs = JsonSerializer.Deserialize<List<JobDefinition>>(json);

        if (jobs != null)
        {
            foreach (var job in jobs)
                _jobs[job.Id] = job;
        }
    }

    private static void CreateDefaultJobs()
    {
        if (_jobs.Count > 0) return;

        // US Army Jobs
        RegisterJob(new JobDefinition
        {
            Id = "us_rifleman",
            Name = "Fusilier US",
            Description = "Infanterie de base équipée d'un M1 Garand.",
            FactionId = FactionId.UsArmy,
            DivisionId = DivisionId.Standard,
            Category = "Infanterie",
            ColorHex = "#4A5D4E",
            Model = "models/citizen/citizen.vmdl",
            Icon = "🪖",
            MaxPlayers = 15,
            Health = 100f,
            Weapons = new List<string> { "m1_garand" }
        });

        RegisterJob(new JobDefinition
        {
            Id = "us_medic",
            Name = "Médecin US",
            Description = "Soigne les alliés sur le champ de bataille.",
            FactionId = FactionId.UsArmy,
            DivisionId = DivisionId.Standard,
            Category = "Médecin",
            ColorHex = "#FFFFFF",
            Model = "models/citizen/citizen.vmdl",
            Icon = "⚕️",
            MaxPlayers = 4,
            Health = 100f,
            Weapons = new List<string> { "m1911" }
        });

        RegisterJob(new JobDefinition
        {
            Id = "us_officer",
            Name = "Officier US",
            Description = "Commande une section, coordonnées les assauts.",
            FactionId = FactionId.UsArmy,
            DivisionId = DivisionId.Standard,
            Category = "Officier",
            ColorHex = "#1A3C5E",
            Model = "models/citizen/citizen.vmdl",
            Icon = "🎖️",
            MaxPlayers = 2,
            Health = 120f,
            Weapons = new List<string> { "m1_carbine", "m1911" },
            CanBuildInPublic = true
        });

        // VIP-only US Job
        RegisterJob(new JobDefinition
        {
            Id = "us_sniper",
            Name = "Sniper US (VIP)",
            Description = "Élimine les cibles à longue distance. Réservé aux VIP.",
            FactionId = FactionId.UsArmy,
            DivisionId = DivisionId.Standard,
            Category = "Infanterie",
            ColorHex = "#2D4A2D",
            Model = "models/citizen/citizen.vmdl",
            Icon = "🎯",
            MaxPlayers = 2,
            Health = 100f,
            Weapons = new List<string> { "springfield_m1903", "m1911" },
            VipOnly = true
        });

        // Admin-only US Job
        RegisterJob(new JobDefinition
        {
            Id = "us_commander",
            Name = "Commandant US (ADMIN)",
            Description = "Accès à toutes les armes et commandes admin. Réservé aux admins.",
            FactionId = FactionId.UsArmy,
            DivisionId = DivisionId.Standard,
            Category = "Officier",
            ColorHex = "#000000",
            Model = "models/citizen/citizen.vmdl",
            Icon = "⚡",
            MaxPlayers = 1,
            Health = 200f,
            Weapons = new List<string> { "m1_garand", "m1_carbine", "m1911", "thompson", "bar", "springfield_m1903" },
            AdminOnly = true,
            CanArrest = true,
            CanDemote = true,
            CanBuildInPublic = true
        });

        // Germany Jobs
        RegisterJob(new JobDefinition
        {
            Id = "germany_rifleman",
            Name = "Fusilier Allemand",
            Description = "Infanterie de base équipée d'un Kar98k.",
            FactionId = FactionId.Germany,
            DivisionId = DivisionId.Standard,
            Category = "Infanterie",
            ColorHex = "#8B0000",
            Model = "models/citizen/citizen.vmdl",
            Icon = "🪖",
            MaxPlayers = 15,
            Health = 100f,
            Weapons = new List<string> { "kar98k" }
        });

        RegisterJob(new JobDefinition
        {
            Id = "germany_medic",
            Name = "Médecin Allemand",
            Description = "Soigne les alliés sur le champ de bataille.",
            FactionId = FactionId.Germany,
            DivisionId = DivisionId.Standard,
            Category = "Médecin",
            ColorHex = "#FFFFFF",
            Model = "models/citizen/citizen.vmdl",
            Icon = "⚕️",
            MaxPlayers = 4,
            Health = 100f,
            Weapons = new List<string> { "luger_p08" }
        });

        RegisterJob(new JobDefinition
        {
            Id = "germany_officer",
            Name = "Offizier Allemand",
            Description = "Commande une section, coordonnées les assauts.",
            FactionId = FactionId.Germany,
            DivisionId = DivisionId.Standard,
            Category = "Officier",
            ColorHex = "#4B0000",
            Model = "models/citizen/citizen.vmdl",
            Icon = "🎖️",
            MaxPlayers = 2,
            Health = 120f,
            Weapons = new List<string> { "mp40", "luger_p08" },
            CanBuildInPublic = true
        });

        // VIP-only Germany Job
        RegisterJob(new JobDefinition
        {
            Id = "germany_sniper",
            Name = "Scharfschütze (VIP)",
            Description = "Élimine les cibles à longue distance. Réservé aux VIP.",
            FactionId = FactionId.Germany,
            DivisionId = DivisionId.Standard,
            Category = "Infanterie",
            ColorHex = "#3D2D2D",
            Model = "models/citizen/citizen.vmdl",
            Icon = "🎯",
            MaxPlayers = 2,
            Health = 100f,
            Weapons = new List<string> { "kar98k_scope", "luger_p08" },
            VipOnly = true
        });

        // Admin-only Germany Job
        RegisterJob(new JobDefinition
        {
            Id = "germany_commander",
            Name = "Kommandant (ADMIN)",
            Description = "Accès à toutes les armes et commandes admin. Réservé aux admins.",
            FactionId = FactionId.Germany,
            DivisionId = DivisionId.Standard,
            Category = "Officier",
            ColorHex = "#000000",
            Model = "models/citizen/citizen.vmdl",
            Icon = "⚡",
            MaxPlayers = 1,
            Health = 200f,
            Weapons = new List<string> { "kar98k", "mp40", "luger_p08", "stg44", "mg42", "kar98k_scope" },
            AdminOnly = true,
            CanArrest = true,
            CanDemote = true,
            CanBuildInPublic = true
        });

        Log.Info("Jobs par défaut WW2 créés (avec jobs VIP et Admin) !");
    }
}
} // End of namespace Valorprojectrp_ww2.Jobs