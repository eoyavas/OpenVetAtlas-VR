// ============================================================================
// AnatomyVRSettings.cs
// Location: Assets/Scripts/Editor/AnatomyVRSettings.cs
//
// Per-machine editor settings for the Anatomi VR tooling, stored in EditorPrefs
// (never committed to the repository). Shown under:
//   Unity → Settings/Preferences → OpenVetAtlas
//
// Nothing here may contain a machine-specific default path: every default is
// either "off" or relative to the current project folder.
// ============================================================================

using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace AnatomiVR.Editor
{
    public static class AnatomyVRSettings
    {
        private const string PrefPrefix               = "OpenVetAtlas.AnatomiVR.";
        private const string KeyDesktopSyncEnabled    = PrefPrefix + "DesktopSync.Enabled";
        private const string KeyDesktopSyncRoot       = PrefPrefix + "DesktopSync.Root";
        private const string KeyApkOutputDirectory    = PrefPrefix + "Build.ApkOutputDirectory";
        private const string KeyPromptAfterBoneImport = PrefPrefix + "Import.PromptAfterBoneImport";

        /// <summary>Absolute path of the Unity project folder (parent of Assets/).</summary>
        public static string ProjectRoot => Path.GetDirectoryName(Application.dataPath);

        /// <summary>
        /// Opt-in: copy newer bone models from an external folder tree
        /// (&lt;root&gt;/&lt;Species&gt;/&lt;System&gt;/&lt;Region&gt;/&lt;Bone&gt;/*.fbx|obj) into Assets/Models/Bones.
        /// Default: off.
        /// </summary>
        public static bool DesktopSyncEnabled
        {
            get => EditorPrefs.GetBool(KeyDesktopSyncEnabled, false);
            set => EditorPrefs.SetBool(KeyDesktopSyncEnabled, value);
        }

        /// <summary>Root folder of the external bone tree (the folder that contains Canis/, Equus/ ...). Empty = not set.</summary>
        public static string DesktopSyncRoot
        {
            get => EditorPrefs.GetString(KeyDesktopSyncRoot, string.Empty);
            set => EditorPrefs.SetString(KeyDesktopSyncRoot, value ?? string.Empty);
        }

        /// <summary>True only when sync is enabled AND the configured folder exists on this machine.</summary>
        public static bool IsDesktopSyncActive =>
            DesktopSyncEnabled && !string.IsNullOrEmpty(DesktopSyncRoot) && Directory.Exists(DesktopSyncRoot);

        /// <summary>Folder where versioned APKs are written. Default: &lt;project&gt;/Builds (gitignored).</summary>
        public static string ApkOutputDirectory
        {
            get
            {
                string v = EditorPrefs.GetString(KeyApkOutputDirectory, string.Empty);
                return string.IsNullOrEmpty(v) ? Path.Combine(ProjectRoot, "Builds") : v;
            }
            set => EditorPrefs.SetString(KeyApkOutputDirectory, value ?? string.Empty);
        }

        /// <summary>Ask (dialog) whether to rebuild bone prefabs after a bone model is imported. Default: on.</summary>
        public static bool PromptAfterBoneImport
        {
            get => EditorPrefs.GetBool(KeyPromptAfterBoneImport, true);
            set => EditorPrefs.SetBool(KeyPromptAfterBoneImport, value);
        }

        [SettingsProvider]
        private static SettingsProvider CreateProvider()
        {
            return new SettingsProvider("Preferences/OpenVetAtlas", SettingsScope.User)
            {
                label = "OpenVetAtlas",
                keywords = new HashSet<string> { "Anatomi", "OpenVetAtlas", "Bone", "Kemik", "Blender", "APK", "Sync" },
                guiHandler = _ => DrawGUI()
            };
        }

        private static void DrawGUI()
        {
            EditorGUIUtility.labelWidth = 260f;

            EditorGUILayout.LabelField("Kemik Modeli İçe Aktarma / Bone Model Import", EditorStyles.boldLabel);
            PromptAfterBoneImport = EditorGUILayout.Toggle(
                new GUIContent("İçe aktarma sonrası sor / Ask after import",
                    "Assets/Models/Bones içine bir FBX/OBJ aktarıldığında kemik prefab'larını yeniden oluşturmak için onay ister.\n" +
                    "Asks for confirmation to rebuild bone prefabs after an FBX/OBJ is imported into Assets/Models/Bones."),
                PromptAfterBoneImport);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Harici Klasör Senkronizasyonu / External Folder Sync (opsiyonel / optional)", EditorStyles.boldLabel);
            DesktopSyncEnabled = EditorGUILayout.Toggle(
                new GUIContent("Senkronizasyonu aç / Enable sync",
                    "Açıkken, seçilen klasördeki daha yeni kemik modelleri her 2 saniyede bir Assets/Models/Bones içine kopyalanır.\n" +
                    "When on, newer bone models in the chosen folder are copied into Assets/Models/Bones every 2 seconds."),
                DesktopSyncEnabled);

            using (new EditorGUI.DisabledScope(!DesktopSyncEnabled))
            {
                EditorGUILayout.BeginHorizontal();
                DesktopSyncRoot = EditorGUILayout.TextField(
                    new GUIContent("Kök klasör / Root folder",
                        "<Root>/<Tür|Species>/<Sistem|System>/<Bölge|Region>/<Kemik|Bone>/*.fbx|obj"),
                    DesktopSyncRoot);
                if (GUILayout.Button("…", GUILayout.Width(28f)))
                {
                    string picked = EditorUtility.OpenFolderPanel("Kemik kök klasörü / Bone root folder", DesktopSyncRoot, string.Empty);
                    if (!string.IsNullOrEmpty(picked))
                    {
                        DesktopSyncRoot = picked;
                        GUI.FocusControl(null);
                    }
                }
                EditorGUILayout.EndHorizontal();

                if (DesktopSyncEnabled && !IsDesktopSyncActive)
                {
                    EditorGUILayout.HelpBox(
                        "Klasör bulunamadı; senkronizasyon devre dışı kalacak.\nFolder not found; sync stays inactive.",
                        MessageType.Warning);
                }
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("APK Derleme / APK Build", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            string current = EditorPrefs.GetString(KeyApkOutputDirectory, string.Empty);
            string edited = EditorGUILayout.TextField(
                new GUIContent("APK çıktı klasörü / APK output folder",
                    "Boş bırakılırsa <proje>/Builds kullanılır. / Empty = <project>/Builds."),
                current);
            if (edited != current) ApkOutputDirectory = edited;
            if (GUILayout.Button("…", GUILayout.Width(28f)))
            {
                string picked = EditorUtility.OpenFolderPanel("APK çıktı klasörü / APK output folder", ApkOutputDirectory, string.Empty);
                if (!string.IsNullOrEmpty(picked))
                {
                    ApkOutputDirectory = picked;
                    GUI.FocusControl(null);
                }
            }
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.LabelField("Etkin / Effective:", ApkOutputDirectory, EditorStyles.miniLabel);
        }
    }
}
