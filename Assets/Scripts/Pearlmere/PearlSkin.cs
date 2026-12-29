using System.Collections.Generic;
using System.Globalization;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>
    /// What the windows of Pearlmere are made of: shell, pearl, gold and coral, painted by Doc/Dev/PixelArt/pearl_ui.py. The letters are the game's own.
    /// They sit on whole dots only at 20, 30 and 40.
    /// </summary>
    public static class PearlSkin
    {
        /// <summary>Units of the canvas to one painted dot.</summary>
        public const float Dot = 2f;

        public static readonly Color Ink = new(.11f, .17f, .30f), Soft = new(.34f, .41f, .54f), Price = new(.56f, .31f, .06f), Red = new(.71f, .24f, .25f), Green = new(.11f, .48f, .38f),
            Cream = new(1f, .96f, .89f), Pale = new(.74f, .86f, .90f), Gold = new(1f, .88f, .54f);

        private const string Sheet = "PixelArt/PearlUi";
        private static readonly Dictionary<string, Sprite> parts = new();

        public static Sprite Part(string name)
        {
            if (parts.TryGetValue(name, out var known) && known) return known;
            var sheet = Resources.Load<Texture2D>(Sheet);
            var list = Resources.Load<TextAsset>(Sheet);
            if (!sheet || !list) return null;
            foreach (string line in list.text.Split('\n'))
            {
                string[] p = line.Trim().Split(' ');
                if (p.Length != 7 || p[0] != name) continue;
                float N(int i) => int.Parse(p[i], CultureInfo.InvariantCulture);
                var one = Sprite.Create(sheet, new Rect(N(1), sheet.height - N(2) - N(4), N(3), N(4)), Vector2.one * .5f, 100f, 0, SpriteMeshType.FullRect, new Vector4(N(5), N(6), N(5), N(6)));
                one.name = name;
                return parts[name] = one;
            }
            Debug.LogError("PearlUi has no part " + name);
            return null;
        }

        /// <summary>A frame of any size: its corners stay as they were painted, its edges and its middle repeat.</summary>
        public static Image Frame(Transform parent, string name, string part)
        {
            var image = PixelUi.Box(parent, name, Color.white);
            image.type = Image.Type.Tiled;
            image.gameObject.AddComponent<PearlFrame>();
            Dress(image, part);
            return image;
        }

        public static void Dress(Image image, string part)
        {
            image.sprite = Part(part);
            if (image.TryGetComponent(out PearlFrame frame)) frame.Fit();
        }

        /// <summary>A piece just as it was painted.</summary>
        public static Image Piece(Transform parent, string part, float x, float y)
        {
            var image = PixelUi.Icon(parent, part, Part(part));
            if (image.sprite) PixelUi.At(image, x, y, image.sprite.rect.width * Dot, image.sprite.rect.height * Dot);
            return image;
        }

        /// <summary>A button of sea glass, or a dull one that does nothing.</summary>
        public static Button Press(Transform parent, string name, string words, string part, int size = PixelUi.HeadText, bool may = true)
        {
            var face = Frame(parent, name, may ? part : "off");
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            PixelUi.Relax(button);
            button.interactable = may;
            var text = PixelUi.Label(face.transform, "Label", words, size, Cream, TextAnchor.MiddleCenter);
            PixelUi.Stretch(text.rectTransform, 8f, 2f, 8f, 10f);
            PixelUiInk.Shade(text);
            return button;
        }

        /// <summary>The next larger size that ends with a whole scallop on the rim of a window.</summary>
        public static float Whole(float size) => 160f + Mathf.Max(0f, Mathf.Ceil((size - 160f) / 32f - .001f)) * 32f;
    }

    /// <summary>Keeps the dots of a frame as large as those of the letters, whatever the size of the screen.</summary>
    public sealed class PearlFrame : MonoBehaviour
    {
        private Image image;
        private float dot;

        private void LateUpdate() => Fit();

        public void Fit()
        {
            if (!image && !TryGetComponent(out image)) return;
            float now = PixelUi.Dot(image.canvas);
            if (Mathf.Approximately(now, dot)) return;
            dot = now;
            image.pixelsPerUnitMultiplier = 1f / now;
        }
    }
}
