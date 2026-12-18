#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Sandbox;

namespace Valorprojectrp_ww2.Player
{
    public static class CharacterManager
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        // Cache: SteamId -> List<CharacterData>
        private static readonly Dictionary<string, List<CharacterData>> _charactersBySteamId = new();
        private static readonly object _lock = new();

        /// <summary>
        /// Loads all characters for the given Steam ID from disk.
        /// If the file doesn't exist, returns an empty list.
        /// </summary>
        public static List<CharacterData> LoadCharactersForSteamId(string steamId)
        {
            if (string.IsNullOrEmpty(steamId))
                return new List<CharacterData>();

            lock (_lock)
            {
                if (_charactersBySteamId.TryGetValue(steamId, out var cached))
                    return new List<CharacterData>(cached); // Return a copy to avoid external modification

                var fileName = $"characters_{steamId}.json";

                if (!FileSystem.Data.FileExists(fileName))
                {
                    _charactersBySteamId[steamId] = new List<CharacterData>();
                    return new List<CharacterData>();
                }

                try
                {
                    var json = FileSystem.Data.ReadAllText(fileName);
                    var characters = JsonSerializer.Deserialize<List<CharacterData>>(json, _jsonOptions)
                                   ?? new List<CharacterData>();

                    // Ensure each character has the correct SteamId (in case of tampering)
                    foreach (var character in characters)
                    {
                        character.SteamId = steamId;
                    }

                    _charactersBySteamId[steamId] = characters;
                    return new List<CharacterData>(characters);
                }
                catch (Exception ex)
                {
                    Log.Error($"[CharacterManager] Failed to load characters for SteamID {steamId}: {ex.Message}");
                    _charactersBySteamId[steamId] = new List<CharacterData>();
                    return new List<CharacterData>();
                }
            }
        }

        /// <summary>
        /// Saves the characters for the given Steam ID to disk.
        /// </summary>
        public static void SaveCharactersForSteamId(string steamId, List<CharacterData> characters)
        {
            if (string.IsNullOrEmpty(steamId))
                return;

            lock (_lock)
            {
                // Update the SteamId on each character to ensure consistency
                foreach (var character in characters)
                {
                    character.SteamId = steamId;
                }

                _charactersBySteamId[steamId] = new List<CharacterData>(characters); // Store a copy

                var fileName = $"characters_{steamId}.json";

                try
                {
                    var json = JsonSerializer.Serialize(characters, _jsonOptions);
                    FileSystem.Data.WriteAllText(fileName, json);
                }
                catch (Exception ex)
                {
                    Log.Error($"[CharacterManager] Failed to save characters for SteamID {steamId}: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Adds a new character for the given Steam ID and saves to disk.
        /// </summary>
        public static CharacterData CreateCharacter(string steamId, CharacterData character)
        {
            if (string.IsNullOrEmpty(steamId))
                throw new ArgumentException("Steam ID cannot be null or empty.", nameof(steamId));

            if (character == null)
                throw new ArgumentNullException(nameof(character));

            // Ensure the character has the correct SteamId
            character.SteamId = steamId;
            // If Id is empty, generate a new GUID
            if (string.IsNullOrEmpty(character.Id))
                character.Id = Guid.NewGuid().ToString();

            // Update JobId based on current faction/division/rank
            character.UpdateJobId();

            var characters = LoadCharactersForSteamId(steamId);
            characters.Add(character);
            SaveCharactersForSteamId(steamId, characters);

            return character;
        }

        /// <summary>
        /// Updates an existing character for the given Steam ID and saves to disk.
        /// </summary>
        public static bool UpdateCharacter(string steamId, CharacterData updatedCharacter)
        {
            if (string.IsNullOrEmpty(steamId))
                return false;

            if (updatedCharacter == null)
                return false;

            lock (_lock)
            {
                if (!_charactersBySteamId.TryGetValue(steamId, out var characters))
                    return false;

                var index = characters.FindIndex(c => c.Id == updatedCharacter.Id);
                if (index == -1)
                    return false;

                // Ensure SteamId consistency
                updatedCharacter.SteamId = steamId;
                // Update JobId based on current faction/division/rank
                updatedCharacter.UpdateJobId();

                characters[index] = updatedCharacter;
                SaveCharactersForSteamId(steamId, characters);
                return true;
            }
        }

        /// <summary>
        /// Deletes a character by its ID for the given Steam ID and saves to disk.
        /// </summary>
        public static bool DeleteCharacter(string steamId, string characterId)
        {
            if (string.IsNullOrEmpty(steamId) || string.IsNullOrEmpty(characterId))
                return false;

            lock (_lock)
            {
                if (!_charactersBySteamId.TryGetValue(steamId, out var characters))
                    return false;

                var index = characters.FindIndex(c => c.Id == characterId);
                if (index == -1)
                    return false;

                characters.RemoveAt(index);
                SaveCharactersForSteamId(steamId, characters);
                return true;
            }
        }

        /// <summary>
        /// Gets a character by its ID for the given Steam ID.
        /// Returns null if not found.
        /// </summary>
        public static CharacterData? GetCharacter(string steamId, string characterId)
        {
            if (string.IsNullOrEmpty(steamId) || string.IsNullOrEmpty(characterId))
                return null;

            var characters = LoadCharactersForSteamId(steamId);
            return characters.FirstOrDefault(c => c.Id == characterId);
        }

        /// <summary>
        /// Gets all characters for the given Steam ID.
        /// </summary>
        public static IReadOnlyList<CharacterData> GetAllCharacters(string steamId)
        {
            if (string.IsNullOrEmpty(steamId))
                return Array.Empty<CharacterData>();

            return LoadCharactersForSteamId(steamId);
        }

        /// <summary>
        /// Clears the internal cache (useful for testing or when changing data directories).
        /// </summary>
        public static void ClearCache()
        {
            lock (_lock)
            {
                _charactersBySteamId.Clear();
            }
        }
    }
}