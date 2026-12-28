using System.Collections.Generic;
using FantasyMerchant.Equipment;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.World
{
    // The pose remains under WorldArtSkin's control, including tools, falls and turns.
    [DefaultExecutionOrder(950)]
    public sealed class HeroOutfit : MonoBehaviour
    {
        private static readonly string[] Hats = { "", "AR-MC01", "AR-WR01", "AR-AC01", "AR-MG01", "AR-PL05", "AR-PL06", "AR-AS01", "AR-DK01" };
        private static readonly Dictionary<string, int> Columns = Poses();
        private readonly Dictionary<Sprite, Sprite> dressed = new();
        private SpriteRenderer body;
        private Sprite original, last, portrait;
        private Texture2D atlas;
        private string wearer;
        private int row;
        private static Color32[] merchant;

        public static string Key(string hero) => "fm.glasses." + hero;
        public static bool Glasses(string hero) => PlayerPrefs.GetString(Key(hero),
            hero == "HR000" && UI.OnboardingCharacterCreateSaveBridge.AccessoryIndex == 1 ? "1" : "0") == "1";

        public static void Toggle()
        {
            string hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            PlayerPrefs.SetString(Key(hero), Glasses(hero) ? "0" : "1");
            PlayerPrefs.Save();
        }

        internal static int Row(string hero)
        {
            int hat = System.Array.IndexOf(Hats, HeroFiveSlotEquipmentStore.GetEquipped(hero, EquipmentFiveSlotKind.Head));
            return Mathf.Max(0, hat) + (Glasses(hero) ? Hats.Length : 0);
        }

        private static Dictionary<string, int> Poses()
        {
            var map = new Dictionary<string, int>();
            void Add(string part, int count)
            {
                for (int i = 0; i < count; i++) map.Add(part + "-" + i, map.Count);
            }
            Add("", 3);
            map.Add("_hurt", 3);
            map.Add("_down", 4);
            Add(WorldArms.Suffix, WorldArms.Poses);
            Add(WorldArtSkin.WalkSuffix, 8);
            Add(WorldArtSkin.BackSuffix, 9);
            Add(WorldArtSkin.SitSuffix, 3);
            return map;
        }

        private static Texture2D Load(string id, bool readable)
        {
            var data = Resources.Load<TextAsset>("PixelArt/Wear" + id);
            if (!data) return null;
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false)
                { name = "Wear" + id, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            if (texture.LoadImage(data.bytes, !readable)) return texture;
            Destroy(texture);
            return null;
        }

        // The merchant has custom colours and hair. Draw this layer before raised arms.
        internal static void Paint(Color32[] pixels, int choice, int shift, bool away)
        {
            if (choice == 0) return;
            if (merchant == null)
            {
                var source = Load("HR000", true);
                if (!source) return;
                merchant = source.GetPixels32();
                Destroy(source);
            }
            for (int y = Mathf.Max(0, shift); y < 46 + Mathf.Min(0, shift); y++)
            for (int x = 0; x < 34; x++)
            {
                var color = merchant[((18 - choice) * 46 - 1 - y + shift) * 68 + x + (away ? 34 : 0)];
                if (color.a > 0) pixels[y * 34 + x] = color;
            }
        }

        private void Awake() => body = GetComponent<SpriteRenderer>();

        private void LateUpdate()
        {
            if (!body || !body.sprite) return;
            SyncOutfit();
            if (!atlas) return;
            var frame = body.sprite == last ? original : body.sprite;
            if (!frame) return;
            original = frame;
            body.sprite = last = Dress(frame);
        }

        // A wardrobe button can request the portrait before the next LateUpdate.
        private void SyncOutfit()
        {
            string hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            int next = hero == "HR000" ? 0 : Row(hero);
            if (wearer != hero || row != next)
            {
                Clear();
                wearer = hero;
                row = next;
                if (row != 0) atlas = Load(hero, false);
            }
        }

        public Sprite Preview()
        {
            SyncOutfit();
            if (portrait) return portrait;
            if (string.IsNullOrEmpty(wearer)) return null;
            var front = WorldArt.Get(WorldArtCatalog.Hero(wearer) + "-0");
            portrait = atlas && front ? Dress(front) : front;
            return portrait;
        }

        private Sprite Dress(Sprite frame)
        {
            if (!dressed.TryGetValue(frame, out var picture))
            {
                string prefix = "hero_" + wearer;
                if (!frame.name.StartsWith(prefix, System.StringComparison.Ordinal) ||
                    !Columns.TryGetValue(frame.name.Substring(prefix.Length), out int column)) return frame;
                var rect = frame.rect;
                var cell = new Rect(column * 50, atlas.height - row * 50 - rect.height, rect.width, rect.height);
                picture = Sprite.Create(atlas, cell, frame.pivot / rect.size, frame.pixelsPerUnit, 0, SpriteMeshType.FullRect);
                picture.name = frame.name;
                dressed.Add(frame, picture);
            }
            return picture;
        }

        private void Clear()
        {
            if (body && last && body.sprite == last) body.sprite = original;
            foreach (var frame in dressed.Values) Destroy(frame);
            dressed.Clear();
            if (atlas) Destroy(atlas);
            atlas = null;
            last = original = portrait = null;
        }

        private void OnDestroy() => Clear();
    }
}
