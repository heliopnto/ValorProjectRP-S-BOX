#nullable enable
using System;
using System.Text.Json.Serialization;
using Sandbox;
using Valorprojectrp_ww2.Jobs;

namespace Valorprojectrp_ww2.Weapons
{
    /// <summary>
    /// Weapon category enumeration for type safety
    /// </summary>
    public enum WeaponCategory
    {
        Primary,
        Secondary,
        Melee,
        Grenade,
        Equipment
    }

    /// <summary>
    /// Represents a weapon definition in the WW2RP server
    /// </summary>
    public class WeaponDefinition
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = System.Guid.NewGuid().ToString();

        [JsonPropertyName("name")]
        public string Name { get; set; } = "Weapon";

        [JsonPropertyName("description")]
        public string Description { get; set; } = "";

        [JsonPropertyName("category")]
        public WeaponCategory Category { get; set; } = WeaponCategory.Primary;

        [JsonPropertyName("model")]
        public string Model { get; set; } = "models/weapons/weapon.vmdl";

        [JsonPropertyName("icon")]
        public string Icon { get; set; } = "🔫";

        [JsonPropertyName("colorHex")]
        public string ColorHex { get; set; } = "#CCCCCC";

        [JsonPropertyName("damage")]
        public int Damage { get; set; } = 25;

        [JsonPropertyName("fireRate")]
        public float FireRate { get; set; } = 600f; // Rounds per minute

        [JsonPropertyName("magazineSize")]
        public int MagazineSize { get; set; } = 30;

        [JsonPropertyName("maxAmmo")]
        public int MaxAmmo { get; set; } = 120;

        [JsonPropertyName("reloadTime")]
        public float ReloadTime { get; set; } = 2.5f; // Seconds

        [JsonPropertyName("weight")]
        public float Weight { get; set; } = 3.5f; // Kilograms

        [JsonPropertyName("className")]
        public string ClassName { get; set; } = "weapon_base";

        [JsonIgnore]
        public Color Color => Color.Parse(ColorHex) ?? Color.White;

        /// <summary>
        /// Checks if this weapon is available for a specific job
        /// </summary>
        /// <param name="jobDefinition">The job to check availability for</param>
        /// <returns>True if the weapon is available for the job</returns>
        public bool IsAvailableForJob(JobDefinition jobDefinition)
        {
            if (jobDefinition == null) return false;

            // Check if the weapon ID is in the job's allowed weapons list
            if (jobDefinition.Weapons != null && jobDefinition.Weapons.Count > 0)
            {
                return jobDefinition.Weapons.Contains(Id);
            }

            // If the job has no weapon restrictions, allow all weapons
            return true;
        }

        /// <summary>
        /// Gets the weapon class name for entity spawning
        /// </summary>
        /// <returns>The class name used to spawn this weapon entity</returns>
        public string GetWeaponClassName()
        {
            return !string.IsNullOrEmpty(ClassName) ? ClassName : Id;
        }

        /// <summary>
        /// Gets the fire rate in seconds between shots
        /// </summary>
        /// <returns>Time in seconds between shots</returns>
        public float GetFireInterval()
        {
            if (FireRate <= 0) return 0.1f;
            return 60f / FireRate;
        }

        /// <summary>
        /// Creates a copy of this weapon definition with a new ID
        /// </summary>
        /// <returns>A new WeaponDefinition instance</returns>
        public WeaponDefinition Clone()
        {
            return new WeaponDefinition
            {
                Id = System.Guid.NewGuid().ToString(),
                Name = Name,
                Description = Description,
                Category = Category,
                Model = Model,
                Icon = Icon,
                ColorHex = ColorHex,
                Damage = Damage,
                FireRate = FireRate,
                MagazineSize = MagazineSize,
                MaxAmmo = MaxAmmo,
                ReloadTime = ReloadTime,
                Weight = Weight,
                ClassName = ClassName
            };
        }
    }
}