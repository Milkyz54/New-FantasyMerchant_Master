#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>Every window is put aside by holding the mouse button on it, and nothing in it is pressed or lost by that (owner, 2026-12-26).</summary>
    public sealed class WindowDragPlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        [UnitySetUp]
        public IEnumerator Open()
        {
            LogAssert.ignoreFailingMessages = true;
            Forget();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            foreach (string key in new[] { ProgressiveUIGatekeeperRules.NpcShopPanelKey }) OnboardingSaveBridge.UnlockPanel(key);
            OnboardingTitleScreenModal.Hide();
            for (int i = 0; i < 40; i++) yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            NpcShopPanel.Instance?.Close();
            SettingsWindow.Close();
            KeysWindow.Close();
            DelinquencyLoanAlertPanel.HidePanel();
            foreach (PixelUiDrag window in Object.FindObjectsByType<PixelUiDrag>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (homes.TryGetValue(window, out Vector2 home)) ((RectTransform)window.transform).anchoredPosition = home;
            homes.Clear();
            Forget();
            OnboardingSaveBridge.ResetForTests();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterThePulling"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        // Where the windows were put is remembered until the game is closed; the next test must find them in their own place.
        private readonly Dictionary<PixelUiDrag, Vector2> homes = new();
        private static void Forget() => ((IDictionary)typeof(PixelUiDrag).GetField("places", Any).GetValue(null)).Clear();

        private static Rect On(Component c)
        {
            var corners = new Vector3[4];
            ((RectTransform)c.transform).GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        /// <summary>The mouse button goes down here, as the game's input module does it. Whatever would be dragged is in pointerDrag.</summary>
        private static PointerEventData Press(Vector2 at)
        {
            var e = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left, position = at, pressPosition = at };
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(e, hits);
            if (hits.Count == 0) return e;
            e.pointerPressRaycast = e.pointerCurrentRaycast = hits[0];
            e.pointerDrag = ExecuteEvents.GetEventHandler<IDragHandler>(hits[0].gameObject);
            if (e.pointerDrag) ExecuteEvents.Execute(e.pointerDrag, e, ExecuteEvents.initializePotentialDrag);
            return e;
        }

        private static void Pull(PointerEventData e, Vector2 by)
        {
            for (int i = 0; i < 4; i++)
            {
                e.position += by / 4f;
                ExecuteEvents.Execute(e.pointerDrag, e, ExecuteEvents.dragHandler);
            }
        }

        private PixelUiDrag Window(Component inside)
        {
            var window = inside.GetComponentInParent<PixelUiDrag>();
            Assert.IsNotNull(window, inside.name + " lies in no window that can be pulled.");
            homes.TryAdd(window, ((RectTransform)window.transform).anchoredPosition);
            return window;
        }

        /// <summary>Where the sheet of the window is seen. What is moved may be a mere point that holds the sheet.</summary>
        private static Rect Seen(PixelUiDrag window) => On(Sheet(window));
        private static RectTransform Sheet(PixelUiDrag window) => (RectTransform)typeof(PixelUiDrag).GetField("sheet", Any).GetValue(window);

        private static bool IsOpen(PixelUiDrag window) => window && Sheet(window).gameObject.activeInHierarchy && window.GetComponentInParent<Canvas>(true) is { } canvas && canvas.isActiveAndEnabled;

        private static IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++) yield return null;
        }

        [UnityTest]
        public IEnumerator AShop_IsPulledByItsTitle_KeepsItsButtonsAndItsList_AndLiesThereWhenItOpensAgain()
        {
            NpcShopPanel.Instance.Open(NpcMerchantShopKind.SeedShop);
            yield return Frames(30);
            Transform shop = NpcShopPanel.Instance.transform;
            Transform close = shop.Find("Panel/Header/CloseBtn"), title = shop.Find("Panel/Header/Title"), list = shop.Find("Panel/Scroll");
            PixelUiDrag window = Window(title);

            Rect before = On(window), x = On(close);
            var way = new Vector2(-48f, 36f);
            PointerEventData hand = Press(On(title).center);
            Assert.AreEqual(window.gameObject, hand.pointerDrag, "The title is no place to hold the window by.");
            Pull(hand, way);
            yield return Frames(3);
            Assert.Less((On(window).position - before.position - way).magnitude, 1.1f, "The window did not follow the mouse.");
            Assert.Less((On(close).position - x.position - way).magnitude, 1.1f, "The close button stayed behind.");

            Button buy = shop.GetComponentsInChildren<Button>().First(b => b.transform.parent.name.StartsWith("Row_"));
            Assert.IsNull(Press(On(close).center).pointerDrag, "The close button pulls the window.");
            GameObject byButton = Press(On(buy).center).pointerDrag;
            Assert.IsTrue(!byButton || byButton == list.gameObject, "The Buy button pulls the window.");
            Assert.AreEqual(list.gameObject, Press(On(buy.transform.parent.Find("Texts")).center).pointerDrag, "The list is not pulled any more.");

            Vector2 lies = ((RectTransform)window.transform).anchoredPosition;
            NpcShopPanel.Instance.Close();
            yield return Frames(3);
            NpcShopPanel.Instance.Open(NpcMerchantShopKind.MaterialShop);
            yield return Frames(20);
            Assert.Less((((RectTransform)window.transform).anchoredPosition - lies).magnitude, .1f, "It forgot where it was put.");
        }

        [UnityTest]
        public IEnumerator AWindow_CanNeverBePulledOutOfReach()
        {
            SettingsWindow.Open();
            yield return Frames(30);
            Component title = Object.FindObjectsByType<Text>(FindObjectsSortMode.None).First(t => t.text == "Settings" && t.name == "Title");
            PixelUiDrag window = Window(title);
            var screen = new Vector2(Screen.width, Screen.height);
            foreach (Vector2 far in new[] { Vector2.left, Vector2.right, Vector2.up, Vector2.down, new Vector2(-1f, -1f), new Vector2(1f, 1f), new Vector2(-1f, 1f), new Vector2(1f, -1f) })
            {
                Vector2 start = On(window).position;
                Rect ribbon = On(title.transform.parent);
                PointerEventData hand = Press(ribbon.center);
                Pull(hand, far * 4000f);
                yield return null;
                ribbon = On(title.transform.parent);
                Rect seen = Rect.MinMaxRect(Mathf.Max(0f, ribbon.xMin), Mathf.Max(0f, ribbon.yMin), Mathf.Min(screen.x, ribbon.xMax), Mathf.Min(screen.y, ribbon.yMax));
                Assert.Greater(seen.width, 20f, $"Pulled {far}: nothing of the title is left on the screen.");
                Assert.Greater(seen.height, 8f, $"Pulled {far}: nothing of the title is left on the screen.");
                hand = Press(seen.center);
                Assert.AreEqual(window.gameObject, hand.pointerDrag, $"Pulled {far}: it cannot be taken again.");
                Pull(hand, start - On(window).position);
                yield return null;
                Assert.Less((On(window).position - start).magnitude, 1.1f, $"Pulled {far}: it did not come back.");
            }
        }

        [UnityTest]
        public IEnumerator TheApesLetter_TremblesWhereItWasPut()
        {
            DelinquencyLoanAlertPanel.ShowLoanDelinquencyAlert(1, 9405);
            yield return Frames(5);
            var letter = Object.FindFirstObjectByType<DelinquencyLoanAlertPanel>();
            // The stamp shakes the letter once more. It falls after the last word, and how soon that is depends on how fast the pictures come.
            float Now(string field) => (float)typeof(DelinquencyLoanAlertPanel).GetField(field, Any).GetValue(letter);
            for (float until = Time.realtimeSinceStartup + 20f; (Now("stampedAt") < 0f || Now("age") < Now("stampedAt") + .6f) && Time.realtimeSinceStartup < until;) yield return null;
            Assert.GreaterOrEqual(Now("stampedAt"), 0f, "The stamp never fell.");
            Transform paper = letter.transform.Find("Letter/Page/Paper");
            PixelUiDrag window = Window(paper);
            Rect before = On(paper);
            PointerEventData hand = Press(new Vector2(before.center.x, before.yMax - before.height * .16f));
            Assert.AreEqual(window.gameObject, hand.pointerDrag, "The letter cannot be taken.");
            Pull(hand, new Vector2(40f, -20f));
            yield return Frames(10);
            Assert.Less((On(paper).position - before.position - new Vector2(40f, -20f)).magnitude, 1.1f, "The letter went back to its old place.");
        }

        [UnityTest]
        public IEnumerator EveryWindowOfTheHouse_CanBePulled_AlsoOnesThatLetTheMouseThrough([Values(false, true)] bool inspectLanguages)
        {
            void Do(object on, string method) => on.GetType().GetMethod(method, Any, null, Type.EmptyTypes, null).Invoke(on, null);
            T One<T>() where T : Object => Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);
            var windows = new (string name, Action open, Action close)[]
            {
                ("warehouse", () => One<FarmPanel>().OpenPanel(), () => One<FarmPanel>().gameObject.SetActive(false)),
                ("food bench", () => Do(One<FoodCraftingInteraction>(), "TogglePanel"), () => Do(One<FoodCraftingInteraction>(), "TogglePanel")),
                ("weapon bench", () => Do(One<WeaponCraftingInteraction>(), "TogglePanel"), () => Do(One<WeaponCraftingInteraction>(), "TogglePanel")),
                ("hero bag", () => One<HeroActiveInventoryPanel>().Open(), () => One<HeroActiveInventoryPanel>().Close()),
                ("bed", () => One<SleepPanel>().Show(), () => One<SleepPanel>().gameObject.SetActive(false)),
                ("achievements", () => One<HeroDetailPanel>().Open(), () => One<HeroDetailPanel>().Close()),
                ("hero swap", () => One<HeroActiveSwapPanel>().OpenPanel(), () => One<HeroActiveSwapPanel>().ClosePanel()),
                ("recipe book", RecipeBook.Open, RecipeBook.Close),
                ("shortcut keys", KeysWindow.Open, KeysWindow.Close),
                ("ledger", OpenLedger, () => Do(One<EconomyDashboard>(), "CloseDashboard")),
                ("pause menu", PauseMenuSetup.Open, () => Do(One<PauseMenuSetup>(), "HandleResumePressed")),
            };
            foreach ((string name, Action open, Action close) in windows)
            {
                var before = new HashSet<PixelUiDrag>(Object.FindObjectsByType<PixelUiDrag>(FindObjectsSortMode.None).Where(IsOpen));
                open();
                yield return Frames(25);
                PixelUiDrag window = Object.FindObjectsByType<PixelUiDrag>(FindObjectsSortMode.None).FirstOrDefault(w => IsOpen(w) && !before.Contains(w));
                Assert.IsNotNull(window, name + ": it cannot be pulled.");
                if (inspectLanguages)
                {
                    yield return CheckWindowLanguages(window, name, before);
                    close();
                    yield return Frames(5);
                    continue;
                }
                Window(window);
                Rect r = Seen(window);
                PointerEventData hand = null;
                string met = string.Empty;
                foreach (float down in new[] { .05f, .1f, .15f, .02f })
                for (float at = .5f; at < .95f && (hand == null || hand.pointerDrag != window.gameObject); at += .08f)
                {
                    hand = Press(new Vector2(Mathf.Lerp(Mathf.Max(0f, r.xMin), Mathf.Min(Screen.width, r.xMax), at), Mathf.Min(r.yMax, Screen.height) - r.height * down));
                    GameObject under = hand.pointerPressRaycast.gameObject;
                    met += under ? $" {under.transform.root.name}..{under.transform.parent.name}/{under.name}" : " nothing";
                }
                Assert.AreEqual(window.gameObject, hand.pointerDrag, name + ": there is no place to hold it by at the top. Under the mouse:" + met);
                Pull(hand, new Vector2(-24f, -32f));
                yield return Frames(3);
                Assert.Less((Seen(window).position - r.position - new Vector2(-24f, -32f)).magnitude, 1.6f, name + ": it did not follow the mouse.");
                close();
                yield return Frames(3);
                Assert.IsFalse(IsOpen(window), name + ": it did not close.");
                Assert.IsFalse(window && CountsAsSeen(window), name + ": the game still takes it for an open window, and whatever waits until none is open waits for ever.");
            }
        }

        private static IEnumerator CheckWindowLanguages(PixelUiDrag window, string name, HashSet<PixelUiDrag> before)
        {
            int original = GameLanguage.Now;
            var problems = new List<string>();
            try
            {
                for (int i = 0; i < GameLanguage.All.Length; i++)
                {
                    GameLanguage.Speak(i);
                    if (name == "shortcut keys" && !KeysWindow.IsOpen) KeysWindow.Open();
                    yield return Frames(6);
                    Canvas.ForceUpdateCanvases();
                    // Some translated windows rebuild their content when the language changes.
                    if (!IsOpen(window))
                        window = Object.FindObjectsByType<PixelUiDrag>(FindObjectsSortMode.None).SingleOrDefault(w => IsOpen(w) && !before.Contains(w));
                    Assert.IsNotNull(window, name + " disappeared in " + GameLanguage.Code);
                    Rect frame = Seen(window);
                    int visible = 0;
                    foreach (var label in window.GetComponentsInChildren<Graphic>())
                    {
                        if (!label.isActiveAndEnabled || label.GetType().GetProperty("text")?.GetValue(label) is not string words || string.IsNullOrWhiteSpace(words)) continue;
                        // Scroll masks intentionally hide the rows beyond the viewport.
                        Component mask = label.GetComponentInParent<RectMask2D>();
                        if (!mask) mask = label.GetComponentInParent<Mask>();
                        if (mask && !On(mask).Overlaps(On(label))) continue;
                        Bounds bounds;
                        if (label is Text)
                        {
                            using var drawn = new VertexHelper();
                            typeof(Text).GetMethod("OnPopulateMesh", Any, null, new[] { typeof(VertexHelper) }, null).Invoke(label, new object[] { drawn });
                            foreach (var effect in label.GetComponents<IMeshModifier>()) effect.ModifyMesh(drawn);
                            if (drawn.currentVertCount == 0) continue;
                            var mesh = new Mesh();
                            drawn.FillMesh(mesh);
                            bounds = mesh.bounds;
                            Object.Destroy(mesh);
                        }
                        else if (label.GetType().GetProperty("textBounds")?.GetValue(label) is Bounds tmp) bounds = tmp;
                        else continue;
                        visible++;
                        Vector3 lo = label.transform.TransformPoint(bounds.min);
                        Vector3 hi = label.transform.TransformPoint(bounds.max);
                        if (mask)
                        {
                            lo = Vector3.Max(lo, On(mask).min);
                            hi = Vector3.Min(hi, On(mask).max);
                            if (lo.x >= hi.x || lo.y >= hi.y) { visible--; continue; }
                        }
                        // Tabs and close buttons can be deliberately outside the book cover.
                        var button = label.GetComponentInParent<Button>();
                        Rect room = button && !frame.Contains(On(button).center) ? On(button) : frame;
                        if (lo.x < room.xMin - 1 || hi.x > room.xMax + 1 || lo.y < room.yMin - 1 || hi.y > room.yMax + 1)
                            problems.Add($"{name} {GameLanguage.Code} {label.name} extends outside the window");
                    }
                    if (visible == 0) problems.Add($"{name} {GameLanguage.Code} has no visible words");
                }
            }
            finally { GameLanguage.Speak(original); }
            Assert.IsEmpty(problems);
        }

        private static bool CountsAsSeen(PixelUiDrag window) => (bool)typeof(FantasyMerchant.Sounds.SoundHost).Assembly.GetType("FantasyMerchant.Sounds.SoundHands").GetMethod("IsSeen", Any).Invoke(null, new object[] { window });

        private static void OpenLedger()
        {
            EconomyDashboardRuntimeHost.EnsureDashboardExists();
            var ledger = Object.FindFirstObjectByType<EconomyDashboard>(FindObjectsInactive.Include);
            ledger.gameObject.SetActive(true);                                                  // the player gets it some days later
            ledger.PrepareAndToggle();
        }

        [UnityTest]
        public IEnumerator TheLinesOfTheHud_LieUnderEveryWindow()
        {
            yield return null;
            int line = Object.FindFirstObjectByType<HeroSitRestStatusHudBridge>().GetComponent<Canvas>().sortingOrder;
            Assert.AreEqual(Object.FindFirstObjectByType<HudMenuButtons>().GetComponentInChildren<Canvas>(true).sortingOrder, line, "The rest line is not with the rest of the HUD.");
            Assert.Less(line, 30600, "It is written over the warehouse.");
            Assert.Less(line, RobinTabPanelLayerRules.DefaultSortingOrder, "It is written over Robin's decorations.");
        }

        [UnityTest]
        public IEnumerator AWindowLargerThanTheScreen_IsShownSmaller_AndTheOthersKeepTheirSize()
        {
            Canvas canvas = PixelUi.Overlay(null, "TooTall", 900);
            try
            {
                RectTransform Sheet(string name, float wide, float high)
                {
                    Image sheet = PixelUi.Frame(canvas.transform, name, PixelUi.Skin.Window);
                    sheet.rectTransform.sizeDelta = new Vector2(wide, high);
                    return sheet.rectTransform;
                }
                RectTransform small = Sheet("Small", 400f, 300f);
                yield return Frames(5);
                Vector2 usual = On(small).size;
                Assert.AreEqual(new Vector2(1920f, 1080f), canvas.GetComponent<CanvasScaler>().referenceResolution, "A window that fits was made smaller.");

                RectTransform tall = Sheet("Tall", 700f, 2600f);
                yield return Frames(5);
                Rect r = On(tall);
                Assert.Greater(r.yMin, 0f, "Its foot is cut off.");
                Assert.Less(r.yMax, Screen.height, "Its title is cut off.");
                Assert.Greater(r.height, Screen.height * .9f, "It is smaller than it need be.");
                var press = Press(new Vector2(r.center.x, r.yMax - 6f));
                Assert.AreEqual(tall.gameObject, press.pointerDrag, "It cannot be taken.");

                tall.gameObject.SetActive(false);
                yield return Frames(3);
                Assert.Less((On(small).size - usual).magnitude, .6f, "The other window stayed small.");
            }
            finally { Object.Destroy(canvas.gameObject); }
        }
    }
}
#endif
