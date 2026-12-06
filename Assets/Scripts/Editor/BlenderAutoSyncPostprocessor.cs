using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AnatomiVR.Editor
{
    /// <summary>
    /// Bir kemik modeli (FBX/OBJ) 'Assets/Models/Bones' içine aktarıldığında bunu algılar ve yalnızca
    /// değişen kemiklerin prefab'larını yeniden oluşturmak için onay ister; yeni kemikler için Add New Bone
    /// penceresini önerir. Hiçbir zaman sessizce yeniden kurulum yapmaz.
    /// Opsiyonel harici klasör senkronizasyonu (Preferences → Anatomi VR) açıksa, o klasörü 2 saniyede
    /// bir kontrol edip daha yeni modelleri projeye kopyalar.
    ///
    /// Detects bone models (FBX/OBJ) imported into Assets/Models/Bones and asks before rebuilding the
    /// prefabs of the changed bones only; offers the Add New Bone window for new bones. Never rebuilds silently. Polls the optional external sync folder only when enabled.
    /// </summary>
    [InitializeOnLoad]
    public class BlenderAutoSyncPostprocessor : AssetPostprocessor
    {
        private const string LogTag = "[BlenderAutoSync]";

        // A model counts as "changed" only if it is this much newer than its prefab
        // (avoids prompting after a fresh clone / Library re-import, where all files share checkout time).
        private const double ModelNewerThanPrefabSeconds = 2.0;

        private static double _lastDesktopCheckTime;
        private static readonly HashSet<string> PendingChangedModels = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private static bool _promptScheduled;

        static BlenderAutoSyncPostprocessor()
        {
            EditorApplication.update -= PollDesktopFbxChanges;
            EditorApplication.update += PollDesktopFbxChanges;
        }

        /// <summary>
        /// Harici klasör senkronizasyonu açıksa (varsayılan: kapalı) her 2 saniyede bir yeni modelleri kopyalar.
        /// Copies newer models from the external folder every 2 s, only when sync is enabled (default: off).
        /// </summary>
        private static void PollDesktopFbxChanges()
        {
            if (!AnatomyVRSettings.DesktopSyncEnabled)
                return;

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling ||
                EditorApplication.isUpdating || AnatomySetupTool.IsRunningSetup)
                return;

            if (EditorApplication.timeSinceStartup - _lastDesktopCheckTime < 2.0)
                return;

            _lastDesktopCheckTime = EditorApplication.timeSinceStartup;

            // Copying triggers an asset import; OnPostprocessAllAssets below then asks the user.
            AnatomySetupTool.SyncDesktopBoneFbxFilesIfNewer();
        }

        /// <summary>
        /// 'Assets/Models/Bones/' içine FBX veya OBJ aktarıldığında tetiklenir; diyaloğu doğrudan açmaz,
        /// EditorApplication.delayCall ile içe aktarma bittikten sonra açar.
        /// Runs on import; the dialog is deferred with EditorApplication.delayCall, never opened here.
        /// </summary>
        private static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            if (AnatomySetupTool.IsRunningSetup)
                return;

            foreach (string path in importedAssets)
            {
                if (!IsBoneModelPath(path) || !IsNewerThanPrefab(path))
                    continue;

                PendingChangedModels.Add(path);
            }

            if (PendingChangedModels.Count > 0 && !_promptScheduled)
            {
                _promptScheduled = true;
                EditorApplication.delayCall += ShowRebuildNotice;
            }
        }

        private static bool IsBoneModelPath(string path)
        {
            if (!path.StartsWith(BoneModelDiscovery.BonesFolder + "/", StringComparison.OrdinalIgnoreCase))
                return false;
            if (path.IndexOf('/', BoneModelDiscovery.BonesFolder.Length + 1) >= 0)
                return false; // only the top level of Assets/Models/Bones is scanned
            return path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase) ||
                   path.EndsWith(".obj", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsNewerThanPrefab(string modelAssetPath)
        {
            if (!BoneModelDiscovery.TryParseFileName(Path.GetFileNameWithoutExtension(modelAssetPath),
                    out string animal, out string stem, out _))
                return true; // badly named: tell the user

            string root = AnatomyVRSettings.ProjectRoot;
            string prefabFull = Path.Combine(root, BoneModelDiscovery.BonePrefabsFolder, BoneCatalog.MakeKey(animal, stem) + ".prefab");
            if (!File.Exists(prefabFull))
                return true; // new bone

            DateTime modelTime = File.GetLastWriteTimeUtc(Path.Combine(root, modelAssetPath));
            DateTime prefabTime = File.GetLastWriteTimeUtc(prefabFull);
            return (modelTime - prefabTime).TotalSeconds > ModelNewerThanPrefabSeconds;
        }

        private static void ShowRebuildNotice()
        {
            _promptScheduled = false;
            if (PendingChangedModels.Count == 0)
                return;

            List<string> changed = PendingChangedModels.OrderBy(p => p, StringComparer.Ordinal).ToList();
            PendingChangedModels.Clear();

            string list = string.Join("\n", changed.Select(p => "  • " + Path.GetFileName(p)));
            Debug.Log($"{LogTag} Kemik modeli değişti; prefab'lar henüz güncellenmedi. / Bone model changed; prefabs not rebuilt yet:\n{list}\n" +
                      $"→ Tools/Anatomi VR/Add New Bone (new bones) or Tools/Anatomi VR/Tüm Kemikleri Yeniden Üret (Rebuild All Bones).");

            if (Application.isBatchMode || !AnatomyVRSettings.PromptAfterBoneImport)
                return;

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                // Try again once the editor is idle.
                foreach (string p in changed) PendingChangedModels.Add(p);
                _promptScheduled = true;
                EditorApplication.delayCall += ShowRebuildNotice;
                return;
            }

            // Registered bones (prefab and menu region exist) are rebuilt on their own; anything else
            // (new bone, no menu region yet, bad file name) is sent to the Add New Bone window.
            var registered = new List<string>();
            var unregistered = new List<string>();
            foreach (string path in changed)
            {
                if (IsRegisteredBone(path)) registered.Add(path);
                else unregistered.Add(path);
            }

            if (registered.Count > 0)
            {
                string regList = string.Join("\n", registered.Select(p => "  • " + Path.GetFileName(p)));
                int choice = EditorUtility.DisplayDialogComplex(
                    "Anatomi VR — Kemik Modeli / Bone Model",
                    "Aşağıdaki kemik modelleri güncellendi:\n" +
                    "The following bone models were updated:\n\n" +
                    regList + "\n\n" +
                    "Yalnızca bu kemiklerin prefab'ları ile menü verisi ve Addressables güncellensin mi? Diğer kemik prefab'larına dokunulmaz, sahne değişmez.\n" +
                    "Rebuild only these bones' prefabs, plus the menu data and Addressables? Other bone prefabs and the scene are not changed.\n\n" +
                    "Bu soruyu kapatmak için / To turn this prompt off: Preferences → Anatomi VR.",
                    "Yalnızca bunları güncelle / Rebuild these only",
                    "Daha sonra / Later",
                    "Tüm kemikleri yeniden üret / Rebuild all bones");

                switch (choice)
                {
                    case 0:
                        AnatomySetupTool.RebuildBonePrefabsForModels(registered);
                        break;
                    case 2:
                        AnatomySetupTool.RebuildBonePrefabsAndMenu();
                        break;
                }
            }

            if (unregistered.Count > 0)
            {
                string newList = string.Join("\n", unregistered.Select(p => "  • " + Path.GetFileName(p)));
                bool open = EditorUtility.DisplayDialog(
                    "Anatomi VR — Yeni Kemik / New Bone",
                    "Bu modeller henüz kayıtlı değil (prefab'ı veya menü bölgesi yok):\n" +
                    "These models are not registered yet (no prefab or menu region):\n\n" +
                    newList + "\n\n" +
                    "Kontrol edip kaydetmek için Add New Bone penceresi açılsın mı?\n" +
                    "Open the Add New Bone window to check and register them?",
                    "Add New Bone'u aç / Open Add New Bone",
                    "Daha sonra / Later");
                if (open)
                    AddNewBoneWindow.OpenForModel(unregistered[0]);
            }
        }

        /// <summary>True when the model is correctly named, already has a prefab and has a menu region.</summary>
        private static bool IsRegisteredBone(string modelAssetPath)
        {
            if (!BoneModelDiscovery.TryParseFileName(Path.GetFileNameWithoutExtension(modelAssetPath),
                    out string animal, out string stem, out _))
                return false;

            string prefabFull = Path.Combine(AnatomyVRSettings.ProjectRoot, BoneModelDiscovery.BonePrefabsFolder,
                                             BoneCatalog.MakeKey(animal, stem) + ".prefab");
            return File.Exists(prefabFull) && BoneCatalog.FindRegionForStem(stem) != null;
        }
    }
}
