using UnityEngine;
using UnityEngine.XR;

namespace AnatomiVR.XR
{
    /// <summary>
    /// Kumanda tuşlarını cihazdan bağımsız okur. Meta Quest / Touch (ve Valve Index) kumandalarında X/A, Y/B ve
    /// joystick kullanılır; HTC Vive (Vive Pro) kumandalarında bu tuşlar olmadığı için karşılıkları:
    ///
    ///   İşlev                          Quest / Touch            HTC Vive
    ///   ─────────────────────────────  ───────────────────────  ─────────────────────────────────────────
    ///   Pinler (kısa) / Bölge renkleri  X / A                    Menü tuşu (trackpad'in üstündeki)
    ///   (uzun basış)
    ///   Havada asma / döndürme          Y / B                    Trackpad ORTASINA basma
    ///   Tutulan kemiği silme            Joystick tıklama L3 / R3 Kemik o eldeyken trackpad ORTASINA basma
    ///   Yürüme (sol) / dönme (sağ)      Joystick                 Trackpad KENARINA basılı tutma
    ///   Tutma / seçme                   Grip / Tetik             Grip / Tetik (aynı)
    ///
    /// Reads controller buttons independent of the device. Quest / Touch (and Valve Index) controllers use X/A, Y/B
    /// and the thumbstick; HTC Vive (Vive Pro) wands have none of these, so they map to: menu button = pins / region
    /// colors, trackpad center press = float / rotate (and delete while holding a bone), trackpad edge press =
    /// walk (left) / turn (right). Grip and trigger are the same on both.
    /// </summary>
    public static class VRControllerInput
    {
        /// <summary>
        /// Vive trackpad'inde bu yarıçapın içi "orta", dışı "kenar" sayılır (eksen 0–1).
        /// On the Vive trackpad, inside this radius is "center", outside is "edge" (axis 0–1).
        /// </summary>
        public const float VivePadCenterRadius = 0.45f;

        /// <summary>True for HTC Vive / Vive Pro wands (no X/A/Y/B buttons, trackpad instead of a thumbstick).</summary>
        public static bool IsViveWand(InputDevice dev)
        {
            if (!dev.isValid)
                return false;

            string name = (dev.name ?? string.Empty).ToLowerInvariant();
            string manufacturer = (dev.manufacturer ?? string.Empty).ToLowerInvariant();

            // Vive Focus / Cosmos kumandaları X/A/Y/B'lidir; yalnızca klasik "Vive Controller" (wand) farklıdır.
            // Vive Focus / Cosmos controllers have X/A/Y/B; only the classic "Vive Controller" wand differs.
            if (name.Contains("cosmos") || name.Contains("focus"))
                return false;

            return name.Contains("vive controller") ||
                   name.Contains("vive wand") ||
                   (manufacturer.Contains("htc") && name.Contains("controller"));
        }

        /// <summary>Pin / region-color button: X or A on Quest, the menu button on a Vive wand.</summary>
        public static bool PinsButton(InputDevice dev)
        {
            if (!dev.isValid)
                return false;

            if (IsViveWand(dev))
                return dev.TryGetFeatureValue(CommonUsages.menuButton, out bool menu) && menu;

            return dev.TryGetFeatureValue(CommonUsages.primaryButton, out bool primary) && primary;
        }

        /// <summary>Float / rotate button: Y or B on Quest, trackpad center press on a Vive wand.</summary>
        public static bool FloatButton(InputDevice dev)
        {
            if (!dev.isValid)
                return false;

            if (IsViveWand(dev))
                return IsVivePadPressed(dev, out Vector2 axis) && axis.magnitude < VivePadCenterRadius;

            return dev.TryGetFeatureValue(CommonUsages.secondaryButton, out bool secondary) && secondary;
        }

        /// <summary>
        /// Delete-held-bone button: thumbstick click (L3 / R3) on Quest, trackpad center press on a Vive wand.
        /// It only deletes when a bone is held in that hand; otherwise the same Vive press floats the bone.
        /// </summary>
        public static bool StickClick(InputDevice dev)
        {
            if (!dev.isValid)
                return false;

            if (IsViveWand(dev))
                return IsVivePadPressed(dev, out Vector2 axis) && axis.magnitude < VivePadCenterRadius;

            return dev.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out bool click) && click;
        }

        /// <summary>
        /// Walk / turn axis: the thumbstick on Quest. On a Vive wand only while the trackpad edge is pressed,
        /// so a thumb resting on the pad does not move the player.
        /// </summary>
        public static Vector2 LocomotionAxis(InputDevice dev)
        {
            if (!dev.isValid)
                return Vector2.zero;

            if (IsViveWand(dev))
            {
                if (IsVivePadPressed(dev, out Vector2 axis) && axis.magnitude >= VivePadCenterRadius)
                    return axis;
                return Vector2.zero;
            }

            return dev.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 stick) ? stick : Vector2.zero;
        }

        private static bool IsVivePadPressed(InputDevice dev, out Vector2 axis)
        {
            axis = Vector2.zero;
            if (!(dev.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out bool pressed) && pressed))
                return false;

            dev.TryGetFeatureValue(CommonUsages.primary2DAxis, out axis);
            return true;
        }
    }
}
