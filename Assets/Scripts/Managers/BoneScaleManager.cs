using System;
using UnityEngine;

namespace AnatomiVR.Managers
{
    /// <summary>
    /// Sahnedeki tüm kemiklerin ortak görüntüleme ölçeği.
    /// Değer gerçek boyutun katıdır: 1.0 = Blender'daki gerçek boyut, 2.5 = standart (prefab'ların kurulduğu ölçek).
    /// Kullanıcı Akıllı Ekran'ın altındaki ölçek barından 0.5 – 3.0 arasında 0.5'lik kademelerle seçer;
    /// masadaki kemikler anında, sonradan çağrılan kemikler doğdukları anda bu ölçeği alır.
    ///
    /// Shared display scale for every bone in the scene, as a multiple of real size: 1.0 = real size from
    /// Blender, 2.5 = standard (the scale prefabs are built at). Chosen from the scale bar under the Smart
    /// Screen in 0.5 steps between 0.5 and 3.0; bones on the table update at once, new bones spawn with it.
    /// </summary>
    public static class BoneScaleManager
    {
        /// <summary>Prefab'ların kurulduğu ölçek (AnatomySetupTool.BoneDisplayScale ile aynı). / Scale prefabs are built at.</summary>
        public const float StandardScale = 2.5f;

        /// <summary>Bardaki kademeler (gerçek boyutun katı). / Bar steps (multiples of real size).</summary>
        public static readonly float[] Steps = { 0.5f, 1.0f, 1.5f, 2.0f, 2.5f, 3.0f };

        /// <summary>Şu anki ölçek (gerçek boyutun katı). / Current scale (multiple of real size).</summary>
        public static float CurrentScale { get; private set; } = StandardScale;

        /// <summary>Şu anki ölçeğin standarda oranı (2.5 → 1.0, 1.0 → 0.4). / Current scale relative to the standard.</summary>
        public static float RelativeToStandard => CurrentScale / StandardScale;

        /// <summary>Ölçek değiştiğinde (yeni ölçek ile) tetiklenir. / Raised with the new scale when it changes.</summary>
        public static event Action<float> ScaleChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            // Domain reload kapalıyken bile her Play'de standarttan başla.
            // Start from the standard on every Play, even with domain reload disabled.
            CurrentScale = StandardScale;
            ScaleChanged = null;
        }

        public static void SetScale(float scale)
        {
            float clamped = Mathf.Clamp(scale, Steps[0], Steps[Steps.Length - 1]);
            if (Mathf.Approximately(clamped, CurrentScale))
                return;

            CurrentScale = clamped;
            Debug.Log($"[BoneScale] Kemik ölçeği / Bone scale = {CurrentScale:0.0}× gerçek boyut / real size");
            ScaleChanged?.Invoke(CurrentScale);
        }
    }
}
