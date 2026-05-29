using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>Ensures CraftingStation world dot matches hero placeholder size.</summary>
    [DisallowMultipleComponent]
    public sealed class CraftingStationWorldMarkerBridge : MonoBehaviour
    {
        private const string HostObjectName = "__CraftingStationWorldMarkerBridgeHost";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (!Application.isPlaying || FindFirstObjectByType<CraftingStationWorldMarkerBridge>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<CraftingStationWorldMarkerBridge>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyToStation();
        }

        private void Start()
        {
            ApplyToStation();
        }

        private static void ApplyToStation()
        {
            GameObject station = GameObject.Find(CraftingStationProximityRules.StationObjectName);
            if (station == null)
            {
                return;
            }

            SpriteRenderer renderer = station.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = station.AddComponent<SpriteRenderer>();
            }

            if (CraftingStationWorldMarkerRules.NeedsMarkerRefresh(renderer))
            {
                renderer.sprite = CreateHeroSizedSprite();
            }

            renderer.color = CraftingStationWorldMarkerRules.MarkerColor;
            renderer.sortingOrder = CraftingStationWorldMarkerRules.SortingOrder;

            BoxCollider2D col = station.GetComponent<BoxCollider2D>();
            if (col != null)
            {
                col.size = CraftingStationWorldMarkerRules.ColliderSize;
            }
        }

        private static Sprite CreateHeroSizedSprite()
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();

            return Sprite.Create(
                texture,
                new Rect(0f, 0f, 1f, 1f),
                new Vector2(0.5f, 0.5f),
                CraftingStationWorldMarkerRules.PixelsPerUnit);
        }
    }
}
