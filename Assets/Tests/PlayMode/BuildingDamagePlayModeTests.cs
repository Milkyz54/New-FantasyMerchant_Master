#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>What the money lender and the raid bosses break is seen to be broken, and is whole again once repaired.</summary>
    public class BuildingDamagePlayModeTests
    {
        private readonly System.Collections.Generic.List<GameObject> made = new();
        private Scene before;
        private float normal;

        [SetUp]
        public void SetUp()
        {
            LogAssert.ignoreFailingMessages = true;
            normal = Time.captureDeltaTime;
            Time.captureDeltaTime = 1f / 30f;
        }

        [TearDown]
        public void TearDown()
        {
            Time.captureDeltaTime = normal;
            LoanSharkApeVisit.Over();
        }

        /// <summary>Later tests bring a hero, lots and services of their own, so nothing of this market may stay behind.</summary>
        [UnityTearDown]
        public IEnumerator LeaveTheMarket()
        {
            BuildingSystem lots = Object.FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include);
            if (lots) lots.RestorePlacementsFromSave(System.Array.Empty<PlacedBuildingSnapshot>());
            foreach (GameObject host in made) if (host) Object.Destroy(host);
            made.Clear();
            if (before.IsValid() && before.isLoaded) SceneManager.SetActiveScene(before);
            Scene market = SceneManager.GetSceneByName("CityIndoor");
            if (market.isLoaded) yield return SceneManager.UnloadSceneAsync(market);
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator Market()
        {
            before = SceneManager.GetActiveScene();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/CityIndoor.unity", new LoadSceneParameters(LoadSceneMode.Additive));
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("CityIndoor"));
            yield return Frames(30);
        }

        private T Service<T>() where T : Component
        {
            T found = Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);
            if (found) return found;
            made.Add(new GameObject(typeof(T).Name));
            return made[^1].AddComponent<T>();
        }

        private static PlacedBuildingSnapshot Lot(string guid, string id, float x, float y) => new()
        {
            instanceGuid = guid, buildingId = id, worldX = x, worldY = y, cumulativeInvestGold = 900, placementSceneName = CityNavContext.CityIndoorSceneName,
        };

        private static WorldDamage DamageOf(string start) =>
            Object.FindObjectsByType<WorldDamage>(FindObjectsSortMode.None).Single(d => d.name.StartsWith(start, System.StringComparison.Ordinal));

        [UnityTest]
        public IEnumerator Lender_BreaksTheVeryBuildingThatWasHit_BlowByBlow()
        {
            yield return Market();
            BuildingSystem lots = Service<BuildingSystem>();
            Vector3 pad = CityIndoorCommercialZoneLayoutRules.ZoneCenter + CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset;
            lots.RestorePlacementsFromSave(new[] { Lot("a1a1a1a1-lender", "SV001", pad.x - 4f, pad.y), Lot("b2b2b2b2-lender", "RS001", pad.x + 5f, pad.y) });
            yield return Frames(30);
            WorldDamage hit = DamageOf("Placed_SV001"), other = DamageOf("Placed_RS001");
            Assert.AreEqual(WorldDamage.Whole, hit.Level);

            LoanSharkApeVisit.Expect();
            LoanApeSabotageExecutor.Result today = default;
            for (int seed = 0; seed < 40 && today.damagedPlacedGuid != "a1a1a1a1-lender"; seed++)
            {
                foreach (string guid in lots.GetDamagedPlacedGuids()) lots.SetPlacedDamaged(guid, false);
                today = LoanApeSabotageExecutor.Execute(null, lots, 5, -1, new System.Random(seed));
            }
            Assert.AreEqual("a1a1a1a1-lender", today.damagedPlacedGuid);
            yield return Frames(20);
            Assert.AreEqual(WorldDamage.Whole, hit.Level, "it stands until he strikes it");

            var host = Object.FindFirstObjectByType<LoanSharkApeCommercialPadSabotageBridge>();
            var walk = (IEnumerator)typeof(LoanSharkApeCommercialPadSabotageBridge)
                .GetMethod("PlayWalkInRoutine", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(host, null);
            host.StartCoroutine(walk);
            yield return null;
            GameObject ape = GameObject.Find("LoanSharkApe_CommercialSabotage");
            WorldArtSkin figure = WorldArtSkin.Of(ape);
            Assert.AreEqual("ape_wreck", figure.Id);

            bool shouted = false, wound = false, struck = false, shook = false;
            var seen = new System.Collections.Generic.List<int> { 0 };
            for (int i = 0; i < 900 && ape; i++)
            {
                if (figure)
                {
                    shouted |= figure.Acting == WorldAct.Roar;
                    wound |= figure.Acting == WorldAct.Ready;
                    struck |= figure.Acting == WorldAct.Strike && !figure.Picture.flipX;
                }
                shook |= hit.Shaking;
                if (seen[^1] != hit.Level) seen.Add(hit.Level);
                yield return null;
            }
            Assert.IsTrue(!ape, "he leaves");
            Assert.IsTrue(shouted && wound && struck && shook);
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3 }, seen, "every blow shows");
            Assert.AreEqual("b_SV001_ruin", WorldArtSkin.Of(hit.gameObject).Picture.sprite.name);
            Assert.IsTrue(hit.HasBill, "his bill hangs on it");
            Assert.AreEqual(WorldDamage.Whole, other.Level, "nothing else is harmed");

            LoanSharkApeVisit.Over();
            Assert.IsTrue(lots.SetPlacedDamaged("a1a1a1a1-lender", false));
            yield return Frames(15);
            Assert.AreEqual(WorldDamage.Whole, hit.Level);
            Assert.AreEqual("b_SV001", WorldArtSkin.Of(hit.gameObject).Picture.sprite.name);
            Assert.IsFalse(hit.HasBill);
        }

        [UnityTest]
        public IEnumerator Raid_BattersTheHall_AndARepairMakesItWhole()
        {
            yield return Market();
            CityBuildingSystem town = Service<CityBuildingSystem>();
            Economy.LedgerSystem ledger = Service<Economy.LedgerSystem>();
            ledger.Initialize();
            town.Initialize(ledger, Service<Economy.InventorySystem>());
            ledger.RecordIncome("test", 1000);
            yield return Frames(20);
            const string id = CommercialPadApeSabotageBuildingIdBridge.RuntimeMarketHallId;
            WorldDamage hall = DamageOf("CityMarketHall");
            Assert.AreEqual(WorldDamage.Whole, hall.Level);
            town.GetRaidDurability(id, out int full);

            town.ApplyRaidDamage(id, Mathf.CeilToInt(full * .2f), out _);
            yield return Frames(2);
            Assert.AreEqual(WorldDamage.Cracked, hall.Level);
            Assert.IsTrue(hall.Shaking);
            town.ApplyRaidDamage(id, Mathf.CeilToInt(full * .4f), out _);
            yield return Frames(2);
            Assert.AreEqual(WorldDamage.Broken, hall.Level);
            town.ApplyRaidDamage(id, full, out bool ruined);
            yield return Frames(2);
            Assert.IsTrue(ruined);
            Assert.AreEqual(WorldDamage.Ruined, hall.Level);
            Assert.AreEqual("b_MARKET_HALL_ruin", WorldArtSkin.Of(hall.gameObject).Picture.sprite.name);
            Assert.IsNotNull(hall.transform.Find("Fire"), "it burns after a raid");
            Assert.IsFalse(hall.HasBill, "the bill is the lender's");

            int gold = ledger.Gold;
            Assert.IsTrue(town.TryGetTownRepairCost(id, out int cost));
            Assert.Greater(cost, 0);
            StringAssert.Contains("Click again", CityBuildingMouseDurabilityBridge.Clicked(town, id, "Hall", 100f));
            Assert.AreEqual(gold, ledger.Gold, "asking is free");
            StringAssert.Contains("repaired", CityBuildingMouseDurabilityBridge.Clicked(town, id, "Hall", 102f));
            Assert.AreEqual(gold - cost, ledger.Gold);
            yield return Frames(2);
            Assert.AreEqual(WorldDamage.Whole, hall.Level);
            StringAssert.Contains("durability", CityBuildingMouseDurabilityBridge.Clicked(town, id, "Hall", 103f));
            Assert.AreEqual(gold - cost, ledger.Gold, "a whole building costs nothing");
        }

        [UnityTest]
        public IEnumerator BossSoul_FloatsUpAndThinsAwaySlowly()
        {
            yield return Market();
            var fallen = new GameObject("SoulTestBoss", typeof(SpriteRenderer));
            WorldArt.StandAt(fallen, "boss_BS001", new Vector2(30f, -10f));
            WorldSoul remains = WorldSoul.Leave(fallen);
            Object.Destroy(fallen);
            yield return Frames(75);
            float low = remains.Soul.transform.localPosition.y;
            Assert.Greater(remains.Soul.color.a, .9f, "it is white and plain to see");
            yield return Frames(60);
            Assert.IsTrue(remains);
            Assert.Greater(remains.Soul.transform.localPosition.y, low + .5f, "it keeps rising");
            float before = 1f;
            for (int i = 0; i < 5; i++)
            {
                yield return Frames(20);
                if (!remains) break;
                Assert.LessOrEqual(remains.Soul.color.a, before);
                before = remains.Soul.color.a;
            }
            Assert.That(before, Is.InRange(.02f, .8f), "it does not go out at once");
            yield return Frames(90);
            Assert.IsTrue(!remains, "and it is gone in the end");
        }
    }
}
#endif
