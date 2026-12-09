using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using AnatomiVR.Managers;

namespace AnatomiVR.UI
{
    /// <summary>
    /// Akıllı Ekran'ın hemen altında, menü açık ya da kapalı her zaman görünen kemik ölçeği barı.
    /// 0.5× – 3.0× (gerçek boyutun katı) arası 6 kademe butonu; seçilen kademe vurgulanır ve
    /// sahnedeki tüm kemiklere (masadakiler + sonradan çağrılanlar) uygulanır.
    ///
    /// Bone scale bar right under the Smart Screen, always visible whether the menu is open or closed.
    /// Six step buttons from 0.5x to 3.0x real size; the chosen step is highlighted and applied to every
    /// bone in the scene (bones on the table and bones spawned later).
    /// </summary>
    public class BoneScaleBar : MonoBehaviour
    {
        public const string ObjectName = "BoneScaleBar";

        private const float BarWidth = 1060f;
        private const float BarHeight = 100f;
        private const float GapBelowScreen = 50f; // ekran çerçevesinin altında kalsın / clear the screen frame
        private const float TitleWidth = 250f;
        private const float StepWidth = 112f;
        private const float StepHeight = 66f;
        private const float StepSpacing = 12f;

        private static readonly Color BarBg = new Color(0.02f, 0.05f, 0.10f, 0.96f);
        private static readonly Color BarOutline = new Color(0.00f, 0.85f, 1.00f, 0.70f);
        private static readonly Color StepIdle = new Color(0.06f, 0.26f, 0.44f, 0.96f);
        private static readonly Color StepSelected = new Color(0.00f, 0.62f, 0.78f, 1.00f);
        private static readonly Color StepOutlineIdle = new Color(0.00f, 0.88f, 1.00f, 0.55f);
        private static readonly Color StepOutlineSelected = new Color(0.75f, 1.00f, 1.00f, 1.00f);

        private readonly List<Image> _stepImages = new List<Image>();
        private readonly List<Outline> _stepOutlines = new List<Outline>();
        private TextMeshProUGUI _titleTmp;
        private bool _english;

        /// <summary>
        /// Ana menü Canvas'ının altına barı kurar (zaten varsa yeniden kullanır).
        /// Builds the bar under the main menu canvas (reuses it if it already exists).
        /// </summary>
        public static BoneScaleBar Ensure(Canvas rootCanvas, TMP_FontAsset font)
        {
            if (rootCanvas == null)
                return null;

            Transform existing = rootCanvas.transform.Find(ObjectName);
            if (existing != null)
            {
                var bar = existing.GetComponent<BoneScaleBar>();
                if (bar != null)
                {
                    existing.gameObject.SetActive(true);
                    return bar;
                }
                Destroy(existing.gameObject);
            }

            var go = new GameObject(ObjectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Outline));
            go.transform.SetParent(rootCanvas.transform, false);
            var created = go.AddComponent<BoneScaleBar>();
            created.Build(font);
            return created;
        }

        private void Build(TMP_FontAsset font)
        {
            // Canvas'ın alt kenarının dışında, ortalı / Centered, just outside the canvas' bottom edge
            var rt = (RectTransform)transform;
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -GapBelowScreen);
            rt.sizeDelta = new Vector2(BarWidth, BarHeight);

            var bg = GetComponent<Image>();
            bg.color = BarBg;
            bg.raycastTarget = false;
            var outline = GetComponent<Outline>();
            outline.effectColor = BarOutline;
            outline.effectDistance = new Vector2(3f, 3f);

            // Başlık / Title
            var titleGO = new GameObject("Title", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            titleGO.transform.SetParent(transform, false);
            var titleRt = titleGO.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0f, 0f);
            titleRt.anchorMax = new Vector2(0f, 1f);
            titleRt.pivot = new Vector2(0f, 0.5f);
            titleRt.anchoredPosition = new Vector2(24f, 0f);
            titleRt.sizeDelta = new Vector2(TitleWidth, 0f);
            _titleTmp = titleGO.GetComponent<TextMeshProUGUI>();
            if (font != null) _titleTmp.font = font;
            _titleTmp.fontSize = 24f;
            _titleTmp.fontStyle = FontStyles.Bold;
            _titleTmp.alignment = TextAlignmentOptions.MidlineLeft;
            _titleTmp.color = new Color(0.90f, 0.98f, 1.00f, 1f);
            _titleTmp.raycastTarget = false;

            // Kademe butonları / Step buttons
            float[] steps = BoneScaleManager.Steps;
            float x = 24f + TitleWidth + 10f;
            for (int i = 0; i < steps.Length; i++)
            {
                float step = steps[i];
                var btnGO = new GameObject($"Step_{step:0.0}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Outline), typeof(Button));
                btnGO.transform.SetParent(transform, false);
                var brt = btnGO.GetComponent<RectTransform>();
                brt.anchorMin = new Vector2(0f, 0.5f);
                brt.anchorMax = new Vector2(0f, 0.5f);
                brt.pivot = new Vector2(0f, 0.5f);
                brt.anchoredPosition = new Vector2(x, 0f);
                brt.sizeDelta = new Vector2(StepWidth, StepHeight);
                x += StepWidth + StepSpacing;

                var img = btnGO.GetComponent<Image>();
                img.raycastTarget = true;
                var ol = btnGO.GetComponent<Outline>();
                ol.effectDistance = new Vector2(2f, 2f);

                var txtGO = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                txtGO.transform.SetParent(btnGO.transform, false);
                var trt = txtGO.GetComponent<RectTransform>();
                trt.anchorMin = Vector2.zero;
                trt.anchorMax = Vector2.one;
                trt.sizeDelta = Vector2.zero;
                var tmp = txtGO.GetComponent<TextMeshProUGUI>();
                if (font != null) tmp.font = font;
                tmp.text = $"{step:0.0}×";
                tmp.fontSize = 26f;
                tmp.fontStyle = FontStyles.Bold;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.color = Color.white;
                tmp.raycastTarget = false;

                btnGO.GetComponent<Button>().onClick.AddListener(() => BoneScaleManager.SetScale(step));

                _stepImages.Add(img);
                _stepOutlines.Add(ol);
            }

            RefreshTexts();
            RefreshSelection(BoneScaleManager.CurrentScale);
        }

        private void OnEnable()
        {
            BoneScaleManager.ScaleChanged -= RefreshSelection;
            BoneScaleManager.ScaleChanged += RefreshSelection;
            RefreshSelection(BoneScaleManager.CurrentScale);
        }

        private void OnDisable()
        {
            BoneScaleManager.ScaleChanged -= RefreshSelection;
        }

        /// <summary>Uygulama dili değişince çağrılır. / Called when the app language changes.</summary>
        public void SetEnglish(bool english)
        {
            _english = english;
            RefreshTexts();
        }

        private void RefreshTexts()
        {
            if (_titleTmp == null)
                return;

            _titleTmp.text = _english
                ? "BONE SCALE\n<size=17><color=#9FE9F5>1.0× = real size</color></size>"
                : "KEMİK ÖLÇEĞİ\n<size=17><color=#9FE9F5>1.0× = gerçek boyut</color></size>";
        }

        private void RefreshSelection(float current)
        {
            float[] steps = BoneScaleManager.Steps;
            for (int i = 0; i < _stepImages.Count && i < steps.Length; i++)
            {
                bool selected = Mathf.Approximately(steps[i], current);
                if (_stepImages[i] != null)
                    _stepImages[i].color = selected ? StepSelected : StepIdle;
                if (_stepOutlines[i] != null)
                {
                    _stepOutlines[i].effectColor = selected ? StepOutlineSelected : StepOutlineIdle;
                    _stepOutlines[i].effectDistance = selected ? new Vector2(3f, 3f) : new Vector2(2f, 2f);
                }
            }
        }
    }
}
