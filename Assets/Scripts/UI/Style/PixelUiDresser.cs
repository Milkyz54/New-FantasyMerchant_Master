using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Put on a canvas or node that draws itself and must stay as it is.</summary>
    [DisallowMultipleComponent]
    public sealed class PixelUiKeep : MonoBehaviour { }

    /// <summary>
    /// Dresses every window of the game in the pixel kit as it opens. The windows were built one by one with flat coloured rectangles; this
    /// looks at each rectangle's size, place and use and gives it a frame, a card, a slot, a button. Panels keep their own code.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PixelUiDresser : MonoBehaviour
    {
        private static readonly Vector2 Screen1080 = new(1920f, 1080f);
        private const float WindowArea = 52000f, WindowSide = 130f, SmallWriting = 17.5f, SmallWindow = 330f, Enlarge = 1.4f;

        private readonly Dictionary<Canvas, (int nodes, int graphics, Graphic last)> seen = new();
        private readonly List<PixelUiLook> looks = new();
        private readonly List<PixelUiInk> inks = new();
        private readonly HashSet<Graphic> done = new();
        private readonly List<Graphic> batch = new();
        private float sweep;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Begin()
        {
            if (FindFirstObjectByType<PixelUiDresser>() || !PixelUi.Sheet) return;
            var host = new GameObject("__PixelUiDresser");
            DontDestroyOnLoad(host);
            host.AddComponent<PixelUiDresser>();
        }

        private void LateUpdate()
        {
            bool all = Time.unscaledTime >= sweep;
            if (all)
            {
                sweep = Time.unscaledTime + 1f;
                done.RemoveWhere(g => !g);
            }
            batch.Clear();
            foreach (Canvas canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (!canvas.isActiveAndEnabled || canvas.rootCanvas.renderMode == RenderMode.WorldSpace) continue;
                if (canvas.isRootCanvas) FollowScreen(canvas);
                IList<Graphic> list = GraphicRegistry.GetGraphicsForCanvas(canvas);
                var now = (canvas.transform.hierarchyCount, list.Count, list.Count > 0 ? list[^1] : null);          // a new graphic always joins at the end
                if (!all && seen.TryGetValue(canvas, out var before) && before == now) continue;
                seen[canvas] = now;
                for (int i = 0; i < list.Count; i++) if (!done.Contains(list[i])) batch.Add(list[i]);
            }
            if (batch.Count > 0)
            {
                Canvas.ForceUpdateCanvases();                                                    // sizes are only known after the layout ran
                foreach (Graphic g in batch) if (g is Image image) Look(image);
                foreach (Graphic g in batch) if (g is Text or TMP_Text) Write(g);
            }
            for (int i = looks.Count - 1; i >= 0; i--) if (!looks[i] || !looks[i].Check()) looks.RemoveAt(i);
            for (int i = inks.Count - 1; i >= 0; i--) if (!inks[i] || !inks[i].Check()) inks.RemoveAt(i);
        }

        private void Write(Graphic g)
        {
            if (!g || !done.Add(g) || g.GetComponentInParent<PixelUiKeep>(true)) return;
            PixelUi.Skin under = Under(g.rectTransform);
            PixelUiInk ink = PixelUiInk.Dress(g, under == PixelUi.Skin.None ? PixelUiInk.Ground.Open : PixelUi.IsLight(under) ? PixelUiInk.Ground.Paper : PixelUiInk.Ground.Dark);
            inks.Add(ink);
        }

        /// <summary>What a text lies on: the nearest dressed thing below it, among its neighbours and the things that hold it.</summary>
        private static PixelUi.Skin Under(RectTransform text)
        {
            Vector3 middle = text.TransformPoint(text.rect.center);
            for (Transform at = text; at.parent && !at.GetComponent<Canvas>(); at = at.parent)
            {
                for (int i = at.GetSiblingIndex() - 1; i >= 0; i--)
                {
                    Transform by = at.parent.GetChild(i);
                    if (by.gameObject.activeInHierarchy && by.TryGetComponent(out PixelUiLook near) && near.Shown is not (PixelUi.Skin.None or PixelUi.Skin.Line) && Covers((RectTransform)by, middle)) return near.Shown;
                }
                if (at.parent.TryGetComponent(out PixelUiLook look) && look.Shown != PixelUi.Skin.None) return look.Shown;
            }
            return PixelUi.Skin.None;
        }

        private static bool Covers(RectTransform rt, Vector3 world) => rt.rect.Contains((Vector2)rt.InverseTransformPoint(world));

        private void Look(Image image)
        {
            if (!image || !done.Add(image)) return;
            if (image.TryGetComponent(out PixelUiLook made))
            {
                looks.Add(made);
                if (made.Skin is PixelUi.Skin.Window or PixelUi.Skin.Tome) PixelUiDrag.Hang(image);
                return;
            }
            if (image.GetComponentInParent<PixelUiKeep>(true)) return;
            for (Transform over = image.transform.parent; over; over = over.parent) if (over.TryGetComponent(out Image outer) && !done.Contains(outer)) { Look(outer); break; }
            if (image.TryGetComponent(out Mask mask) && (!image.sprite || Plain(image.sprite)))
            {
                mask.showMaskGraphic = false;                                                    // it cuts the list off; it is not a white sheet behind it
                return;
            }

            if (image.sprite && !Plain(image.sprite)) return;
            if (image.name.StartsWith("Heart_") && Square(image.rectTransform.rect, 40f) && PixelUi.Picture("heart_pale") is { } heart && heart)
            {
                image.sprite = heart;
                image.preserveAspect = true;
                return;
            }

            if (!Judge(image, out PixelUi.Skin skin, out bool byColour)) return;
            if (image.sprite) image.sprite = null;
            looks.Add(PixelUiLook.Put(image, skin, byColour));
            if (skin == PixelUi.Skin.Window)
            {
                Zoom(image);
                PixelUiWindow.Hang(image);
                PixelUiDrag.Hang(image);
            }
            if (image.TryGetComponent(out Button button)) PixelUi.Relax(button);
        }

        private static bool Plain(Sprite s) => s.name is "UISprite" or "Background" or "InputFieldBackground" or "Knob" or "UIMask" or "Checkmark" or "DropdownArrow";

        /// <summary>Decides what a flat rectangle is.</summary>
        private static bool Judge(Image image, out PixelUi.Skin skin, out bool byColour)
        {
            skin = PixelUi.Skin.None;
            byColour = false;
            Rect r = image.rectTransform.rect, screen = ((RectTransform)image.canvas.rootCanvas.transform).rect;
            if (r.width < 2f || r.height < 2f) return false;
            RectTransform rt = image.rectTransform;
            if (r.width >= screen.width * .97f && r.height >= screen.height * .97f && rt.anchorMin == Vector2.zero && rt.anchorMax == Vector2.one) return false;       // a dimmed screen
            string id = image.name.ToLowerInvariant();
            if (image.TryGetComponent(out Selectable control))
            {
                switch (control)
                {
                    case Scrollbar: skin = PixelUi.Skin.Groove; return true;
                    case InputField or TMP_InputField or Dropdown or TMP_Dropdown: skin = PixelUi.Skin.Field; return true;
                    case Button when image.color.a >= .02f:
                        string label = image.GetComponentInChildren<Text>(true) is { } t && t ? t.text : image.GetComponentInChildren<TMP_Text>(true) is { } m && m ? m.text : string.Empty;
                        bool shut = label.Trim() is "X" or "x" or "×" or "✕" || label.StartsWith("Close");
                        if (!shut && r.height > 74f && r.width > 120f) { skin = PixelUi.Skin.Card; return true; }
                        if (!shut && label.Length == 0 && Square(r, 130f)) { skin = PixelUi.Skin.Slot; return true; }
                        if (!shut && Leans(image) && PixelUi.ButtonFor(image.color) is PixelUi.Skin.Wood or PixelUi.Skin.Grey) { skin = Host(image.transform) is { } card && card && card.Skin == PixelUi.Skin.Card ? PixelUi.Skin.None : PixelUi.Skin.Card; return true; }     // a line of a list
                        skin = shut ? PixelUi.Skin.Red : PixelUi.Skin.Wood;
                        byColour = !shut;
                        return true;
                }
            }
            if (image.color.a < .02f) return false;
            if (image.GetComponentInParent<Scrollbar>(true) is { } bar && bar && bar.handleRect == image.rectTransform) { skin = PixelUi.Skin.Knob; return true; }
            if (image.GetComponentInParent<Slider>(true) is { } slide && slide)
            {
                skin = slide.fillRect == image.rectTransform ? PixelUi.Skin.Fill : slide.handleRect == image.rectTransform ? PixelUi.Skin.Knob : PixelUi.Skin.Groove;
                return true;
            }
            if (image.GetComponentInParent<Toggle>(true) is { } box && box && Square(r, 60f)) { skin = box.graphic == image ? PixelUi.Skin.Tick : PixelUi.Skin.Field; return true; }
            if (image.type == Image.Type.Filled) { skin = PixelUi.Skin.Fill; return image.fillMethod == Image.FillMethod.Horizontal; }
            if (r.height <= 40f && (id.Contains("fill") || id.Contains("progress"))) { skin = PixelUi.Skin.Fill; return true; }
            if (r.height <= 40f && r.width > r.height * 2f && (id.Contains("track") || id.Contains("barback") || id.Contains("barbg") || HasFill(image.transform))) { skin = PixelUi.Skin.Groove; return true; }
            PixelUiLook host = Host(image.transform);
            if (r.width <= 5f || r.height <= 5f) { skin = PixelUi.Skin.Line; return host; }
            if (!host)
            {
                skin = r.width * r.height >= WindowArea && Mathf.Min(r.width, r.height) >= WindowSide ? PixelUi.Skin.Window : PixelUi.Skin.Plaque;
                return Mathf.Min(r.width, r.height) >= 14f;
            }
            var under = (RectTransform)host.transform;
            Rect h = under.rect;
            if (host.Skin == PixelUi.Skin.Window)
            {
                if (Mathf.Abs(h.width - r.width) < 27f && Mathf.Abs(h.height - r.height) < 27f) return true;           // the same sheet again
                float top = under.InverseTransformPoint(image.rectTransform.TransformPoint(new Vector3(0f, r.yMax))).y;
                if (!image.GetComponentInParent<ScrollRect>(true) && r.width >= h.width * .8f && h.yMax - top < 32f && r.height <= Mathf.Min(130f, h.height * .36f)) { skin = PixelUi.Skin.Ribbon; return true; }
            }
            if (host.Skin is PixelUi.Skin.Plaque or PixelUi.Skin.Slot or PixelUi.Skin.Ribbon) { skin = PixelUi.Skin.Slot; return Square(r, 130f) && r.width > 18f; }
            if (Square(r, 200f)) { skin = PixelUi.Skin.Slot; return r.width > 18f; }
            skin = r.height > 150f || r.width * r.height > h.width * h.height * .34f ? host.Skin == PixelUi.Skin.Well ? PixelUi.Skin.None : PixelUi.Skin.Well : PixelUi.Skin.Card;
            if (skin == PixelUi.Skin.Card && host.Skin is PixelUi.Skin.Card or PixelUi.Skin.CardOn) skin = PixelUi.Skin.None;       // a card on a card is one frame too many
            return r.height >= 12f;
        }

        private static bool Leans(Image row) =>
            row.GetComponentInChildren<Text>(true) is { } t && t ? t.alignment is TextAnchor.UpperLeft or TextAnchor.MiddleLeft or TextAnchor.LowerLeft
            : row.GetComponentInChildren<TMP_Text>(true) is { } m && m && (m.horizontalAlignment & HorizontalAlignmentOptions.Left) != 0;

        private static bool Square(Rect r, float most) => Mathf.Max(r.width, r.height) <= most && r.width < r.height * 1.6f && r.height < r.width * 1.6f;

        private static bool HasFill(Transform t)
        {
            for (int i = 0; i < t.childCount; i++) if (t.GetChild(i).name.IndexOf("fill", System.StringComparison.OrdinalIgnoreCase) >= 0 && t.GetChild(i).TryGetComponent(out Image _)) return true;
            return false;
        }

        private static PixelUiLook Host(Transform of)
        {
            for (Transform at = of.parent; at; at = at.parent) if (at.TryGetComponent(out PixelUiLook look) && look.Skin != PixelUi.Skin.None) return look;
            return null;
        }

        /// <summary>
        /// Windows written in small letters are shown larger, as far as the screen allows.
        /// </summary>
        private static void Zoom(Image window)
        {
            Canvas root = window.canvas.rootCanvas;
            if (!root.TryGetComponent(out CanvasScaler scaler) || root.TryGetComponent(out PixelUiZoomed _)) return;
            root.gameObject.AddComponent<PixelUiZoomed>();
            if (scaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize || scaler.referenceResolution != Screen1080) return;
            int small = 0, all = 0, windows = 0;
            foreach (Graphic g in window.GetComponentsInChildren<Graphic>(true))
            {
                float size = g is Text t ? t.fontSize : g is TMP_Text m ? m.fontSize : 0f;
                if (size <= 0f) continue;
                all++;
                if (size < SmallWriting) small++;
            }
            foreach (Transform child in root.transform) if (child.TryGetComponent(out Image other) && other.rectTransform.rect.width * other.rectTransform.rect.height >= WindowArea) windows++;
            Rect r = window.rectTransform.rect;
            float zoom = (small * 2 > all || r.height < SmallWindow) && windows <= 2 ? Mathf.Clamp(Mathf.Min(1800f / r.width, 1010f / r.height), 1f, Enlarge) : 1f;
            if (zoom <= 1.01f) return;
            scaler.referenceResolution = Screen1080 / zoom;
            Apply(scaler);
        }

        /// <summary>A canvas counted in screen pixels would be tiny on a large screen; from now on it is counted in the units of the others.</summary>
        private static void FollowScreen(Canvas root)
        {
            if (root.renderMode != RenderMode.ScreenSpaceOverlay && !root.TryGetComponent(out CanvasScaler _) || root.TryGetComponent(out PixelUiKeep _)) return;
            if (!root.TryGetComponent(out CanvasScaler scaler)) scaler = root.gameObject.AddComponent<CanvasScaler>();
            if (scaler.uiScaleMode != CanvasScaler.ScaleMode.ConstantPixelSize) return;
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = Screen1080;
            scaler.matchWidthOrHeight = .5f;
            Apply(scaler);
        }

        private static void Apply(CanvasScaler scaler)
        {
            scaler.enabled = false;                                                               // switching it on again works the new size out at once
            scaler.enabled = true;
        }
    }

    /// <summary>Marks a canvas whose size was already settled.</summary>
    [DisallowMultipleComponent]
    public sealed class PixelUiZoomed : MonoBehaviour { }
}
