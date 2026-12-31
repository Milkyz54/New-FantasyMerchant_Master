using FantasyMerchant.Plumhollow;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The painted parts of the Merchant's Journal, three units to a dot. Each town has a binding of its own: lake blue, waves and amber in Amberlake; red
    /// lacquer, plum blossom and jade in Plumhollow.
    /// </summary>
    internal static class JournalArt
    {
        internal const float Dot = 3f;
        private static readonly TownArt Painted = new(() => Time.unscaledTime, null, ("j_", "PixelArt/Journal"));
        private static readonly System.Collections.Generic.Dictionary<string, Sprite> cut = new();

        internal static string Town => PlumTown.Live ? "plum" : "amber";
        internal static Sprite Get(string id) => Painted.Get("j_" + id);

        /// <summary>A picture at its own size; x and y are its top left corner in units.</summary>
        internal static Image Put(Transform parent, string name, string id, float x, float y)
        {
            var image = Icon(parent, name, Get(id));
            Vector2 size = image.sprite ? image.sprite.rect.size * Dot : Vector2.zero;
            At(image, x, y, size.x, size.y);
            return image;
        }

        /// <summary>A picture whose edges stay as they are while its middle is drawn out.</summary>
        internal static void Stretch(Image image, string id, int side, int top)
        {
            if (!cut.TryGetValue(id, out var sprite) || !sprite)
            {
                var whole = Get(id);
                if (!whole) return;
                cut[id] = sprite = Sprite.Create(whole.texture, whole.rect, new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(side, top, side, top));
            }
            image.sprite = sprite;
            image.enabled = true;
            image.overrideSprite = null;
            image.color = Color.white;
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 1f / Dot;
        }

        /// <summary>Lacquer in a gold setting. Wide buttons have a scroll at both ends.</summary>
        internal static Button Dress(Button button, Skin skin, float wide)
        {
            string id = skin switch
            {
                Skin.Red => "red", Skin.Gold => "gold", Skin.Blue => "blue", Skin.Plum => "plum", Skin.Wood => "wood", Skin.Grey => "grey", _ => "green"
            };
            string kind = wide >= 330f ? "b_" : "s_";
            Stretch(button.image, kind + id, 18, 8);
            Stretch(button.image, kind + "grey", 18, 8);
            Stretch(button.image, kind + id + "_hi", 18, 8);
            Stretch(button.image, kind + id, 18, 8);
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState { highlightedSprite = cut[kind + id + "_hi"], disabledSprite = cut[kind + "grey"] };
            button.targetGraphic = button.image;
            if (button.transform.Find("Label") is RectTransform label)
            {
                float side = wide >= 330f ? 48f : 13f;
                label.offsetMin = new Vector2(side, 14f);
                label.offsetMax = new Vector2(-side, -6f);
            }
            return button;
        }

        /// <summary>A card of stiff paper with words on it; what is not known yet is grey and cannot be pressed.</summary>
        internal static Button Card(Transform parent, string name, string id, string words, float x, float y, float left, bool known)
        {
            var face = Put(parent, name, id, x, y);
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            Relax(button);
            var colors = button.colors;
            colors.disabledColor = Color.white;
            button.colors = colors;
            button.interactable = known;
            var text = Label(face.transform, "Label", words, 29, known ? Ink : CreamSoft, TextAnchor.MiddleCenter);
            PixelUi.Stretch(text.rectTransform, left, 6f, 14f, 12f);
            return button;
        }
    }
}
