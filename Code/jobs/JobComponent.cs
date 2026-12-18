// Code/Jobs/JobComponent.cs
using System;
using System.Collections.Generic;
using System.Linq;
using Sandbox;
using Valorprojectrp_ww2.Jobs;
using Valorprojectrp_ww2.Weapons;

namespace Valorprojectrp_ww2.Jobs
{
    public sealed class JobComponent : Component
    {
        [Property, Sync] public string JobId { get; private set; }
        [Property, Sync] public string JobName { get; private set; } = "Sans emploi";
        [Property, Sync] public string JobColorHex { get; private set; } = "#808080";

        /// <summary>
        /// Synced list of current weapon entity network IDs for networking
        /// </summary>
        [Property, Sync]
        private List<Guid> _currentWeaponNetworkIds { get; set; } = new();

        private JobDefinition _currentJob;
        private readonly List<GameObject> _currentWeapons = new();

        public JobDefinition CurrentJob => _currentJob;
        public Color JobColor => Color.Parse(JobColorHex) ?? Color.Gray;

        public bool HasJob() => _currentJob != null;
        public string GetJobName() => JobName;
        public Color GetJobColor() => JobColor;
        public bool CanArrest() => _currentJob?.CanArrest ?? false;
        public bool CanDemote() => _currentJob?.CanDemote ?? false;
        public bool CanBuildInPublic() => _currentJob?.CanBuildInPublic ?? false;

        [Rpc.Broadcast]
        public void SetJob(JobDefinition job)
        {
            // Remove old weapons before assigning new job
            RemoveCurrentWeapons();

            _currentJob = job;
            JobId = job.Id;
            JobName = job.Name;
            JobColorHex = job.ColorHex;

            // Clear synced weapon network IDs
            _currentWeaponNetworkIds.Clear();

            if (IsProxy) return;

            ApplyJobStats();
            ApplyJobModel();
            ApplyJobWeapons();

            Log.Info($"[JobComponent] {GameObject.Name} -> {job.Name}");
        }

        private void ApplyJobStats()
        {
            if (_currentJob == null) return;
            // TODO: Implement health/armor
        }

        private void ApplyJobModel()
        {
            if (_currentJob == null) return;

            if (Components.TryGet<SkinnedModelRenderer>(out var renderer))
            {
                var model = Model.Load(_currentJob.Model);
                if (model != null)
                    renderer.Model = model;
            }
        }

        private void ApplyJobWeapons()
        {
            if (_currentJob == null) return;

            // Ensure WeaponManager is initialized
            var _ = WeaponManager.AllWeapons;

            var weapons = WeaponManager.GetWeaponsAvailableForJob(_currentJob);
            if (weapons.Count == 0)
            {
                Log.Info($"[JobComponent] Aucune arme définie pour le job {_currentJob.Name}");
                return;
            }

            foreach (var weaponDef in weapons)
            {
                GiveWeapon(weaponDef);
            }

            // Sync weapon network IDs to clients
            UpdateSyncedWeaponIds();

            Log.Info($"[JobComponent] {weapons.Count} arme(s) donnée(s) pour le job {_currentJob.Name}");
        }

        private void GiveWeapon(WeaponDefinition weaponDef)
        {
            try
            {
                // Create a visual weapon representation as a child GameObject
                // This is for visual representation only - actual weapon functionality would be a separate system
                var weapon = new GameObject();

                // Add model renderer for the weapon
                var renderer = weapon.Components.GetOrCreate<ModelRenderer>();

                // Load the weapon model
                var model = Model.Load(weaponDef.Model);
                if (model != null)
                {
                    renderer.Model = model;
                    Log.Info($"[JobComponent] Loaded model for weapon: {weaponDef.Name} ({weaponDef.Model})");
                }
                else
                {
                    Log.Warning($"[JobComponent] Could not load model for weapon: {weaponDef.Name} ({weaponDef.Model}) - using fallback");
                    // Keep the weapon object but without a model (invisible but tracked)
                }

                // Parent the weapon to the player (attach to hand or keep in inventory)
                // Using SetParent with worldPositionStays=true keeps the weapon at world position
                // We'll position it relative to the player
                weapon.SetParent(GameObject, true);
                weapon.LocalPosition = Vector3.Zero;
                weapon.LocalRotation = Rotation.Identity;

                // Networking is automatic for GameObjects in the scene
                // The weapon will be networked because it's a child of the player GameObject

                // Track the weapon for cleanup and networking
                _currentWeapons.Add(weapon);

                Log.Info($"[JobComponent] Arme donnée (visual): {weaponDef.Name} - Network ID: {weapon.Id}");
            }
            catch (Exception ex)
            {
                Log.Error($"[JobComponent] Erreur lors de la création de l'arme {weaponDef.Name}: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates the synced list of weapon network IDs for networking
        /// </summary>
        private void UpdateSyncedWeaponIds()
        {
            _currentWeaponNetworkIds.Clear();
            foreach (var weapon in _currentWeapons)
            {
                if (weapon.IsValid() && weapon.Network.Active)
                {
                    _currentWeaponNetworkIds.Add(weapon.Id);
                }
            }
        }

        private void RemoveCurrentWeapons()
        {
            // Remove tracked weapons first
            foreach (var weapon in _currentWeapons)
            {
                if (weapon.IsValid())
                {
                    weapon.Destroy();
                }
            }
            _currentWeapons.Clear();

            // Clear synced weapon IDs
            _currentWeaponNetworkIds.Clear();
        }

        protected override void OnDestroy()
        {
            RemoveCurrentWeapons();

            if (Network.Owner != null)
                JobManager.RemovePlayer(Network.Owner);
        }

        /// <summary>
        /// Gets the current weapons for external systems (e.g., UI, save systems)
        /// </summary>
        public IReadOnlyList<GameObject> GetCurrentWeapons() => _currentWeapons.AsReadOnly();
    }
}