using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Late-updates existing Player HP / Stamina HUD fills from <see cref="PlayerStats.Instance"/> so bars stay
    /// in sync during raids even if another PlayerStats reference is resolved elsewhere.
    /// Does not replace PlayerHpHUD / StaminaHUD — only mirrors authoritative stats last in the frame.
    /// </summary>
    public sealed class PlayerHudCombatAuthority : MonoBehaviour
    {
        private Image hpFill;
        private Image staminaFill;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void HookSceneRefresh()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            EnsureForActiveScene();
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            EnsureForActiveScene();
        }

        private static void EnsureForActiveScene()
        {
            PlayerHudCombatAuthority[] existing = FindObjectsByType<PlayerHudCombatAuthority>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i] != null)
                {
                    Destroy(existing[i].gameObject);
                }
            }

            GameObject host = new GameObject(nameof(PlayerHudCombatAuthority));
            host.AddComponent<PlayerHudCombatAuthority>();
        }

        private void Awake()
        {
            ResolveFillImages();
        }

        private void LateUpdate()
        {
            PlayerStats stats = PlayerStats.Instance;
            if (stats == null)
            {
                return;
            }

            if (hpFill == null || staminaFill == null)
            {
                ResolveFillImages();
            }

            ApplyFill(hpFill, stats.CurrentHp, stats.MaxHp);
            ApplyFill(staminaFill, stats.CurrentStamina, stats.MaxStamina);
        }

        private void ResolveFillImages()
        {
            PlayerHpHUD hpHud = FindFirstObjectByType<PlayerHpHUD>();
            if (hpHud != null)
            {
                hpFill = FindFillImage(hpHud.transform);
            }

            StaminaHUD stHud = FindFirstObjectByType<StaminaHUD>();
            if (stHud != null)
            {
                staminaFill = FindFillImage(stHud.transform);
            }
        }

        private static Image FindFillImage(Transform root)
        {
            if (root == null)
            {
                return null;
            }

            Transform fill = root.Find("Fill");
            if (fill != null)
            {
                return fill.GetComponent<Image>();
            }

            Image[] images = root.GetComponentsInChildren<Image>(true);
            for (int i = 0; i < images.Length; i++)
            {
                if (images[i] != null && images[i].gameObject.name == "Fill")
                {
                    return images[i];
                }
            }

            return null;
        }

        private static void ApplyFill(Image image, float current, float max)
        {
            if (image == null)
            {
                return;
            }

            float ratio = max > 0f ? Mathf.Clamp01(current / max) : 0f;
            image.fillAmount = ratio;
            RectTransform rt = image.rectTransform;
            if (rt != null)
            {
                float baseW = Mathf.Abs(rt.rect.width);
                if (baseW <= 1f)
                {
                    baseW = 300f;
                }

                rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, baseW * ratio);
            }
        }
    }
}
