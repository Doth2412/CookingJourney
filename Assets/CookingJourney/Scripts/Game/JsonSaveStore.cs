using System;
using System.IO;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Keeps one save as a JSON file in the user's data folder.</summary>
    public sealed class JsonSaveStore : ISaveStore
    {
        private readonly string path;

        public JsonSaveStore(string path) => this.path = path;

        public static JsonSaveStore Default => new JsonSaveStore(Path.Combine(Application.persistentDataPath, "save.json"));

        public SaveData Load()
        {
            if (!File.Exists(path)) return null;
            try
            {
                var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
                return data != null && data.Version == SaveData.CurrentVersion ? data : null;
            }
            catch (Exception error) when (error is IOException || error is ArgumentException)
            {
                Debug.LogWarning($"Could not read the save, starting over: {error.Message}");
                return null;
            }
        }

        /// <summary>Writes to a second file first, so a crash cannot destroy the old save.</summary>
        public void Save(SaveData data)
        {
            string temporary = path + ".tmp";
            File.WriteAllText(temporary, JsonUtility.ToJson(data, true));
            if (File.Exists(path)) File.Replace(temporary, path, null);
            else File.Move(temporary, path);
        }

        public void Delete() => File.Delete(path);
    }
}
