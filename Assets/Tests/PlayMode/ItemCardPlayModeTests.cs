#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.House;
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
    /// <summary>The window with a thing's details in the game: everything is seen and can be read, it is pulled aside, and a long list is turned (owner, 2026-12-26).</summary>
    public sealed class ItemCardPlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private const string Long = "AM005", Short = "fish_dragon", Tool = "Hoe", Sofa = "SOFA_01";
        private Camera eye;

        private static ItemCardPage Goods => ItemDetailPanel.Instance.GetComponentInChildren<ItemCardPage>(true);
        private static ItemCardPage Furniture => FurnitureDetailPanel.Instance.GetComponentInChildren<ItemCardPage>(true);
        private static bool IsOpen(Component card) => card.GetComponentInParent<Canvas>(true).rootCanvas.enabled;
        private static RectTransform Page(Component card) => (RectTransform)card.transform.Find("Page");
        private static RectTransform At(Component card, string path) => (RectTransform)card.transform.Find("Page/Body/" + path);
        private static ScrollRect List(Component card) => At(card, "Rows").GetComponent<ScrollRect>();
        private static void Forget() => ((IDictionary)typeof(PixelUiDrag).GetField("places", Any).GetValue(null)).Clear();

        private static IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++) yield return null;
        }

        [UnitySetUp]
        public IEnumerator Open()
        {
            LogAssert.ignoreFailingMessages = true;
            Forget();
            BossVictoryPanel.Hide();                        // it lies over everything until somebody presses Continue
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingTitleScreenModal.Hide();
            yield return Frames(20);
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            ItemDetailPanelOpenBridge.Close();
            FurnitureDetailPanelOpenBridge.Close();
            foreach (MonoBehaviour window in new MonoBehaviour[] { ItemDetailPanel.Instance, FurnitureDetailPanel.Instance })
                if (window) window.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            if (eye) Object.Destroy(eye.gameObject);
            EquipmentDurabilityStore.RestoreToMax(Tool);
            Forget();
            // The windows outlive the scene. Whoever opens them next has them built anew, in their own place.
            foreach (ItemCardPage card in Object.FindObjectsByType<ItemCardPage>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (Page(card)) Object.Destroy(Page(card).gameObject);
            OnboardingSaveBridge.ResetForTests();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheCard"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        // ---- the mouse, as the game's input module does it ----------------------------------------------------------------------------------

        private static Rect On(Component c)
        {
            var corners = new Vector3[4];
            ((RectTransform)c.transform).GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        private static PointerEventData Mouse(Vector2 at)
        {
            var e = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left, position = at, pressPosition = at };
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(e, hits);
            Assert.That(hits, Is.Not.Empty, "nothing lies under the mouse");
            Assert.IsTrue(hits[0].gameObject.GetComponentInParent<ItemCardPage>(), "something lies over the card: " + PathOf(hits[0].gameObject.transform));
            e.pointerPressRaycast = e.pointerCurrentRaycast = hits[0];
            return e;
        }

        private static string PathOf(Transform one) => one.parent ? PathOf(one.parent) + "/" + one.name : one.name;

        private static PointerEventData Press(Vector2 at)
        {
            PointerEventData e = Mouse(at);
            e.pointerDrag = ExecuteEvents.GetEventHandler<IDragHandler>(e.pointerPressRaycast.gameObject);
            if (e.pointerDrag) ExecuteEvents.Execute(e.pointerDrag, e, ExecuteEvents.initializePotentialDrag);
            return e;
        }

        private static void Pull(PointerEventData e, Vector2 by)
        {
            ExecuteEvents.Execute(e.pointerDrag, e, ExecuteEvents.beginDragHandler);
            for (int i = 0; i < 4; i++)
            {
                e.position += by / 4f;
                ExecuteEvents.Execute(e.pointerDrag, e, ExecuteEvents.dragHandler);
            }
            ExecuteEvents.Execute(e.pointerDrag, e, ExecuteEvents.endDragHandler);
        }

        private static void Wheel(Vector2 at, float by)
        {
            PointerEventData e = Mouse(at);
            e.scrollDelta = new Vector2(0f, by);
            GameObject turns = ExecuteEvents.GetEventHandler<IScrollHandler>(e.pointerCurrentRaycast.gameObject);
            Assert.IsTrue(turns, "the wheel over the card moves the camera");
            ExecuteEvents.ExecuteHierarchy(turns, e, ExecuteEvents.scrollHandler);
        }

        private static void Click(Vector2 at)
        {
            PointerEventData e = Mouse(at);
            ExecuteEvents.ExecuteHierarchy(e.pointerCurrentRaycast.gameObject, e, ExecuteEvents.pointerClickHandler);
        }

        // ---- what can be seen ---------------------------------------------------------------------------------------------------------------

        /// <summary>Shows the window as it would be on a screen of this size.</summary>
        private IEnumerator OnAScreen(Canvas canvas, int wide, int high)
        {
            if (!eye)
            {
                eye = new GameObject("CardEye").AddComponent<Camera>();
                eye.orthographic = true;
                eye.cullingMask = 0;
                eye.depth = -100f;
            }
            eye.targetTexture = new RenderTexture(wide, high, 0);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = eye;
            canvas.planeDistance = 1f;
            yield return Frames(3);
            Assert.That(canvas.pixelRect.size, Is.EqualTo(new Vector2(wide, high)));
        }

        /// <summary>Its place on the page, in drawn dots from the top left.</summary>
        private static Rect Place(Component card, Component part)
        {
            RectTransform page = Page(card);
            float dot = page.rect.width / 256f;
            var corners = new Vector3[4];
            ((RectTransform)part.transform).GetWorldCorners(corners);
            Vector2 low = page.InverseTransformPoint(corners[0]) / dot, high = page.InverseTransformPoint(corners[2]) / dot;
            return Rect.MinMaxRect(low.x, -high.y, high.x, -low.y);
        }

        /// <summary>Where the thing itself is seen, without the empty dots round it.</summary>
        private static Rect Drawn(ItemCardPage card)
        {
            Sprite picture = At(card, "Thing").GetComponent<Image>().sprite;
            Rect all = Place(card, At(card, "Thing"));
            RectInt part = ItemCardPictures.Drawn(picture);
            float times = all.width / picture.rect.width;
            return new Rect(all.xMin + part.xMin * times, all.yMax - part.yMax * times, part.width * times, part.height * times);
        }

        /// <summary>The window springs open and the thing hops on the plinth. This is how it looks when all that is over.</summary>
        private static void Settle(ItemCardPage card)
        {
            foreach (string time in new[] { "age", "came" }) typeof(ItemCardPage).GetField(time, Any).SetValue(card, 5f);
            typeof(ItemCardPage).GetMethod("Move", Any).Invoke(card, new object[] { 0f });
        }

        private static IEnumerable<string> Wrong(ItemCardPage card)
        {
            float dot = Page(card).rect.width / 256f;
            float Across(Text t) => t.preferredWidth / dot;
            var picture = At(card, "Thing").GetComponent<Image>();
            if (!picture.enabled || !picture.sprite)
            {
                yield return "no picture";
                yield break;
            }
            Rect thing = Drawn(card);
            if (Mathf.Abs(thing.center.x - 128f) > .6f || Mathf.Abs(thing.yMax - 120f) > .6f) yield return $"it does not stand on the plinth: {thing}";
            if (thing.width > 108.1f || thing.height > 82.1f) yield return $"it is larger than its plinth: {thing}";
            if (Mathf.Max(thing.width, thing.height) < 24f) yield return $"it is too small to see: {thing}";
            foreach (string sign in new[] { "Ribbon", "Tag" })
                if (At(card, sign).gameObject.activeSelf && Place(card, At(card, sign)) is var on && Mathf.Min(on.xMax, thing.xMax) - Mathf.Max(on.xMin, thing.xMin) > 4f) yield return sign + " lies on the picture";

            foreach ((string text, float room) in new[] { ("Name", 188f), ("Sort", 222f), ("Ribbon/Grade", 56f), ("Tag/Count", 32f) })
                if (At(card, text) is var place && place.gameObject.activeInHierarchy && Across(place.GetComponent<Text>()) > room) yield return $"{text} is too long: {place.GetComponent<Text>().text}";

            Transform rows = At(card, "Rows/Content");
            float end = Place(card, rows).yMin;
            foreach (Transform row in rows)
            {
                if (!row.gameObject.activeSelf) continue;
                Rect line = Place(card, row);
                if (line.yMin < end - .1f) yield return row.name + " lies on the row above it";
                end = line.yMax;
                var words = row.Find("Words").GetComponent<Text>();
                if (words.text.Length == 0) yield return "an empty row";
                if (row.name is "Note" or "Warning")
                {
                    if (words.preferredHeight / dot > line.height + .1f) yield return "a note is cut off: " + words.text;
                    continue;
                }
                float needs = Across(words);
                if (row.Find("Value")) needs += Across(row.Find("Value").GetComponent<Text>()) + 4f;
                if (row.Find("Bar")) needs += 54f;
                if (needs > Place(card, words).width + .1f) yield return $"{words.text}: runs into its number";
            }
            float foot = Place(card, At(card, "Foot")).yMin, seen = List(card).enabled ? Place(card, At(card, "Rows")).yMax : end;
            if (rows.Cast<Transform>().Any(r => r.gameObject.activeSelf) && foot < seen) yield return "the rows run over the frame";
            if (foot > seen + 8f && List(card).enabled) yield return "the frame is too long";
        }

        private static string[] AllGoods()
        {
            ItemDatabase.EnsureLoaded();
            BuildingDataCatalog.EnsureLoaded();
            return ItemDatabase.GetAllItemEntriesSnapshot().Select(e => e.id).Concat(BuildingDataCatalog.Database.buildings.Select(b => b.id)).Concat(ItemDatabase.GetAnimalDefinitions().Select(a => a.id)).Distinct().ToArray();
        }

        private static string[] AllFurniture() =>
            JsonUtility.FromJson<FurnitureDefinitionRoot>(Resources.LoadAll<TextAsset>("Data").First(t => t.name == "HouseFurnitureData").text).furniture.Select(f => f.id).ToArray();

        [UnityTest]
        public IEnumerator EveryThing_IsSeenInItsCase_AndAllAboutItCanBeRead_OnEveryScreen()
        {
            string[] goods = AllGoods(), furniture = AllFurniture();
            Assert.That(goods.Length, Is.GreaterThan(250));
            Assert.That(furniture.Length, Is.GreaterThan(100));
            var wrong = new List<string>();
            foreach ((int wide, int high) in new[] { (1920, 1080), (1440, 755), (1200, 400) })
            foreach (bool house in new[] { false, true })
            {
                if (house) FurnitureDetailPanelOpenBridge.Show(furniture[0], 2);
                else ItemDetailPanelOpenBridge.Show(goods[0], 2);
                ItemCardPage card = house ? Furniture : Goods;
                yield return OnAScreen(card.GetComponentInParent<Canvas>().rootCanvas, wide, high);
                int shown = 0;
                foreach (string id in house ? furniture : goods)
                {
                    if (house) FurnitureDetailPanelOpenBridge.Show(id, 12);
                    else ItemDetailPanelOpenBridge.Show(id, 125, 3);
                    Settle(card);
                    wrong.AddRange(Wrong(card).Select(w => $"{id} at {wide}x{high}: {w}"));
                    if (++shown % 25 == 0) yield return null;                                    // the rows of the last ones are put away
                }
            }
            Assert.That(wrong, Is.Empty);
        }

        [UnityTest]
        public IEnumerator AThing_StandsOnItsOwnFeet_AndNotOnTheEdgeOfItsPicture()
        {
            const string Hat = "AR-MC01";                                                       // painted four rows over the edge
            ItemDetailPanelOpenBridge.Show(Hat, 1);
            yield return null;
            Settle(Goods);
            Assert.That(ItemCardPictures.Drawn(At(Goods, "Thing").GetComponent<Image>().sprite).yMin, Is.EqualTo(4));
            Assert.That(Drawn(Goods).yMax, Is.EqualTo(120f).Within(.6f));
            Assert.That(Place(Goods, At(Goods, "Thing")).yMax, Is.GreaterThan(125f));
        }

        [UnityTest]
        public IEnumerator BothCards_ArePulledAsideByAnyFreePlace_AndLieThereForTheNextThing()
        {
            foreach (bool house in new[] { false, true })
            {
                if (house) FurnitureDetailPanelOpenBridge.Show(Sofa, 1);
                else ItemDetailPanelOpenBridge.Show(Short, 1);
                ItemCardPage card = house ? Furniture : Goods;
                yield return Frames(30);
                Assert.That(card.GetComponentInParent<Canvas>().rootCanvas.GetComponentsInChildren<PixelUiDrag>(true).Length, Is.EqualTo(1), "one window, one handle");
                RectTransform page = Page(card);
                foreach (string place in new[] { "Case", "Plate", "Rows", "Foot", "Thing" })
                {
                    Rect before = On(page), x = On(At(card, "Close"));
                    var way = new Vector2(place is "Plate" or "Foot" ? -30f : 44f, place is "Rows" ? 12f : -8f);
                    PointerEventData hand = Press(On(At(card, place)).center);
                    Assert.AreEqual(page.gameObject, hand.pointerDrag, $"It cannot be held by its {place}.");
                    Pull(hand, way);
                    yield return Frames(3);
                    Assert.Less((On(page).position - before.position - way).magnitude, 1.1f, $"Held by its {place} it did not follow the mouse.");
                    Assert.Less((On(At(card, "Close")).position - x.position - way).magnitude, 1.6f, "The close button stayed behind.");
                }
                Assert.IsNull(Press(On(At(card, "Close")).center).pointerDrag, "The close button pulls the window.");

                Vector2 lies = page.anchoredPosition;
                if (house) FurnitureDetailPanelOpenBridge.Close();
                else ItemDetailPanelOpenBridge.Close();
                yield return Frames(3);
                if (house) FurnitureDetailPanelOpenBridge.Show("TV_01", 1);
                else ItemDetailPanelOpenBridge.Show(Long, 1);
                yield return Frames(5);
                Assert.Less((Page(card).anchoredPosition - lies).magnitude, .1f, "It forgot where it was put.");
            }
        }

        [UnityTest]
        public IEnumerator ALongList_IsTurnedByWheelAndHand_AndTheNextThingStartsAtItsTop()
        {
            ItemDetailPanelOpenBridge.Show(Long, 1);
            yield return Frames(30);
            ScrollRect list = List(Goods);
            RectTransform last = (RectTransform)At(Goods, "Rows/Content").Cast<Transform>().Last(r => r.gameObject.activeSelf);
            Assert.IsTrue(list.enabled && At(Goods, "Groove").gameObject.activeSelf, "There is more than can be seen, and nothing tells it.");
            Assert.That(list.verticalNormalizedPosition, Is.EqualTo(1f).Within(.001f), "It does not start at its top.");
            Assert.Less(On(last).yMin, On(list).yMin, "The last row should lie further down.");

            Vector2 head = On(At(Goods, "Name")).position;
            Wheel(On(At(Goods, "Thing")).center, -3f);                                           // also while the mouse is on the picture
            yield return null;
            Assert.Less(list.verticalNormalizedPosition, .95f, "The wheel turned nothing.");
            PointerEventData hand = Press(On(At(Goods, "Rows")).center);
            Assert.AreEqual(list.gameObject, hand.pointerDrag, "The list cannot be pulled.");
            Pull(hand, new Vector2(0f, 2000f));
            yield return Frames(3);
            Assert.That(On(last).yMin, Is.GreaterThanOrEqualTo(On(list).yMin - 1f), "The last row cannot be reached.");

            ItemDetailPanelOpenBridge.Show(Short, 1);
            yield return Frames(3);
            Assert.IsFalse(list.enabled || At(Goods, "Groove").gameObject.activeSelf, "One row needs no list.");
            Assert.Less((On(At(Goods, "Name")).position - head).magnitude, .6f, "The head jumps when the paper gets shorter.");
            ItemDetailPanelOpenBridge.Show("AM007", 1);
            yield return Frames(3);
            Assert.IsTrue(list.enabled);
            Assert.That(list.verticalNormalizedPosition, Is.EqualTo(1f).Within(.001f), "The next list starts in the middle.");
        }

        [UnityTest]
        public IEnumerator OnlyOneCardIsOpen_AndItsXClosesIt()
        {
            FurnitureDetailPanelOpenBridge.Show(Sofa, 1);
            yield return Frames(20);
            Assert.IsTrue(IsOpen(Furniture));
            ItemDetailPanelOpenBridge.Show(Short, 2);
            yield return Frames(20);
            Assert.IsTrue(IsOpen(Goods) && !IsOpen(Furniture), "The new card lies under the old one.");
            Assert.That(At(Goods, "Name").GetComponent<Text>().text, Is.EqualTo(ItemDatabase.GetItemDisplayName(Short)));

            Click(On(At(Goods, "Close")).center);
            yield return null;
            Assert.IsFalse(IsOpen(Goods) || IsOpen(Furniture), "X did not close it.");
            FurnitureDetailPanelOpenBridge.Show(Sofa, 1);
            yield return Frames(20);
            Click(On(At(Furniture, "Close")).center);
            yield return null;
            Assert.IsFalse(IsOpen(Goods) || IsOpen(Furniture), "X did not close the furniture card.");
        }

        [UnityTest]
        public IEnumerator AWornTool_ShowsItOnItsBar_AndWarns()
        {
            Transform Row(string name) => At(Goods, "Rows/Content").Cast<Transform>().FirstOrDefault(r => r.gameObject.activeSelf && r.name == name);
            foreach ((int now, bool warns) in new[] { (100, false), (22, true), (0, true) })
            {
                EquipmentDurabilityStore.SetCurrent(Tool, now);
                ItemDetailPanelOpenBridge.Show(Tool, 1);
                yield return null;
                Transform bar = Row("Bar").Find("Bar"), full = bar.Find("Full");
                Assert.That(Row("Bar").Find("Value").GetComponent<Text>().text, Is.EqualTo(now + "/100"));
                Assert.That(full.GetComponent<Image>().enabled, Is.EqualTo(now > 0));
                if (now > 0) Assert.That(On(full).width / On(bar).width, Is.EqualTo(48f / 52f * now / 100f).Within(.02f), now + ": the bar shows something else");
                Assert.That(Row("Warning") != null, Is.EqualTo(warns), now + ": the warning");
            }
        }

        [UnityTest]
        public IEnumerator AnotherScreenSize_BuildsTheCardAnew_AndKeepsWhatWasRead()
        {
            ItemDetailPanelOpenBridge.Show(Long, 1);
            Canvas canvas = Goods.GetComponentInParent<Canvas>().rootCanvas;
            yield return OnAScreen(canvas, 1920, 1080);
            List(Goods).verticalNormalizedPosition = .4f;
            yield return OnAScreen(canvas, 1200, 400);
            yield return Frames(3);
            Assert.That(Page(Goods).rect.width * canvas.scaleFactor, Is.EqualTo(256f).Within(.1f), "one drawn dot is one pixel in a low window");
            Assert.That(List(Goods).verticalNormalizedPosition, Is.EqualTo(.4f).Within(.05f));
            Assert.That(Goods.transform.Cast<Transform>().Count(), Is.EqualTo(1), "the old card is gone");
            Settle(Goods);
            Assert.That(Wrong(Goods), Is.Empty);
        }
    }
}
#endif
