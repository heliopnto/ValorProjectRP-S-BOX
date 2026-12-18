namespace Valorprojectrp_ww2.Debug
{
    using Sandbox;
    using Valorprojectrp_ww2.Factions;
    using Valorprojectrp_ww2.Player;
    using Valorprojectrp_ww2.Spawning;
using Valorprojectrp_ww2.Jobs;

    public static class DebugCommands
    {
        /// <summary>
        /// Affiche l'état de faction/division/job de tous les joueurs connectés.
        /// Tapez dans la console s&box: debug_factions
        /// </summary>
        [ConCmd("debug_factions")]
        public static void ShowAllPlayersFactionInfo()
        {
            Log.Info("===== DEBUG FACTIONS - État de tous les joueurs =====");

            foreach (var conn in Connection.All)
            {
                var playerGo = conn.GetPlayerGameObject();
                if (playerGo == null)
                {
                    Log.Info($"[DEBUG] {conn.DisplayName ?? "Unknown"}: Pas de GameObject");
                    continue;
                }

                var playerState = playerGo.GetComponent<PlayerState>();
                var jobComp = playerGo.GetComponent<JobComponent>();

                string factionName = playerState?.GetFactionName() ?? "Pas de PlayerState";
                string divisionName = playerState?.GetDivisionName() ?? "Pas de PlayerState";
                string jobId = playerState?.SelectedJobId ?? "<aucun>";
                string jobName = jobComp?.JobName ?? "aucun";
                bool isValid = playerState != null &&
                             playerState.SelectedFaction != FactionId.None &&
                             playerState.SelectedDivision != DivisionId.None;

                Log.Info($"[DEBUG] {conn.DisplayName ?? "Unknown"}: " +
                        $"Faction={factionName}, " +
                        $"Division={divisionName}, " +
                        $"JobID={jobId}, " +
                        $"JobName={jobName}, " +
                        $"Valid={(isValid ? "OUI" : "NON")}");
            }

            Log.Info("===== FIN DEBUG FACTIONS =====");
        }

        /// <summary>
        /// Affiche l'état de faction/division/job du joueur ayant exécuté la commande.
        /// Tapez dans la console s&box: debug_local
        /// </summary>
        [ConCmd("debug_local")]
        public static void ShowLocalPlayerFactionInfo(Connection caller)
        {
            // caller is the Connection of the player who ran the command
            if (caller == null)
            {
                Log.Info("[DEBUG LOCAL] Aucun appelant de commande");
                return;
            }

            var playerGo = caller.GetPlayerGameObject();
            if (playerGo == null)
            {
                Log.Info("[DEBUG LOCAL] Pas de GameObject pour l'appelant");
                return;
            }

            var playerState = playerGo.GetComponent<PlayerState>();
            var jobComp = playerGo.GetComponent<JobComponent>();

            string factionName = playerState?.GetFactionName() ?? "Pas de PlayerState";
            string divisionName = playerState?.GetDivisionName() ?? "Pas de PlayerState";
            string jobId = playerState?.SelectedJobId ?? "<aucun>";
            string jobName = jobComp?.JobName ?? "aucun";
            bool isValid = playerState != null &&
                         playerState.SelectedFaction != FactionId.None &&
                         playerState.SelectedDivision != DivisionId.None;

            Log.Info($"[DEBUG LOCAL] Joueur {caller.DisplayName ?? "Unknown"}: " +
                    $"Faction={factionName}, " +
                    $"Division={divisionName}, " +
                    $"JobID={jobId}, " +
                    $"JobName={jobName}, " +
                    $"Valid={(isValid ? "OUI" : "NON")}");
        }

        /// <summary>
        /// Affiche tous les jobs disponibles et leur faction/division de restriction.
        /// Tapez dans la console s&box: debug_jobs
        /// </summary>
        [ConCmd("debug_jobs")]
        public static void ShowAllJobsInfo()
        {
            Log.Info("===== DEBUG JOBS - Liste de tous les jobs =====");

            foreach (var job in JobManager.AllJobs.Values)
            {
                string factionName = FactionManager.GetFaction(job.FactionId)?.Name ?? "Inconnu";
                string divisionName = DivisionManager.GetDivision(job.DivisionId)?.Name ?? "Inconnu";

                Log.Info($"[DEBUG] Job: {job.Name} (ID: {job.Id}) " +
                        $"=> Faction: {factionName}, Division: {divisionName}, " +
                        $"MaxPlayers: {job.MaxPlayers}, Current: {JobManager.GetPlayerCount(job)}");
            }

            Log.Info("===== FIN DEBUG JOBS =====");
        }

        /// <summary>
        /// Affiche tous les points de spawn configurés.
        /// Tapez dans la console s&box: debug_spawns
        /// </summary>
        [ConCmd("debug_spawns")]
        public static void ShowSpawnPointsInfo()
        {
            Log.Info("===== DEBUG SPAWNS - Configuration des points de spawn =====");
            SpawnManager.DebugDumpSpawnPoints();
            Log.Info("");
            SpawnManager.DebugShowDivisionSpawnPoints();
            Log.Info("===== FIN DEBUG SPAWNS =====");
        }

        /// <summary>
        /// Force une revérification de la cohérence entre le PlayerState et le Job assegnato.
        /// Tapez dans la console s&box: debug_validate
        /// </summary>
        [ConCmd("debug_validate")]
        public static void ValidatePlayerJobConsistency()
        {
            Log.Info("===== DEBUG VALIDATION - Vérification de cohérence =====");

            int invalidCount = 0;
            int totalCount = 0;

            foreach (var conn in Connection.All)
            {
                var playerGo = conn.GetPlayerGameObject();
                if (playerGo == null) continue;

                var playerState = playerGo.GetComponent<PlayerState>();
                var jobComp = playerGo.GetComponent<JobComponent>();

                if (playerState == null) continue;

                totalCount++;

                bool hasJobState = !string.IsNullOrEmpty(playerState.SelectedJobId);
                bool hasJobComponent = jobComp != null && !string.IsNullOrEmpty(jobComp.JobId);
                bool jobIdsMatch = hasJobState && hasJobComponent &&
                                 playerState.SelectedJobId == jobComp.JobId;

                bool factionDivisionMatch = true;
                if (hasJobState && jobComp != null)
                {
                    var jobDef = JobManager.GetJob(playerState.SelectedJobId);
                    if (jobDef != null)
                    {
                        factionDivisionMatch =
                            jobDef.FactionId == playerState.SelectedFaction &&
                            jobDef.DivisionId == playerState.SelectedDivision;
                    }
                    else
                    {
                        factionDivisionMatch = false; // Job ID invalide
                    }
                }

                bool isConsistent = (!hasJobState && !hasJobComponent) ||
                                   (hasJobState && hasJobComponent && jobIdsMatch && factionDivisionMatch);

                if (!isConsistent)
                {
                    invalidCount++;
                    Log.Warning($"[DEBUG VALIDATION] INCOHÉRENCE pour {conn.DisplayName ?? "Unknown"}: " +
                               $"PlayerState.JobID={(playerState.SelectedJobId ?? "<null>")}, " +
                               $"JobComponent.JobID={(jobComp?.JobId ?? "<null>")}, " +
                               $"IDs match: {jobIdsMatch}, " +
                               $"Faction/Division match: {factionDivisionMatch}");
                }
            }

            Log.Info($"[DEBUG VALIDATION] Vérification terminée: {totalCount} joueurs vérifiés, " +
                    $"{invalidCount} incohérences détectées.");
            Log.Info("===== FIN DEBUG VALIDATION =====");
        }
    }
}