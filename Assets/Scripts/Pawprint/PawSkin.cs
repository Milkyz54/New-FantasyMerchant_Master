using System.Collections.Generic;
using System.Globalization;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;
using Skin = FantasyMerchant.UI.PixelUi.Skin;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// What the windows of Pawprint Harbor are made of: a small temple for cats, with ears, feet and a tail, a fish for the title, and buttons with ears. Painted by
    /// Doc/Dev/PixelArt/paw_ui.py. The windows ask for the same skins as everywhere else in the game; here each of them has its own picture.
    /// </summary>
    public static class PawSkin
    {
        private const string Sheet = "PixelArt/PawUi";
        private static readonly Dictionary<string, Sprite> parts = new();

        public static string PartOf(Skin skin) => skin switch
        {
            Skin.Window => "window", Skin.Night => "night", Skin.Plaque or Skin.Ribbon => "plate", Skin.CardOn => "card_on", Skin.Well => "well", Skin.Slot or Skin.SlotOn => "slot", Skin.Leaf => "leaf",
            Skin.Green => "green", Skin.Red => "red", Skin.Wood => "wood", Skin.Gold => "gold", Skin.Blue => "blue", Skin.Plum => "plum", Skin.Grey => "grey", Skin.Groove => "groove", Skin.Fill => "fill", _ => "card",
        };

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
            Debug.LogError("PawUi has no part " + name);
            return null;
        }

        /// <summary>A frame of any size: its corners stay as they were painted, its edges and its middle repeat.</summary>
        public static Image Frame(Transform parent, string name, Skin skin)
        {
            var image = PixelUi.Box(parent, name, Color.white);
            image.type = Image.Type.Tiled;
            image.gameObject.AddComponent<PearlFrame>();
            Dress(image, skin);
            return image;
        }

        public static Image Frame(Transform parent, string name, string part)
        {
            var image = Frame(parent, name, Skin.Window);
            image.sprite = Part(part);
            image.GetComponent<PearlFrame>().Fit();
            return image;
        }

        public static void Dress(Image image, Skin skin)
        {
            image.sprite = Part(PartOf(skin));
            if (image.TryGetComponent(out PearlFrame frame)) frame.Fit();
        }

        /// <summary>A piece just as it was painted.</summary>
        public static Image Piece(Transform parent, string part, float x, float y)
        {
            var image = PixelUi.Icon(parent, part, Part(part));
            if (image.sprite) PixelUi.At(image, x, y, image.sprite.rect.width * PearlSkin.Dot, image.sprite.rect.height * PearlSkin.Dot);
            return image;
        }

        /// <summary>A button; the words stand below its ears.</summary>
        public static Button Press(Transform parent, string name, string words, Skin skin, int size = PixelUi.BodyText)
        {
            var face = Frame(parent, name, skin);
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            PixelUi.Relax(button);
            var text = PixelUi.Label(face.transform, "Label", words, size, PixelUi.Cream, TextAnchor.MiddleCenter);
            PixelUi.Stretch(text.rectTransform, 10f, 15f, 10f, 15f);
            PixelUiInk.Shade(text);
            return button;
        }

        /// <summary>Ears and a tail for a box in which somebody talks.</summary>
        public static void Ears(Transform box, float wide, float high)
        {
            Piece(box, "ear_l", 40f, -84f);
            Piece(box, "ear_r", wide - 156f, -84f);
            // On the left: on the right lies the board with the weather.
            Piece(box, "tail", 12f, high - 220f).rectTransform.localScale = new Vector3(-1f, 1f, 1f);
        }

        /// <summary>Columns, ears, feet and a tail for a window of this size, and whoever wears the crown above its title.</summary>
        public static void Trim(Transform window, float wide, float high)
        {
            foreach (bool left in new[] { true, false })
            {
                PixelUi.At(Frame(window, "Column", "column"), left ? -80f : wide - 12f, -4f, 92f, high + 8f);
                Piece(window, left ? "guard_l" : "guard_r", left ? -84f : wide - 16f, -104f);
            }
            // Only where there is room between an ear and the title.
            if (wide >= 1100f)
            {
                Piece(window, "swag", 148f, -8f);
                Piece(window, "swag", wide - 332f, -8f);
            }
            Piece(window, "crest", Mathf.Round(wide * .25f) * 2f - 140f, -152f);
            Piece(window, "medal", Mathf.Round(wide * .25f) * 2f - 120f, high - 36f);
            Piece(window, "ear_l", 24f, -88f);
            Piece(window, "ear_r", wide - 140f, -88f);
            Piece(window, "tail", wide - 14f, high - 236f);
            Piece(window, "paw", 104f, high - 26f);
            Piece(window, "paw", wide - 192f, high - 26f);
            PawGleam.Over(window, wide, high);
        }
    }
}
