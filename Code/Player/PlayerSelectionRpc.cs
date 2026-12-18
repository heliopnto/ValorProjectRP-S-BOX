namespace Valorprojectrp_ww2.Player
{
    using Sandbox;
    using Valorprojectrp_ww2.Factions;
    using Valorprojectrp_ww2.Jobs;

    public static class PlayerSelectionRpc
    {
        /// <summary>
        /// Called by the UI to set the player's faction.
        /// Resets division and job when faction changes.
        /// </summary>
        [Rpc.Host]
        public static void SetFaction(FactionId factionId)
        {
            var connection = Rpc.Caller as Connection;
            if (connection == null)
            {
                Log.Warning("[PlayerSelectionRpc] SetFaction called from non-connection");
                return;
            }

            var playerGo = connection.GetPlayerGameObject();
            if (playerGo == null)
            {
                Log.Warning("[PlayerSelectionRpc] No GameObject for player");
                return;
            }

            var playerState = playerGo.GetComponent<PlayerState>();
            if (playerState == null)
            {
                Log.Warning("[PlayerSelectionRpc] No PlayerState for player");
                return;
            }

            // When changing faction, reset division and job
            playerState.SetSelection(factionId, DivisionId.None, string.Empty);
            Log.Info($"[PlayerSelectionRpc] {connection.DisplayName} set faction to {FactionManager.GetFaction(factionId)?.Name}");
        }

        /// <summary>
        /// Called by the UI to set the player's faction using string ID.
        /// Resets division and job when faction changes.
        /// </summary>
        [Rpc.Host]
        public static void SetFaction(string factionStringId)
        {
            var connection = Rpc.Caller as Connection;
            if (connection == null)
            {
                Log.Warning("[PlayerSelectionRpc] SetFaction called from non-connection");
                return;
            }

            var playerGo = connection.GetPlayerGameObject();
            if (playerGo == null)
            {
                Log.Warning("[PlayerSelectionRpc] No GameObject for player");
                return;
            }

            var playerState = playerGo.GetComponent<PlayerState>();
            if (playerState == null)
            {
                Log.Warning("[PlayerSelectionRpc] No PlayerState for player");
                return;
            }

            // When changing faction, reset division and job
            playerState.SetSelection(factionStringId, DivisionId.None.ToString(), string.Empty);
            Log.Info($"[PlayerSelectionRpc] {connection.DisplayName} set faction to {FactionManager.GetFaction(factionStringId)?.Name}");
        }

        /// <summary>
        /// Called by the UI to set the player's division.
        /// Resets job when division changes.
        /// </summary>
        [Rpc.Host]
        public static void SetDivision(DivisionId divisionId)
        {
            var connection = Rpc.Caller as Connection;
            if (connection == null)
            {
                Log.Warning("[PlayerSelectionRpc] SetDivision called from non-connection");
                return;
            }

            var playerGo = connection.GetPlayerGameObject();
            if (playerGo == null)
            {
                Log.Warning("[PlayerSelectionRpc] No GameObject for player");
                return;
            }

            var playerState = playerGo.GetComponent<PlayerState>();
            if (playerState == null)
            {
                Log.Warning("[PlayerSelectionRpc] No PlayerState for player");
                return;
            }

            // When changing division, reset job
            playerState.SetSelection(playerState.SelectedFaction, divisionId, string.Empty);
            Log.Info($"[PlayerSelectionRpc] {connection.DisplayName} set division to {DivisionManager.GetDivision(divisionId)?.Name}");
        }

        /// <summary>
        /// Called by the UI to set the player's division using string ID.
        /// Resets job when division changes.
        /// </summary>
        [Rpc.Host]
        public static void SetDivision(string divisionStringId)
        {
            var connection = Rpc.Caller as Connection;
            if (connection == null)
            {
                Log.Warning("[PlayerSelectionRpc] SetDivision called from non-connection");
                return;
            }

            var playerGo = connection.GetPlayerGameObject();
            if (playerGo == null)
            {
                Log.Warning("[PlayerSelectionRpc] No GameObject for player");
                return;
            }

            var playerState = playerGo.GetComponent<PlayerState>();
            if (playerState == null)
            {
                Log.Warning("[PlayerSelectionRpc] No PlayerState for player");
                return;
            }

            // When changing division, reset job
            playerState.SetSelection(playerState.SelectedFactionStringId, divisionStringId, string.Empty);
            Log.Info($"[PlayerSelectionRpc] {connection.DisplayName} set division to {DivisionManager.GetDivision(divisionStringId)?.Name}");
        }
    }
}