using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-A-ENTRY — runtime visual marker for selected hair color/style on player sprite.</summary>
    [DefaultExecutionOrder(760)]
    public sealed class OnboardingCharacterHairColorPlayerOverlayBridge : MonoBehaviour
    {
        private const string HostName = "__OnboardingCharacterHairColorPlayerOverlayBridge";
        private const string OverlayName = "__CharacterHairOverlay";

        private static OnboardingCharacterHairColorPlayerOverlayBridge s_instance;
        private static Sprite s_overlaySprite;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            var host = new GameObject(HostName);
            DontDestroyOnLoad(host);
            s_instance = host.AddComponent<OnboardingCharacterHairColorPlayerOverlayBridge>();
        }

        private void Update()
        {
            PlayerController player = Object.FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include);
            if (player == null)
            {
                return;
            }

            SpriteRenderer body = player.GetComponent<SpriteRenderer>();
            if (body == null)
            {
                return;
            }

            SpriteRenderer hair = EnsureHairOverlay(player.transform);
            if (hair == null)
            {
                return;
            }

            int hairStyle = Mathf.Clamp(OnboardingCharacterCreateSaveBridge.HairIndex, 0, 9);
            int hairColor = Mathf.Clamp(OnboardingCharacterCreateSaveBridge.HairColorIndex, 0, 9);
            int gender = Mathf.Clamp(OnboardingCharacterCreateSaveBridge.GenderIndex, 0, 1);

            hair.color = ResolveHairColor(hairColor, gender);
            hair.sortingLayerID = body.sortingLayerID;
            hair.sortingOrder = body.sortingOrder + 1;
            hair.transform.localPosition = new Vector3(0f, 0.34f + hairStyle * 0.01f, 0f);
            hair.transform.localScale = new Vector3(0.78f + hairStyle * 0.02f, 0.2f + hairStyle * 0.012f, 1f);
        }

        private static SpriteRenderer EnsureHairOverlay(Transform player)
        {
            Transform existing = player.Find(OverlayName);
            GameObject overlayGo = existing != null ? existing.gameObject : null;
            if (overlayGo == null)
            {
                overlayGo = new GameObject(OverlayName);
                overlayGo.transform.SetParent(player, false);
            }

            SpriteRenderer renderer = overlayGo.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = overlayGo.AddComponent<SpriteRenderer>();
            }

            if (s_overlaySprite == null)
            {
                var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp
                };
                texture.SetPixel(0, 0, Color.white);
                texture.Apply();
                s_overlaySprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
            }

            renderer.sprite = s_overlaySprite;
            return renderer;
        }

        private static Color ResolveHairColor(int index, int gender)
        {
            float hueOffset = gender == 1 ? 0.06f : 0f;
            return Color.HSVToRGB((index * 0.09f + hueOffset) % 1f, 0.82f, 0.95f);
        }
    }
}
