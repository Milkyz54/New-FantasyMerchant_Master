#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Text.RegularExpressions;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.World;
using FantasyMerchant.Hero;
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
    /// <summary>The wardrobe window in the game (owner, 2026-12-26): what is kept, what the hero carries, and how a piece goes from one side to the other.</summary>
    public sealed class WardrobePagePlayModeTests
    {
        private const string Sword = "SteelSword", Armor = "AR-WR02", Shield = "AR-PL01", Hat = "AR-MC01", Ring = "RG-GL01";
        private HeroItemSlot[] carried, kept;
        private HouseWardrobePanel panel;

        private static string Hero => FarmPlotHeroBagBridge.ResolveActiveHeroId();
        private static HeroInventorySystem Bag => HeroInventorySystem.Instance;
        private WardrobePage Page => panel.GetComponentInChildren<WardrobePage>(true);
        private Transform At(string path) => Page.transform.Find("Page/" + path);
        private string Said(string name) => At(name).GetComponent<Text>().text;
        private void Press(string name) => At(name).GetComponent<Button>().onClick.Invoke();
        private Transform[] Things(string side) => At(side + "/Rows").GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("Thing_")).ToArray();
        private Transform Thing(string side, string id, int upgrades = 0) =>
            Things(side).FirstOrDefault(t => t.name == "Thing_" + id && (t.Find("Upgrades") ? t.Find("Upgrades").GetComponent<Text>().text : string.Empty) == (upgrades > 0 ? "+" + upgrades : string.Empty));
        private static string Words(Transform thing, string name) => thing.Find(name).GetComponent<Text>().text;
        private static void Click(Transform thing, PointerEventData.InputButton with) =>
            ExecuteEvents.Execute(thing.gameObject, new PointerEventData(EventSystem.current) { button = with }, ExecuteEvents.pointerClickHandler);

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
            OnboardingTitleScreenModal.Hide();
            for (int i = 0; i < 20; i++) yield return null;
            OnboardingSaveBridge.UnlockPanel(ProgressiveUIGatekeeperRules.HouseWardrobePanelKey);
            carried = Bag.CaptureBagSnapshot(Hero);
            kept = WardrobeSystem.Instance.CaptureSnapshot();
            Bag.ClearAllBags();
            HouseWardrobePanel.EnsureHost();
            panel = HouseWardrobePanel.Instance;
            panel.Open();                                               // an older save is brought in with the first opening
            WardrobeSystem.Instance.ApplySnapshot(new HeroItemSlot[WardrobeRules.SlotCount]);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            HouseWardrobePanel.CloseIfOpen();
            WardrobeSystem.Instance.ApplySnapshot(kept);
            Bag.ApplyBagSnapshot(Hero, carried);
            OnboardingSaveBridge.ResetForTests();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheWardrobe"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        [UnityTest]
        public IEnumerator HatsAndGlassesFollowTheActiveHero()
        {
            var heroes = HeroUnlockStateSystem.Instance;
            var roster = heroes.CaptureUnlockedHeroIds();
            string prior = Hero;
            var head = EquipmentFiveSlotKind.Head;
            var ids = new[] { "HR000", "HR001", "HR002", "HR003", "HR004", "HR005", "HR006" };
            string[] hats = { Hat, "AR-WR01", "AR-AC01", "AR-MG01", "AR-PL05", "AR-AS01", "AR-DK01" };
            var worn = ids.Select(id => HeroFiveSlotEquipmentStore.GetEquipped(id, head)).ToArray();
            var keys = ids.Select(HeroOutfit.Key).ToArray();
            var prefs = keys.Select(k => PlayerPrefs.HasKey(k) ? PlayerPrefs.GetString(k) : null).ToArray();
            try
            {
                var outfit = Object.FindFirstObjectByType<HeroOutfit>();
                Assert.IsNotNull(outfit);
                var body = outfit.GetComponent<SpriteRenderer>();
                for (int i = 0; i < ids.Length; i++)
                {
                    heroes.ApplyUnlockedHeroIds(ids, ids[i]);
                    PlayerPrefs.SetString(keys[i], "0");
                    HeroFiveSlotEquipmentStore.SetEquipped(ids[i], head, hats[i]);
                    Page.Refresh();
                    Press("Glasses");
                    Assert.IsTrue(HeroOutfit.Glasses(ids[i]));
                    Assert.AreEqual(hats[i], HeroFiveSlotEquipmentStore.GetEquipped(ids[i], head));
                    yield return new WaitForSecondsRealtime(.65f);
                    var mirror = At("Mirror").GetComponent<Image>();
                    Assert.IsTrue(mirror.enabled);
                    Assert.AreSame(body.sprite.texture, outfit.Preview().texture, "front pose");
                    Assert.AreSame(body.sprite.texture, mirror.sprite.texture,
                        $"active {Page.isActiveAndEnabled}, mirrors {Page.GetComponentsInChildren<Image>().Count(x => x.name == "Mirror")}, heroes {Object.FindObjectsByType<HeroOutfit>(FindObjectsSortMode.None).Length}");
                    if (i > 0)
                    {
                        Assert.AreEqual("Wear" + ids[i], body.sprite.texture.name);
                        Assert.Less(body.sprite.rect.y, 450);
                    }
                    else
                    {
                        var pixels = body.sprite.texture.GetPixels32();
                        Press("Glasses");
                        yield return null;
                        Assert.IsFalse(pixels.SequenceEqual(body.sprite.texture.GetPixels32()));
                        Press("Glasses");
                    }
                    Press("Glasses");
                    Assert.IsFalse(HeroOutfit.Glasses(ids[i]));
                    HeroFiveSlotEquipmentStore.ClearSlot(ids[i], head);
                    yield return null;
                    Assert.AreNotEqual("Wear" + ids[i], body.sprite.texture.name);
                }
            }
            finally
            {
                for (int i = 0; i < ids.Length; i++)
                {
                    if (prefs[i] == null) PlayerPrefs.DeleteKey(keys[i]);
                    else PlayerPrefs.SetString(keys[i], prefs[i]);
                    HeroFiveSlotEquipmentStore.SetEquipped(ids[i], head, worn[i]);
                }
                heroes.ApplyUnlockedHeroIds(roster, prior);
            }
        }

        [UnityTest]
        public IEnumerator EveryPiece_IsSeenOnItsSide_AndGoesToTheOther()
        {
            Assert.IsTrue(HouseWardrobePanel.IsOpen && Page && At("Case"), "the drawn wardrobe is not there");
            Assert.That((Said("KeptEmpty"), Said("BagEmpty"), Said("Note")), Is.EqualTo((WardrobeWords.Nothing, WardrobeWords.NoGear, WardrobeWords.Empty)), "an empty wardrobe tells what it is for");
            Assert.IsFalse(At("Move").gameObject.activeSelf);
            foreach ((string id, int count) in new[] { (Sword, 2), (Armor, 1), (Shield, 1), (Hat, 1), (Ring, 1), ("Tomato", 5) }) Assert.IsTrue(Bag.TryAddItem(Hero, id, count), id);
            yield return null;
            Assert.That(Things("Bag").Select(t => t.name.Substring(6)), Is.EquivalentTo(new[] { Sword, Armor, Shield, Hat, Ring }), "gear, and nothing to eat");
            Assert.That(Things("Kept"), Is.Empty);
            foreach (Transform thing in Things("Bag"))
            {
                Assert.AreSame(ShopPlaceholderSprites.GetOrCreate(thing.name.Substring(6)), thing.Find("Picture").GetComponent<Image>().sprite, thing.name);
                Assert.AreEqual(ItemDatabase.GetItemDisplayName(thing.name.Substring(6)), Words(thing, "Name"));
            }

            Assert.That((Words(Thing("Bag", Sword), "Count"), Thing("Bag", Sword).Find("Tag").gameObject.activeSelf), Is.EqualTo(("2", true)));
            Assert.IsFalse(Thing("Bag", Armor).Find("Tag").gameObject.activeSelf, "one piece needs no number");
            Assert.AreEqual("6 pieces", Said("BagCount"));

            Click(Thing("Bag", Sword), PointerEventData.InputButton.Left);
            Assert.That((Said("ThingName"), Said("Gives")), Is.EqualTo(("Steel Sword", "ATK +15")));
            StringAssert.StartsWith("Weapon · Common · for ", Said("Kind"));
            Assert.AreEqual(WardrobeWords.PutAway, At("Move").GetComponentInChildren<Text>().text);
            Press("Move");
            yield return null;
            Assert.That((Bag.CountItem(Hero, Sword), WardrobeSystem.Instance.CaptureSnapshot().Where(s => s.itemId == Sword).Sum(s => s.quantity)), Is.EqualTo((1, 1)));
            Assert.AreEqual(WardrobeWords.IsPutAway, Said("Note"));
            Assert.IsTrue(Thing("Kept", Sword), "it does not lie in the wardrobe");
            Assert.IsFalse(Thing("Bag", Sword).Find("Tag").gameObject.activeSelf);
            Assert.AreEqual("1 / 50", Said("KeptCount"));
            Assert.AreEqual("Steel Sword", Said("ThingName"), "the other one is still looked at");
            Press("Move");
            yield return null;
            Assert.IsNull(Thing("Bag", Sword));
            Assert.AreEqual("2", Words(Thing("Kept", Sword), "Count"));
            Assert.AreNotEqual("Steel Sword", Said("ThingName"), "its neighbour in the bag is looked at next");

            foreach (string id in new[] { Armor, Shield, Hat, Ring })
            {
                Click(Thing("Bag", id), PointerEventData.InputButton.Right);
                yield return null;
                Assert.IsTrue(Thing("Kept", id) && !Thing("Bag", id), id + " did not move with a right-click");
            }

            string Rest(string id) => Thing("Kept", id).Find("Rest") is { } rest ? rest.GetComponent<Image>().sprite.name : null;
            Assert.That((Rest(Armor), Rest(Shield), Rest(Hat), Rest(Ring), Rest(Sword)), Is.EqualTo(("hanger", (string)null, "block", "cushion", (string)null)));
            Click(Thing("Kept", Ring), PointerEventData.InputButton.Left);
            Assert.AreEqual(WardrobeWords.TakeOut, At("Move").GetComponentInChildren<Text>().text);
            Press("Move");
            yield return null;
            Assert.AreEqual(1, Bag.CountItem(Hero, Ring));
            Assert.AreEqual(WardrobeWords.IsTakenOut, Said("Note"));
        }

        [UnityTest]
        public IEnumerator PiecesWithDifferentUpgrades_LieApart_AndKeepThem()
        {
            Bag.TryAddItem(Hero, Sword, 1);
            Bag.TryAddItem(Hero, Sword, 1, 3);
            yield return null;
            Assert.AreEqual(2, Things("Bag").Length);
            Click(Thing("Bag", Sword, 3), PointerEventData.InputButton.Left);
            Assert.AreEqual("Steel Sword +3", Said("ThingName"));
            Assert.AreNotEqual("ATK +15", Said("Gives"), "the upgrades are not counted");
            Press("Move");
            yield return null;
            Assert.IsTrue(Thing("Kept", Sword, 3) && Thing("Bag", Sword) && !Thing("Bag", Sword, 3));
            Click(Thing("Kept", Sword, 3), PointerEventData.InputButton.Right);
            yield return null;
            Assert.AreEqual(3, Bag.CaptureBagSnapshot(Hero).Where(s => s.itemId == Sword).Max(s => s.upgradeTier));
        }

        [UnityTest]
        public IEnumerator AFullWardrobe_CanBeSeenToTheLastPlace_AndTakesNoMore()
        {
            string[] all = ItemDatabase.GetAllItemEntriesSnapshot().Where(e => WardrobeRules.CanAccept(e.id)).Select(e => e.id).Distinct().ToArray();
            Assert.That(all.Length, Is.GreaterThan(WardrobeRules.SlotCount));
            foreach (string id in all.Take(WardrobeRules.SlotCount)) Assert.IsTrue(WardrobeSystem.Instance.TryDeposit(id), id);
            string more = all[WardrobeRules.SlotCount];
            Bag.TryAddItem(Hero, more, 1);
            yield return null;
            Canvas.ForceUpdateCanvases();
            Transform[] things = Things("Kept");
            Assert.AreEqual(WardrobeRules.SlotCount, things.Length);
            Assert.AreEqual("50 / 50", Said("KeptCount"));
            Assert.That(things.Select(t => Words(t, "Name")), Is.Ordered.Using((IComparer)System.StringComparer.OrdinalIgnoreCase));
            var list = At("Kept").GetComponent<ScrollRect>();
            var last = (RectTransform)things.Last();
            Assert.IsFalse(Seen(list.viewport, last), "there is more than can be seen at once");
            list.verticalNormalizedPosition = 0f;
            Canvas.ForceUpdateCanvases();
            Assert.IsTrue(Seen(list.viewport, last), "the last place cannot be reached");

            Click(Thing("Bag", more), PointerEventData.InputButton.Right);
            yield return null;
            Assert.AreEqual(1, Bag.CountItem(Hero, more), "it is gone and lies nowhere");
            StringAssert.Contains("full", Said("Note"));
            Assert.AreEqual(PixelUi.InkRed, At("Note").GetComponent<Text>().color);
        }

        private static bool Seen(RectTransform view, RectTransform thing)
        {
            var corners = new Vector3[4];
            thing.GetWorldCorners(corners);
            return corners.All(c => view.rect.yMin - 1f <= view.InverseTransformPoint(c).y && view.InverseTransformPoint(c).y <= view.rect.yMax + 1f);
        }

        [UnityTest]
        public IEnumerator EveryWordFitsItsPlace_AndIsNoCode()
        {
            string[] all = ItemDatabase.GetAllItemEntriesSnapshot().Where(e => WardrobeRules.CanAccept(e.id)).Select(e => e.id).Distinct().ToArray();
            for (int from = 0; from < all.Length; from += WardrobeRules.SlotCount)
            {
                WardrobeSystem.Instance.ApplySnapshot(new HeroItemSlot[WardrobeRules.SlotCount]);
                foreach (string id in all.Skip(from).Take(WardrobeRules.SlotCount)) Assert.IsTrue(WardrobeSystem.Instance.TryDeposit(id, 1, 5), id);
                yield return null;
                foreach (Transform thing in Things("Kept"))
                {
                    Click(thing, PointerEventData.InputButton.Left);
                    foreach (Text words in thing.GetComponentsInChildren<Text>().Concat(new[] { "ThingName", "Kind", "Gives" }.Select(n => At(n).GetComponent<Text>())))
                    {
                        Assert.That(words.text, Is.Not.Empty.Or.EqualTo(words.name == "Gives" ? string.Empty : null), thing.name + ": " + words.name);
                        Assert.IsFalse(Regex.IsMatch(words.text, @"[A-Z]{2,}(-[A-Z]+)?\d{2,}|_"), $"{thing.name}: {words.text}");
                        Rect room = words.rectTransform.rect;
                        var drawn = new TextGenerator();                                 // what is scrolled out of sight is not drawn by itself
                        drawn.Populate(words.text, words.GetGenerationSettings(room.size));
                        Assert.That(drawn.characterCountVisible, Is.GreaterThanOrEqualTo(words.text.Length), $"{words.text} is cut off in {room.size}");
                    }
                }
            }
        }

        [UnityTest]
        public IEnumerator ItIsClosedWithItsX_AndLiesUnderTheBag()
        {
            Assert.AreEqual(WardrobePage.Layer, Page.GetComponentInParent<Canvas>().rootCanvas.sortingOrder);
            Assert.IsTrue(InteractionHintSuppressRules.ShouldSuppressHintsRuntime(), "the sign with E lies over the window");
            Press("Close");
            yield return null;
            Assert.IsFalse(HouseWardrobePanel.IsOpen);
            Assert.IsFalse(InteractionHintSuppressRules.ShouldSuppressHintsRuntime(), "E is offered again right away");
            panel.Open();
            yield return null;
            Assert.IsTrue(HouseWardrobePanel.IsOpen);
            panel.SetStatusMessage("Home wardrobe full.");               // the bag window says it here
            yield return null;
            Assert.AreEqual("Home wardrobe full.", Said("Note"));
        }
    }
}
#endif
