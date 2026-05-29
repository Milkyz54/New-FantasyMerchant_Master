using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Runtime gate ForestZone → LakeZone — ไม่แก้ <c>ForestZone.unity</c> / <c>ForestZoneSceneBootstrap</c>.</summary>
    public static class ForestLakeZoneEntryBootstrap
    {
        /// <summary>เรียกจาก <see cref="ForestZoneExpandedLayoutBootstrap"/> หลังขยายป่าแล้ว.</summary>
        public static void EnsureLakeEntryGate()
        {
            GameObject gate = GameObject.Find("LakeZoneGate");
            if (gate == null)
            {
                gate = CreateLakeEntryGateObject();
            }

            ApplyLakeEntryGateComponents(gate);
            PlaceLakeEntryGate(gate);
        }

        private static GameObject CreateLakeEntryGateObject()
        {
            Transform parent = GameObject.Find("ForestRoot")?.transform;
            GameObject gate = new GameObject("LakeZoneGate");
            if (parent != null)
            {
                gate.transform.SetParent(parent, false);
            }

            PlaceLakeEntryGate(gate);
            return gate;
        }

        private static void PlaceLakeEntryGate(GameObject gate)
        {
            gate.transform.localPosition = ForestZoneExpandedLayoutRules.LakeGateLocalPosition;
            gate.transform.localScale = ForestZoneExpandedLayoutRules.LakeGateScale;
        }

        private static void ApplyLakeEntryGateComponents(GameObject gate)
        {
            if (!gate.scene.IsValid() || !gate.scene.isLoaded)
            {
                SceneManager.MoveGameObjectToScene(gate, SceneManager.GetActiveScene());
            }

            SpriteRenderer sr = gate.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = gate.AddComponent<SpriteRenderer>();
            }

            sr.sprite = GetGateSprite();
            sr.color = ForestZoneExpandedLayoutRules.LakeGateColor;
            sr.sortingOrder = 6;

            if (!gate.TryGetComponent(out BoxCollider2D col))
            {
                col = gate.AddComponent<BoxCollider2D>();
            }

            col.isTrigger = true;
            col.size = new Vector2(1f, 1f);

            if (!gate.TryGetComponent<ForestLakeZoneEntryWarp>(out _))
            {
                gate.AddComponent<ForestLakeZoneEntryWarp>();
            }
        }

        private static Sprite s_gateSprite;

        private static Sprite GetGateSprite()
        {
            if (s_gateSprite != null)
            {
                return s_gateSprite;
            }

            const int size = 4;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }

            tex.SetPixels(pixels);
            tex.Apply();
            s_gateSprite = Sprite.Create(
                tex,
                new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f),
                size);
            return s_gateSprite;
        }
    }
}
