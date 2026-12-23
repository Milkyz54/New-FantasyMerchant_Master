using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    // The atlas is authored in top-left pixel coordinates. All visual children are
    // independent of the scale, trigger size and interaction point of their parents.
    public static class CoastMarketArt
    {
        private static readonly Dictionary<RectInt, Sprite> sprites = new();
        private static Texture2D atlas;

        public static Sprite Cut(int x, int y, int width, int height)
        {
            var key = new RectInt(x, y, width, height);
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

        /// <summary>The painted beach and sea, one picture for the whole zone and what can be seen beyond it.</summary>
        private static void LayShore(Transform root)
        {
            if (!WorldArt.LayGround(root, "Lake")) return;
            foreach (string square in new[] { "ForestTrail", "SeaZone" })
                if (root.Find(square) is { } host) WorldArt.Hide(host.gameObject);
        }

        /// <summary>The shop front beside the door, from the porch back to the solid walls.</summary>
        private static void Wing(Transform walls, float left, float right)
        {
            var wing = new GameObject("Wing").transform;
            wing.SetParent(walls, false);
            WorldArt.Block(wing.gameObject, new Vector2(right - left, 2.2f), new Vector2((left + right) * .5f, -.5f));
        }

        /// <summary>The scene file still starts the hero where the shop front now stands; put them before the door instead.</summary>
        private static void StepOutside(Transform shop, Transform walls)
        {
            Physics2D.SyncTransforms();
            foreach (GameObject hero in GameObject.FindGameObjectsWithTag("Player"))
            {
                foreach (Collider2D wall in walls.GetComponentsInChildren<Collider2D>())
                {
                    if (!wall.OverlapPoint(hero.transform.position)) continue;
                    ZoneSceneTeleport.ApplyToPlayer(hero, shop.position + new Vector3(0f, -2.4f, 0f));
                    break;
                }
            }
        }

        public static void DecorateLake(Transform root)
        {
            LayShore(root);
            var shop = root.Find(LakeZoneContentLayoutRules.ShopRootName);
            WorldArt.Stand(shop.Find("NolandShop_Building").gameObject, "shop_Noland", new Vector2(0f, .9f), 3);
            var walls = shop.Find("NolandShop_Walls");
            if (!walls)
            {
                walls = new GameObject("NolandShop_Walls").transform;
                walls.SetParent(shop, false);
                // Open in front of the door, so it can still be walked up to.
                WorldArt.Block(walls.gameObject, new Vector2(9.4f, 3.3f), new Vector2(0f, 2.25f));
                Wing(walls, -4.7f, -1.2f);
                Wing(walls, 1.2f, 4.4f);
                StepOutside(shop, walls);
            }
            var door = shop.Find("NolandShop_EntryDoor");
            if (door && door.TryGetComponent<SpriteRenderer>(out var entry)) entry.color = Color.clear;
            if (root.Find("LakeForestExitGate") is { } gate) WorldArt.Stand(gate.gameObject, "gate_forest");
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
