using System.Reflection;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class StaminaHUDTests
    {
        private GameObject playerGo;
        private PlayerStats playerStats;
        private GameObject hudRoot;
        private StaminaHUD hud;
        private Image fillImage;
        private float fillBeforeEvent;

        [SetUp]
        public void SetUp()
        {
            ResetPlayerStatsInstance();
            playerGo = new GameObject("StaminaHUDTests_Player");
            playerGo.tag = "Player";
            playerStats = playerGo.AddComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(playerStats);

            hudRoot = CreateHudWithFill(out fillImage);
            hud = hudRoot.GetComponent<StaminaHUD>();
            InvokeLifecycle(hud);
            hudRoot.SetActive(true);
            fillImage.fillAmount = 0.25f;
            fillBeforeEvent = fillImage.fillAmount;
        }

        [TearDown]
        public void TearDown()
        {
            if (hudRoot != null)
            {
                Object.DestroyImmediate(hudRoot);
            }

            if (playerGo != null)
            {
                Object.DestroyImmediate(playerGo);
            }

            ResetPlayerStatsInstance();
        }

        [Test]
        public void OnStaminaChanged_UpdatesBar()
        {
            playerStats.SpendStamina(50f);

            Assert.AreEqual(0.5f, fillImage.fillAmount, 0.01f);
        }

        [Test]
        public void OnStaminaChanged_Zero_ShowsEmpty()
        {
            playerStats.SpendStamina(200f);

            Assert.AreEqual(0f, fillImage.fillAmount, 0.01f);
        }

        [Test]
        public void OnStaminaChanged_Max_ShowsFull()
        {
            playerStats.SpendStamina(40f);
            playerStats.RestoreStamina(40f);

            Assert.AreEqual(1f, fillImage.fillAmount, 0.01f);
        }

        [Test]
        public void StaminaBar_RefreshesOnEvent()
        {
            Assert.AreEqual(0.25f, fillBeforeEvent, 0.01f);
            fillImage.fillAmount = 0.1f;

            playerStats.SpendStamina(25f);

            Assert.AreEqual(0.75f, fillImage.fillAmount, 0.01f);
            Assert.AreNotEqual(fillBeforeEvent, fillImage.fillAmount);
        }

        private static GameObject CreateHudWithFill(out Image fill)
        {
            GameObject root = new GameObject("StaminaHUDTests_Root", typeof(RectTransform));
            root.SetActive(false);

            GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(root.transform, false);
            fill = fillGo.GetComponent<Image>();
            RectTransform fillRect = fillGo.GetComponent<RectTransform>();
            fillRect.sizeDelta = new Vector2(300f, 24f);

            root.AddComponent<StaminaHUD>();
            CombatEditModeTestUtil.EnsureInActiveLoadedScene(root);
            return root;
        }

        private static void InvokeLifecycle(StaminaHUD target)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            typeof(StaminaHUD).GetMethod("Awake", flags)?.Invoke(target, null);
            typeof(StaminaHUD).GetMethod("OnEnable", flags)?.Invoke(target, null);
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
