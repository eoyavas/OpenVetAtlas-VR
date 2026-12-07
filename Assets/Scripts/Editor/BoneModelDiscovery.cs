// ============================================================================
// BoneModelDiscovery.cs
// Location: Assets/Scripts/Editor/BoneModelDiscovery.cs
//
// Discovers bone models from the naming convention
//     Assets/Models/Bones/{Animal}_{BoneStem}.fbx | .obj
//     Animal   = Dog | Horse | Cow | Pig   (exact case)
//     BoneStem = PascalCase, ASCII letters/digits, no spaces or hyphens;
//                optional region qualifier: {Qualifier}_{Bone} (e.g. Pelvini_Phalanx)
//
// The first letter of every stem segment is upper-cased to form the key, so the
// legacy files Dog_humerus.fbx / Dog_scapula.fbx / Dog_ulna.fbx keep their
// existing keys Dog_Humerus / Dog_Scapula / Dog_Ulna. When both .fbx and .obj
// exist for the same key, the .fbx wins (it can carry Blender Pin_* empties).
// ============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace AnatomiVR.Editor
{
    public static class BoneModelDiscovery
    {
        public const string BonesFolder       = "Assets/Models/Bones";
        public const string BoneMaterialsDir  = "Assets/Materials/Bones";
        public const string DefaultMaterial   = BoneMaterialsDir + "/Bone_Default_Unlit.mat";
        public const string BonePrefabsFolder = "Assets/Prefabs/Bones";

        private static readonly Regex StemRegex = new Regex(
            @"^[A-Za-z][A-Za-z0-9]*(_[A-Za-z][A-Za-z0-9]*)?$", RegexOptions.Compiled);

        public sealed class BoneModel
        {
            public string AnimalCode;
            public string Stem;          // normalized (first letter of each segment upper-case)
            public string Key;           // {AnimalCode}_{Stem}
            public string ModelPath;     // asset path of the .fbx/.obj
            public string MaterialPath;  // {Key}_Unlit.mat if present, else Bone_Default_Unlit.mat
            public string PrefabPath => $"{BonePrefabsFolder}/{Key}.prefab";
        }

        /// <summary>
        /// Parses "{Animal}_{BoneStem}" (file name without extension).
        /// Returns false with a bilingual error message when the name does not follow the convention.
        /// </summary>
        public static bool TryParseFileName(string fileNameWithoutExtension, out string animalCode, out string stem, out string error)
        {
            animalCode = null;
            stem = null;
            error = null;

            string name = fileNameWithoutExtension ?? string.Empty;
            int sep = name.IndexOf('_');
            if (sep <= 0 || sep == name.Length - 1)
            {
                error = $"'{name}': ad '{{Hayvan}}_{{Kemik}}' biçiminde olmalı / name must be '{{Animal}}_{{Bone}}' (e.g. Dog_Femur).";
                return false;
            }

            string animalPart = name.Substring(0, sep);
            string stemPart = name.Substring(sep + 1);

            if (!BoneCatalog.Animals.Any(a => a.Code == animalPart))
            {
                string allowed = string.Join(", ", BoneCatalog.Animals.Select(a => a.Code));
                error = $"'{name}': hayvan kodu geçersiz / invalid animal code '{animalPart}' (allowed: {allowed}).";
                return false;
            }

            if (!StemRegex.IsMatch(stemPart))
            {
                error = $"'{name}': kemik adı yalnızca harf/rakam içermeli, çok kelimeli adlar PascalCase yazılmalı / " +
                        $"bone name must be ASCII letters/digits, multi-word names in PascalCase (e.g. Dog_OsPenis).";
                return false;
            }

            animalCode = animalPart;
            stem = NormalizeStem(stemPart);
            return true;
        }

        /// <summary>Upper-cases the first letter of every '_' segment: "pelvini_phalanx" → "Pelvini_Phalanx".</summary>
        public static string NormalizeStem(string stem)
        {
            if (string.IsNullOrEmpty(stem)) return stem;
            return string.Join("_", stem.Split('_').Select(s =>
                s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s.Substring(1)));
        }

        /// <summary>Scans Assets/Models/Bones (top level only) and returns one model per key, ordered by key.</summary>
        public static List<BoneModel> DiscoverModels(List<string> problems = null)
        {
            var result = new List<BoneModel>();
            string fullDir = Path.Combine(AnatomyVRSettings.ProjectRoot, BonesFolder);
            if (!Directory.Exists(fullDir))
                return result;

            var files = Directory.GetFiles(fullDir)
                .Where(f => f.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".obj", StringComparison.OrdinalIgnoreCase))
                .Select(Path.GetFileName)
                .OrderBy(f => f, StringComparer.Ordinal)
                .ToList();

            var byKey = new Dictionary<string, BoneModel>(StringComparer.OrdinalIgnoreCase);
            foreach (string file in files)
            {
                string nameNoExt = Path.GetFileNameWithoutExtension(file);
                if (!TryParseFileName(nameNoExt, out string animal, out string stem, out string error))
                {
                    problems?.Add(error);
                    continue;
                }

                string key = BoneCatalog.MakeKey(animal, stem);
                string assetPath = $"{BonesFolder}/{file}";
                bool isFbx = file.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase);

                if (byKey.TryGetValue(key, out BoneModel existing))
                {
                    bool existingIsFbx = existing.ModelPath.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase);
                    if (isFbx && !existingIsFbx)
                    {
                        existing.ModelPath = assetPath;
                    }
                    else if (isFbx == existingIsFbx)
                    {
                        problems?.Add($"'{key}': birden fazla model / more than one model ({existing.ModelPath}, {assetPath}); first one is used.");
                    }
                    continue;
                }

                byKey[key] = new BoneModel
                {
                    AnimalCode = animal,
                    Stem = stem,
                    Key = key,
                    ModelPath = assetPath,
                    MaterialPath = ResolveMaterialPath(key)
                };
            }

            result.AddRange(byKey.Values.OrderBy(b => b.Key, StringComparer.Ordinal));
            return result;
        }

        /// <summary>Asset path of the model for a key (case-insensitive file match), or null.</summary>
        public static string FindModelPathForKey(string key)
        {
            return DiscoverModels()
                .FirstOrDefault(m => string.Equals(m.Key, key, StringComparison.OrdinalIgnoreCase))
                ?.ModelPath;
        }

        public static string ResolveMaterialPath(string key)
        {
            string specific = $"{BoneMaterialsDir}/{key}_Unlit.mat";
            return File.Exists(Path.Combine(AnatomyVRSettings.ProjectRoot, specific)) ? specific : DefaultMaterial;
        }

        // ───────────────────────── Validation report ─────────────────────────

        private const string ValidateMenuPath = "Tools/Anatomi VR/Kemik Kataloğunu Doğrula (Validate Bone Catalog)";

        /// <summary>
        /// Logs every discovered bone (key, model, material, prefab, menu region) and every naming
        /// problem. Read-only: writes no assets. Also usable in batch mode via -executeMethod.
        /// </summary>
        [MenuItem(ValidateMenuPath, priority = 30)]
        public static void LogCatalogReport()
        {
            var problems = new List<string>();
            List<BoneModel> models = DiscoverModels(problems);
            BoneCatalog.GetMergedRegions(problems);

            var sb = new StringBuilder();
            sb.AppendLine($"[BoneCatalog] {models.Count} kemik modeli bulundu / bone models found in {BonesFolder}:");
            foreach (BoneModel m in models)
            {
                string region = BoneCatalog.FindRegionForStem(m.Stem);
                bool prefabExists = File.Exists(Path.Combine(AnatomyVRSettings.ProjectRoot, m.PrefabPath));
                sb.AppendLine($"  Key={m.Key} | NameTR={BoneCatalog.GetPrefabDisplayName(m.Stem)} | Fbx={m.ModelPath} | Mat={m.MaterialPath} | " +
                              $"Prefab={(prefabExists ? "yes" : "no")} | Region={region ?? "—"}");
                if (region == null)
                {
                    problems.Add($"'{m.Key}': menüde bölgesi yok / has no menu region — use Tools/Anatomi VR/Add New Bone.");
                }
            }

            if (problems.Count == 0)
            {
                sb.AppendLine("[BoneCatalog] Sorun yok / No problems.");
                Debug.Log(sb.ToString());
            }
            else
            {
                sb.AppendLine($"[BoneCatalog] {problems.Count} sorun / problem(s):");
                foreach (string p in problems) sb.AppendLine("  • " + p);
                Debug.LogWarning(sb.ToString());
            }
        }
    }
}
