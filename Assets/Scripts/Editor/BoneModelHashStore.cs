using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEngine;

namespace AnatomiVR.Editor
{
    /// <summary>
    /// Remembers the SHA-256 of each bone model (FBX/OBJ) its prefab was last built from, so the import
    /// dialog only appears when a model's content really changed (not when a fresh clone, a Library
    /// re-import or a "Reimport" touches it). Stored per machine in Library/AnatomiVR/BoneModelHashes.json,
    /// which is never committed.
    /// </summary>
    public static class BoneModelHashStore
    {
        [Serializable]
        private class Entry
        {
            public string modelPath;
            public string sha256;
        }

        [Serializable]
        private class Store
        {
            public List<Entry> entries = new List<Entry>();
        }

        private static Dictionary<string, string> _cache;

        private static string StoreFile =>
            Path.Combine(AnatomyVRSettings.ProjectRoot, "Library", "AnatomiVR", "BoneModelHashes.json");

        /// <summary>SHA-256 of the model file as lowercase hex, or null if the file cannot be read.</summary>
        public static string ComputeHash(string modelAssetPath)
        {
            string full = Path.Combine(AnatomyVRSettings.ProjectRoot, modelAssetPath);
            if (!File.Exists(full))
                return null;

            try
            {
                using (var sha = SHA256.Create())
                using (var stream = File.OpenRead(full))
                    return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty).ToLowerInvariant();
            }
            catch (IOException e)
            {
                Debug.LogWarning($"[BoneModelHashStore] {modelAssetPath}: {e.Message}");
                return null;
            }
        }

        /// <summary>The hash recorded for this model, or null when there is no record yet.</summary>
        public static string GetRecordedHash(string modelAssetPath)
        {
            return Load().TryGetValue(modelAssetPath, out string hash) ? hash : null;
        }

        /// <summary>Records the model's current content hash (call after its prefab was built).</summary>
        public static void Record(string modelAssetPath)
        {
            string hash = ComputeHash(modelAssetPath);
            if (hash == null)
                return;

            Dictionary<string, string> map = Load();
            if (map.TryGetValue(modelAssetPath, out string old) && old == hash)
                return;

            map[modelAssetPath] = hash;
            Save(map);
        }

        private static Dictionary<string, string> Load()
        {
            if (_cache != null)
                return _cache;

            _cache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (!File.Exists(StoreFile))
                return _cache;

            try
            {
                Store store = JsonUtility.FromJson<Store>(File.ReadAllText(StoreFile));
                if (store?.entries != null)
                    foreach (Entry e in store.entries)
                        if (!string.IsNullOrEmpty(e.modelPath) && !string.IsNullOrEmpty(e.sha256))
                            _cache[e.modelPath] = e.sha256;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[BoneModelHashStore] {StoreFile} okunamadı / could not be read: {e.Message}");
            }
            return _cache;
        }

        private static void Save(Dictionary<string, string> map)
        {
            var store = new Store();
            foreach (KeyValuePair<string, string> kv in map)
                store.entries.Add(new Entry { modelPath = kv.Key, sha256 = kv.Value });
            store.entries.Sort((a, b) => string.CompareOrdinal(a.modelPath, b.modelPath));

            Directory.CreateDirectory(Path.GetDirectoryName(StoreFile));
            File.WriteAllText(StoreFile, JsonUtility.ToJson(store, true));
        }
    }
}
