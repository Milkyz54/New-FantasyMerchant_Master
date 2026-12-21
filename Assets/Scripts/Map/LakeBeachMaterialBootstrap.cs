using FantasyMerchant.Fishing;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>§L10.4 — วางหอย/ปลาดาวบนชายหาด (ไม่ใช่กลางน้ำ).</summary>
    public static class LakeBeachMaterialBootstrap
    {
        public static void EnsureBeachPickups(Transform forestRoot)
        {
            if (forestRoot == null)
            {
                return;
            }

            Transform root = GetOrCreateChild(forestRoot, LakeBeachMaterialLayoutRules.BeachPickupsRootName);
            root.localPosition = LakeBeachMaterialLayoutRules.BeachPickupsRootLocalPosition;

            EnsurePickup(root, "LakeBeachPickup_Shell", LakeBeachMaterialLayoutRules.ShellPickupLocal,
                FishingRandomEvent.ShellId, LakeBeachMaterialLayoutRules.ShellColor);
            EnsurePickup(root, "LakeBeachPickup_Starfish", LakeBeachMaterialLayoutRules.StarfishPickupLocal,
                FishingRandomEvent.StarfishId, LakeBeachMaterialLayoutRules.StarfishColor);
            EnsurePickup(root, "LakeBeachPickup_Shell2", LakeBeachMaterialLayoutRules.ShellPickupSecondLocal,
                FishingRandomEvent.ShellId, LakeBeachMaterialLayoutRules.ShellColor);
        }

        private static void EnsurePickup(Transform parent, string objectName, Vector3 localPos, string itemId, Color color)
        {
            Transform existing = parent.Find(objectName);

            // Taken today: it comes back tomorrow, not each time the lake is entered (3,400+ gold a day for nothing).
            if (LakeBeachMaterialDailyRules.WasTakenToday(parent.gameObject.scene.name, parent.TransformPoint(localPos)))
            {
                if (existing != null)
                {
                    Object.Destroy(existing.gameObject);
                }

                return;
            }
            GameObject go = existing != null ? existing.gameObject : new GameObject(objectName);
            if (existing == null)
            {
                go.transform.SetParent(parent, false);
            }

            go.transform.localPosition = localPos;
            go.transform.localScale = LakeBeachMaterialLayoutRules.PickupScale;
            ApplyVisual(go, color);

            if (!go.TryGetComponent(out BoxCollider2D col))
            {
                col = go.AddComponent<BoxCollider2D>();
            }

            col.isTrigger = true;
            col.size = LakeBeachMaterialLayoutRules.PickupColliderSize;

            LakeBeachMaterialPickup pickup = go.GetComponent<LakeBeachMaterialPickup>() ?? go.AddComponent<LakeBeachMaterialPickup>();
            pickup.Configure(itemId);
        }

        private static void ApplyVisual(GameObject go, Color color)
        {
            if (!go.TryGetComponent(out SpriteRenderer sr))
            {
                sr = go.AddComponent<SpriteRenderer>();
            }

            sr.sprite = WhiteSprite();
            sr.color = color;
            sr.sortingOrder = 5;
        }

        private static Transform GetOrCreateChild(Transform parent, string name)
        {
            Transform child = parent.Find(name);
            if (child != null)
            {
                return child;
            }

            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        private static Sprite s_sprite;

        private static Sprite WhiteSprite()
        {
            if (s_sprite != null)
            {
                return s_sprite;
            }

            Texture2D tex = Texture2D.whiteTexture;
            s_sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 64f);
            return s_sprite;
        }
    }
}
