#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Inventory;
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
        public IEnumerator InTown_AllOfTheBuildingStandsOnTheLots()
        {
            yield return Open("CityIndoor");
            Rect pad = CityIndoorCommercialZoneLayoutRules.BuildingPad;
            const string outside = "Build on the lots, to the right of the avenue", edge = "The edge of the lots is in the way here";
            Refuses("SV003", new Vector2(-1.3f, -6f), outside);                                          // on the avenue
            Refuses("SV003", CityIndoorCommercialZoneLayoutRules.CityExitDoorLocal, outside);
            Refuses("UT001", new Vector2(-24f, 2f), outside);                                            // among the shops
            foreach (string big in new[] { "RS003", "AM009", "AM005" })
            {
                Rect plot = BuildingRoom.Plot(big, Vector2.zero);
                var at = new Vector2(pad.xMin - plot.xMin, -9f);
                Allows(big, at);
                Refuses(big, at + Vector2.left * .5f, edge);
                Refuses(big, new Vector2(pad.xMin + .1f, -9f), edge);                                    // only its middle stood on the lots, and the rest on the avenue
                Refuses(big, new Vector2(30f, pad.yMin + .5f), edge);
                Refuses(big, new Vector2(pad.xMax - .5f, -9f), edge);
            }

            // One that is there from earlier stays, but it does not grow over the edge.
            Rect small = BuildingRoom.Plot("RS001", Vector2.zero);
            Put(Lot("aaaa7777-room", "RS001", new Vector2(pad.xMin - small.xMin, -9f)), Lot("bbbb8888-room", "RS003", new Vector2(pad.xMin + 1f, 5f)));
            yield return Frames(3);
            Assert.AreEqual(2, lots.GetPlacedBuildings().Count);
            Assert.IsFalse(BuildingRoom.CanGrow(lots, "aaaa7777-room", out string why));
            Assert.AreEqual("No room to grow: the edge of the lots is in the way", why);
            Assert.IsTrue(BuildingRoom.CanGrow(lots, "bbbb8888-room", out why), why);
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
            at = new Vector2(-1.3f, -6f);
            Assert.IsTrue(InTheWay(), "a building on the avenue");
            typeof(BuildingPlacementMode).GetField("pendingBuildingId", Hidden).SetValue(placing, null);
        }

        [UnityTest]
        public IEnumerator TheHeldBuilding_IsRedWhereItCannotStand()
        {
            yield return Open("CityIndoor");
            Vector2 free = Free("SV001", 0f), avenue = new(-1.3f, -6f);
            var placing = Service<BuildingPlacementMode>();
            HeroInventorySystem bag = Service<HeroInventorySystem>();
            string hero = BuildingPlacementHeroBagBridge.ResolveActiveHeroId();
            Camera eye = new GameObject("Eye").AddComponent<Camera>();
            made.Add(eye.gameObject);
            eye.orthographic = true;
            eye.transform.position = Vector3.back * 10f;

            // The mouse is where it is, so the town is moved under it.
            IEnumerator Over(Vector2 spot)
            {
                eye.transform.position += (Vector3)(spot - (Vector2)eye.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f)));
                yield return Frames(3);
                yield return new WaitForSecondsRealtime(.15f);                                           // longer than new things wait for their picture
            }
            Color Held()
            {
                var ghost = (GameObject)typeof(BuildingPlacementMode).GetField("ghost", Hidden).GetValue(placing);
                return WorldArtSkin.Of(ghost).Picture.color;
            }

            try
            {
                Assert.IsTrue(bag.TryAddItem(hero, "SV001", 1));
                placing.Begin("SV001", null);
                Assert.IsTrue(BuildingPlacementMode.IsActive);
                typeof(BuildingPlacementMode).GetField("mainCam", Hidden).SetValue(placing, eye);
                foreach (bool stands in new[] { false, true, false, true })                              // it may begin where it cannot stand
                {
                    yield return Over(stands ? free : avenue);
                    Color look = Held();
                    Assert.AreEqual(.6f, look.a, .01f);
                    Assert.AreEqual(stands ? 1f : .42f, look.g, .01f, stands ? "red on free ground" : "not red on the avenue");
                }
            }
            finally
            {
                typeof(BuildingPlacementMode).GetMethod("EndPlacementSilently", Hidden).Invoke(placing, null);
                bag.TryRemoveItem(hero, "SV001", 1);
            }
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
                yield return null;
                GameObject grown = MarkerOf("cccc3333-room");
                Assert.AreEqual("b_RS002", Seen(grown), "the small house still stands there");                    // in the very next picture
                yield return Frames(4);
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

        [UnityTest]
        public IEnumerator DemolishAtThePad_RepairCancelRefundAndPlaceAgain()
        {
            yield return Open("CityIndoor");
            var ledger = Service<LedgerSystem>();
            Service<InventorySystem>();
            Service<PlayerStats>();
            var purse = typeof(LedgerSystem).GetProperty("Gold");
            int beforeGold = ledger.Gold;
            var events = new List<string>();
            PlacedBuildingDemolishBridge.TornDown += events.Add;
            const string guid = "bbbb7777-room";
            try
            {
                purse.SetValue(ledger, 500000);
                var rows = BuildingDataCatalog.Database.buildings.Where(d =>
                    d.category != "Utility" && d.category != "Farm" && d.category != "Livestock").ToArray();
                Assert.AreEqual(32, rows.Length);
                foreach (var row in rows)
                {
                    string id = row.id;
                    Vector2 at = Free(id, 0);
                    Put(Lot(guid, id, at));
                    yield return Frames(3);
                    Assert.IsTrue(lots.SetPlacedDamaged(guid, true), id);
                    Click(at);
                    var root = GameObject.Find("CommercialPadPanelRoot").transform;
                    var hammer = root.Find("DemolishButton").GetComponent<UnityEngine.UI.Button>();
                    var store = root.Find("Footer/StoreButton").GetComponent<UnityEngine.UI.Button>();
                    Assert.IsFalse(hammer.interactable || store.interactable, id);
                    Assert.IsFalse(lots.TrySellBackPlaced(guid));
                    Assert.IsFalse(CommercialPadBuildingSystemStoreToBagBridge.TryStoreToBag(id, guid, null));
                    Assert.IsFalse(lots.TryReturnPlacedToInventory(guid));
                    Assert.IsTrue(Upgrade.interactable, id);
                    Upgrade.onClick.Invoke();
                    Assert.IsFalse(lots.IsPlacedDamaged(guid), id);
                    Assert.IsTrue(hammer.interactable, id);
                    if (row.category == "Recovery") Assert.IsTrue(root.Find("ServiceButton").gameObject.activeSelf, id);
                    if (ResearchBuildingRules.TryGetDurationDays(row, out _))
                    {
                        Assert.IsFalse(store.interactable);
                        Assert.IsFalse(lots.TryReturnPlacedToInventory(guid));
                        Assert.AreEqual(5000, row.sellBackPrice);
                    }
                    else Assert.IsTrue(store.interactable, id);
                    if (id == "RD003" || id == "SE003")
                    {
                        int language = FantasyMerchant.UI.GameLanguage.Now;
                        try
                        {
                            for (int i = 0; i < FantasyMerchant.UI.GameLanguage.All.Length; i++)
                            {
                                FantasyMerchant.UI.GameLanguage.Speak(i);
                                hammer.onClick.Invoke();
                                yield return Frames(5);
                                Canvas.ForceUpdateCanvases();
                                var dialog = GameObject.Find("DemolishConfirm");
                                Assert.IsTrue(dialog, FantasyMerchant.UI.GameLanguage.Code);
                                foreach (var graphic in dialog.GetComponentsInChildren<UnityEngine.UI.Graphic>())
                                {
                                    var type = graphic.GetType();
                                    if (type.GetProperty("text") == null) continue;
                                    type.GetMethod("ForceMeshUpdate").Invoke(graphic, new object[] { false, false });
                                    var text = (string)type.GetProperty("text").GetValue(graphic);
                                    Assert.IsNotEmpty(text);
                                    StringAssert.DoesNotContain("{0}", text);
                                    if (graphic.name == "Refund" && i > 0) StringAssert.DoesNotContain("You get", text);
                                    Assert.IsFalse((bool)type.GetProperty("isTextOverflowing").GetValue(graphic), text);
                                }
                                dialog.transform.Find("Cancel").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                            }
                        }
                        finally { FantasyMerchant.UI.GameLanguage.Speak(language); }
                    }
                    int gold = ledger.Gold, count = events.Count;
                    hammer.onClick.Invoke();
                    GameObject.Find("DemolishConfirm").transform.Find("Cancel").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                    Assert.AreEqual(gold, ledger.Gold);
                    Assert.AreEqual(count, events.Count);
                    Assert.AreEqual(id, IdOf(guid));
                    hammer.onClick.Invoke();
                    var panel = GameObject.Find("DemolishConfirm").transform;
                    var amount = panel.Find("Refund").GetComponent<UnityEngine.UI.Graphic>();
                    StringAssert.Contains(row.sellBackPrice.ToString(), (string)amount.GetType().GetProperty("text").GetValue(amount));
                    var yes = panel.Find("Confirm").GetComponent<UnityEngine.UI.Button>();
                    yes.onClick.Invoke();
                    yes.onClick.Invoke();
                    Assert.AreEqual(gold + row.sellBackPrice, ledger.Gold, id);
                    Assert.AreEqual(count + 1, events.Count, id);
                    Assert.AreEqual(id, events.Last());
                    Assert.IsEmpty(lots.GetPlacedBuildings());
                    yield return Frames(2);
                    Assert.IsFalse(BuildingRoom.InTheWay(zone, id, at, out string why), id + why);
                    if ((row.category is "Production" or "Recovery" or "Waste" or "RD")
                        && !ResearchBuildingRules.TryGetDurationDays(row, out _))
                    {
                        Put(Lot(guid, id, at));
                        yield return Frames(3);
                        Click(at);
                        store.onClick.Invoke();
                        GameObject.Find("ConfirmRoot").transform.Find("Yes").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                        Assert.IsEmpty(lots.GetPlacedBuildings(), id);
                        Assert.AreEqual(count + 1, events.Count);
                        Assert.AreEqual(gold + row.sellBackPrice, ledger.Gold);
                        yield return Frames(2);
                    }
                }
            }
            finally
            {
                PlacedBuildingDemolishBridge.TornDown -= events.Add;
                purse.SetValue(ledger, beforeGold);
            }
        }

        // The hero stands beside it, or the window would close again at once.
        private static void Click(Vector2 at)
        {
            PlayerStats.Instance.transform.position = at + Vector2.down * 3.6f;
            Physics2D.SyncTransforms();
            Assert.IsTrue(CommercialPadPlacedBuildingClickDispatchBridge.TryHandleLeftClick(at));
        }

        // What is drawn there: its own picture, and not the plain spot it was laid out with.
        private static string Seen(GameObject placed)
        {
            WorldArtSkin skin = WorldArtSkin.Of(placed);
            return skin && skin.Picture && placed.GetComponent<SpriteRenderer>().forceRenderingOff ? skin.Picture.sprite.name : "a plain spot";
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

        /// <summary>The look round that dresses the world comes ten times a second; on what the player puts down one could see it.</summary>
        [UnityTest]
        public IEnumerator WhatIsPutDown_IsSeenAsItselfFromItsFirstPicture()
        {
            yield return Open("Main");
            Rect field = HomeYardLayoutRules.PlotClearings[0], paddock = HomeYardLayoutRules.AnimalClearings[0];
            Put(Lot("cccc9999-room", FarmPlotWorldInteract.FarmPlotBuildingId, new Vector2(field.xMin + 1f, field.yMax - 1.2f)),
                Lot("dddd9999-room", AnimalFarmSystem.LivestockPenBuildingId, new Vector2(paddock.xMin + 2f, paddock.center.y)),
                Lot("eeee9999-room", "SV001", new Vector2(-30f, -30f)));
            Utilities.UtilityBuildingPlacementVisualBridge.SpawnPlacedMarker("UT001", new Vector3(-40f, -30f));
            GameObject path = FarmDecorationVisualBridge.CreatePlacementVisual(lots.transform, new FarmDecorationPlacedEntry { itemId = "FarmDecoSp01", instanceGuid = "ffff9999-room", cellX = -50, cellY = -30 });
            made.Add(path);
            made.Add(GameObject.Find("Placed_UT001"));

            var rooms = Service<House.HouseDecorationSystem>();
            var chair = new House.FurnitureItem { itemId = "FLOOR_01", instanceGuid = "abcd9999-room", posX = -60f, posY = -30f };
            typeof(House.HouseDecorationSystem).GetMethod("CreateOrUpdatePlacementVisual", Hidden).Invoke(rooms, new object[] { chair, lots.transform });
            try
            {
                // Not one picture is waited for.
                foreach (string name in new[] { "Placed_" + FarmPlotWorldInteract.FarmPlotBuildingId + "_cccc9999", "Placed_" + AnimalFarmSystem.LivestockPenBuildingId + "_dddd9999", "Placed_SV001_eeee9999", "Placed_UT001", path.name, "Placed_FLOOR_01" })
                    Assert.AreNotEqual("a plain spot", Seen(GameObject.Find(name)), name);
            }
            finally
            {
                typeof(House.HouseDecorationSystem).GetMethod("DestroyPlacementVisual", Hidden).Invoke(rooms, new object[] { chair.instanceGuid });
            }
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

        [UnityTest]
        public IEnumerator AtHome_PathsAndFencesKeepOffTheBuildingsAndTheBeds()
        {
            yield return Open("Main");
            const string path = "FarmDecoSp01";
            FarmDecorationSystem.EnsureHost();
            FarmDecorationSystem ground = FarmDecorationSystem.Instance;
            FarmDecorationPanel list = FarmDecorationPanel.EnsureInstance();
            FarmDecorationPlacedEntry[] before = ground.GetPlacedEntries().ToArray();
            int had = FarmDecorationTabInventoryBridge.CountOwned(path);
            Camera eye = new GameObject("Eye").AddComponent<Camera>();
            made.Add(eye.gameObject);
            eye.orthographic = true;
            eye.transform.position = Vector3.back * 10f;

            // Exactly what a click does: the mouse is where it is, so the land is moved under it.
            bool Click(float x, float y)
            {
                ground.SetPendingPlacementItem(path);
                Assert.IsTrue(FarmDecorationPanelPlacementInputRules.TryResolveMouseWorldPosition(eye, out Vector2 now));
                eye.transform.position += (Vector3)(new Vector2(x, y) - now);
                return list.TryPlacePendingAtMouse(eye);
            }

            try
            {
                ground.ReplacePlacedEntriesForTests(null);
                FarmDecorationTabInventoryRules.Add(path, 8);
                Rect field = HomeYardLayoutRules.PlotClearings[0], paddock = HomeYardLayoutRules.AnimalClearings[0];
                Vector2 bed = new(field.xMin + 2f, field.yMax - 2.4f), stall = new(paddock.xMin + 2f, paddock.center.y);
                Put(Lot("aaaa9999-room", FarmPlotWorldInteract.FarmPlotBuildingId, bed), Lot("bbbb9999-room", AnimalFarmSystem.LivestockPenBuildingId, stall));
                yield return Frames(3);

                Assert.IsFalse(Click(bed.x, bed.y), "a path on the farm plot");
                Assert.IsFalse(Click(stall.x, stall.y), "a path in the pen");
                Assert.IsFalse(Click(0f, 6f), "a path through the house");
                Assert.IsFalse(Click(9f, 7f), "a path through the warehouse");
                Assert.IsFalse(Click(7f, 5f), "a path on the flower bed");
                Assert.IsEmpty(ground.GetPlacedEntries());
                Assert.AreEqual(had + 8, FarmDecorationTabInventoryBridge.CountOwned(path), "nothing is used up");

                Assert.IsTrue(Click(0f, 4f), "a path up to the door");
                Assert.IsFalse(Click(0f, 4f), "one path on the other");
                Assert.IsTrue(Click(1f, 4f), "and the next beside it");
                Assert.IsTrue(Click(Mathf.Round(bed.x) + 2f, Mathf.Round(bed.y)), "a path along the farm plot");
                Assert.AreEqual(3, ground.GetPlacedEntries().Count);

                bool Says(Vector2 cell, string said) => BuildingRoom.InTheWay(zone, new Rect(cell - Vector2.one * .5f, Vector2.one), out string why) && why == said;
                Assert.IsTrue(Says(bed, "The Farm Plot is in the way here"));
                Assert.IsTrue(Says(stall, "The Livestock Pen is in the way here"));
                Assert.IsTrue(Says(new Vector2(0f, 6f), "Your house is in the way here"));
                Assert.IsTrue(Says(new Vector2(0f, 4f), "A decoration is in the way here"));
            }
            finally
            {
                ground.ClearPendingPlacement();
                ground.ReplacePlacedEntriesForTests(before);
                ground.RefreshSceneVisuals(zone);
                while (FarmDecorationTabInventoryBridge.CountOwned(path) > had) FarmDecorationTabInventoryBridge.TryConsumeOne(path);
            }
        }
    }
}
#endif
