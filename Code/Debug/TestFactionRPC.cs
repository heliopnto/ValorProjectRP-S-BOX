using Sandbox;
using Valorprojectrp_ww2.Player;

public static class TestFactionRPC
{
    [Rpc.Broadcast] // Appelé sur le serveur, envoie le résultat à tous les clients
    public static void ShowPlayerFactions()
    {
        foreach (var conn in Connection.All)
        {
            var go = conn.GetPlayerGameObject();
            if (go == null) continue;

            var state = go.GetComponent<PlayerState>();
            if (state == null) continue;

            Log.Info($"[Test] {conn.DisplayName}: Faction={state.GetFactionName()}, Division={state.GetDivisionName()}");
        }
    }
}