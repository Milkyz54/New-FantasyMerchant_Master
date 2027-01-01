using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>ตั้ง LakeZone เป็นทะเลทราย + ทะเล ตอนโหลด scene (ไม่แก้ <c>LakeZone.unity</c> โดยตรง).</summary>
    public static class LakeZoneBiomeBootstrap
    {
        private static bool s_sceneHooked;
        private static Sprite s_biomeSprite;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void RegisterSceneHook()
        {
            if (s_sceneHooked)
            {
                return;
            }

            s_sceneHooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!string.Equals(scene.name, LakeNavContext.LakeSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            GameObject host = new GameObject("LakeZoneBiomeHost");
            host.AddComponent<LakeZoneBiomeSceneHost>();
        }

        public static void ApplyDesertAndSeaLayout()
        {
            Transform root = GameObject.Find("ForestRoot")?.transform;
            if (root == null)
            {
                return;
            }

            StyleGround(root, "ForestTrail", LakeZoneBiomeLayoutRules.DesertGroundLocalPosition, LakeZoneBiomeLayoutRules.DesertGroundScale,
                LakeZoneBiomeLayoutRules.DesertGroundColor, 0);
            EnsureSeaZone(root);
            if (!root.GetComponent<LakeShoreLife>()) root.gameObject.AddComponent<LakeShoreLife>();
            SetInactive("ForestExitPortal");
            SetInactive("DungeonGate");
            SetInactive("KappaNpcPlaceholder");
            SetInactive("LakeZoneGate");
        }

        private static void EnsureSeaZone(Transform root)
        {
            Transform sea = root.Find("SeaZone");
            GameObject seaGo;
            if (sea == null)
            {
                seaGo = new GameObject("SeaZone");
                seaGo.transform.SetParent(root, false);
            }
            else
            {
                seaGo = sea.gameObject;
            }

            seaGo.transform.localPosition = LakeZoneBiomeLayoutRules.SeaZoneLocalPosition;
            seaGo.transform.localScale = LakeZoneBiomeLayoutRules.SeaZoneScale;
            StyleRenderer(seaGo, LakeZoneBiomeLayoutRules.SeaZoneColor, 1);
            SetInactive("WaterZone");
        }

        private static void StyleGround(Transform root, string trailName, Vector3 middle, Vector3 scale, Color color, int sortOrder)
        {
            Transform trail = root.Find(trailName);
            if (trail == null)
            {
                return;
            }

            trail.localPosition = middle;
            trail.localScale = scale;
            StyleRenderer(trail.gameObject, color, sortOrder);
        }

        private static void StyleRenderer(GameObject go, Color color, int sortOrder)
        {
            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = go.AddComponent<SpriteRenderer>();
            }

            sr.sprite = GetBiomeSprite();
            sr.color = color;
            sr.sortingOrder = sortOrder;
        }

        private static void SetInactive(string objectName)
        {
            GameObject go = GameObject.Find(objectName);
            if (go != null)
            {
                go.SetActive(false);
            }
        }

        private static Sprite GetBiomeSprite()
        {
            if (s_biomeSprite != null)
            {
                return s_biomeSprite;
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
            s_biomeSprite = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
            return s_biomeSprite;
        }

        private sealed class LakeZoneBiomeSceneHost : MonoBehaviour
        {
            private void Start()
            {
                LakeZoneBiomeBootstrap.ApplyDesertAndSeaLayout();
                World.WorldMovementColliderBootstrap.EnsurePerimeter();
                LakeForestExitBootstrap.EnsureForestExitGate();
                LakeZoneContentBootstrap.EnsureLakeContent();
                Destroy(gameObject);
            }
        }
    }
}
