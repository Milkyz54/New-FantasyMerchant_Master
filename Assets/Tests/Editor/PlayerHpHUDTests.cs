using System.Reflection;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class PlayerHpHUDTests
    {
        private GameObject playerGo;
        private PlayerStats playerStats;
        private GameObject hudRoot;
        private PlayerHpHUD hud;
        private Image fillImage;
        private float fillBeforeEvent;

        [SetUp]
        public void SetUp()
        {
            ResetPlayerStatsInstance();
            playerGo = new GameObject("PlayerHpHUDTests_Player");
            playerGo.tag = "Player";
            playerStats = playerGo.AddComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(playerStats);

            hudRoot = CreateHudWithFill(out fillImage);
            hud = hudRoot.GetComponent<PlayerHpHUD>();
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
        public void OnHpChanged_UpdatesHpBar()
        {
            playerStats.TakeDamage(50);

            Assert.AreEqual(0.5f, fillImage.fillAmount, 0.01f);
        }

        [Test]
        public void OnHpChanged_Zero_ShowsEmpty()
        {
            playerStats.TakeDamage(200);

            Assert.AreEqual(0f, fillImage.fillAmount, 0.01f);
        }

        [Test]
        public void OnHpChanged_Max_ShowsFull()
        {
            playerStats.TakeDamage(40);
            playerStats.Heal(40);

            Assert.AreEqual(1f, fillImage.fillAmount, 0.01f);
        }

        [Test]
        public void HpBar_RefreshesOnEvent()
        {
            Assert.AreEqual(0.25f, fillBeforeEvent, 0.01f);
            fillImage.fillAmount = 0.1f;

            playerStats.TakeDamage(25);

            Assert.AreEqual(0.75f, fillImage.fillAmount, 0.01f);
            Assert.AreNotEqual(fillBeforeEvent, fillImage.fillAmount);
        }

        private static GameObject CreateHudWithFill(out Image fill)
        {
            GameObject root = new GameObject("PlayerHpHUDTests_Root", typeof(RectTransform));
            root.SetActive(false);

            GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(root.transform, false);
            fill = fillGo.GetComponent<Image>();
            RectTransform fillRect = fillGo.GetComponent<RectTransform>();
            fillRect.sizeDelta = new Vector2(300f, 24f);

            root.AddComponent<PlayerHpHUD>();
            CombatEditModeTestUtil.EnsureInActiveLoadedScene(root);
            return root;
        }

        private static void InvokeLifecycle(PlayerHpHUD target)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            typeof(PlayerHpHUD).GetMethod("Awake", flags)?.Invoke(target, null);
            typeof(PlayerHpHUD).GetMethod("OnEnable", flags)?.Invoke(target, null);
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
