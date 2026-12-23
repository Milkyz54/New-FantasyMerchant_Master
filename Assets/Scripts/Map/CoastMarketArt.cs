using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Map
{
    // The atlas is authored in top-left pixel coordinates. All visual children are
    // independent of the scale, trigger size and interaction point of their parents.
    public static class CoastMarketArt
    {
        private static readonly Dictionary<Vector2Int, Sprite> sprites = new();
        private static Texture2D atlas;

        public static Sprite Cut(int x, int y, int width, int height)
        {
            var key = new Vector2Int(x, y);
            if (sprites.TryGetValue(key, out var existing) && existing) return existing;
            if (!atlas) atlas = Resources.Load<Texture2D>("CoastMarket");
            var sprite = Sprite.Create(atlas, new Rect(x, atlas.height - y - height, width, height),
                Vector2.one * .5f, 24f, 0, SpriteMeshType.FullRect);
            sprite.name = $"CoastMarket_{x}_{y}";
            sprites[key] = sprite;
            return sprite;
        }

        public static SpriteRenderer Place(Transform parent, string id, Sprite sprite, Vector2 local,
            float w, float h, int order)
        {
            var node = parent.Find(id);
            if (!node)
            {
                node = new GameObject(id, typeof(SpriteRenderer)).transform;
                node.SetParent(parent, false);
            }
            node.localPosition = local;
            Vector3 scale = parent.lossyScale;
            node.localScale = new Vector3(w / sprite.bounds.size.x / scale.x, h / sprite.bounds.size.y / scale.y, 1);
            var sr = node.GetComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        public static void Cover(Transform host, Sprite sprite, float w, float h, int order, Vector2 offset = default)
        {
            if (!host) return;
            if (host.TryGetComponent<SpriteRenderer>(out var sr)) sr.color = Color.clear;
            Place(host, "PixelArt", sprite, offset, w, h, order);
        }

        public static void DecorateLake(Transform root)
        {
            Cover(root.Find("ForestTrail"), Cut(0,480,1024,320), 64,20,0);
            Cover(root.Find("SeaZone"), Cut(680,0,344,160), 22,10,1);
            var shop = root.Find(LakeZoneContentLayoutRules.ShopRootName);
            Cover(shop.Find("NolandShop_Building"), Cut(0,800,232,144), 10.4f,6.45f,3, new Vector2(0,.13f));
            var door = shop.Find("NolandShop_EntryDoor");
            if (door && door.TryGetComponent<SpriteRenderer>(out var entry)) entry.color = Color.clear;
            Cover(root.Find("LakeForestExitGate"), Cut(920,163,46,42), 1.9f,1.74f,7);
            var pier = root.Find(LakeZoneContentLayoutRules.BridgeRootName);
            for (int i = 0; i < LakeZoneContentLayoutRules.BridgePlankLocalOffsets.Length; i++)
            {
                var plank = pier.Find("Bridge_Plank_" + i);
                if (plank) plank.GetComponent<SpriteRenderer>().color = Color.clear;
            }
            Place(pier, "TimberPier", Cut(236,800,410,112), new Vector2(6.4f,-.56f),16.4f,4.48f,4);
        }
    }
}
