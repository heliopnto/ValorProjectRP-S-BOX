#nullable enable
using System.Linq;
using Sandbox;
using Valorprojectrp_ww2.Factions;
using Valorprojectrp_ww2.UI;
using Valorprojectrp_ww2.Jobs;
using Valorprojectrp_ww2.Player;

namespace Valorprojectrp_ww2.Core
{
    public sealed class WW2RPGameMode : Component, Component.INetworkListener
    {
        protected override void OnAwake()
        {
            JobManager.Initialize();
            VipManager.Initialize();
            Log.Info("WW2RP GameMode started");
        }

        void INetworkListener.OnActive(Connection connection)
        {
            Log.Info($"[WW2RP] {connection.DisplayName} a rejoint");

            // Ensure PlayerState exists on the player
            var playerGo = connection.GetPlayerGameObject();
            if (playerGo != null)
            {
                var playerState = playerGo.Components.GetOrCreate<PlayerState>();
                // Initialize to None/None if not already set
                if (playerState.SelectedFaction == FactionId.None && playerState.SelectedDivision == DivisionId.None)
                {
                    playerState.SetSelection(FactionId.None, DivisionId.None, string.Empty);
                }

                // Ensure MainMenu UI exists on the player (shown by default)
                var mainMenu = playerGo.Components.GetOrCreate<MainMenu>();
                mainMenu.IsOpen = true;
            }
        }

        void INetworkListener.OnDisconnected(Connection connection)
        {
            JobManager.RemovePlayer(connection);
        }
    }
}