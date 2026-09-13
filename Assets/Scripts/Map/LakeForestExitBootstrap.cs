using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>สร้างวาร์ปออก LakeZone → Forest (§L8.3).</summary>
    public static class LakeForestExitBootstrap
    {
        private static Sprite s_gateSprite;

        public static void EnsureForestExitGate()
        {
            GameObject gate = GameObject.Find("LakeForestExitGate");
            if (gate == null)
            {
                gate = CreateForestExitGateObject();
            }

            ApplyForestExitGateComponents(gate);
            PlaceForestExitGate(gate);
        }

        private static GameObject CreateForestExitGateObject()
        {
            Transform parent = GameObject.Find("ForestRoot")?.transform;
            GameObject gate = new GameObject("LakeForestExitGate");
            if (parent != null)
            {
                gate.transform.SetParent(parent, false);
            }

            PlaceForestExitGate(gate);
            return gate;
        }

        private static void PlaceForestExitGate(GameObject gate)
        {
            gate.transform.localPosition = LakeZoneBiomeLayoutRules.ForestExitGateLocalPosition;
            gate.transform.localScale = LakeZoneBiomeLayoutRules.ForestExitGateScale;
        }

        private static void ApplyForestExitGateComponents(GameObject gate)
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
            sr.color = LakeZoneBiomeLayoutRules.ForestExitGateColor;
            sr.sortingOrder = 7;

            if (!gate.TryGetComponent(out BoxCollider2D col))
            {
                col = gate.AddComponent<BoxCollider2D>();
            }

            col.isTrigger = true;
            col.size = new Vector2(1f, 1f);

            if (!gate.TryGetComponent<LakeForestExitWarp>(out _))
            {
                gate.AddComponent<LakeForestExitWarp>();
            }
        }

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
            s_gateSprite = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
            return s_gateSprite;
        }
    }
}
