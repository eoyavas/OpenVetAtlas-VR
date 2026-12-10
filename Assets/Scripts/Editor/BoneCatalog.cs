// ============================================================================
// BoneCatalog.cs
// Location: Assets/Scripts/Editor/BoneCatalog.cs
//
// Single source of truth for the skeletal menu structure used by the editor
// tooling:
//   • Animals          — fixed set of species codes used in file names / keys.
//   • SkeletalTemplate — built-in region → bone list (NAV region names). Every
//                        animal gets the same template; a bone is unlocked in
//                        the menu only when its model exists in
//                        Assets/Models/Bones.
//   • BoneCatalog.asset (Assets/Data/BoneCatalog.asset) — committed, shared
//                        list of EXTRA bones that contributors add with
//                        "Tools/OpenVetAtlas Tools/Add New Bone" (bone stem → region).
//
// Addressable key   = "{AnimalCode}_{BoneStem}"  (e.g. Dog_Humerus).
// Model file name   = "{AnimalCode}_{BoneStem}.fbx|obj" in Assets/Models/Bones.
// Multi-word bones  : BoneStem is written in PascalCase without spaces,
//                     hyphens or diacritics (NAV "Os penis" → Dog_OsPenis.fbx).
//                     A region qualifier is prefixed with '_' only when the
//                     same bone exists in two regions (Dog_Pelvini_Phalanx).
// ============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace AnatomiVR.Editor
{
    public sealed class BoneCatalog : ScriptableObject
    {
        public const string AssetPath = "Assets/Data/BoneCatalog.asset";

        [Serializable]
        public class ExtraBone
        {
            [Tooltip("Key stem, e.g. 'Atlas' or 'OsPenis'. Addressable key = {AnimalCode}_{boneStem}.")]
            public string boneStem;

            [Tooltip("Region display name, one of the built-in NAV regions (e.g. 'Columna Vertebralis').")]
            public string regionName;

            [Tooltip("Menu display name (NAV Latin), e.g. 'Atlas' or 'Os penis'.")]
            public string displayName;

            [Tooltip("Optional sub-group inside the region (e.g. 'Vertebrae cervicales'). Empty = listed directly in the region.")]
            public string groupName;
        }

        [Tooltip("Bones added by contributors in addition to the built-in template.")]
        public List<ExtraBone> extraBones = new List<ExtraBone>();

        // ───────────────────────── Static definitions ─────────────────────────

        public readonly struct AnimalDef
        {
            public readonly string Code;            // file-name / key prefix
            public readonly string DisplayName;     // menu label
            public readonly string MenuAssetPath;   // per-animal MenuData asset
            public readonly string[] SyncFolderNames; // accepted folder names in the optional external sync tree

            public AnimalDef(string code, string displayName, string menuAssetPath, params string[] syncFolderNames)
            {
                Code = code;
                DisplayName = displayName;
                MenuAssetPath = menuAssetPath;
                SyncFolderNames = syncFolderNames;
            }
        }

        public static readonly AnimalDef[] Animals =
        {
            new AnimalDef("Dog",   "Canis",    "Assets/Data/Dog_MenuData.asset",   "Canis"),
            // "Equide" is accepted only as a legacy folder name of the optional external sync tree.
            new AnimalDef("Horse", "Equus",    "Assets/Data/Horse_MenuData.asset", "Equus", "Equide"),
            new AnimalDef("Cow",   "Ruminant", "Assets/Data/Cow_MenuData.asset",   "Ruminant"),
            new AnimalDef("Pig",   "Sus",      "Assets/Data/Pig_MenuData.asset",   "Sus"),
        };

        public readonly struct TemplateBone
        {
            public readonly string Stem;
            public readonly string DisplayName;
            public readonly string[] OnlyAnimals;    // null = every animal
            public readonly string[] ExceptAnimals;  // null = none
            public readonly string Group;            // null/empty = listed directly in the region

            public TemplateBone(string stem, string displayName, string[] onlyAnimals = null, string[] exceptAnimals = null, string group = null)
            {
                Stem = stem;
                DisplayName = displayName;
                OnlyAnimals = onlyAnimals;
                ExceptAnimals = exceptAnimals;
                Group = group;
            }

            /// <summary>True when this template slot is shown for the animal (independent of whether a model exists).</summary>
            public bool AppliesTo(string animalCode)
            {
                if (OnlyAnimals != null && !OnlyAnimals.Contains(animalCode, StringComparer.Ordinal)) return false;
                if (ExceptAnimals != null && ExceptAnimals.Contains(animalCode, StringComparer.Ordinal)) return false;
                return true;
            }

            public TemplateBone Only(params string[] animalCodes) => new TemplateBone(Stem, DisplayName, animalCodes, ExceptAnimals, Group);
            public TemplateBone Except(params string[] animalCodes) => new TemplateBone(Stem, DisplayName, OnlyAnimals, animalCodes, Group);
            /// <summary>Places the bone in a sub-group of its region (e.g. "Vertebrae cervicales").</summary>
            public TemplateBone In(string group) => new TemplateBone(Stem, DisplayName, OnlyAnimals, ExceptAnimals, group);
        }

        public readonly struct TemplateRegion
        {
            public readonly string Name;
            public readonly TemplateBone[] Bones;
            public TemplateRegion(string name, params TemplateBone[] bones) { Name = name; Bones = bones; }
        }

        private static TemplateBone B(string stem, string display = null) => new TemplateBone(stem, display ?? stem);

        /// <summary>
        /// Built-in skeletal template. Stems are part of the addressable keys and must not change
        /// for bones that already have prefabs (Dog_Scapula, Dog_Humerus, Dog_Radius, Dog_Ulna,
        /// Dog_Coxae, Dog_Femur, Dog_Tibia, Dog_Atlas). Display names may follow NAV.
        /// Bones marked .In("…") are shown inside that sub-group of the region, in template order
        /// (Columna Vertebralis → Vertebrae cervicales → Atlas, Axis, C3–C7).
        /// The thoracic, lumbar and caudal groups hold one placeholder each until their single
        /// vertebra models (e.g. T1…, L1…) are added here.
        /// </summary>
        public const string GroupCervical = "Vertebrae cervicales";
        public const string GroupThoracic = "Vertebrae thoracicae";
        public const string GroupLumbar   = "Vertebrae lumbales";
        public const string GroupCaudal   = "Vertebrae caudales";

        public static readonly TemplateRegion[] SkeletalTemplate =
        {
            new TemplateRegion("Ossa Membri Thoracici",
                B("Scapula"), B("Humerus"), B("Radius"), B("Ulna"), B("Carpal"), B("Metacarpal"), B("Phalanx")),
            new TemplateRegion("Ossa Membri Pelvini",
                B("Coxae"), B("Femur"), B("Tibia"), B("Fibula"), B("Tarsal"), B("Metatarsal"), B("Pelvini_Phalanx", "Phalanx")),
            new TemplateRegion("Columna Vertebralis",
                B("Atlas").In(GroupCervical),
                B("Axis").In(GroupCervical),
                B("C3").In(GroupCervical),
                B("C4").In(GroupCervical),
                B("C5").In(GroupCervical),
                B("C6").In(GroupCervical),
                B("C7").In(GroupCervical),
                B("Thoracic", "Vertebrae thoracicae").In(GroupThoracic),
                B("Lumbal",   "Vertebrae lumbales").In(GroupLumbar),
                B("Sacrum",   "Os sacrum"),
                B("Caudal",   "Vertebrae caudales").In(GroupCaudal)),
            new TemplateRegion("Skeleton Thoracis",
                B("Costa"), B("Sternum")),
            new TemplateRegion("Skeleton Axiale",
                B("Cranium"), B("Mandibula")),
        };

        public static IEnumerable<string> RegionNames => SkeletalTemplate.Select(r => r.Name);

        /// <summary>
        /// Legacy stems produced by older folder names in the optional external sync tree.
        /// Only used to map those folder names to current stems; no asset uses the old stems.
        /// </summary>
        public static readonly Dictionary<string, string> LegacyStemAliases =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Throcal", "Thoracic" },
            };

        public static string MakeKey(string animalCode, string stem) => $"{animalCode}_{stem}";

        // ───────────────────────── Asset access ─────────────────────────

        public static BoneCatalog Load() => AssetDatabase.LoadAssetAtPath<BoneCatalog>(AssetPath);

        public static BoneCatalog LoadOrCreate()
        {
            BoneCatalog catalog = Load();
            if (catalog != null) return catalog;

            catalog = CreateInstance<BoneCatalog>();
            AssetDatabase.CreateAsset(catalog, AssetPath);
            AssetDatabase.SaveAssets();
            return catalog;
        }

        /// <summary>
        /// Template regions merged with the extra bones from BoneCatalog.asset (if present).
        /// Extra bones whose stem already exists in the template, or whose region is unknown, are skipped.
        /// </summary>
        public static List<(string regionName, List<TemplateBone> bones)> GetMergedRegions(List<string> problems = null)
        {
            var merged = SkeletalTemplate
                .Select(r => (regionName: r.Name, bones: r.Bones.ToList()))
                .ToList();

            BoneCatalog catalog = Load();
            if (catalog == null || catalog.extraBones == null)
                return merged;

            foreach (ExtraBone extra in catalog.extraBones)
            {
                if (extra == null || string.IsNullOrWhiteSpace(extra.boneStem))
                    continue;

                if (merged.Any(r => r.bones.Any(b => string.Equals(b.Stem, extra.boneStem, StringComparison.OrdinalIgnoreCase))))
                {
                    problems?.Add($"BoneCatalog: '{extra.boneStem}' is already in the menu; extra entry ignored.");
                    continue;
                }

                int idx = merged.FindIndex(r => string.Equals(r.regionName, extra.regionName, StringComparison.Ordinal));
                if (idx < 0)
                {
                    problems?.Add($"BoneCatalog: '{extra.boneStem}' has unknown region '{extra.regionName}'.");
                    continue;
                }

                string display = string.IsNullOrWhiteSpace(extra.displayName) ? StemToDisplayName(extra.boneStem) : extra.displayName;
                string group = string.IsNullOrWhiteSpace(extra.groupName) ? null : extra.groupName.Trim();
                var extraBone = new TemplateBone(extra.boneStem, display, group: group);

                // Keep a grouped extra bone next to the other bones of its group (after the last one).
                int insertAt = group == null
                    ? -1
                    : merged[idx].bones.FindLastIndex(b => string.Equals(b.Group, group, StringComparison.Ordinal));
                if (insertAt >= 0)
                    merged[idx].bones.Insert(insertAt + 1, extraBone);
                else
                    merged[idx].bones.Add(extraBone);
            }

            return merged;
        }

        /// <summary>Region that lists the given stem in the template or in BoneCatalog.asset; null if none.</summary>
        public static string FindRegionForStem(string stem)
        {
            foreach (var region in GetMergedRegions())
            {
                if (region.bones.Any(b => string.Equals(b.Stem, stem, StringComparison.OrdinalIgnoreCase)))
                    return region.regionName;
            }
            return null;
        }

        /// <summary>True when the stem is one of the built-in template bones (their region is fixed).</summary>
        public static bool IsTemplateStem(string stem)
        {
            return SkeletalTemplate.Any(r => r.Bones.Any(b => string.Equals(b.Stem, stem, StringComparison.OrdinalIgnoreCase)));
        }

        /// <summary>The BoneCatalog.asset entry of a contributor bone; null if none.</summary>
        public static ExtraBone FindExtraBone(string stem)
        {
            BoneCatalog catalog = Load();
            return catalog?.extraBones?.FirstOrDefault(e =>
                e != null && string.Equals(e.boneStem, stem, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// A template bone whose stem is almost the same as the given one (singular/plural, a typo),
        /// e.g. "Costae" for "Costa". Used to warn before a duplicate bone is registered. Null if none.
        /// </summary>
        public static (string stem, string regionName)? FindSimilarTemplateStem(string stem)
        {
            if (string.IsNullOrEmpty(stem) || IsTemplateStem(stem))
                return null;

            string s = stem.ToLowerInvariant();
            foreach (TemplateRegion region in SkeletalTemplate)
            {
                foreach (TemplateBone bone in region.Bones)
                {
                    string t = bone.Stem.ToLowerInvariant();
                    if (t.Length < 4 || s.Length < 4)
                        continue;
                    if (t.StartsWith(s, StringComparison.Ordinal) || s.StartsWith(t, StringComparison.Ordinal) ||
                        LevenshteinDistance(s, t) <= 2)
                    {
                        return (bone.Stem, region.Name);
                    }
                }
            }
            return null;
        }

        private static int LevenshteinDistance(string a, string b)
        {
            var d = new int[a.Length + 1, b.Length + 1];
            for (int i = 0; i <= a.Length; i++) d[i, 0] = i;
            for (int j = 0; j <= b.Length; j++) d[0, j] = j;
            for (int i = 1; i <= a.Length; i++)
            {
                for (int j = 1; j <= b.Length; j++)
                {
                    int cost = a[i - 1] == b[j - 1] ? 0 : 1;
                    d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
                }
            }
            return d[a.Length, b.Length];
        }

        /// <summary>
        /// Name stored in the prefab's BoneIdentifier.DisplayNameTR (shown when hovering/holding a bone).
        /// Template bones keep their stem's last segment (Dog_Coxae → "Coxae"), so existing prefabs
        /// are rebuilt byte-identical; contributor bones use their BoneCatalog display name.
        /// </summary>
        public static string GetPrefabDisplayName(string stem)
        {
            BoneCatalog catalog = Load();
            ExtraBone extra = catalog?.extraBones?.FirstOrDefault(e =>
                e != null && string.Equals(e.boneStem, stem, StringComparison.OrdinalIgnoreCase));
            if (extra != null && !string.IsNullOrWhiteSpace(extra.displayName))
                return extra.displayName;

            return stem.Contains('_') ? stem.Substring(stem.LastIndexOf('_') + 1) : stem;
        }

        /// <summary>"OsPenis" → "Os penis"; "Pelvini_Phalanx" → "Phalanx".</summary>
        public static string StemToDisplayName(string stem)
        {
            if (string.IsNullOrEmpty(stem)) return stem;
            string last = stem.Contains('_') ? stem.Substring(stem.LastIndexOf('_') + 1) : stem;

            var sb = new StringBuilder();
            for (int i = 0; i < last.Length; i++)
            {
                char c = last[i];
                if (i > 0 && char.IsUpper(c) && !char.IsUpper(last[i - 1]))
                {
                    sb.Append(' ');
                    sb.Append(char.ToLowerInvariant(c));
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
    }
}
