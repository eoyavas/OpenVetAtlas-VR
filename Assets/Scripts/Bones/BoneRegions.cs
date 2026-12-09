using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AnatomiVR.Bones
{
    /// <summary>
    /// Bir kemik bölgesi: Blender'da kemiğin bir kısmına atanmış materyal (ör. "os_frontale").
    /// One bone region: a material assigned to part of the bone in Blender (e.g. "os_frontale").
    /// </summary>
    [Serializable]
    public class BoneRegion
    {
        [Tooltip("Etikette görünen ad (ör. Os frontale) / Name shown on the label")]
        public string displayName;

        [Tooltip("Mesh'teki alt mesh (materyal yuvası) sırası / Sub-mesh (material slot) index")]
        public int subMeshIndex;

        [Tooltip("Blender'daki bölge rengi / Region color from Blender")]
        public Color color = Color.white;

        [Tooltip("Lazer üzerine gelince ad gösterilsin mi (Bone ve boşluk için kapalı) / Show the name on hover")]
        public bool showLabel = true;
    }

    /// <summary>
    /// Çok materyalli kemikler (ör. kafatası) için renkli bölgeler:
    /// 1) Her bölge Blender'daki rengiyle gösterilir; "Bone" materyali fildişi kalır.
    /// 2) VR lazeri veya PC faresi kemiğin hangi bölgesine değiyorsa o bölgenin adı küçük bir etikette görünür.
    ///    Pin küreciğinin üzerindeyken pin önceliklidir.
    /// 3) Bölge renkleri [B] tuşuyla (VR'da [X]/[A] uzun basış) açılıp kapanır; kapalıyken kemik tamamen fildişidir.
    /// Prefab kurulumu (AnatomySetupTool) bu bileşeni yalnızca birden fazla materyali olan kemiklere ekler.
    ///
    /// Colored regions for multi-material bones (e.g. the skull): each region keeps its Blender color, the
    /// "Bone" material stays ivory, the region under the laser/mouse shows its name, and [B] (VR: hold X/A)
    /// toggles the colors. Added by the setup tool only to bones with more than one material.
    /// </summary>
    [DisallowMultipleComponent]
    public class BoneRegions : MonoBehaviour
    {
        [Tooltip("Her materyal yuvası için bir kayıt / One entry per material slot")]
        public List<BoneRegion> regions = new List<BoneRegion>();

        [Tooltip("Renkler açıkken yuvaların materyalleri / Slot materials while colors are on")]
        public Material[] coloredMaterials;

        [Tooltip("Renkler kapalıyken tüm yuvalarda kullanılan fildişi materyal / Ivory material used when colors are off")]
        public Material plainMaterial;

        private static readonly List<BoneRegions> Active = new List<BoneRegions>();

        /// <summary>Masada renkli bölgeli en az bir kemik var mı? / Is any region bone on the table?</summary>
        public static bool AnyActive => Active.Count > 0;

        /// <summary>Bölge renkleri açık mı (varsayılan: açık)? / Are region colors on (default: on)?</summary>
        public static bool ColorsVisible { get; private set; } = true;

        private const int RaySourceCount = 3; // 0 = sol / left, 1 = sağ / right, 2 = fare / mouse
        private const float LabelWorldScale = 0.00042f;
        private static readonly Color LabelBgColor = new Color(0.02f, 0.07f, 0.14f, 0.92f);
        private static readonly Color LabelTextColor = new Color(0.95f, 0.98f, 1.00f, 1.00f);

        private static int _lastUpdateFrame = -1;
        private static readonly RegionLabel[] Labels = new RegionLabel[RaySourceCount];

        private MeshRenderer _renderer;
        private BoneAnatomicalLabels _labelSystem;
        private int[] _subMeshTriangleEnds;
        private BoneRegion[] _regionBySubMesh;

        private class RegionLabel
        {
            public GameObject Root;
            public RectTransform Rect;
            public TextMeshProUGUI Text;
            public Image Accent;
            public string CurrentText;
        }

        private void Awake()
        {
            _renderer = GetComponentInChildren<MeshRenderer>(true);
            _labelSystem = GetComponent<BoneAnatomicalLabels>();

            MeshFilter mf = GetComponentInChildren<MeshFilter>(true);
            Mesh mesh = mf != null ? mf.sharedMesh : null;
            int subCount = mesh != null ? mesh.subMeshCount : 0;

            // MeshCollider.triangleIndex, mesh.triangles dizisindeki sıradır: alt mesh'ler sırayla art arda gelir.
            // MeshCollider triangle indices follow mesh.triangles, where sub-meshes are concatenated in order.
            _subMeshTriangleEnds = new int[subCount];
            int running = 0;
            for (int i = 0; i < subCount; i++)
            {
                running += (int)(mesh.GetIndexCount(i) / 3);
                _subMeshTriangleEnds[i] = running;
            }

            _regionBySubMesh = new BoneRegion[subCount];
            if (regions != null)
            {
                foreach (BoneRegion r in regions)
                {
                    if (r != null && r.subMeshIndex >= 0 && r.subMeshIndex < subCount)
                        _regionBySubMesh[r.subMeshIndex] = r;
                }
            }
        }

        private void OnEnable()
        {
            if (!Application.isPlaying)
                return;

            if (!Active.Contains(this))
                Active.Add(this);
            ApplyColors();
        }

        private void OnDisable()
        {
            Active.Remove(this);
            if (Active.Count == 0)
                HideAllLabels();
        }

        private void Update()
        {
            if (!Application.isPlaying)
                return;

            UpdateGlobal();
        }

        /// <summary>
        /// Tüm bölgeli kemiklerde renkleri aç/kapat. / Toggle region colors on every region bone.
        /// </summary>
        public static void ToggleColorsVisible()
        {
            ColorsVisible = !ColorsVisible;
            for (int i = 0; i < Active.Count; i++)
            {
                if (Active[i] != null)
                    Active[i].ApplyColors();
            }

            if (!ColorsVisible)
                HideAllLabels();

            Debug.Log($"[BoneRegions] Kemik bölge renkleri {(ColorsVisible ? "açık" : "kapalı")} / Region colors {(ColorsVisible ? "on" : "off")}");
        }

        private void ApplyColors()
        {
            if (_renderer == null || coloredMaterials == null || coloredMaterials.Length == 0)
                return;

            if (ColorsVisible || plainMaterial == null)
            {
                _renderer.sharedMaterials = coloredMaterials;
                return;
            }

            var plain = new Material[coloredMaterials.Length];
            for (int i = 0; i < plain.Length; i++)
                plain[i] = plainMaterial;
            _renderer.sharedMaterials = plain;
        }

        // ─────────────── Lazer / fare altındaki bölgenin adı ───────────────

        private static void UpdateGlobal()
        {
            if (_lastUpdateFrame == Time.frameCount)
                return;
            _lastUpdateFrame = Time.frameCount;

            var kb = Keyboard.current;
            if (kb != null && kb.bKey.wasPressedThisFrame)
                ToggleColorsVisible();

            Camera cam = Camera.main;

            for (int source = 0; source < RaySourceCount; source++)
            {
                string text = null;
                Color accent = Color.white;
                Vector3 hitPoint = Vector3.zero;

                if (ColorsVisible && cam != null &&
                    BoneAnatomicalLabels.TryGetFrameRay(source, out Ray ray) &&
                    !BoneAnatomicalLabels.IsSourceHoveringPin(source))
                {
                    float bestDistance = float.MaxValue;
                    for (int i = 0; i < Active.Count; i++)
                    {
                        BoneRegions bone = Active[i];
                        if (bone == null || !bone.isActiveAndEnabled)
                            continue;

                        if (bone.TryHitRegion(ray, out RaycastHit hit, out BoneRegion region) && hit.distance < bestDistance)
                        {
                            bestDistance = hit.distance;
                            hitPoint = hit.point;
                            // Öndeki kemik kazanır; etiketsiz bölgeye (Bone, boşluk) değiyorsa etiket gösterilmez.
                            // The nearest bone wins; an unlabeled region (Bone, cavity) shows no label.
                            if (region != null && region.showLabel && !string.IsNullOrEmpty(region.displayName))
                            {
                                text = region.displayName;
                                accent = region.color;
                            }
                            else
                            {
                                text = null;
                            }
                        }
                    }
                }

                if (text != null)
                    ShowLabel(source, text, accent, hitPoint, cam);
                else
                    HideLabel(source);
            }
        }

        private bool TryHitRegion(Ray ray, out RaycastHit hit, out BoneRegion region)
        {
            hit = default;
            region = null;

            if (_labelSystem == null || _renderer == null)
                return false;

            // Ucuz ön kontrol: ışın kemiğin sınır kutusuna değmiyorsa tam mesh testine gerek yok.
            // Cheap pre-check: skip the exact mesh test when the ray misses the bone's bounds.
            Bounds b = _renderer.bounds;
            b.Expand(0.02f);
            if (!b.IntersectRay(ray))
                return false;

            MeshCollider exact = _labelSystem.EnsureExactSurfaceColliderSynced();
            if (exact == null)
                return false;

            exact.enabled = true;
            bool ok = exact.Raycast(ray, out hit, 4.0f);
            exact.enabled = false;
            if (!ok)
                return false;

            int sub = SubMeshOfTriangle(hit.triangleIndex);
            if (sub >= 0 && sub < _regionBySubMesh.Length)
                region = _regionBySubMesh[sub];
            return true;
        }

        private int SubMeshOfTriangle(int triangleIndex)
        {
            if (triangleIndex < 0 || _subMeshTriangleEnds == null)
                return -1;

            int lo = 0, hi = _subMeshTriangleEnds.Length - 1;
            while (lo <= hi)
            {
                int mid = (lo + hi) / 2;
                int start = mid == 0 ? 0 : _subMeshTriangleEnds[mid - 1];
                if (triangleIndex < start) hi = mid - 1;
                else if (triangleIndex >= _subMeshTriangleEnds[mid]) lo = mid + 1;
                else return mid;
            }
            return -1;
        }

        private static void ShowLabel(int source, string text, Color accent, Vector3 hitPoint, Camera cam)
        {
            RegionLabel label = Labels[source];
            if (label == null || label.Root == null)
            {
                label = CreateLabel(source);
                Labels[source] = label;
            }

            if (label.CurrentText != text)
            {
                label.CurrentText = text;
                label.Text.text = text;
                label.Rect.sizeDelta = new Vector2(Mathf.Max(150f, text.Length * 15f + 44f), 46f);
            }

            accent.a = 1f;
            label.Accent.color = accent;

            // Etiket, değilen noktanın biraz önünde ve üstünde durur ve kameraya döner.
            // The label sits slightly in front of and above the hit point, facing the camera.
            Vector3 toCam = (cam.transform.position - hitPoint).normalized;
            Vector3 pos = hitPoint + toCam * 0.04f + Vector3.up * 0.025f;
            label.Root.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(pos - cam.transform.position, Vector3.up));

            if (!label.Root.activeSelf)
                label.Root.SetActive(true);
        }

        private static void HideLabel(int source)
        {
            RegionLabel label = Labels[source];
            if (label != null && label.Root != null && label.Root.activeSelf)
                label.Root.SetActive(false);
        }

        private static void HideAllLabels()
        {
            for (int i = 0; i < RaySourceCount; i++)
                HideLabel(i);
        }

        private static RegionLabel CreateLabel(int source)
        {
            var root = new GameObject($"[BoneRegionLabel_{source}]", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;

            var rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200f, 46f);
            rect.localScale = Vector3.one * LabelWorldScale;

            var bg = new GameObject("Bg", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bg.transform.SetParent(root.transform, false);
            var bgRt = bg.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.sizeDelta = Vector2.zero;
            var bgImage = bg.GetComponent<Image>();
            bgImage.color = LabelBgColor;
            bgImage.raycastTarget = false;

            // Sol şerit bölgenin rengini taşır. / The left bar carries the region color.
            var bar = new GameObject("Accent", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bar.transform.SetParent(bg.transform, false);
            var barRt = bar.GetComponent<RectTransform>();
            barRt.anchorMin = new Vector2(0f, 0f);
            barRt.anchorMax = new Vector2(0f, 1f);
            barRt.pivot = new Vector2(0f, 0.5f);
            barRt.anchoredPosition = Vector2.zero;
            barRt.sizeDelta = new Vector2(10f, 0f);
            var barImage = bar.GetComponent<Image>();
            barImage.raycastTarget = false;

            var txt = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            txt.transform.SetParent(bg.transform, false);
            var txtRt = txt.GetComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = new Vector2(18f, 3f);
            txtRt.offsetMax = new Vector2(-8f, -3f);

            var tmp = txt.GetComponent<TextMeshProUGUI>();
            if (TMP_Settings.defaultFontAsset != null)
                tmp.font = TMP_Settings.defaultFontAsset;
            tmp.fontSize = 22f;
            tmp.fontStyle = FontStyles.Bold | FontStyles.Italic;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = LabelTextColor;
            tmp.raycastTarget = false;

            root.SetActive(false);

            return new RegionLabel { Root = root, Rect = rect, Text = tmp, Accent = barImage };
        }
    }
}
