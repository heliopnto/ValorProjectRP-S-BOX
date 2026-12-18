#nullable enable
using System;
using System.Linq;
using Sandbox;
using Valorprojectrp_ww2.Jobs;

namespace Valorprojectrp_ww2.Player
{
    /// <summary>
    /// Extension methods for Connection to provide permission checks and player utilities
    /// </summary>
    public static class ConnectionExtensions
    {
        public static bool IsHostConnection(this Connection? connection)
        {
            return connection != null && connection.IsHost;
        }

        public static bool IsVipConnection(this Connection? connection)
        {
            if (connection == null) return false;
            return VipManager.IsVip(connection.SteamId.ToString());
        }

        public static string GetVipRank(this Connection? connection)
        {
            if (connection == null) return "None";
            return VipManager.GetVipRank(connection.SteamId.ToString());
        }

        public static bool HasVipRank(this Connection? connection, string requiredRank)
        {
            if (connection == null) return false;
            return VipManager.HasVipRank(connection.SteamId.ToString(), requiredRank);
        }

        /// <summary>
        /// Gets the player's GameObject via PlayerState component
        /// </summary>
        public static GameObject? GetPlayerGameObject(this Connection? connection)
        {
            if (connection == null) return null;

            var playerStates = Game.ActiveScene?.GetAllComponents<PlayerState>();
            if (playerStates == null) return null;

            var state = playerStates.FirstOrDefault(ps => ps.Network.Owner == connection);
            return state?.GameObject;
        }
    }
}
