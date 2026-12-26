#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.Utilities;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>No building is put on another one, on the Market Hall or on the house, and none grows into its neighbour (owner 2026-12-26).</summary>
    public sealed class BuildingRoomPlayModeTests
    {
        private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly List<GameObject> made = new();
        private Scene before, zone;
        private BuildingSystem lots;

        private IEnumerator Open(string scene)
        {
            LogAssert.ignoreFailingMessages = true;
            before = SceneManager.GetActiveScene();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + scene + ".unity", new LoadSceneParameters(LoadSceneMode.Additive));
            zone = SceneManager.GetSceneByName(scene);
            SceneManager.SetActiveScene(zone);
            yield return Frames(30);
            lots = Service<BuildingSystem>();
            lots.RestorePlacementsFromSave(System.Array.Empty<PlacedBuildingSnapshot>());
        }

        /// <summary>Later tests bring a hero, lots and services of their own, so nothing of this one may stay behind.</summary>
        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (CommercialPadPlacedBuildingPanel.IsPanelOpen) CommercialPadPlacedBuildingPanel.EnsureInstance().Close();
            if (lots) lots.RestorePlacementsFromSave(System.Array.Empty<PlacedBuildingSnapshot>());
            foreach (GameObject host in made) if (host) Object.Destroy(host);
            made.Clear();
            if (before.IsValid() && before.isLoaded) SceneManager.SetActiveScene(before);
            if (zone.isLoaded) yield return SceneManager.UnloadSceneAsync(zone);
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private T Service<T>() where T : Component
        {
            T found = Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);
            if (found) return found;
            made.Add(new GameObject(typeof(T).Name));
            return made[^1].AddComponent<T>();
        }

        private PlacedBuildingSnapshot Lot(string guid, string id, Vector2 at) => new()
        {
            instanceGuid = guid, buildingId = id, worldX = at.x, worldY = at.y, cumulativeInvestGold = 900, placementSceneName = zone.name,
        };

        private void Put(params PlacedBuildingSnapshot[] all) => lots.RestorePlacementsFromSave(all);

        // A place on the lots where this building may stand, with this much free ground on its right.
        private Vector2 Free(string id, float right)
        {
            Vector2 middle = CityIndoorCommercialZoneLayoutRules.ZoneCenter + CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset, half = CityIndoorCommercialZoneLayoutRules.BuildingPadScale * .5f;
            for (float y = middle.y - half.y + 4f; y < middle.y + half.y - 4f; y += .5f)
                for (float x = middle.x - half.x + 4f; x < middle.x + half.x - 4f - right; x += .5f)
                {
                    bool free = true;
                    for (float on = 0f; free && on <= right; on += 1f) free = !BuildingRoom.InTheWay(zone, id, new Vector2(x + on, y), out _);
                    if (free) return new Vector2(x, y);
                }
            Assert.Fail("no room for " + id);
            return default;
        }

        private void Refuses(string id, Vector2 at, string why)
        {
            Assert.IsTrue(BuildingRoom.InTheWay(zone, id, at, out string said), $"{id} at {at} should be refused: {why}");
            Assert.AreEqual(why, said);
        }

        private void Allows(string id, Vector2 at) => Assert.IsFalse(BuildingRoom.InTheWay(zone, id, at, out string said), $"{id} at {at}: {said}");

        [UnityTest]
        public IEnumerator InTown_NoBuildingStandsOnAnother()
        {
            yield return Open("CityIndoor");
            Vector2 at = Free("RS002", 6f);
            Allows("SV001", at);
            Put(Lot("aaaa1111-room", "SV001", at));
            yield return Frames(3);
            Refuses("SV001", at, "The Tavern is in the way here");
            Refuses("SV003", at + new Vector2(1f, .5f), "The Tavern is in the way here");
            Refuses("RS002", at + Vector2.right * 3f, "The Tavern is in the way here");
            Rect tavern = BuildingRoom.Plot("SV001", at), cafe = BuildingRoom.Plot("SV003", Vector2.zero);
            Allows("SV003", new Vector2(tavern.xMax - cafe.xMin, at.y));

            // In the bag it takes no ground.
            Put(Lot("aaaa1111-room", "SV001", Vector2.zero));
            yield return Frames(3);
            Allows("SV001", at);
        }

        [UnityTest]
        public IEnumerator InTown_WhatBelongsToTheTownKeepsItsGround()
        {
            yield return Open("CityIndoor");
            Transform Find(string name) => zone.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).First(t => t.name == name);
            Refuses("SV003", Find("CityMarketHall").position, "The Market Hall is in the way here");
            Refuses("SV003", Find("CityMarketHall").position + Vector3.down * 1.5f, "The Market Hall is in the way here");
            typeof(MikChangShopInteractable).GetMethod("TrySpawnInCityIndoor", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);     // the town was not opened through its gate here
            Refuses("SV003", Object.FindFirstObjectByType<MikChangShopInteractable>().transform.position, "Mik Chang is in the way here");
            Assert.AreEqual((Vector2)Find("NightMarket").position, BuildingRoom.NightStall);
            Refuses("SV003", BuildingRoom.NightStall, "The night market is in the way here");
            CollectionAssert.AreEqual(Find("StreetLamps").Cast<Transform>().Select(lamp => (Vector2)lamp.position), BuildingRoom.NightLamps);
            foreach (Vector2 lamp in BuildingRoom.NightLamps) Refuses("SV003", lamp + Vector2.up * .2f, "A street lamp is in the way here");
        }

        [UnityTest]
        public IEnumerator ThePlacingItself_AsksForTheGround()
        {
            yield return Open("CityIndoor");
            Vector2 at = Free("SV001", 0f);
            var placing = Service<BuildingPlacementMode>();
            typeof(BuildingPlacementMode).GetField("pendingBuildingId", Hidden).SetValue(placing, "SV001");
            bool InTheWay() => (bool)typeof(BuildingPlacementMode).GetMethod("InTheWay", Hidden).Invoke(placing, new object[] { (Vector3)at, null });
            Assert.IsFalse(InTheWay());
            Put(Lot("bbbb2222-room", "SV002", at));
            yield return Frames(3);
            Assert.IsTrue(InTheWay());
            typeof(BuildingPlacementMode).GetField("pendingBuildingId", Hidden).SetValue(placing, null);
        }

        [UnityTest]
        public IEnumerator AnUpgrade_NeedsRoomToGrow_AndTheBiggerHouseStandsThereAtOnce()
        {
            yield return Open("CityIndoor");
            LedgerSystem ledger = Service<LedgerSystem>();
            Service<InventorySystem>();
            PlayerStats hero = Service<PlayerStats>();
            FieldInfo level = typeof(PlayerStats).GetField("level", Hidden);
            PropertyInfo purse = typeof(LedgerSystem).GetProperty("Gold");
            int levelBefore = (int)level.GetValue(hero), goldBefore = ledger.Gold;
            try
            {
                level.SetValue(hero, 3);
                purse.SetValue(ledger, 20000);
                typeof(BuildingSystem).GetMethod("ResolveServices", Hidden).Invoke(lots, null);

                // Its neighbour leaves room for the small house, but not for the next one.
                Vector2 at = Free("RS002", 5f);
                Rect small = BuildingRoom.Plot("RS001", at), cafe = BuildingRoom.Plot("SV003", Vector2.zero);
                Put(Lot("cccc3333-room", "RS001", at), Lot("dddd4444-room", "SV003", new Vector2(small.xMax - cafe.xMin + .1f, at.y)));
                yield return Frames(3);
                Click(at);
                Assert.IsTrue(CommercialPadPlacedBuildingPanel.IsPanelOpen);
                StringAssert.Contains("No room to grow: the Café is in the way", Panel());
                Assert.IsFalse(Upgrade.interactable);
                Assert.IsFalse(CommercialPadPlacedBuildingUpgradeButtonBridge.TryExecuteUpgrade("cccc3333-room"));
                Assert.AreEqual(20000, ledger.Gold, "gold was taken for nothing");
                Assert.AreEqual("RS001", IdOf("cccc3333-room"));

                Assert.IsTrue(lots.TryReturnPlacedToInventory("dddd4444-room"));
                yield return Frames(3);
                Click(at);
                Assert.IsTrue(Upgrade.interactable, Panel());
                Upgrade.onClick.Invoke();
                Assert.AreEqual("RS002", IdOf("cccc3333-room"));
                Assert.AreEqual(8000, ledger.Gold);
                yield return Frames(5);
                GameObject grown = MarkerOf("cccc3333-room");
                Assert.AreEqual("b_RS002", WorldArtSkin.Of(grown).Picture.sprite.name, "the small house still stands there");
                Assert.AreEqual(1, Object.FindObjectsByType<CommercialPadPlacedBuildingMarkerTag>(FindObjectsSortMode.None).Count(m => m.InstanceGuid == "cccc3333-room"));
                Assert.Greater(grown.transform.Find("MovementBlockCollider").GetComponent<Collider2D>().bounds.size.x, 5f, "its walls are still the small ones");
                Assert.IsTrue(CommercialPadPlacedBuildingPanel.IsPanelOpen, "the window follows the house");
                StringAssert.Contains("Residential House Lv.2", Panel());
                StringAssert.DoesNotContain("Residential House Lv.1", Panel());
            }
            finally
            {
                level.SetValue(hero, levelBefore);
                purse.SetValue(ledger, goldBefore);
            }
        }

        // The hero stands beside it, or the window would close again at once.
        private static void Click(Vector2 at)
        {
            PlayerStats.Instance.transform.position = at + Vector2.down * 3.6f;
            Physics2D.SyncTransforms();
            Assert.IsTrue(CommercialPadPlacedBuildingClickDispatchBridge.TryHandleLeftClick(at));
        }

        private static GameObject MarkerOf(string guid) =>
            Object.FindObjectsByType<CommercialPadPlacedBuildingMarkerTag>(FindObjectsSortMode.None).Single(m => m.InstanceGuid == guid).gameObject;

        private string IdOf(string guid) => lots.GetPlacedBuildings().Single(b => b.instanceGuid == guid).buildingId;

        private static CommercialPadPlacedBuildingPanel Window => CommercialPadPlacedBuildingPanel.EnsureInstance();
        private static UnityEngine.UI.Button Upgrade => (UnityEngine.UI.Button)typeof(CommercialPadPlacedBuildingPanel).GetField("upgradeButton", Hidden).GetValue(Window);

        private static string Panel()
        {
            string all = "";
            foreach (string part in new[] { "titleText", "bodyText" })
            {
                object text = typeof(CommercialPadPlacedBuildingPanel).GetField(part, Hidden).GetValue(Window);
                all += text.GetType().GetProperty("text").GetValue(text) + "\n";
            }
            return all;
        }

        [UnityTest]
        public IEnumerator AtHome_BedsAndPensKeepOffTheHouseAndEachOther()
        {
            yield return Open("Main");
            const string bed = FarmPlotWorldInteract.FarmPlotBuildingId, pen = AnimalFarmSystem.LivestockPenBuildingId;
            Refuses(bed, new Vector2(0f, 6.5f), "Your house is in the way here");
            Refuses(bed, new Vector2(0f, 3.6f), "Your house is in the way here");
            Refuses(bed, new Vector2(9f, 7f), "The warehouse is in the way here");
            Refuses(bed, new Vector2(-7f, 4.5f), "The well is in the way here");
            Refuses(bed, new Vector2(-9.5f, -6.2f), "The crafting station is in the way here");
            Refuses(bed, new Vector2(7.1f, 3.2f), "A garden bed is in the way here");

            Rect field = HomeYardLayoutRules.PlotClearings[0], paddock = HomeYardLayoutRules.AnimalClearings[0];
            Vector2 first = new(field.xMin + 1f, field.yMax - 1.2f), stall = new(paddock.xMin + 2f, paddock.center.y);
            Allows(bed, first);
            Allows(pen, stall);
            Put(Lot("eeee5555-room", bed, first), Lot("ffff6666-room", pen, stall));
            yield return Frames(3);
            Refuses(bed, first + Vector2.right, "The Farm Plot is in the way here");
            Allows(bed, first + Vector2.right * 2f);
            Allows(bed, first + Vector2.down * 2f);
            Refuses(pen, stall + Vector2.right, "The Livestock Pen is in the way here");
            Refuses(bed, stall, "The Livestock Pen is in the way here");
            Allows(pen, stall + Vector2.right * 4f);
        }
    }
}
#endif
