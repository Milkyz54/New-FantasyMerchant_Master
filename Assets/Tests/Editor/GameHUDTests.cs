using System.Reflection;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Documents legacy <see cref="GameHUD"/> (disabled by default) vs active HUD bars.
    /// Does not modify <see cref="GameHUD"/> production code.
    /// </summary>
    public sealed class GameHUDTests
    {
        [Test]
        public void LegacyHud_IsDisabledByDefault()
        {
            GameObject legacyRoot = new GameObject("GameHUDTests_Legacy", typeof(RectTransform));
            GameHUD legacyHud = legacyRoot.AddComponent<GameHUD>();

            Assert.IsTrue(GetDisableLegacyHudRoot(legacyHud));

            InvokeAwake(legacyHud);

            Assert.IsFalse(legacyRoot.activeSelf);
        }

        [Test]
        public void LegacyHud_DoesNotInterfere_WithPlayerHpHUD()
        {
            GameObject legacyRoot = CreateLegacyHudRoot();
            GameObject playerGo = null;
            GameObject hpHudRoot = null;
            Image hpFill = null;

            try
            {
                ResetPlayerStatsInstance();
                playerGo = new GameObject("GameHUDTests_Player");
                playerGo.tag = "Player";
                PlayerStats playerStats = playerGo.AddComponent<PlayerStats>();
                PlayerStats.SetRuntimeInstance(playerStats);

                hpHudRoot = CreatePlayerHpHudRoot(out hpFill);
                PlayerHpHUD hpHud = hpHudRoot.GetComponent<PlayerHpHUD>();
                InvokePlayerHpLifecycle(hpHud);
                hpHudRoot.SetActive(true);

                Assert.IsFalse(legacyRoot.activeSelf);

                playerStats.TakeDamage(50);
                Assert.AreEqual(0.5f, hpFill.fillAmount, 0.01f);
            }
            finally
            {
                if (hpHudRoot != null)
                {
                    Object.DestroyImmediate(hpHudRoot);
                }

                if (playerGo != null)
                {
                    Object.DestroyImmediate(playerGo);
                }

                if (legacyRoot != null)
                {
                    Object.DestroyImmediate(legacyRoot);
                }

                ResetPlayerStatsInstance();
            }
        }

        [Test]
        public void LegacyHud_DoesNotInterfere_WithStaminaHUD()
        {
            GameObject legacyRoot = CreateLegacyHudRoot();
            GameObject playerGo = null;
            GameObject staminaHudRoot = null;
            Image staminaFill = null;

            try
            {
                ResetPlayerStatsInstance();
                playerGo = new GameObject("GameHUDTests_Player");
                playerGo.tag = "Player";
                PlayerStats playerStats = playerGo.AddComponent<PlayerStats>();
                PlayerStats.SetRuntimeInstance(playerStats);

                staminaHudRoot = CreateStaminaHudRoot(out staminaFill);
                StaminaHUD staminaHud = staminaHudRoot.GetComponent<StaminaHUD>();
                InvokeStaminaLifecycle(staminaHud);
                staminaHudRoot.SetActive(true);

                Assert.IsFalse(legacyRoot.activeSelf);

                playerStats.SpendStamina(50f);
                Assert.AreEqual(0.5f, staminaFill.fillAmount, 0.01f);
            }
            finally
            {
                if (staminaHudRoot != null)
                {
                    Object.DestroyImmediate(staminaHudRoot);
                }

                if (playerGo != null)
                {
                    Object.DestroyImmediate(playerGo);
                }

                if (legacyRoot != null)
                {
                    Object.DestroyImmediate(legacyRoot);
                }

                ResetPlayerStatsInstance();
            }
        }

        private static GameObject CreateLegacyHudRoot()
        {
            GameObject legacyRoot = new GameObject("GameHUDTests_Legacy", typeof(RectTransform));
            GameHUD legacyHud = legacyRoot.AddComponent<GameHUD>();
            InvokeAwake(legacyHud);
            return legacyRoot;
        }

        private static bool GetDisableLegacyHudRoot(GameHUD hud)
        {
            FieldInfo field = typeof(GameHUD).GetField(
                "disableLegacyHudRoot",
                BindingFlags.Instance | BindingFlags.NonPublic);
            return field != null && (bool)field.GetValue(hud);
        }

        private static void InvokeAwake(GameHUD target)
        {
            typeof(GameHUD).GetMethod(
                "Awake",
                BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(target, null);
        }

        private static void InvokePlayerHpLifecycle(PlayerHpHUD target)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            typeof(PlayerHpHUD).GetMethod("Awake", flags)?.Invoke(target, null);
            typeof(PlayerHpHUD).GetMethod("OnEnable", flags)?.Invoke(target, null);
        }

        private static void InvokeStaminaLifecycle(StaminaHUD target)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            typeof(StaminaHUD).GetMethod("Awake", flags)?.Invoke(target, null);
            typeof(StaminaHUD).GetMethod("OnEnable", flags)?.Invoke(target, null);
        }

        private static GameObject CreatePlayerHpHudRoot(out Image fill)
        {
            GameObject root = new GameObject("GameHUDTests_PlayerHp", typeof(RectTransform));
            root.SetActive(false);

            GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(root.transform, false);
            fill = fillGo.GetComponent<Image>();
            fill.rectTransform.sizeDelta = new Vector2(300f, 24f);

            root.AddComponent<PlayerHpHUD>();
            CombatEditModeTestUtil.EnsureInActiveLoadedScene(root);
            return root;
        }

        private static GameObject CreateStaminaHudRoot(out Image fill)
        {
            GameObject root = new GameObject("GameHUDTests_Stamina", typeof(RectTransform));
            root.SetActive(false);

            GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(root.transform, false);
            fill = fillGo.GetComponent<Image>();
            fill.rectTransform.sizeDelta = new Vector2(300f, 24f);

            root.AddComponent<StaminaHUD>();
            CombatEditModeTestUtil.EnsureInActiveLoadedScene(root);
            return root;
        }

        private static void ResetPlayerStatsInstance()
        {
            PlayerStats[] leftovers = Object.FindObjectsByType<PlayerStats>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < leftovers.Length; i++)
            {
                if (leftovers[i] != null)
                {
                    Object.DestroyImmediate(leftovers[i].gameObject);
                }
            }
        }
    }
}
