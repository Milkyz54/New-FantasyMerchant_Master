#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>A customer in the real shop window, in three seasons: the number on the row is the gold that comes, in the first scene and behind a door.</summary>
    public sealed class SeasonShopPricePlayModeTests
    {
        private static readonly string[] Basket = { "Milk", "Tomato", "Cucumber", "ChickenEgg" };

        [UnitySetUp]
        public IEnumerator Load()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkCoachMarkComplete();
            OnboardingSaveBridge.UnlockPanel(ProgressiveUIGatekeeperRules.NpcShopPanelKey);
            OnboardingTitleScreenModal.Hide();
            float until = Time.realtimeSinceStartup + 8f;
            yield return new WaitForSecondsRealtime(1f);
            while (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys && Time.realtimeSinceStartup < until) yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (NpcShopPanel.Instance) NpcShopPanel.Instance.Close();
            MarketDemandState.ResetForTests();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheSeasons"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static string Hero => HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();

        private readonly Dictionary<(string id, int day), int> paid = new();

        /// <summary>Opens the shop, looks at the Sell page, and sells one of everything by its button.</summary>
        private IEnumerator SellOneOfEach(int day, string where)
        {
            DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(day - 1);
            MarketDemandState.ResetForTests();
            foreach (string id in Basket) Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(Hero, id, 1), id);
            NpcShopPanel.Instance.Open(NpcMerchantShopKind.SeedShop);
            yield return null;
            NpcShopPanel.Instance.GetComponentsInChildren<Button>().Single(one => one.name == "TabSell").onClick.Invoke();
            yield return null;
            foreach (string id in Basket)
            {
                Transform row = NpcShopPanel.Instance.GetComponentsInChildren<Transform>().Single(one => one.name == "SellRow_" + id);
                int shown = int.Parse(row.GetComponentsInChildren<Text>().Single(one => one.name == "Price").text, System.Globalization.NumberStyles.AllowThousands, System.Globalization.CultureInfo.InvariantCulture);
                int before = LedgerSystem.Instance.Gold;
                row.GetComponentsInChildren<Button>().Single(one => one.name == "Sell").onClick.Invoke();
                yield return null;
                Assert.AreEqual(shown, LedgerSystem.Instance.Gold - before, id + " on day " + day + " " + where + ": the price shown is not the gold that came");
                if (paid.TryGetValue((id, day), out int outside)) Assert.AreEqual(outside, shown, id + " on day " + day + " costs something else " + where);
                paid[(id, day)] = shown;
            }
            NpcShopPanel.Instance.Close();
            yield return null;
        }

        [UnityTest, Timeout(240000)]
        public IEnumerator TheShopPaysByTheSeason_OutsideAndBehindADoor()
        {
            yield return SellOneOfEach(20, "at home");
            yield return SellOneOfEach(60, "at home");
            yield return SellOneOfEach(100, "at home");
            Assert.AreEqual((true, true, true), (paid[("Milk", 100)] > paid[("Milk", 20)], paid[("Tomato", 20)] < paid[("Tomato", 60)], paid[("Cucumber", 60)] < paid[("Cucumber", 20)]),
                "the seasons move nothing: " + string.Join(", ", paid.Select(one => one.Key + " " + one.Value)));
            Assert.AreEqual(1, new[] { 20, 60, 100 }.Select(day => paid[("ChickenEgg", day)]).Distinct().Count(), "eggs have no season, and yet their price moves");

            ZoneSceneTeleport.LoadSceneWithSpawn(CityNavContext.CityIndoorSceneName, Vector3.zero);
            for (int i = 0; i < 1200 && (SceneManager.GetActiveScene().name != CityNavContext.CityIndoorSceneName || SceneCurtain.Covers); i++) yield return null;
            for (int i = 0; i < 60; i++) yield return null;
            Assert.IsFalse(Object.FindFirstObjectByType<MarketSystem>(), "there is a market here after all, and this shows nothing new");
            yield return SellOneOfEach(20, "in the city");
            yield return SellOneOfEach(60, "in the city");
            yield return SellOneOfEach(100, "in the city");
            Debug.Log("SEASONS " + string.Join(", ", paid.Select(one => one.Key + " " + one.Value)));
        }
    }
}
#endif
