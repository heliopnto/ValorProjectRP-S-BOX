#nullable enable
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Sandbox;
using Valorprojectrp_ww2.Jobs;

namespace Valorprojectrp_ww2.Weapons
{
    public static class WeaponManager
    {
        private static Dictionary<string, WeaponDefinition> _weapons = new();
        private static bool _initialized = false;
        private static readonly object _lock = new();

        public static IReadOnlyDictionary<string, WeaponDefinition> AllWeapons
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

                return _weapons;
            }
        }

        public static void Initialize()
        {
            Log.Info("[WeaponManager] Initialize called");

            // Try to load weapons from JSON configuration files first
            bool loadedFromJsonConfigs = false;
            try
            {
                var weaponsFolder = "Configs/Weapons";
                if (FileSystem.Data.DirectoryExists(weaponsFolder))
                {
                    foreach (var file in FileSystem.Data.FindFile(weaponsFolder, "*.json", true))
                    {
                        try
                        {
                            var json = FileSystem.Data.ReadAllText(file);
                            var weapon = JsonSerializer.Deserialize<WeaponDefinition>(json);
                            if (weapon != null)
                            {
                                RegisterWeapon(weapon);
                                loadedFromJsonConfigs = true;
                                Log.Info($"[WeaponManager] Loaded weapon from {file}: {weapon.Name}");
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Warning($"[WeaponManager] Erreur lors du chargement de l'arme depuis {file}: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"[WeaponManager] Erreur lors du chargement des armes depuis les configs JSON: {ex.Message}");
            }

            // Then try to load from the legacy weapons.json file
            bool loadedFromLegacyFile = false;
            try
            {
                if (FileSystem.Data.FileExists("weapons.json"))
                {
                    LoadWeaponsFromFile();
                    if (_weapons.Count > 0)
                    {
                        loadedFromLegacyFile = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"[WeaponManager] Erreur lors du chargement des armes depuis weapons.json: {ex.Message}");
            }

            // If no weapons were loaded from either source, create default weapons
            if ((!loadedFromJsonConfigs || _weapons.Count == 0) && (!loadedFromLegacyFile || _weapons.Count == 0))
            {
                CreateDefaultWeapons();
            }

            Log.Info($"[WeaponManager] {_weapons.Count} armes chargées");
            _initialized = true;
        }

        public static void RegisterWeapon(WeaponDefinition weapon)
        {
            if (_weapons.ContainsKey(weapon.Id))
            {
                Log.Warning($"[WeaponManager] Arme {weapon.Name} existe déjà");
            }

            _weapons[weapon.Id] = weapon;
            SaveWeaponsToFile();
        }

        public static void UnregisterWeapon(string weaponId)
        {
            if (_weapons.Remove(weaponId))
            {
                SaveWeaponsToFile();
            }
        }

        public static WeaponDefinition? GetWeapon(string weaponId)
            => _weapons.GetValueOrDefault(weaponId);

        public static List<WeaponDefinition> GetWeaponsByCategory(WeaponCategory category)
            => _weapons.Values.Where(w => w.Category == category).ToList();

        public static List<WeaponDefinition> GetWeaponsAvailableForJob(JobDefinition jobDefinition)
        {
            if (jobDefinition == null) return new List<WeaponDefinition>();

            return _weapons.Values.Where(w => w.IsAvailableForJob(jobDefinition)).ToList();
        }

        public static List<WeaponDefinition> GetWeaponsByCategoryForJob(JobDefinition jobDefinition, WeaponCategory category)
        {
            if (jobDefinition == null) return new List<WeaponDefinition>();

            return _weapons.Values
                .Where(w => w.Category == category && w.IsAvailableForJob(jobDefinition))
                .ToList();
        }

        private static void SaveWeaponsToFile()
        {
            if (!Networking.IsHost) return;

            var json = JsonSerializer.Serialize(_weapons.Values.ToList(), new JsonSerializerOptions
            {
                WriteIndented = true
            });

            FileSystem.Data.WriteAllText("weapons.json", json);
        }

        private static void LoadWeaponsFromFile()
        {
            if (!FileSystem.Data.FileExists("weapons.json")) return;

            var json = FileSystem.Data.ReadAllText("weapons.json");
            var weapons = JsonSerializer.Deserialize<List<WeaponDefinition>>(json);

            if (weapons != null)
            {
                foreach (var weapon in weapons)
                    _weapons[weapon.Id] = weapon;
            }
        }

        private static void CreateDefaultWeapons()
        {
            if (_weapons.Count > 0) return;

            // US Weapons
            RegisterWeapon(new WeaponDefinition
            {
                Id = "m1_garand",
                Name = "M1 Garand",
                Description = "Semi-automatic rifle, standard issue for US infantry",
                Category = WeaponCategory.Primary,
                Model = "models/weapons/w_m1garand.vmdl",
                Icon = "🔫",
                ColorHex = "#4A5D4E",
                Damage = 45,
                FireRate = 300f,
                MagazineSize = 8,
                MaxAmmo = 80,
                ReloadTime = 2.5f,
                Weight = 4.3f,
                ClassName = "weapon_m1garand"
            });

            RegisterWeapon(new WeaponDefinition
            {
                Id = "m1_carbine",
                Name = "M1 Carbine",
                Description = "Lightweight semi-automatic carbine",
                Category = WeaponCategory.Primary,
                Model = "models/weapons/w_m1carbine.vmdl",
                Icon = "🔫",
                ColorHex = "#4A5D4E",
                Damage = 35,
                FireRate = 450f,
                MagazineSize = 15,
                MaxAmmo = 90,
                ReloadTime = 2.0f,
                Weight = 2.4f,
                ClassName = "weapon_m1carbine"
            });

            RegisterWeapon(new WeaponDefinition
            {
                Id = "thompson_m1a1",
                Name = "Thompson M1A1",
                Description = "American submachine gun, .45 ACP",
                Category = WeaponCategory.Primary,
                Model = "models/weapons/w_thompson.vmdl",
                Icon = "🔫",
                ColorHex = "#4A5D4E",
                Damage = 30,
                FireRate = 700f,
                MagazineSize = 30,
                MaxAmmo = 120,
                ReloadTime = 2.8f,
                Weight = 4.9f,
                ClassName = "weapon_thompson"
            });

            RegisterWeapon(new WeaponDefinition
            {
                Id = "browning_m1919",
                Name = "Browning M1919",
                Description = "American medium machine gun, .30-06",
                Category = WeaponCategory.Primary,
                Model = "models/weapons/w_m1919.vmdl",
                Icon = "🔫",
                ColorHex = "#4A5D4E",
                Damage = 50,
                FireRate = 500f,
                MagazineSize = 250,
                MaxAmmo = 500,
                ReloadTime = 5.0f,
                Weight = 14.0f,
                ClassName = "weapon_m1919"
            });

            // German Weapons
            RegisterWeapon(new WeaponDefinition
            {
                Id = "kar98k",
                Name = "Kar98k",
                Description = "Bolt-action rifle, standard issue for German infantry",
                Category = WeaponCategory.Primary,
                Model = "models/weapons/w_kar98k.vmdl",
                Icon = "🔫",
                ColorHex = "#8B0000",
                Damage = 60,
                FireRate = 30f,
                MagazineSize = 5,
                MaxAmmo = 50,
                ReloadTime = 3.0f,
                Weight = 3.9f,
                ClassName = "weapon_kar98k"
            });

            RegisterWeapon(new WeaponDefinition
            {
                Id = "mp40",
                Name = "MP40",
                Description = "German submachine gun, 9mm",
                Category = WeaponCategory.Primary,
                Model = "models/weapons/w_mp40.vmdl",
                Icon = "🔫",
                ColorHex = "#8B0000",
                Damage = 25,
                FireRate = 500f,
                MagazineSize = 32,
                MaxAmmo = 128,
                ReloadTime = 2.5f,
                Weight = 4.0f,
                ClassName = "weapon_mp40"
            });

            RegisterWeapon(new WeaponDefinition
            {
                Id = "stg44",
                Name = "StG 44",
                Description = "German assault rifle, 7.92x33mm Kurz",
                Category = WeaponCategory.Primary,
                Model = "models/weapons/w_stg44.vmdl",
                Icon = "🔫",
                ColorHex = "#8B0000",
                Damage = 35,
                FireRate = 500f,
                MagazineSize = 30,
                MaxAmmo = 120,
                ReloadTime = 2.8f,
                Weight = 5.2f,
                ClassName = "weapon_stg44"
            });

            RegisterWeapon(new WeaponDefinition
            {
                Id = "mg42",
                Name = "MG42",
                Description = "German general-purpose machine gun",
                Category = WeaponCategory.Primary,
                Model = "models/weapons/w_mg42.vmdl",
                Icon = "🔫",
                ColorHex = "#8B0000",
                Damage = 45,
                FireRate = 1200f,
                MagazineSize = 50,
                MaxAmmo = 250,
                ReloadTime = 4.0f,
                Weight = 11.6f,
                ClassName = "weapon_mg42"
            });

            // Sidearms
            RegisterWeapon(new WeaponDefinition
            {
                Id = "m1911",
                Name = "M1911",
                Description = "US standard issue semi-automatic pistol, .45 ACP",
                Category = WeaponCategory.Secondary,
                Model = "models/weapons/w_m1911.vmdl",
                Icon = "🔫",
                ColorHex = "#4A5D4E",
                Damage = 30,
                FireRate = 250f,
                MagazineSize = 7,
                MaxAmmo = 35,
                ReloadTime = 1.8f,
                Weight = 1.1f,
                ClassName = "weapon_m1911"
            });

            RegisterWeapon(new WeaponDefinition
            {
                Id = "luger_p08",
                Name = "Luger P08",
                Description = "German semi-automatic pistol, 9mm",
                Category = WeaponCategory.Secondary,
                Model = "models/weapons/w_luger.vmdl",
                Icon = "🔫",
                ColorHex = "#8B0000",
                Damage = 28,
                FireRate = 250f,
                MagazineSize = 8,
                MaxAmmo = 40,
                ReloadTime = 2.0f,
                Weight = 0.9f,
                ClassName = "weapon_luger"
            });

            RegisterWeapon(new WeaponDefinition
            {
                Id = "walther_p38",
                Name = "Walther P38",
                Description = "German semi-automatic pistol, 9mm",
                Category = WeaponCategory.Secondary,
                Model = "models/weapons/w_p38.vmdl",
                Icon = "🔫",
                ColorHex = "#8B0000",
                Damage = 28,
                FireRate = 250f,
                MagazineSize = 8,
                MaxAmmo = 40,
                ReloadTime = 1.8f,
                Weight = 0.9f,
                ClassName = "weapon_p38"
            });

            // Melee
            RegisterWeapon(new WeaponDefinition
            {
                Id = "m1918_bayonet",
                Name = "M1918 Bayonet",
                Description = "US bayonet for M1 Garand",
                Category = WeaponCategory.Melee,
                Model = "models/weapons/w_bayonet_us.vmdl",
                Icon = "🔪",
                ColorHex = "#4A5D4E",
                Damage = 75,
                FireRate = 60f,
                MagazineSize = 1,
                MaxAmmo = 1,
                ReloadTime = 0f,
                Weight = 0.5f,
                ClassName = "weapon_bayonet_us"
            });

            RegisterWeapon(new WeaponDefinition
            {
                Id = "k98_bayonet",
                Name = "K98 Bayonet",
                Description = "German bayonet for Kar98k",
                Category = WeaponCategory.Melee,
                Model = "models/weapons/w_bayonet_ger.vmdl",
                Icon = "🔪",
                ColorHex = "#8B0000",
                Damage = 75,
                FireRate = 60f,
                MagazineSize = 1,
                MaxAmmo = 1,
                ReloadTime = 0f,
                Weight = 0.5f,
                ClassName = "weapon_bayonet_ger"
            });

            // Grenades
            RegisterWeapon(new WeaponDefinition
            {
                Id = "mk2_grenade",
                Name = "Mk 2 Grenade",
                Description = "US fragmentation grenade (pineapple)",
                Category = WeaponCategory.Grenade,
                Model = "models/weapons/w_mk2.vmdl",
                Icon = "💣",
                ColorHex = "#4A5D4E",
                Damage = 150,
                FireRate = 10f,
                MagazineSize = 1,
                MaxAmmo = 4,
                ReloadTime = 0f,
                Weight = 0.6f,
                ClassName = "weapon_mk2"
            });

            RegisterWeapon(new WeaponDefinition
            {
                Id = "stielhandgranate",
                Name = "Stielhandgranate",
                Description = "German stick grenade",
                Category = WeaponCategory.Grenade,
                Model = "models/weapons/w_stickgrenade.vmdl",
                Icon = "💣",
                ColorHex = "#8B0000",
                Damage = 150,
                FireRate = 10f,
                MagazineSize = 1,
                MaxAmmo = 4,
                ReloadTime = 0f,
                Weight = 0.6f,
                ClassName = "weapon_stickgrenade"
            });

            // Equipment
            RegisterWeapon(new WeaponDefinition
            {
                Id = "bandage",
                Name = "Bandage",
                Description = "Medical bandage for healing",
                Category = WeaponCategory.Equipment,
                Model = "models/items/bandage.vmdl",
                Icon = "🩹",
                ColorHex = "#FFFFFF",
                Damage = 0,
                FireRate = 0f,
                MagazineSize = 1,
                MaxAmmo = 4,
                ReloadTime = 0f,
                Weight = 0.1f,
                ClassName = "weapon_bandage"
            });

            RegisterWeapon(new WeaponDefinition
            {
                Id = "medkit",
                Name = "Medkit",
                Description = "Medical kit for full healing",
                Category = WeaponCategory.Equipment,
                Model = "models/items/medkit.vmdl",
                Icon = "🩹",
                ColorHex = "#FFFFFF",
                Damage = 0,
                FireRate = 0f,
                MagazineSize = 1,
                MaxAmmo = 2,
                ReloadTime = 0f,
                Weight = 1.5f,
                ClassName = "weapon_medkit"
            });

            RegisterWeapon(new WeaponDefinition
            {
                Id = "ammo_crate",
                Name = "Ammo Crate",
                Description = "Resupply ammunition for nearby allies",
                Category = WeaponCategory.Equipment,
                Model = "models/items/ammo_crate.vmdl",
                Icon = "📦",
                ColorHex = "#FFD700",
                Damage = 0,
                FireRate = 0f,
                MagazineSize = 1,
                MaxAmmo = 1,
                ReloadTime = 0f,
                Weight = 15.0f,
                ClassName = "weapon_ammocrate"
            });

            Log.Info("Armes par défaut WW2 créées !");
        }
    }
}