#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The warehouse window in the game: goods on their shelves, the slip they are taken from, and the stalls of the animals.</summary>
    public sealed class WarehousePagePlayModeTests
    {
        private const string Pen = "AF001", Chicken = "AN002";
        private InventoryItemSnapshot[] kept;
        private PlacedBuildingSnapshot[] built;
        private FarmPanel panel;
        private bool quiet;

        private static string Hero => FarmPlotHeroBagBridge.ResolveActiveHeroId();
        private WarehousePage Page => panel.GetComponentInChildren<WarehousePage>(true);
        private Transform At(string path) => Page.transform.Find("Page/" + path);
        private string Said(string path) => At(path).GetComponent<Text>().text;
        private void Press(string path) => At(path).GetComponent<Button>().onClick.Invoke();
        private Transform Good(string id) => Page.GetComponentsInChildren<Transform>().FirstOrDefault(t => t.name == "Good_" + id);
        private string Stall(int number) => $"Barn/List/Content/Pen_1/Stall_{number}/";

        [UnitySetUp]
        public IEnumerator Load()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkCoachMarkComplete();
            OnboardingTitleScreenModal.Hide();
            float until = Time.realtimeSinceStartup + 8f;
            yield return new WaitForSecondsRealtime(1f);
            while (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys && Time.realtimeSinceStartup < until) yield return null;
            kept = InventorySystem.Instance.CaptureInventoryForSave();
            built = BuildingSystem.Instance.CapturePlacementsForSave();
            InventorySystem.Instance.RestoreInventoryFromSave(new InventoryItemSnapshot[0]);
            panel = Object.FindFirstObjectByType<FarmPanel>(FindObjectsInactive.Include);
            quiet = !InteractionHintSuppressRules.ShouldSuppressHintsRuntime();
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (panel) panel.OnClosePressed();
            foreach (string id in new[] { "Tomato", "Orange", Chicken, "Egg", Pen }) HeroInventorySystem.Instance.TryRemoveItem(Hero, id, HeroInventorySystem.Instance.CountItem(Hero, id));
            BuildingSystem.Instance.RestorePlacementsFromSave(built);
            InventorySystem.Instance.RestoreInventoryFromSave(kept);
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheWarehouse"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        [UnityTest]
        public IEnumerator EveryGood_StandsOnItsShelf_AndIsTakenFromTheSlip()
        {
            InventorySystem.Instance.AddItem("Tomato", 2);
            InventorySystem.Instance.AddItem("Orange", 40);
            panel.OpenPanel();
            yield return null;
            Press("TabStorage");
            yield return null;

            Transform tomato = Good("Tomato"), orange = Good("Orange");
            Assert.That(tomato && orange, "both goods are on the shelves");
            foreach (Transform good in new[] { tomato, orange }) Assert.That(good.Find("Thing").GetComponent<Image>().sprite, Is.Not.Null, good.name + " has its picture");
            Assert.That((tomato.Find("Name").GetComponent<Text>().text, tomato.Find("Count").GetComponent<Text>().text), Is.EqualTo(("Tomato", "2")));
            Assert.That(orange.Find("Count").GetComponent<Text>().text, Is.EqualTo("40"));
            Assert.That(Said("Store/Slip/GoodName"), Is.EqualTo("Orange"), "the first good is written up");

            tomato.GetComponent<Button>().onClick.Invoke();
            Assert.That((Said("Store/Slip/GoodName"), Said("Store/Slip/InStore"), Said("Store/Slip/InBag")), Is.EqualTo(("Tomato", "2", "0")));
            Press("Store/Slip/Take");
            yield return null;
            Assert.That((InventorySystem.Instance.GetCount("Tomato"), HeroInventorySystem.Instance.CountItem(Hero, "Tomato")), Is.EqualTo((1, 1)));
            Assert.That((Said("Store/Slip/InStore"), Said("Store/Slip/InBag")), Is.EqualTo(("1", "1")));
            Assert.That(Said("Store/Slip/Note"), Does.Contain("Tomato"), "and the page says what happened");

            Press("Store/Slip/Take");
            yield return null;
            Assert.That(Good("Tomato"), Is.Null, "nothing is left of it");
            Assert.That(Said("Store/Slip/GoodName"), Is.EqualTo("Orange"), "the neighbour is looked at next");
            Assert.That(Said("Store/Slip/Note"), Does.Contain("Tomato"));
        }

        [UnityTest]
        public IEnumerator AFullStore_CanBeSeenToTheLastShelf()
        {
            string[] ids = ItemDatabase.GetAllItemEntriesSnapshot().Select(e => e.id).Distinct().Take(63).ToArray();
            foreach (string id in ids) InventorySystem.Instance.AddItem(id, 1);
            panel.OpenPanel();
            yield return null;
            Press("TabStorage");
            yield return null;
            Canvas.ForceUpdateCanvases();
            var list = At("Store/List").GetComponent<ScrollRect>();
            Transform[] goods = Page.GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("Good_")).ToArray();
            Assert.That(goods.Length, Is.EqualTo(ids.Length));
            foreach (Transform good in goods) Assert.That(good.Find("Thing").GetComponent<Image>().sprite, Is.Not.Null, good.name);
            Assert.That(goods.Select(g => g.Find("Name").GetComponent<Text>().text), Is.Ordered.Using((IComparer)System.StringComparer.OrdinalIgnoreCase));

            var last = (RectTransform)goods.Last();
            Assert.That(Seen(list.viewport, last), Is.False, "there is more than can be seen at once");
            list.verticalNormalizedPosition = 0f;
            Canvas.ForceUpdateCanvases();
            Assert.That(Seen(list.viewport, last), "the last shelf can be reached");
            last.GetComponent<Button>().onClick.Invoke();
            Assert.That(Said("Store/Slip/GoodName"), Is.EqualTo(last.Find("Name").GetComponent<Text>().text));
            Assert.That(list.verticalNormalizedPosition, Is.LessThan(.01f), "looking at something does not pull the list away");
        }

        private static bool Seen(RectTransform view, RectTransform thing)
        {
            var corners = new Vector3[4];
            thing.GetWorldCorners(corners);
            return corners.All(c => view.rect.yMin - 1f <= view.InverseTransformPoint(c).y && view.InverseTransformPoint(c).y <= view.rect.yMax + 1f);
        }

        [UnityTest]
        public IEnumerator AnAnimal_MovesIn_GivesItsGoods_AndMovesOut()
        {
            panel.OpenPanel();
            yield return null;
            Assert.That(At("Barn/NoPen").gameObject.activeInHierarchy, "without a pen the page says what to do");
            InventorySystem.Instance.AddItem(Pen, 1);
            Assert.That(BuildingSystem.Instance.TryPlaceFromInventory(Pen, new Vector3(200f, 200f)));
            Page.Refresh();
            yield return null;
            Assert.That(At("Barn/NoPen").gameObject.activeInHierarchy, Is.False);

            Press(Stall(1) + "Add");
            yield return null;
            Assert.That(At("Chooser"), Is.Null, "the bag is empty");
            Assert.That(Said("Barn/Day"), Is.EqualTo(WarehouseRules.NoAnimal));

            HeroInventorySystem.Instance.TryAddItem(Hero, Chicken, 2);
            Press(Stall(1) + "Add");
            yield return null;
            Assert.That(At("Chooser/Board/Kind_" + Chicken + "/Animal").GetComponent<Image>().sprite, Is.Not.Null);
            Press("Chooser/Board/Kind_" + Chicken);
            yield return null;
            Assert.That(At("Chooser"), Is.Null);
            Assert.That(HeroInventorySystem.Instance.CountItem(Hero, Chicken), Is.EqualTo(1));
            Assert.That((Said(Stall(1) + "Name"), Said(Stall(1) + "State")), Is.EqualTo(("Chicken", "Needs feed")));
            Assert.That(At(Stall(1) + "Animal").GetComponent<Image>().sprite, Is.Not.Null);
            Assert.That(At(Stall(1) + "Wish/Thing").GetComponent<Image>().sprite, Is.Not.Null, "the feed it wants");

            string guid = BuildingSystem.Instance.GetPlacedBuildings().Last(b => b.buildingId == Pen).instanceGuid;
            Assert.That(AnimalFarmSystem.Instance.TryGetPen(guid, out AnimalPenState pen));
            pen.slots[0].phase = AnimalFarmSlotPhase.ReadyToCollect;
            pen.slots[0].productionDaysAccumulated = 1;
            Page.Refresh();
            yield return null;
            Assert.That(Said(Stall(1) + "State"), Is.EqualTo("Ready!"));
            Press(Stall(1) + "Remove");
            yield return null;
            Assert.That(Said("Barn/Day"), Is.EqualTo(WarehouseRules.CollectFirst));
            Press(Stall(1) + "Collect");
            yield return null;
            ItemDatabase.TryGetAnimalDefinition(Chicken, out AnimalFarmDefJson kind);
            Assert.That(HeroInventorySystem.Instance.CountItem(Hero, kind.productItemId), Is.GreaterThan(0), "the egg is in the bag");
            Assert.That(Said("Barn/Day"), Does.Contain(ItemDatabase.GetItemDisplayName(kind.productItemId)));
            HeroInventorySystem.Instance.TryRemoveItem(Hero, kind.productItemId, HeroInventorySystem.Instance.CountItem(Hero, kind.productItemId));

            Press(Stall(1) + "Remove");
            yield return null;
            Assert.That(HeroInventorySystem.Instance.CountItem(Hero, Chicken), Is.EqualTo(2), "it went back to the bag");
            Assert.That(At(Stall(1) + "Add"), Is.Not.Null, "and the stall is free");
        }

        [UnityTest]
        public IEnumerator ThePage_SpeaksInNames_NotInTheNumbersOfTheDataSheets()
        {
            InventorySystem.Instance.AddItem(Pen, 2);
            Assert.That(BuildingSystem.Instance.TryPlaceFromInventory(Pen, new Vector3(200f, 200f)));
            foreach (ItemDbEntry item in ItemDatabase.GetAllItemEntriesSnapshot().Where(e => Regex.IsMatch(e.id, @"\d"))) InventorySystem.Instance.AddItem(item.id, 1);
            HeroInventorySystem.Instance.TryAddItem(Hero, Chicken, 1);
            panel.OpenPanel();
            yield return null;
            Press(Stall(1) + "Add");
            yield return null;
            Read();
            Press("Chooser/Board/Kind_" + Chicken);
            yield return null;
            Read();
            Press("TabStorage");
            yield return null;
            Read();

            void Read()
            {
                foreach (Text words in Page.GetComponentsInChildren<Text>()) Assert.That(Regex.IsMatch(words.text, @"[A-Z]{2,}(-NEW)?\d{2,}|_"), Is.False, $"{words.name}: {words.text}");
            }
        }

        [UnityTest]
        public IEnumerator TheKeyOnceMore_KeepsThePage_AndClosingBringsTheHintsBack()
        {
            Assert.That(quiet, "no window is open before");
            panel.OpenPanel();
            yield return null;
            Assert.That(panel.IsOpen && InteractionHintSuppressRules.ShouldSuppressHintsRuntime());
            Press("TabStorage");
            panel.OpenPanel();
            yield return null;
            Assert.That(At("Store").gameObject.activeInHierarchy, "the shelves are still looked at");
            Assert.That(panel.GetComponent<Canvas>().sortingOrder, Is.EqualTo(WarehousePage.Layer), "over the gold and the small map");

            Press("Close");
            yield return null;
            Assert.That(panel.IsOpen, Is.False);
            Assert.That(Page.gameObject.activeInHierarchy, Is.False);
            Assert.That(InteractionHintSuppressRules.ShouldSuppressHintsRuntime(), Is.False, "E is offered again right away");
            panel.OpenPanel();
            yield return null;
            Assert.That(At("Barn").gameObject.activeInHierarchy, "it opens on the animals, as before");
        }
    }
}
#endif
