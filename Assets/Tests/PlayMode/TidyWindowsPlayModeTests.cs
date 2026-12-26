#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>A window lies over none of its own words, takes the card along that was opened from it, and shows what it lists (owner, 2026-12-26).</summary>
    public sealed class TidyWindowsPlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        private static IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++) yield return null;
        }

        private static IEnumerator Go(string scene)
        {
            LogAssert.ignoreFailingMessages = true;
            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode($"Assets/Scenes/{scene}.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingTitleScreenModal.Hide();
            yield return Frames(30);
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            ItemDetailPanelOpenBridge.Close();
            OnboardingSaveBridge.ResetForTests();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheTidyWindows"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static bool CardIsOpen => ItemDetailPanel.Instance.GetComponent<Canvas>().enabled;

        private static Rect On(Component c)
        {
            var corners = new Vector3[4];
            ((RectTransform)c.transform).GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        private static void Press(Component window, string button) => window.GetComponentsInChildren<Button>().First(b => b.name == button).onClick.Invoke();

        // ---- the panel of a building that stands in town ------------------------------------------------------------------------------------

        // These words are drawn by TextMesh, which the tests do not know by name.
        private static T Of<T>(Graphic words, string what) => (T)words.GetType().GetProperty(what).GetValue(words);

        private static Rect Letters(Graphic words)
        {
            words.GetType().GetMethod("ForceMeshUpdate").Invoke(words, new object[] { false, false });
            Bounds b = Of<Bounds>(words, "textBounds");
            Vector3 low = words.transform.TransformPoint(b.min), high = words.transform.TransformPoint(b.max);
            return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }

        [UnityTest]
        public IEnumerator ABuildingThatStandsInTown_HasItsNameItsWordsAndItsButtons_OneBelowTheOther()
        {
            yield return Go("CityIndoor");
            BuildingDataCatalog.EnsureLoaded();
            CommercialPadPlacedBuildingPanel panel = CommercialPadPlacedBuildingPanel.EnsureInstance();
            var wrong = new List<string>();
            foreach (BuildingEntryJson one in BuildingDataCatalog.Database.buildings)
            {
                panel.Open(CommercialPadPlacedBuildingPick.Commercial(one.id, null, null));
                yield return Frames(3);
                Transform root = GameObject.Find("CommercialPadPanelRoot").transform;
                Graphic name = root.Find("Title").GetComponent<Graphic>(), words = root.Find("Body").GetComponent<Graphic>();
                Rect head = Letters(name), text = Letters(words), buttons = On(root.Find("Footer")), frame = On(root);
                if (text.yMax > head.yMin) wrong.Add($"{one.id}: the words begin {text.yMax - head.yMin:0} above the end of the name");
                if (text.yMin < buttons.yMax) wrong.Add($"{one.id}: the buttons lie on the last words");
                if (head.yMax > frame.yMax || text.xMin < frame.xMin || text.xMax > frame.xMax) wrong.Add($"{one.id}: something stands out of the window");
                if (Of<string>(words, "text").StartsWith(Of<string>(name, "text"))) wrong.Add($"{one.id}: the name is written twice");
                if (Of<float>(words, "fontSize") < 12f) wrong.Add($"{one.id}: too small to read");
            }
            panel.Close();
            Assert.That(wrong, Is.Empty);
        }

        // ---- the card goes with the window --------------------------------------------------------------------------------------------------

        [UnityTest]
        public IEnumerator TheCard_IsClosedTogetherWithTheWindowItWasOpenedFrom()
        {
            yield return Go("Main");
            OnboardingSaveBridge.UnlockPanel(ProgressiveUIGatekeeperRules.NpcShopPanelKey);
            NpcShopPanel shop = NpcShopPanel.Instance;
            shop.Open(NpcMerchantShopKind.SeedShop);
            yield return Frames(20);
            shop.GetComponentsInChildren<NpcShopRowDetailClickTarget>().First()
                .OnPointerClick(new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Right });
            Assert.IsTrue(CardIsOpen, "A right click on a row of the shop opens no card.");
            shop.GetComponentsInChildren<Button>().First(b => b.GetComponentInChildren<Text>() is { } t && t && t.text == "X").onClick.Invoke();
            Assert.IsFalse(shop.gameObject.activeInHierarchy, "X did not close the shop.");
            Assert.IsFalse(CardIsOpen, "The shop is closed and the card stayed.");

            var gear = Object.FindFirstObjectByType<EquipmentCharacterPanel>(FindObjectsInactive.Include);
            typeof(EquipmentCharacterPanel).GetMethod("TogglePanel", Any).Invoke(gear, null);                      // what the Q key does
            ItemDetailPanelOpenBridge.Show("SteelSword");
            Assert.IsTrue(CardIsOpen);
            Press(gear, "CloseButton");
            Assert.IsFalse(CardIsOpen, "The gear window is closed and the card stayed.");

            FarmDecorationPanel list = FarmDecorationPanel.EnsureInstance();
            list.Open();
            Assert.IsTrue(list.IsOpen);
            ItemDetailPanelOpenBridge.Show("SteelSword");
            Assert.IsTrue(CardIsOpen);
            list.Toggle();                                                                                         // what the Tab key does
            Assert.IsFalse(list.IsOpen);
            Assert.IsFalse(CardIsOpen, "Robin's list is closed and the card stayed.");
        }

        // ---- lists with pictures ------------------------------------------------------------------------------------------------------------

        // Every row shows the picture of its own thing, whole and inside the list, and the words begin beside it.
        private static void EveryRowIsSeen(Component window, string[] things, string where)
        {
            Transform[] rows = window.GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("Row_")).ToArray();
            Assert.That(rows.Select(r => r.name.Substring(4)), Is.EquivalentTo(things), where);
            foreach (Transform row in rows)
            {
                Rect list = On(row.GetComponentInParent<RectMask2D>()), line = On(row);
                Assert.That(line.xMin, Is.GreaterThanOrEqualTo(list.xMin), $"{where}: {row.name} is cut off on the left");
                Assert.That(line.xMax, Is.LessThanOrEqualTo(list.xMax), $"{where}: {row.name} is cut off on the right");
                Image picture = row.Find("Picture").GetComponent<Image>();
                Assert.AreSame(ShopPlaceholderSprites.GetOrCreate(row.name.Substring(4)), picture.sprite, $"{where}: {row.name} shows something else");
                Assert.IsTrue(picture.enabled && !picture.raycastTarget, $"{where}: {row.name}");
                Rect seen = On(picture);
                Assert.That(seen.xMin, Is.GreaterThanOrEqualTo(line.xMin), $"{where}: {row.name}");
                Assert.That(Mathf.Min(seen.width, seen.height), Is.GreaterThan(line.height * .5f), $"{where}: {row.name} is too small to see");
                Assert.That(seen.height, Is.LessThanOrEqualTo(line.height), $"{where}: {row.name}");
                Assert.That(seen.xMax, Is.LessThanOrEqualTo(On(row.Find("Label")).xMin + .5f), $"{where}: the picture of {row.name} lies on its words");
            }
        }

        // The wardrobe has shelves instead of rows (owner 2026-12-26): every thing stands there with its own picture over its name.
        private static void EveryThingIsSeen(Component window, string[] things, string where)
        {
            Transform[] all = window.GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("Thing_")).ToArray();
            Assert.That(all.Select(t => t.name.Substring(6)), Is.EquivalentTo(things), where);
            foreach (Transform thing in all)
            {
                Rect list = On(thing.GetComponentInParent<RectMask2D>()), place = On(thing);
                Assert.That(place.xMin, Is.GreaterThanOrEqualTo(list.xMin - .5f), $"{where}: {thing.name} is cut off on the left");
                Assert.That(place.xMax, Is.LessThanOrEqualTo(list.xMax + .5f), $"{where}: {thing.name} is cut off on the right");
                Image picture = thing.Find("Picture").GetComponent<Image>();
                Assert.AreSame(ShopPlaceholderSprites.GetOrCreate(thing.name.Substring(6)), picture.sprite, $"{where}: {thing.name} shows something else");
                Assert.IsTrue(picture.enabled && !picture.raycastTarget, $"{where}: {thing.name}");
                Rect seen = On(picture);
                Assert.That(seen.xMin, Is.GreaterThanOrEqualTo(place.xMin), $"{where}: {thing.name}");
                Assert.That(seen.xMax, Is.LessThanOrEqualTo(place.xMax), $"{where}: {thing.name}");
                Assert.That(Mathf.Max(seen.width, seen.height), Is.GreaterThan(place.height * .5f), $"{where}: {thing.name} is too small to see");
                Assert.That(seen.yMin, Is.GreaterThanOrEqualTo(On(thing.Find("Name")).yMax - .5f), $"{where}: the picture of {thing.name} lies on its name");
            }
        }

        [UnityTest]
        public IEnumerator TheTrashCanAndTheWardrobe_ShowAPictureOfEveryThing()
        {
            yield return Go("Main");
            HeroInventorySystem bag = HeroInventorySystem.Instance;
            string who = FarmPlotHeroBagBridge.ResolveActiveHeroId();
            HeroItemSlot[] before = bag.CaptureBagSnapshot(who);
            const string Sword = "SteelSword";
            bool stored = false;
            HouseWardrobePanel.EnsureHost();
            HouseWardrobePanel wardrobe = HouseWardrobePanel.Instance;
            MethodInfo open = typeof(HouseWardrobePanel).GetMethod("SetOpen", Any), again = typeof(HouseWardrobePanel).GetMethod("RebuildLists", Any);
            try
            {
                bag.ClearAllBags();
                foreach (string id in new[] { "Tomato", "IronOre", Sword }) Assert.IsTrue(bag.TryAddItem(who, id, 2), id);
                TrashPanel.Instance.Open();
                yield return Frames(5);
                EveryRowIsSeen(TrashPanel.Instance, new[] { "Tomato", "IronOre", Sword }, "the trash can");
                TrashPanel.Instance.Close();

                open.Invoke(wardrobe, new object[] { true });
                string[] had = HouseWardrobePanelListBridge.CollectWardrobeRows().Select(r => r.itemId).ToArray();
                stored = HouseWardrobeTransferBridge.TryDepositFromHeroBag(Sword, 0, out string answer);
                Assert.IsTrue(stored, answer);
                again.Invoke(wardrobe, null);
                yield return Frames(5);
                Assert.IsNotEmpty(HouseWardrobePanelListBridge.CollectWardrobeRows());
                EveryThingIsSeen(wardrobe, HouseWardrobePanelListBridge.CollectWardrobeRows().Select(r => r.itemId).Append(Sword).ToArray(), "the wardrobe");
                Assert.That(HouseWardrobePanelListBridge.CollectWardrobeRows().Count, Is.GreaterThanOrEqualTo(had.Length));
            }
            finally
            {
                if (stored) HouseWardrobeTransferBridge.TryWithdrawToHeroBag(Sword, 0, out _);
                open.Invoke(wardrobe, new object[] { false });
                TrashPanel.Instance.Close();
                bag.ApplyBagSnapshot(who, before);
            }
        }
    }
}
#endif
