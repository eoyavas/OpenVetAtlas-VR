using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Build;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;
using UnityEngine.XR.OpenXR.Features.Interactions;

namespace AnatomiVR.Editor
{
    /// <summary>
    /// Windows PC VR derlemesi (HTC Vive / Vive Pro, Valve Index, Oculus Rift / Link — SteamVR veya başka bir
    /// OpenXR çalışma zamanı üzerinden). Menü: Tools -> OpenVetAtlas Tools -> Build PC VR (Windows).
    /// Çıktı: &lt;APK çıktı klasörü&gt;/PC/OpenVetAtlasVR_PC_V{n}/OpenVetAtlasVR.exe (klasörün tamamı dağıtılır).
    ///
    /// Windows PC VR build (HTC Vive / Vive Pro, Valve Index, Oculus Rift / Link through SteamVR or another
    /// OpenXR runtime). Output: &lt;APK output folder&gt;/PC/OpenVetAtlasVR_PC_V{n}/OpenVetAtlasVR.exe
    /// (ship the whole folder).
    /// </summary>
    public static class PcVrBuilder
    {
        private const string FolderPrefix     = "OpenVetAtlasVR_PC_V";
        private const string ExeName          = "OpenVetAtlasVR.exe";
        private const string BuildReqFilePath = "Temp/TriggerPcVrBuild.req";
        private const string BuildStatusPath  = "Temp/PcVrBuildStatus.txt";
        private const string LogTag           = "[PcVrBuilder]";

        private static readonly Regex VersionFolderRegex = new Regex(
            @"^OpenVetAtlasVR_PC_V(\d+)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        [InitializeOnLoadMethod]
        private static void CheckPendingBuild()
        {
            if (!File.Exists(BuildReqFilePath))
                return;

            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
                    return;
                if (!File.Exists(BuildReqFilePath))
                    return;

                File.Delete(BuildReqFilePath);
                ExecuteBuild();
            };
        }

        public static void BuildPcVr()
        {
            try
            {
                File.WriteAllText(BuildStatusPath, $"STARTED|{DateTime.Now:HH:mm:ss}");
                Debug.Log($"{LogTag} 1/4: Windows + OpenXR (PC VR) ayarları yapılandırılıyor / configuring Windows + OpenXR (PC VR)...");

                if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneWindows64)
                {
                    Debug.Log($"{LogTag} Aktif platform Windows'a geçiriliyor / switching the active platform to Windows...");
                    File.WriteAllText(BuildReqFilePath, "BUILD");

                    bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);
                    if (!switched)
                    {
                        if (File.Exists(BuildReqFilePath)) File.Delete(BuildReqFilePath);
                        const string err = "Windows platformuna geçilemedi. / Could not switch to the Windows platform.";
                        File.WriteAllText(BuildStatusPath, $"FAILED|{err}");
                        Debug.LogError($"{LogTag} {err}");
                        return;
                    }

                    // Platform geçişi bu çağrı içinde tamamlanmaz (Unity derleme butonunu hâlâ kapalı görür);
                    // derleme, geçiş + script yeniden yüklemesi bittikten sonra başlar (CheckPendingBuild).
                    // Yeniden yükleme olmazsa bir sonraki editör karesinde başlar.
                    // The platform switch is not finished inside this call (Unity still reports the build button
                    // as disabled), so the build starts after the switch and script reload (CheckPendingBuild),
                    // or on the next editor tick if no reload happens.
                    EditorApplication.delayCall += CheckPendingBuild;
                    return;
                }

                ExecuteBuild();
            }
            catch (Exception ex)
            {
                File.WriteAllText(BuildStatusPath, $"FAILED|{ex}");
                Debug.LogError($"{LogTag} Hata / Error: {ex}");
            }
        }

        /// <summary>
        /// Windows (Standalone) için OpenXR kumanda profillerini açar: HTC Vive, Valve Index, Oculus Touch.
        /// Enables the OpenXR controller profiles for Windows (Standalone): HTC Vive, Valve Index, Oculus Touch.
        /// </summary>
        internal static void ConfigurePcVrSettings()
        {
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);

            OpenXRSettings standalone = OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.Standalone);
            if (standalone == null)
            {
                Debug.LogWarning($"{LogTag} Windows için OpenXR ayarı bulunamadı / no OpenXR settings for Windows.");
                return;
            }

            EnableFeature<HTCViveControllerProfile>(standalone);
            EnableFeature<ValveIndexControllerProfile>(standalone);
            EnableFeature<OculusTouchControllerProfile>(standalone);
            AssetDatabase.SaveAssets();
        }

        private static void EnableFeature<T>(OpenXRSettings settings) where T : OpenXRFeature
        {
            T feature = settings.GetFeature<T>();
            if (feature == null || feature.enabled)
                return;

            feature.enabled = true;
            EditorUtility.SetDirty(feature);
            Debug.Log($"{LogTag} OpenXR (Windows): {typeof(T).Name} açıldı / enabled.");
        }

        private static int DetermineNextVersion(string pcRoot)
        {
            if (!Directory.Exists(pcRoot))
                return 1;

            int max = 0;
            foreach (string dir in Directory.GetDirectories(pcRoot))
            {
                Match m = VersionFolderRegex.Match(Path.GetFileName(dir));
                if (m.Success && int.TryParse(m.Groups[1].Value, out int v) && v > max)
                    max = v;
            }
            return max + 1;
        }

        private static void ExecuteBuild()
        {
            try
            {
                // 1. Sahne, prefab'lar, menü ve Addressables (Quest derlemesiyle aynı hazırlık)
                // Scene, prefabs, menu and Addressables (same preparation as the Quest build)
                AnatomySetupTool.PrepareSceneAndAddressablesForBuild();
                ConfigurePcVrSettings();

                string pcRoot = Path.Combine(AnatomyVRSettings.ApkOutputDirectory, "PC");
                Directory.CreateDirectory(pcRoot);
                int version = DetermineNextVersion(pcRoot);
                string outputDir = Path.Combine(pcRoot, $"{FolderPrefix}{version}");
                string exePath = Path.Combine(outputDir, ExeName);

                // 2. Addressables (Windows içeriği / Windows content)
                File.WriteAllText(BuildStatusPath, $"BUILDING_ADDRESSABLES|{DateTime.Now:HH:mm:ss}");
                Debug.Log($"{LogTag} 2/4: Addressables (Windows) derleniyor / building...");
                AddressableAssetSettings addrSettings = AddressableAssetSettingsDefaultObject.GetSettings(true);
                if (addrSettings != null)
                {
                    AddressableAssetSettings.CleanPlayerContent(addrSettings.ActivePlayerDataBuilder);
                    AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult addrResult);
                    if (!string.IsNullOrEmpty(addrResult.Error))
                        Debug.LogWarning($"{LogTag} Addressables: {addrResult.Error}");
                }

                // 3. Windows player
                File.WriteAllText(BuildStatusPath, $"BUILDING_PLAYER|{DateTime.Now:HH:mm:ss}");
                Debug.Log($"{LogTag} 3/4: Windows derlemesi başlıyor / building -> {exePath}");
                BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { "Assets/Scenes/MainLab.unity" },
                    locationPathName = exePath,
                    targetGroup = BuildTargetGroup.Standalone,
                    target = BuildTarget.StandaloneWindows64,
                    options = BuildOptions.None
                });

                BuildSummary summary = report.summary;
                if (summary.result == BuildResult.Succeeded)
                {
                    double sizeMb = summary.totalSize / (1024.0 * 1024.0);
                    File.WriteAllText(BuildStatusPath, $"SUCCEEDED|{exePath}|{sizeMb:F1} MB|{summary.totalTime.TotalSeconds:F1}s");
                    Debug.Log($"{LogTag} 4/4: PC VR derlemesi hazır / build ready: {outputDir} | {sizeMb:F1} MB | {summary.totalTime.TotalSeconds:F1} s. " +
                              "Klasörün tamamını paylaşın; SteamVR açıkken OpenVetAtlasVR.exe'yi çalıştırın. / " +
                              "Share the whole folder; run OpenVetAtlasVR.exe with SteamVR running.");
                    EditorUtility.RevealInFinder(exePath);
                }
                else
                {
                    string msg = $"FAILED|Result={summary.result}, Errors={summary.totalErrors}";
                    File.WriteAllText(BuildStatusPath, msg);
                    Debug.LogError($"{LogTag} PC VR derlemesi başarısız / build failed: {msg}");
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(BuildStatusPath, $"FAILED|{ex}");
                Debug.LogError($"{LogTag} Hata / Error: {ex}");
            }
        }
    }
}
