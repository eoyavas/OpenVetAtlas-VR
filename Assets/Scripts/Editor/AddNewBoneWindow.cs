// ============================================================================
// AddNewBoneWindow.cs
// Location: Assets/Scripts/Editor/AddNewBoneWindow.cs
//
// Menu: Tools/OpenVetAtlas Tools/Add New Bone
//
// Registers a bone model that is already inside Assets/Models/Bones:
//   1. validates the file name ({Animal}_{BoneStem}.fbx|obj),
//   2. checks Read/Write and the 32-bit index format (one-click fix),
//   3. reports vertex/triangle counts against Meta Quest budgets,
//   4. lists the Blender "Pin_*" empties found in the model,
//   5. asks for the menu region (only for bones not in the built-in template),
//   6. builds the prefab, updates the MenuData assets and the Addressable entry.
// The scene is never modified.
// ============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace AnatomiVR.Editor
{
    public class AddNewBoneWindow : EditorWindow
    {
        private const string MenuPath = "Tools/OpenVetAtlas Tools/Add New Bone";

        // Above this, a single index buffer needs 32-bit indices.
        private const int UInt16VertexLimit = 65535;
        // Per-bone budget for Meta Quest (several bones can be on the table at once).
        private const int QuestVertexWarning = 100000;

        private sealed class Analysis
        {
            public string ModelPath;
            public bool NameValid;
            public string NameError;
            public string AnimalCode;
            public string Stem;
            public string Key;
            public bool IsFbx;
            public bool IsReadable;
            public bool IsUInt32;
            public int VertexCount;
            public int TriangleCount;
            public int MeshCount;
            public List<string> PinNames = new List<string>();          // "Pin_*" children, as labels
            public List<string> ImplicitPinNames = new List<string>();  // unprefixed empties also imported as pins
            public List<string> DefaultNamedPins = new List<string>();  // subset of the above with Blender default names (Empty.001 ...)
            public string TemplateRegion;     // non-null when the stem is a built-in template bone (region fixed)
            public string CatalogRegion;      // non-null when the stem is a contributor bone already in BoneCatalog.asset (region editable)
            public string SimilarTemplateStem;   // template bone with an almost identical stem (e.g. Costae for Costa)
            public string SimilarTemplateRegion;
            public bool PrefabExists;
            public string MaterialPath;
            public string ExistingAddress;    // address of the prefab's Addressable entry, if any
            public bool KeyClashesWithOtherModel;
        }

        private string[] _modelPaths = Array.Empty<string>();
        private int _selectedIdx = -1;
        private Analysis _analysis;
        private int _regionIdx;
        private string _displayName = string.Empty;
        private Vector2 _scroll;
        private static string _requestedModelPath;   // set by OpenForModel, consumed by the next refresh

        [MenuItem(MenuPath, priority = 1)]
        public static void OpenWindow()
        {
            var win = GetWindow<AddNewBoneWindow>("Yeni Kemik / Add Bone");
            win.minSize = new Vector2(460f, 560f);
            win.Show();
        }

        /// <summary>Opens the window with the given model (Assets/Models/Bones/...) selected.</summary>
        public static void OpenForModel(string modelAssetPath)
        {
            _requestedModelPath = modelAssetPath;
            OpenWindow();
            GetWindow<AddNewBoneWindow>().RefreshModelList();
        }

        [MenuItem(MenuPath, true)]
        private static bool ValidateOpenWindow() => !EditorApplication.isPlayingOrWillChangePlaymode;

        private void OnEnable()
        {
            RefreshModelList();
        }

        private void OnFocus()
        {
            RefreshModelList();
        }

        private void RefreshModelList()
        {
            string previous = _selectedIdx >= 0 && _selectedIdx < _modelPaths.Length ? _modelPaths[_selectedIdx] : null;

            string fullDir = Path.Combine(AnatomyVRSettings.ProjectRoot, BoneModelDiscovery.BonesFolder);
            _modelPaths = Directory.Exists(fullDir)
                ? Directory.GetFiles(fullDir)
                    .Where(f => f.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase) ||
                                f.EndsWith(".obj", StringComparison.OrdinalIgnoreCase))
                    .Select(f => $"{BoneModelDiscovery.BonesFolder}/{Path.GetFileName(f)}")
                    .OrderBy(p => p, StringComparer.Ordinal)
                    .ToArray()
                : Array.Empty<string>();

            // Keep the current choice; otherwise preselect a model chosen in the Project window.
            string wanted = _requestedModelPath ?? previous;
            _requestedModelPath = null;
            if (wanted == null && Selection.activeObject != null)
                wanted = AssetDatabase.GetAssetPath(Selection.activeObject);

            int idx = wanted != null ? Array.IndexOf(_modelPaths, wanted) : -1;
            if (idx != _selectedIdx || (idx >= 0 && _analysis == null))
            {
                _selectedIdx = idx;
                Analyze();
            }
            Repaint();
        }

        private void Analyze()
        {
            _analysis = null;
            if (_selectedIdx < 0 || _selectedIdx >= _modelPaths.Length)
                return;

            string path = _modelPaths[_selectedIdx];
            var a = new Analysis
            {
                ModelPath = path,
                IsFbx = path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)
            };

            a.NameValid = BoneModelDiscovery.TryParseFileName(
                Path.GetFileNameWithoutExtension(path), out a.AnimalCode, out a.Stem, out a.NameError);

            if (AssetImporter.GetAtPath(path) is ModelImporter importer)
            {
                a.IsReadable = importer.isReadable;
                a.IsUInt32 = importer.indexFormat == ModelImporterIndexFormat.UInt32;
            }

            foreach (Mesh mesh in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>())
            {
                a.MeshCount++;
                a.VertexCount += mesh.vertexCount;
                for (int sm = 0; sm < mesh.subMeshCount; sm++)
                    a.TriangleCount += (int)(mesh.GetIndexCount(sm) / 3);
            }

            GameObject modelRoot = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (modelRoot != null)
            {
                CollectImportedPins(modelRoot, a.PinNames, a.ImplicitPinNames, a.DefaultNamedPins);
            }

            if (a.NameValid)
            {
                a.Key = BoneCatalog.MakeKey(a.AnimalCode, a.Stem);
                BoneCatalog.ExtraBone extra = null;
                if (BoneCatalog.IsTemplateStem(a.Stem))
                {
                    a.TemplateRegion = BoneCatalog.FindRegionForStem(a.Stem);
                }
                else
                {
                    extra = BoneCatalog.FindExtraBone(a.Stem);
                    a.CatalogRegion = extra?.regionName;
                    var similar = BoneCatalog.FindSimilarTemplateStem(a.Stem);
                    if (similar.HasValue)
                    {
                        a.SimilarTemplateStem = similar.Value.stem;
                        a.SimilarTemplateRegion = similar.Value.regionName;
                    }
                }
                a.MaterialPath = BoneModelDiscovery.ResolveMaterialPath(a.Key);

                string prefabPath = $"{BoneModelDiscovery.BonePrefabsFolder}/{a.Key}.prefab";
                a.PrefabExists = File.Exists(Path.Combine(AnatomyVRSettings.ProjectRoot, prefabPath));

                var settings = UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.Settings;
                if (settings != null && a.PrefabExists)
                    a.ExistingAddress = settings.FindAssetEntry(AssetDatabase.AssetPathToGUID(prefabPath))?.address;

                // Another file resolving to the same key (e.g. Dog_Femur.obj next to Dog_Femur.fbx) is not used.
                string chosen = BoneModelDiscovery.FindModelPathForKey(a.Key);
                a.KeyClashesWithOtherModel = chosen != null && !string.Equals(chosen, path, StringComparison.Ordinal);

                // Yeni kemikte bölge kendiliğinden seçilmez (-1 = "— seçin —"); kayıtlı kemikte kayıtlı bölgesi seçilir.
                // A new bone gets no region by default (-1 = "— choose —"); a registered bone starts at its saved region.
                string[] regions = BoneCatalog.RegionNames.ToArray();
                _regionIdx = Array.IndexOf(regions, a.TemplateRegion ?? a.CatalogRegion);
                _displayName = extra != null && !string.IsNullOrWhiteSpace(extra.displayName)
                    ? extra.displayName
                    : BoneCatalog.StemToDisplayName(a.Stem);
            }

            _analysis = a;
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("🦴 Yeni Kemik Ekle / Add New Bone", new GUIStyle(EditorStyles.boldLabel) { fontSize = 14 });
            EditorGUILayout.HelpBox(
                "Modeli önce 'Assets/Models/Bones' içine '{Hayvan}_{Kemik}.fbx' adıyla kopyalayın (ör. Dog_Fibula.fbx, çok kelimeli: Dog_OsPenis.fbx).\n" +
                "First copy the model into 'Assets/Models/Bones' as '{Animal}_{Bone}.fbx' (e.g. Dog_Fibula.fbx; multi-word: Dog_OsPenis.fbx).\n" +
                "Hayvan / Animal: " + string.Join(", ", BoneCatalog.Animals.Select(x => x.Code)),
                MessageType.Info);

            EditorGUILayout.BeginHorizontal();
            if (_modelPaths.Length == 0)
            {
                EditorGUILayout.LabelField("Model bulunamadı / No model found in " + BoneModelDiscovery.BonesFolder);
            }
            else
            {
                string[] labels = _modelPaths.Select(Path.GetFileName).ToArray();
                int newIdx = EditorGUILayout.Popup("Model", _selectedIdx, labels);
                if (newIdx != _selectedIdx)
                {
                    _selectedIdx = newIdx;
                    Analyze();
                }
            }
            if (GUILayout.Button("Yenile / Refresh", GUILayout.Width(110f)))
            {
                AssetDatabase.Refresh();
                RefreshModelList();
                Analyze();
            }
            EditorGUILayout.EndHorizontal();

            if (_analysis == null)
                return;

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            DrawNameSection();
            if (_analysis.NameValid)
            {
                DrawImportSection();
                DrawMeshSection();
                DrawPinSection();
                DrawRegisterSection();
            }
            EditorGUILayout.EndScrollView();
        }

        private void DrawNameSection()
        {
            Analysis a = _analysis;
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("1. Dosya adı / File name", EditorStyles.boldLabel);
            if (!a.NameValid)
            {
                EditorGUILayout.HelpBox(a.NameError + "\nDosyayı Project penceresinde yeniden adlandırın. / Rename the file in the Project window.", MessageType.Error);
                return;
            }

            EditorGUILayout.LabelField("Hayvan / Animal", a.AnimalCode);
            EditorGUILayout.LabelField("Addressable key", a.Key);
            if (!Path.GetFileNameWithoutExtension(a.ModelPath).EndsWith(a.Stem, StringComparison.Ordinal))
            {
                EditorGUILayout.HelpBox($"Kemik adı büyük harfle başlamalı; anahtar yine '{a.Key}' olur. / " +
                                        $"Bone name should start upper-case; the key is still '{a.Key}'.", MessageType.None);
            }
            if (!a.IsFbx)
            {
                EditorGUILayout.HelpBox("OBJ dosyaları Blender Pin_* boşluklarını taşıyamaz; mümkünse FBX kullanın. / " +
                                        "OBJ cannot carry Blender Pin_* empties; prefer FBX.", MessageType.Warning);
            }
            if (a.KeyClashesWithOtherModel)
            {
                EditorGUILayout.HelpBox($"Aynı anahtar için başka bir model kullanılıyor: {BoneModelDiscovery.FindModelPathForKey(a.Key)} / " +
                                        "Another model with the same key is used instead (FBX wins over OBJ).", MessageType.Warning);
            }
        }

        private void DrawImportSection()
        {
            Analysis a = _analysis;
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("2. İçe aktarma ayarları / Import settings", EditorStyles.boldLabel);
            DrawCheck(a.IsReadable, "Read/Write açık / enabled");
            DrawCheck(a.IsUInt32, "Index Format: 32-bit (UInt32)");

            if (!a.IsReadable || !a.IsUInt32)
            {
                if (GUILayout.Button("Ayarları düzelt / Fix import settings"))
                {
                    AnatomySetupTool.ApplyRequiredModelImportSettings(a.ModelPath, requireUInt32Indices: true);
                    Analyze();
                }
            }
        }

        private void DrawMeshSection()
        {
            Analysis a = _analysis;
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("3. Mesh / Quest bütçesi / Quest budget", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Mesh", a.MeshCount.ToString());
            EditorGUILayout.LabelField(
                new GUIContent("Vertex (Unity)",
                    "Unity/GPU vertex sayısı: UV ve normal dikişlerinde bölünmüş köşeler dahil; Blender'ın gösterdiği sayıdan büyüktür.\n" +
                    "Unity/GPU vertex count, including vertices split at UV and normal seams; higher than the count Blender shows."),
                new GUIContent(a.VertexCount.ToString("N0")));
            EditorGUILayout.LabelField("Üçgen / Triangles", a.TriangleCount.ToString("N0"));

            if (a.MeshCount == 0)
            {
                EditorGUILayout.HelpBox("Modelde mesh yok. / The model contains no mesh.", MessageType.Error);
            }
            else if (a.VertexCount > QuestVertexWarning)
            {
                EditorGUILayout.HelpBox($"{a.VertexCount:N0} vertex, Quest için kemik başına önerilen {QuestVertexWarning:N0} sınırının üzerinde. " +
                                        "Blender'da Decimate ile azaltmayı düşünün.\n" +
                                        $"{a.VertexCount:N0} vertices exceeds the suggested {QuestVertexWarning:N0} per bone for Quest. Consider Decimate in Blender.",
                                        MessageType.Warning);
            }
            else if (a.VertexCount > UInt16VertexLimit)
            {
                EditorGUILayout.HelpBox("65.535 vertex üzerinde: 32-bit index formatı gerekli. / Above 65,535 vertices: 32-bit index format required.",
                                        MessageType.Info);
            }
        }

        private void DrawPinSection()
        {
            Analysis a = _analysis;
            int total = a.PinNames.Count + a.ImplicitPinNames.Count;

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField($"4. Blender Pin_* noktaları / empties ({a.PinNames.Count})", EditorStyles.boldLabel);
            if (total == 0)
            {
                EditorGUILayout.HelpBox(a.PrefabExists
                    ? "Pin_* yok: prefab'daki mevcut etiketler korunur. / No Pin_* empties: existing prefab landmarks are kept."
                    : "Pin_* yok: varsayılan etiketler oluşturulur; sonra Anatomical Pin Editor ile düzenleyin. / " +
                      "No Pin_* empties: default landmarks are generated; refine them with the Pin editor.",
                    MessageType.None);
                return;
            }

            foreach (string pin in a.PinNames)
                EditorGUILayout.LabelField("  • " + pin);

            if (a.ImplicitPinNames.Count > 0)
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.LabelField($"Pin_ ön eki olmayan Empty'ler / Empties without the Pin_ prefix ({a.ImplicitPinNames.Count})",
                                           EditorStyles.boldLabel);
                EditorGUILayout.HelpBox(
                    "Bu Empty'ler de pin olarak içe aktarılır (mevcut kemiklerde bu normaldir). Yeni kemiklerde 'Pin_' ön eki önerilir.\n" +
                    "These Empties are imported as pins too (normal for the existing bones). The 'Pin_' prefix is recommended for new bones.",
                    MessageType.Info);
                foreach (string pin in a.ImplicitPinNames)
                    EditorGUILayout.LabelField("  • " + pin);
            }

            if (a.DefaultNamedPins.Count > 0)
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.LabelField($"⚠ Blender varsayılan adlı Empty'ler / Empties with Blender default names ({a.DefaultNamedPins.Count})",
                                           EditorStyles.boldLabel);
                EditorGUILayout.HelpBox(
                    "Bu Empty'ler büyük olasılıkla anatomik nokta değildir ama pin olarak içe aktarılacak. Blender'da silin veya " +
                    "'Pin_<NAV terimi>' olarak yeniden adlandırın, sonra modeli yeniden dışa aktarın.\n" +
                    "These Empties are probably not landmarks but will be imported as pins. Delete them in Blender or rename them " +
                    "'Pin_<NAV term>', then re-export the model.",
                    MessageType.Warning);
                foreach (string pin in a.DefaultNamedPins)
                    EditorGUILayout.LabelField("  • " + pin);
            }

            if (a.PrefabExists)
            {
                EditorGUILayout.HelpBox($"Bu {total} nokta prefab'daki mevcut etiketlerin yerine geçer. / " +
                                        $"These {total} points replace the prefab's current landmarks.",
                                        MessageType.Warning);
            }
        }

        // Blender's automatic object names ("Empty", "Empty.001", "Cube.002" ...). An unprefixed empty
        // with such a name is almost certainly left over from modelling, not an anatomical landmark.
        private static readonly Regex BlenderDefaultName = new Regex(
            @"^(Empty|Cube|Camera|Light|Lamp|Plane|Sphere|Icosphere|Cylinder|Cone|Torus|Suzanne|Armature|Circle|Grid)(\.\d{3})?$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // Names that BoneAnatomicalLabels.SyncFromBlenderChildPinsIfPresent skips for unprefixed empties
        // (Assets/Scripts/Bones/BoneAnatomicalLabels.cs). Keep this list identical to that one.
        private static readonly HashSet<string> ImporterSkippedNames = new HashSet<string>(StringComparer.Ordinal)
        {
            "camera", "light", "lamp", "armature", "surface", "default", "empty", "cube", "sphere", "icosphere",
            "cylinder", "plane", "rootnode", "scene", "collection",
            "humerus", "radius", "scapula", "ulna",
            "dog humerus", "dog radius", "dog scapula", "dog ulna",
            "atlas", "dog atlas", "cervical", "dog cervical",
            "coxae", "coxea", "dog coxae", "dog coxea",
            "femur", "femur r", "dog femur",
            "tibia", "tibia r", "dog tibia"
        };

        /// <summary>
        /// Editor-side mirror of the child selection in BoneAnatomicalLabels.SyncFromBlenderChildPinsIfPresent,
        /// applied to the model as the prefab builder sees it (root = model root, mesh = first MeshFilter).
        /// "Pin_*" children go to <paramref name="prefixed"/>; childless empties without the prefix that the
        /// importer would also turn into pins go to <paramref name="implicitPins"/>.
        /// </summary>
        private static void CollectImportedPins(GameObject modelRoot, List<string> prefixed, List<string> implicitPins,
                                                List<string> defaultNamedPins)
        {
            MeshFilter mf = modelRoot.GetComponentInChildren<MeshFilter>(true);
            Transform meshTr = mf != null ? mf.transform : modelRoot.transform;

            foreach (Transform child in modelRoot.GetComponentsInChildren<Transform>(true))
            {
                if (child == modelRoot.transform || child == meshTr) continue;
                if (child.name.StartsWith("[Holographic", StringComparison.OrdinalIgnoreCase)) continue;
                if (child.GetComponentInParent<Canvas>() != null) continue;

                bool hasPrefix = child.name.StartsWith("Pin_", StringComparison.OrdinalIgnoreCase);
                bool isEmpty = child.GetComponent<MeshRenderer>() == null &&
                               child.GetComponent<MeshFilter>() == null &&
                               child.GetComponent<LineRenderer>() == null &&
                               child.GetComponent<Canvas>() == null &&
                               child.childCount == 0;
                if (!hasPrefix && !isEmpty) continue;

                string label = (hasPrefix ? child.name.Substring(4) : child.name).Replace("_", " ").Trim();
                if (string.IsNullOrEmpty(label)) continue;

                if (hasPrefix)
                {
                    prefixed.Add(label);
                }
                else if (!ImporterSkippedNames.Contains(label.ToLowerInvariant()))
                {
                    string entry = $"{child.name}  →  \"{label}\"";
                    implicitPins.Add(entry);
                    if (BlenderDefaultName.IsMatch(child.name))
                        defaultNamedPins.Add(entry);
                }
            }
        }

        private void DrawRegisterSection()
        {
            Analysis a = _analysis;
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("5. Menü ve kayıt / Menu & registration", EditorStyles.boldLabel);

            string[] regions = BoneCatalog.RegionNames.ToArray();
            if (a.TemplateRegion != null)
            {
                EditorGUILayout.LabelField("Bölge / Region", a.TemplateRegion);
                EditorGUILayout.HelpBox("Hazır şablon kemiği; bölgesi sabittir. / Built-in template bone; its region is fixed.", MessageType.None);
            }
            else
            {
                if (a.SimilarTemplateStem != null)
                {
                    EditorGUILayout.HelpBox(
                        $"Şablonda benzer bir kemik var: '{a.SimilarTemplateStem}' ({a.SimilarTemplateRegion}). " +
                        $"Onu kastediyorsanız dosyayı '{a.AnimalCode}_{a.SimilarTemplateStem}' olarak adlandırın; yoksa menüde iki ayrı kemik olur.\n" +
                        $"The template already has a similar bone: '{a.SimilarTemplateStem}' ({a.SimilarTemplateRegion}). " +
                        $"If you mean that one, name the file '{a.AnimalCode}_{a.SimilarTemplateStem}'; otherwise the menu gets two separate bones.",
                        MessageType.Warning);
                }

                var options = new string[regions.Length + 1];
                options[0] = "— Bölge seçin / Choose a region —";
                Array.Copy(regions, 0, options, 1, regions.Length);
                _regionIdx = EditorGUILayout.Popup("Bölge / Region", _regionIdx + 1, options) - 1;

                _displayName = EditorGUILayout.TextField(
                    new GUIContent("Menü adı (NAV) / Menu name", "Nomina Anatomica Veterinaria, ör. 'Os penis', 'Atlas'."),
                    _displayName);

                if (a.CatalogRegion != null)
                {
                    EditorGUILayout.HelpBox($"Kayıtlı bölge: {a.CatalogRegion}. Değiştirip Kaydet'e basarsanız kemik yeni bölgeye taşınır ('{BoneCatalog.AssetPath}', commit edin).\n" +
                                            $"Saved region: {a.CatalogRegion}. Change it and press Register to move the bone (commit the catalog asset).", MessageType.None);
                }
                else
                {
                    EditorGUILayout.HelpBox($"Bu kemik '{BoneCatalog.AssetPath}' dosyasına eklenecek (commit edin). / " +
                                            "This bone will be added to the catalog asset (commit it).", MessageType.None);
                }
            }

            EditorGUILayout.LabelField("Materyal / Material", a.MaterialPath);
            EditorGUILayout.LabelField("Prefab", (a.PrefabExists ? "güncellenecek / will be rebuilt: " : "oluşturulacak / will be created: ") +
                                                 $"{BoneModelDiscovery.BonePrefabsFolder}/{a.Key}.prefab");
            EditorGUILayout.LabelField("Addressable", string.IsNullOrEmpty(a.ExistingAddress) ? "yeni / new" : a.ExistingAddress);

            bool blocked = a.MeshCount == 0 || a.KeyClashesWithOtherModel ||
                           (a.TemplateRegion == null && (string.IsNullOrWhiteSpace(_displayName) || _regionIdx < 0 || _regionIdx >= regions.Length));
            using (new EditorGUI.DisabledScope(blocked || EditorApplication.isPlayingOrWillChangePlaymode))
            {
                if (GUILayout.Button("Kaydet: Prefab + Menü + Addressables / Register", GUILayout.Height(32f)))
                {
                    string region = a.TemplateRegion ?? regions[_regionIdx];
                    string key = AnatomySetupTool.RegisterSingleBone(a.ModelPath, region, _displayName);
                    Analyze();
                    if (key != null)
                    {
                        EditorUtility.DisplayDialog("Anatomi VR",
                            $"'{key}' kaydedildi ({region}).\n'{key}' registered ({region}).\n\n" +
                            "Sahnedeki düzenleme önizleme butonları bir sonraki 'Full System Setup' ile güncellenir.\n" +
                            "Edit-mode preview buttons in the scene refresh on the next full setup.",
                            "Tamam / OK");
                    }
                }
            }
        }

        private static void DrawCheck(bool ok, string label)
        {
            EditorGUILayout.LabelField((ok ? "✔ " : "✘ ") + label, ok ? EditorStyles.label : EditorStyles.boldLabel);
        }
    }
}
