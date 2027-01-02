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

        // ---- every word has its room, in every language (owner 2026-12-27) -------------------------------------------------------------------

        private Camera eye;

        // The screen most people have. In the small one of a test run the letters are larger than the windows were made for.
        [UnityTest]
        public IEnumerator ServiceButtons_FitInEveryLanguage()
        {
            yield return Go("CityIndoor");
            var panel = CommercialPadPlacedBuildingPanel.EnsureInstance();
            var wrong = new List<string>();
            Assert.AreEqual(7, BuildingServices.All.Count());
            foreach (var service in BuildingServices.All)
            {
                panel.Open(CommercialPadPlacedBuildingPick.Commercial(service.BuildingId, null, null));
                yield return Frames(3);
                var root = GameObject.Find("CommercialPadPanelRoot").transform;
                Assert.IsTrue(root.Find("ServiceButton").gameObject.activeInHierarchy, service.BuildingId);
                yield return IsTidyInEveryLanguage(root, service.BuildingId, wrong);
                panel.Close();
            }
            Assert.That(wrong, Is.Empty);
        }

        private IEnumerator OnAWholeScreen(Component window)
        {
            eye = new GameObject("Eye").AddComponent<Camera>();
            eye.orthographic = true;
            eye.targetTexture = new RenderTexture(1920, 1080, 24);
            Canvas canvas = window.GetComponentInParent<Canvas>(true).rootCanvas;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = eye;
            canvas.planeDistance = 1f;
            yield return new WaitForSecondsRealtime(1.2f);                                                          // new windows are dressed once a second
        }

        private void AsBefore(Component window)
        {
            window.GetComponentInParent<Canvas>(true).rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            Object.Destroy(eye.targetTexture);
            Object.Destroy(eye.gameObject);
        }

        private Rect OnScreen(Vector3 low, Vector3 high)
        {
            Vector2 a = eye.WorldToScreenPoint(low), b = eye.WorldToScreenPoint(high);
            return Rect.MinMaxRect(a.x, a.y, b.x, b.y);
        }

        // Where the letters are, as they are drawn in the chosen language. False if none is drawn.
        private bool Seen(Graphic words, out Rect letters)
        {
            letters = default;
            if (words is not Text)
            {
                letters = Letters(words);
                letters = OnScreen(letters.min, letters.max);
                return letters.width > 1f;
            }
            using var drawn = new VertexHelper();
            typeof(Text).GetMethod("OnPopulateMesh", Any, null, new[] { typeof(VertexHelper) }, null).Invoke(words, new object[] { drawn });
            foreach (IMeshModifier effect in words.GetComponents<IMeshModifier>()) effect.ModifyMesh(drawn);
            if (drawn.currentVertCount == 0) return false;
            var mesh = new Mesh();
            drawn.FillMesh(mesh);
            letters = OnScreen(words.transform.TransformPoint(mesh.bounds.min), words.transform.TransformPoint(mesh.bounds.max));
            Object.Destroy(mesh);
            return letters.width > 1f;
        }

        private Rect Place(Component c) => OnScreen(On(c).min, On(c).max);

        private static bool Meet(Rect a, Rect b) => a.xMin < b.xMax - 1f && b.xMin < a.xMax - 1f && a.yMin < b.yMax - 1f && b.yMin < a.yMax - 1f;

        private IEnumerator IsTidyInEveryLanguage(Component window, string what, List<string> wrong, int minimum = 3)
        {
            yield return OnAWholeScreen(window);
            for (int i = 0; i < GameLanguage.All.Length; i++)
            {
                GameLanguage.Speak(i);
                yield return Frames(5);
                Canvas.ForceUpdateCanvases();
                string where = $"{GameLanguage.Code}, {what}";
                Rect frame = Place(window);
                Graphic[] words = window.GetComponentsInChildren<Graphic>().Where(g => g.GetType().GetProperty("text") != null && Of<string>(g, "text").Trim('\u200b', ' ').Length > 0).ToArray();
                Button[] buttons = window.GetComponentsInChildren<Button>();
                Assert.That(words.Length, Is.GreaterThanOrEqualTo(minimum), where);
                foreach (Graphic one in words)
                {
                    string said = Of<string>(one, "text").Split('\n')[0];
                    if (!Seen(one, out Rect letters))
                    {
                        wrong.Add($"{where}: \"{said}\" is not there");
                        continue;
                    }
                    if (one is Text text ? GameLanguage.Plain && text.cachedTextGenerator.characterCountVisible < text.text.Length : Of<bool>(one, "isTextTruncated")) wrong.Add($"{where}: \"{said}\" is cut");
                    if (letters.xMin < frame.xMin || letters.xMax > frame.xMax || letters.yMin < frame.yMin || letters.yMax > frame.yMax) wrong.Add($"{where}: \"{said}\" stands out of the window");
                    foreach (Graphic other in words) if (other != one && Seen(other, out Rect others) && Meet(letters, others)) wrong.Add($"{where}: \"{said}\" lies on \"{Of<string>(other, "text").Split('\n')[0]}\"");
                    foreach (Button b in buttons) if (!one.transform.IsChildOf(b.transform) && Meet(letters, Place(b))) wrong.Add($"{where}: \"{said}\" lies under {b.name}");
                }
                foreach (Button b in buttons)
                {
                    Rect plate = Place(b);
                    if (plate.xMin < frame.xMin || plate.xMax > frame.xMax || plate.yMin < frame.yMin + 8f || plate.yMax > frame.yMax) wrong.Add($"{where}: {b.name} stands out of the window");
                    foreach (Button other in buttons) if (other != b && Meet(plate, Place(other))) wrong.Add($"{where}: {b.name} lies on {other.name}");
                }
            }
            GameLanguage.Speak(0);
            AsBefore(window);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator EventWindows_ChoicesAndGrowthInTenLanguages()
        {
            yield return Go("Main");
            int language = GameLanguage.Now;
            var wrong = new List<string>();
            try
            {
                foreach (var phase in new[] { Core.GamePhase.Phase2, Core.GamePhase.Phase3 })
                {
                    PhaseUnlockPopup.Show(phase);
                    yield return Frames(3);
                    yield return IsTidyInEveryLanguage(GameObject.Find("PhaseUnlockPopupCanvas/Panel").transform, phase.ToString(), wrong);
                    PhaseUnlockPopup.Hide();
                }
                foreach (bool paw in new[] { false, true })
                {
                    if (paw) Pawprint.PawChoice.Ask(_ => { });
                    else Pearlmere.PearlChoose.Ask(_ => { });
                    yield return Frames(3);
                    var panel = Pearlmere.PearlPanel.Now<Pearlmere.PearlPanel>();
                    yield return IsTidyInEveryLanguage(panel.GetComponentInChildren<Canvas>().transform, panel.name, wrong);
                    Pearlmere.PearlPanel.Shut();
                    yield return Frames(2);
                }
            }
            finally
            {
                Pearlmere.PearlPanel.Shut();
                PhaseUnlockPopup.Hide();
                GameLanguage.Speak(language);
            }
            Assert.That(wrong, Is.Empty);
        }

        [UnityTest, Timeout(900000)]
        public IEnumerator BranchText_AnswersAndRepliesInTenLanguages()
        {
            yield return Go("Main");
            int language = GameLanguage.Now;
            var wrong = new List<string>();
            try
            {
                foreach (bool paw in new[] { false, true })
                {
                    var talks = paw ? Pawprint.PawWords.Talks : Pearlmere.PearlWords.Talks;
                    int count = 0;
                    foreach (var pair in talks)
                    foreach (var choice in pair.Value.Where(line => line.Answers != null))
                    for (int index = 0; index < choice.Answers.Count; index++)
                    {
                        count++;
                        var lines = new List<Pearlmere.PearlLine> { choice };
                        lines.AddRange(pair.Value.Where(line => line.Answers == null));
                        Pearlmere.PearlTalk.Play(lines, null, wood: paw);
                        var canvas = Object.FindFirstObjectByType<Pearlmere.PearlTalk>().GetComponentInChildren<Canvas>();
                        string id = pair.Key + "/" + index;
                        Assert.AreEqual(choice.Answers.Count, Pearlmere.PearlTalk.Choices, id);
                        if (index == 0) yield return IsTidyInEveryLanguage(canvas.transform, id, wrong, choice.Answers.Count);
                        Pearlmere.PearlTalk.Choose(index);
                        foreach (var reply in new[] { choice.Answers[index].Words }.Concat(choice.Answers[index].Then.Select(t => t.Words)))
                        {
                            Assert.AreEqual(reply, Pearlmere.PearlTalk.Line, id);
                            Pearlmere.PearlTalk.Press();
                            yield return Frames(2);
                            yield return IsTidyInEveryLanguage(canvas.transform, id, wrong, 1);
                            Pearlmere.PearlTalk.Press();
                        }
                        Pearlmere.PearlTalk.Close();
                        yield return Frames(2);
                    }
                    Assert.Greater(count, 0);
                }
            }
            finally
            {
                Pearlmere.PearlTalk.Close();
                GameLanguage.Speak(language);
            }
            Assert.That(wrong, Is.Empty);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator BranchText_ThreeDebtEndingsInTenLanguages()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingTitleScreenModal.Hide();
            yield return Frames(20);
            var world = Object.FindFirstObjectByType<DebtOpening>();
            var account = world.Book.Final;
            var field = typeof(Story.FinalAccount).GetField("result", Any);
            var before = account.Result;
            int language = GameLanguage.Now;
            DebtJournalPanel panel = null;
            var wrong = new List<string>();
            try
            {
                foreach (var way in new[] { Story.Settlement.Pay, Story.Settlement.Town, Story.Settlement.Sign })
                {
                    field.SetValue(account, way);
                    panel = DebtJournalPanel.Open(world.Book, null, world);
                    Assert.IsNotNull(panel, way.ToString());
                    typeof(DebtJournalPanel).GetMethod("Aftercare", Any).Invoke(panel, null);
                    yield return Frames(2);
                    Button Find(string key) => panel.GetComponentsInChildren<Button>().FirstOrDefault(b => b.name == key && b.isActiveAndEnabled);
                    Find("Replay").onClick.Invoke();
                    yield return Frames(2);
                    int page = 0;
                    while (!Find("Replay") && page < 10)
                    {
                        yield return IsTidyInEveryLanguage(panel, way + "/" + page++, wrong);
                        Find("Next").onClick.Invoke();
                        yield return Frames(2);
                    }
                    Assert.That(page, Is.InRange(2, 9));
                    Find("Close").onClick.Invoke();
                    yield return Frames(3);
                }
            }
            finally
            {
                field.SetValue(account, before);
                if (panel) panel.Close();
                GameLanguage.Speak(language);
            }
            Assert.That(wrong, Is.Empty);
        }

        [UnityTest]
        public IEnumerator BlueprintDetails_HaveRoomForEveryWord()
        {
            yield return Go("CityIndoor");
            var wrong = new List<string>();
            var shop = new Utilities.MikChangShop(null);
            var panel = Utilities.UtilityInfoPanel.EnsureInstance();
            foreach (var entry in shop.Data.entries)
            {
                panel.Open(entry.buildingCode, shop);
                yield return Frames(3);
                yield return IsTidyInEveryLanguage(GameObject.Find("InfoPanelRoot").transform, entry.buildingCode, wrong);
                panel.CloseImmediate();
            }
            Assert.That(wrong, Is.Empty);
        }

        [UnityTest]
        public IEnumerator ThePen_TheGiftForZincrae_AndTheUtilities_HaveRoomForEveryWord()
        {
            yield return Go("Main");
            var wrong = new List<string>();
            AnimalBarnInteractPanel.EnsureWorldInstance();
            AnimalBarnInteractPanel pen = AnimalBarnInteractPanel.Instance;
            foreach (AnimalFarmSlotPhase phase in new[] { AnimalFarmSlotPhase.Producing, AnimalFarmSlotPhase.ReadyToCollect })
            {
                pen.Open("nowhere", 0, "AN002");
                Text Line(string field) => (Text)typeof(AnimalBarnInteractPanel).GetField(field, Any).GetValue(pen);
                Line("titleText").text = ItemDatabase.GetAnimalDisplayNameById("AN002") + " (#0)";
                Line("statusText").text = (string)typeof(AnimalBarnInteractPanel).GetMethod("DescribePhase", Any).Invoke(null, new object[] { new AnimalFarmSlotState { animalDefId = "AN002", phase = phase } });
                yield return IsTidyInEveryLanguage(((GameObject)typeof(AnimalBarnInteractPanel).GetField("rootPanel", Any).GetValue(pen)).transform, "the pen, " + phase, wrong);
            }
            pen.Hide();

            HeroInventorySystem bag = HeroInventorySystem.Instance;
            string who = FarmPlotHeroBagBridge.ResolveActiveHeroId();
            HeroItemSlot[] before = bag.CaptureBagSnapshot(who);
            bag.ClearAllBags();                                                                                     // "No mushrooms in hero bag …" is the longest answer
            NPC.ZincraeGiftUiBridge.OpenGiftMenu();
            yield return IsTidyInEveryLanguage(GameObject.Find("ZincraeGiftCanvas/Panel").transform, "the gift for Zincrae", wrong);
            NPC.ZincraeGiftUiBridge.CloseGiftMenu();
            bag.ApplyBagSnapshot(who, before);

            Utilities.UtilityServicePanel service = Utilities.UtilityServicePanel.EnsureInstance();
            foreach (string id in new[] { "UT001", "UT002", "UT003", "UT004" })
            {
                service.OpenPlacedBuilding(null, id);
                yield return IsTidyInEveryLanguage(GameObject.Find("UtilityPanelRoot").transform, id, wrong);
            }
            service.Close();
            Assert.That(wrong, Is.Empty);
        }

        private static Transform[] Notices => GameObject.Find("ItemPickupCanvas/StackRoot").transform.Cast<Transform>().Where(t => t.name.StartsWith("Pickup_")).ToArray();

        [UnityTest]
        public IEnumerator TheNoticeOfAFullBag_HasWordsOnItsButtons_AndTheyDoWhatTheySay()
        {
            yield return Go("Main");
            var wrong = new List<string>();
            foreach (string id in new[] { "Tomato", "GoldenMushroomSoup" })
            {
                ItemPickupPopup.ShowBagFull(id, 1);
                yield return null;
                Object.FindFirstObjectByType<ItemPickupPopup>().StopAllCoroutines();                                // it would leave after four seconds
                yield return IsTidyInEveryLanguage(Notices.Single(), "the full bag, " + id, wrong);
                Press(Notices.Single(), "Leave");
                yield return null;
                Assert.IsEmpty(Notices, "\"Leave it\" leaves the notice there");
            }
            Assert.That(wrong, Is.Empty);

            ItemPickupPopup.ShowBagFull("Tomato", 1);
            ItemPickupPopup.ShowBagFull("IronOre", 1);
            yield return null;
            Assert.AreEqual("Pickup_IronOre", Notices.Single().name, "one full bag is said once, with the last thing");
            HeroActiveInventoryPanel bag = HeroActiveInventoryPanel.Instance;
            bag.Close();
            Press(Notices.Single(), "OpenBag");
            yield return null;
            Assert.IsTrue(bag.IsPanelOpen);
            Assert.IsEmpty(Notices, "the notice lies on the bag");
            bag.Close();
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
