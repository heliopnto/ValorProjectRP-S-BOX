using System;
using System.Linq;
using Sandbox;
using Valorprojectrp_ww2.Jobs;

namespace Valorprojectrp_ww2.Jobs
{
    public static class JobNetworking
{
    /// <summary>
    /// Un client demande au serveur de lui donner un job
    /// </summary>
    [Rpc.Host] // Seul le serveur exécutera ce code
    public static void RequestJob(string jobId)
    {
        // Rpc.Caller est AUTOMATIQUEMENT la Connection du joueur qui a cliqué
        var caller = Rpc.Caller;
        if (caller == null) return;

        Log.Info($"[Network] {caller.DisplayName} demande le job: {jobId}");

        // Le serveur exécute la logique de changement
        JobManager.AssignJob(caller, jobId);
    }

    /// <summary>
    /// Un admin demande la création d'un job
    /// </summary>
    [Rpc.Host]
    public static void CreateJob(string jsonData)
    {
        // VÉRIFICATION DE SÉCURITÉ
        if (!Rpc.Caller.IsHost) 
        {
            Log.Warning($"[Security] {Rpc.Caller.DisplayName} a tenté de créer un job sans permission !");
            return;
        }

        try
        {
            var job = System.Text.Json.JsonSerializer.Deserialize<JobDefinition>(jsonData);
            if (job == null) return;

            // On enregistre le job chez TOUT LE MONDE (hôte inclus) avec les mêmes données,
            // sinon seul l'hôte aurait le job dans son JobManager local.
            BroadcastJobRegistration(jsonData);
        }
        catch (Exception ex)
        {
            Log.Error($"Erreur création job : {ex.Message}");
        }
    }

    /// <summary>
    /// Enregistre le job dans le JobManager local de chaque client (hôte inclus).
    /// </summary>
    [Rpc.Broadcast]
    private static void BroadcastJobRegistration(string jsonData)
    {
        try
        {
            var job = System.Text.Json.JsonSerializer.Deserialize<JobDefinition>(jsonData);
            if (job != null)
            {
                JobManager.RegisterJob(job);
            }
        }
        catch (Exception ex)
        {
            Log.Error($"Erreur synchronisation job : {ex.Message}");
        }
    }

    // On peut supprimer RequestJobWithId car Rpc.Caller remplace l'ID manuel
    }
}