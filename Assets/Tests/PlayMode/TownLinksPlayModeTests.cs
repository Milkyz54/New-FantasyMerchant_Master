#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.Sea;
using FantasyMerchant.Story;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The towns beyond the city know who walks in them and what the sky does: heroes are swapped there, and the weather of the calendar is felt.</summary>
    public sealed class TownLinksPlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private const string First = "HR000", Second = "HR001", Fruit = "Apple";
        private readonly PearlmerePlayModeTests host = new();

        private object Call(string name, params object[] with) => typeof(PearlmerePlayModeTests).GetMethod(name, Any).Invoke(host, with);

        [UnityTearDown]
        public IEnumerator Home()
        {
            HeroSwapCooldownBridge.ClearCooldown();
            if (HeroUnlockStateSystem.Instance) HeroUnlockStateSystem.Instance.ApplyUnlockedHeroIds(new[] { First }, First);
            yield return new WaitForSecondsRealtime(.6f);       // what the second hero added to the health goes again
            yield return Call("Leave");
        }

        private static int InTheBag() => HeroInventorySystem.Instance.CountItem(NpcShopHeroBagSellBridge.ResolveActiveHeroId(), Fruit);

        private static string Figure() => PlayerStats.Instance.GetComponentInChildren<WorldArtSkin>().Id;

        /// <summary>The page opens, its button is pressed, another hero comes, and the figure, the bag and the health are theirs.</summary>
        private static IEnumerator Swap(string where)
        {
            var heroes = HeroUnlockStateSystem.Instance;
            var bags = HeroInventorySystem.Instance;
            heroes.ApplyUnlockedHeroIds(new[] { First, Second }, First);
            HeroSwapCooldownBridge.ClearCooldown();
            yield return new WaitForSecondsRealtime(.8f);       // the health is looked at four times a second
            Assert.AreEqual(WorldArtCatalog.Hero(First), Figure(), where);
            Assert.IsTrue(bags.TryAddItem(First, Fruit, 3));
            int had = InTheBag();
            float health = PlayerStats.Instance.MaxHp;
            Assert.IsTrue(HeroSwapUnifiedOpenBridge.TryOpenProgressionHeroPanel(), where + ": the heroes' page stays shut");
            yield return null;
            HeroActiveSwapPanel page = HeroActiveSwapPanel.Instance;
            Assert.IsTrue(page.IsPanelOpen, where);
            page.Choose(Second);
            yield return null;
            Button act = page.GetComponentsInChildren<Button>().Single(b => b.name == "Act");
            Assert.IsTrue(act.interactable, where + ": the button cannot be pressed");
            act.onClick.Invoke();
            page.ClosePanel();
            yield return new WaitForSecondsRealtime(.8f);
            Assert.AreEqual(WorldArtCatalog.Hero(Second), Figure(), where + ": the old figure still stands there");
            Assert.AreEqual(Second, NpcShopHeroBagSellBridge.ResolveActiveHeroId(), where);
            Assert.AreEqual(had - 3, InTheBag(), where + ": the shops look into the wrong bag");
            Assert.AreEqual(health + Extra(Second) - Extra(First), PlayerStats.Instance.MaxHp, where + ": the health is not theirs");
            Debug.Log($"LINK {where}: swapped, figure {Figure()}, health {health} -> {PlayerStats.Instance.MaxHp}");
        }

        private static int Extra(string id)
        {
            HeroRosterEntryJson[] all = HeroProgressionDataCatalog.HeroRoster.heroes;
            return HeroStatsAndRingsRules.HpExtra(Array.Find(all, h => h.id == id), Array.Find(all, h => h.id == HeroStatsAndRingsRules.BaselineHeroId));
        }

        /// <summary>Whoever was swapped in over there still walks here, with the same health.</summary>
        private IEnumerator Back(string where, string spot, Vector2 at)
        {
            float health = PlayerStats.Instance.MaxHp;
            string there = SceneManager.GetActiveScene().name;
            if (spot == null) ZoneSceneTeleport.LoadSceneWithSpawn("LakeZone", at);
            else yield return Call("Use", spot, at);
            float until = Time.realtimeSinceStartup + 60f;
            while (!(SceneManager.GetActiveScene().name != there && !SceneCurtain.Covers && PlayerStats.Instance) && Time.realtimeSinceStartup < until) yield return null;
            yield return new WaitForSecondsRealtime(1f);
            Assert.AreNotEqual(there, SceneManager.GetActiveScene().name, where);
            Assert.AreEqual(WorldArtCatalog.Hero(Second), Figure(), "the hero from " + where + " stayed behind");
            Assert.AreEqual(health, PlayerStats.Instance.MaxHp, "the way back from " + where + " changes the health");
            Debug.Log($"LINK back from {where} to {SceneManager.GetActiveScene().name}: figure {Figure()}, health {PlayerStats.Instance.MaxHp}");
        }

        /// <summary>How fast one walks out of doors under this sky.</summary>
        private static IEnumerator Under(WeatherType sky, System.Action<float, float> felt)
        {
            WeatherSystem.DebugForceWeatherGlobally(sky);
            yield return new WaitForSecondsRealtime(1.5f);
            felt(WeatherOutdoorEffectBridge.GetSpeedMultiplier(), DailyCycleSystem.Instance.GetMarketMultiplier());
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator InPlumhollow_HeroesSwap_TheSkyIsFelt_AndBaoWeighsTheMarket()
        {
            yield return Call("Begin", WeatherType.Sunny, 15);
            FarlightVisit visit = DebtSaveBridge.Current(Object.FindFirstObjectByType<SaveSystem>()).Visit;
            typeof(FarlightVisit).GetMethod("Board", Any).Invoke(visit, new object[] { 14, 1 });
            float until = Time.realtimeSinceStartup + 60f;
            while (!(PlumTown.Live && SeaNow.Free) && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsTrue(PlumTown.Live);
            yield return Swap("Plumhollow");
            float dry = 0f, wet = 0f, market = 0f, marketWet = 0f;
            yield return Under(WeatherType.Sunny, (walk, price) => (dry, market) = (walk, price));
            int quote = visit.Quote(0, 1);
            yield return Under(WeatherType.HeavyRain, (walk, price) => (wet, marketWet) = (walk, price));
            int quoteWet = visit.Quote(0, 1);
            Debug.Log($"LINK Plumhollow: walk {dry} -> {wet}, market {market} -> {marketWet}, Bao pays {quote} -> {quoteWet}, purse {visit.Purse}");
            Assert.Less(wet, dry, "heavy rain slows nobody down");
            Assert.AreNotEqual(market, marketWet);
            Assert.Greater(quote, 0);
            yield return Back("Plumhollow", "ToMarket", PlumMap.Wagon - WorldBodies.HeroFeet);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator InPearlmere_HeroesSwap_AndTheSkyAboveIsFelt()
        {
            yield return Call("Down", "city", PearlMap.Painted.center, WeatherType.Sunny, 16, null);
            yield return Swap("Pearlmere");
            Assert.AreEqual(0, PearlMarket.Count(Fruit), "the counter looks into the wrong bag");
            Assert.Less(PearlRules.Light(SkyKind.Storm), PearlRules.Light(SkyKind.Sunny));
            Assert.Greater(PearlRules.Noodles(SkyKind.Storm), PearlRules.Noodles(SkyKind.Sunny));
            Debug.Log($"LINK Pearlmere: light {PearlRules.Light(SkyKind.Sunny)} -> {PearlRules.Light(SkyKind.Storm)}, people {PearlRules.Crowd(SkyKind.Sunny, 16f)} -> {PearlRules.Crowd(SkyKind.Storm, 16f)}, purse by electricity {PearlRules.Purse(0)} -> {PearlRules.Purse(3)}");
            yield return Back("Pearlmere", null, new Vector2(2f, -12f));
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator AtTheLake_WhereTheJournalIsRead_HeroesSwap_AndTheSkyIsFelt()
        {
            yield return Call("Begin", WeatherType.Sunny, 15);
            ZoneSceneTeleport.LoadSceneWithSpawn("LakeZone", new Vector2(2f, -12f));
            float until = Time.realtimeSinceStartup + 60f;
            while (!(SceneManager.GetActiveScene().name == "LakeZone" && !SceneCurtain.Covers && Object.FindFirstObjectByType<DebtOpening>()) && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsTrue(Object.FindFirstObjectByType<DebtOpening>(), "no journal at the lake");
            yield return Swap("the lake");
            float dry = 0f, wet = 0f;
            yield return Under(WeatherType.Sunny, (walk, _) => dry = walk);
            yield return Under(WeatherType.HeavyRain, (walk, _) => wet = walk);
            Assert.Less(wet, dry);
        }
    }
}
#endif
