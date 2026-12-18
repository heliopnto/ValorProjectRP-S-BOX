#nullable enable
using System;
using Sandbox;
using Valorprojectrp_ww2.Factions;

namespace Valorprojectrp_ww2.Player
{
    public sealed class PlayerState : Component
    {
        // Current selected faction (enum for backward compatibility)
        [Sync] public FactionId SelectedFaction { get; private set; } = FactionId.None;
        // Current selected division (enum for backward compatibility)
        [Sync] public DivisionId SelectedDivision { get; private set; } = DivisionId.None;
        // Current selected job ID (string)
        [Sync] public string SelectedJobId { get; private set; } = "";

        // String-based IDs for data-driven approach (backward compatibility)
        [Sync] public string SelectedFactionStringId { get; private set; } = "";
        [Sync] public string SelectedDivisionStringId { get; private set; } = "";

        // Active character ID (the persistent RP character this player is currently using)
        [Sync] public string ActiveCharacterId { get; private set; } = "";

        /// <summary>
        /// Sets the selection using enum IDs (used by existing job system).
        /// </summary>
        public void SetSelection(FactionId faction, DivisionId division, string jobId)
        {
            SelectedFaction = faction;
            SelectedDivision = division;
            SelectedJobId = jobId;

            // Also set string IDs for backward compatibility
            SelectedFactionStringId = faction.ToString();
            SelectedDivisionStringId = division.ToString();

            Log.Info($"[PlayerState] {GameObject.Name} selected: {faction} / {division} / {jobId}");
        }

        /// <summary>
        /// Sets the selection using string IDs (new data-driven approach).
        /// </summary>
        public void SetSelection(string factionStringId, string divisionStringId, string jobId)
        {
            SelectedJobId = jobId;
            SelectedFactionStringId = factionStringId;
            SelectedDivisionStringId = divisionStringId;

            // Try to parse back to enums for backward compatibility
            if (FactionManager.TryGetFactionId(factionStringId, out var factionEnum))
                SelectedFaction = factionEnum;
            else
                SelectedFaction = FactionId.None;

            if (DivisionManager.TryGetDivisionId(divisionStringId, out var divisionEnum))
                SelectedDivision = divisionEnum;
            else
                SelectedDivision = DivisionId.None;

            Log.Info($"[PlayerState] {GameObject.Name} selected: {factionStringId} / {divisionStringId} / {jobId}");
        }

        /// <summary>
        /// Sets the active character and updates the player's faction, division, and job accordingly.
        /// </summary>
        /// <param name="character">The character data to activate.</param>
        public void SetActiveCharacter(CharacterData character)
        {
            if (character == null)
            {
                ClearActiveCharacter();
                return;
            }

            ActiveCharacterId = character.Id;

            // Update the player's state to match the character's faction, division, and job
            SetSelection(
                character.FactionStringId,
                character.DivisionStringId,
                character.JobId
            );

            Log.Info($"[PlayerState] {GameObject.Name} activated character: {character.FullName} (ID: {character.Id})");
        }

        /// <summary>
        /// Clears the active character and resets the player's state to none.
        /// </summary>
        public void ClearActiveCharacter()
        {
            ActiveCharacterId = "";
            SetSelection(FactionId.None, DivisionId.None, string.Empty);
            Log.Info($"[PlayerState] {GameObject.Name} cleared active character.");
        }

        public bool IsFaction(FactionId faction) => SelectedFaction == faction;
        public bool IsFaction(string factionStringId) =>
            SelectedFactionStringId.Equals(factionStringId, StringComparison.OrdinalIgnoreCase) ||
            SelectedFaction.ToString().Equals(factionStringId, StringComparison.OrdinalIgnoreCase);

        public bool IsDivision(DivisionId division) => SelectedDivision == division;
        public bool IsDivision(string divisionStringId) =>
            SelectedDivisionStringId.Equals(divisionStringId, StringComparison.OrdinalIgnoreCase) ||
            SelectedDivision.ToString().Equals(divisionStringId, StringComparison.OrdinalIgnoreCase);

        public string GetFactionName()
        {
            // Try string ID first, then fall back to enum
            if (!string.IsNullOrEmpty(SelectedFactionStringId))
            {
                var faction = FactionManager.GetFaction(SelectedFactionStringId);
                if (faction != null) return faction.Name;
            }

            var factionEnum = FactionManager.GetFaction(SelectedFaction);
            return factionEnum?.Name ?? "None";
        }

        public string GetDivisionName()
        {
            // Try string ID first, then fall back to enum
            if (!string.IsNullOrEmpty(SelectedDivisionStringId))
            {
                var division = DivisionManager.GetDivision(SelectedDivisionStringId);
                if (division != null) return division.Name;
            }

            var divisionEnum = DivisionManager.GetDivision(SelectedDivision);
            return divisionEnum?.Name ?? "None";
        }
    }
}