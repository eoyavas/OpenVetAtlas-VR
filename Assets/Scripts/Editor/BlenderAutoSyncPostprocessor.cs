using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AnatomiVR.Editor
{
    /// <summary>
    /// Bir kemik modeli (FBX/OBJ) 'Assets/Models/Bones' içine aktarıldığında bunu algılar ve kemik
    /// prefab'larını yeniden oluşturmak için onay ister; hiçbir zaman sessizce yeniden kurulum yapmaz.
    /// Opsiyonel harici klasör senkronizasyonu (Preferences → Anatomi VR) açıksa, o klasörü 2 saniyede
    /// bir kontrol edip daha yeni modelleri projeye kopyalar.
    ///
    /// Detects bone models (FBX/OBJ) imported into Assets/Models/Bones and asks before rebuilding the
    /// bone prefabs; never rebuilds silently. Polls the optional external sync folder only when enabled.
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
                      $"→ Tools/Anatomi VR/Otomatik Sistem Kurulumu or Preferences → Anatomi VR.");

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

            int choice = EditorUtility.DisplayDialogComplex(
                "Anatomi VR — Kemik Modeli / Bone Model",
                "Aşağıdaki kemik modelleri içe aktarıldı veya güncellendi:\n" +
                "The following bone models were imported or updated:\n\n" +
                list + "\n\n" +
                "Kemik prefab'ları, menü verisi ve Addressables şimdi güncellensin mi? (Sahne değişmez.)\n" +
                "Rebuild bone prefabs, menu data and Addressables now? (The scene is not changed.)",
                "Güncelle / Rebuild",
                "Daha sonra / Later",
                "Bir daha sorma / Don't ask again");

            switch (choice)
            {
                case 0:
                    AnatomySetupTool.RebuildBonePrefabsAndMenu();
                    break;
                case 2:
                    AnatomyVRSettings.PromptAfterBoneImport = false;
                    Debug.Log($"{LogTag} İçe aktarma sonrası onay kapatıldı; Preferences → Anatomi VR'dan tekrar açılabilir. / " +
                              "Prompt disabled; re-enable in Preferences → Anatomi VR.");
                    break;
            }
        }
    }
}
