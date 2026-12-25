#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>In the game: the joy over a boss's heart, the drawing of a hero with its way out, and the hall in which the hero is chosen.</summary>
    public sealed class HeroShowPlayModeTests
    {
        private const BindingFlags Inside = BindingFlags.Instance | BindingFlags.NonPublic;
        private static readonly string[] All = { "HR000", "HR001", "HR002", "HR003", "HR004", "HR005", "HR006" };
        private string[] met;
        private string active;

        [UnitySetUp]
        public IEnumerator Load()
        {
            LogAssert.ignoreFailingMessages = true;
            Time.timeScale = 1f;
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
            met = HeroUnlockStateSystem.Instance.CaptureUnlockedHeroIds();
            active = HeroUnlockStateSystem.Instance.ActiveHeroId;
            HeroSwapCooldownBridge.StartCooldown(0);
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            Time.captureDeltaTime = 0f;
            if (Object.FindFirstObjectByType<SummonScene>() is { } scene && scene) Object.DestroyImmediate(scene.gameObject);
            Time.timeScale = 1f;
            HeroActiveSwapPanel.Instance.ClosePanel();
            HeroSwapCooldownBridge.StartCooldown(0);
            HeroUnlockStateSystem.Instance.ApplyUnlockedHeroIds(met, active);
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheHeroes"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        // ---- the joy -----------------------------------------------------------------------------------------------------------------------

        [UnityTest]
        public IEnumerator EveryHero_DancesWithTheHeart_AndSaysSomething()
        {
            HeroUnlockStateSystem.Instance.ApplyUnlockedHeroIds(All, "HR000");
            GameObject hero = PlayerStats.Instance.gameObject;
            Time.captureDeltaTime = 1f / 15f;
            foreach (string id in All)
            {
                HeroUnlockStateSystem.Instance.SetActiveHero(id);
                for (int i = 0; i < 6; i++) yield return null;
                bool told = false;
                HeartJoy.Begin("HEART_T1", (Vector2)hero.transform.position + Vector2.right * 2f);
                HeartJoy.After(() => told = true);
                Assert.IsTrue(HeartJoy.On, id);
                bool danced = false, early = false;
                float widest = 0f;
                Transform show = GameObject.Find("__HeartJoy").transform;
                for (int i = 0; i < 100 && HeartJoy.On; i++)
                {
                    yield return null;
                    danced |= WorldArms.Cheering(hero);
                    foreach (Transform bit in show) if (bit.name == "Scrap") widest = Mathf.Max(widest, bit.localScale.x);
                    early |= told && HeartJoy.On;
                }

                Assert.IsTrue(danced, id + " stands still");
                Assert.AreEqual(2f / WorldArt.PixelsPerUnit, widest, 1e-4f, "a scrap of paper is two dots wide from its first frame on");
                Assert.IsNotEmpty(HeartJoy.Line, id + " says nothing");
                Assert.IsFalse(early, "the window of the victory must wait until the dance is over");
                Assert.IsTrue(told, "the window of the victory never comes");
                yield return null;
            }
        }

        // ---- the drawing -------------------------------------------------------------------------------------------------------------------

        private static Text Said(string name) => Object.FindFirstObjectByType<SummonScene>().GetComponentsInChildren<Text>(true).Single(t => t.name == name);
        private static Button Way(string name) => Object.FindFirstObjectByType<SummonScene>().GetComponentsInChildren<Button>(true).Single(t => t.name == name);

        private static IEnumerator Run(float seconds, System.Func<bool> until)
        {
            var scene = Object.FindFirstObjectByType<SummonScene>();
            MethodInfo step = typeof(SummonScene).GetMethod("Step", Inside);
            for (float t = 0f; t < seconds && scene && SummonScene.IsVisible && !until(); t += .05f)
            {
                step.Invoke(scene, new object[] { .05f });
                if ((int)(t / .05f) % 20 == 0) yield return null;
            }
        }

        [UnityTest]
        public IEnumerator Drawing_PlaysToTheEnd_ShowsTheHero_AndGivesTheGameBack()
        {
            Assert.IsTrue(SummonScene.ShowUnlock("HR005", 2));
            Assert.IsFalse(SummonScene.ShowUnlock("HR001", 2), "one at a time");
            Assert.Zero(Time.timeScale);
            Assert.IsTrue(OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys, "keys would open windows during the drawing");
            Assert.AreEqual(SummonScene.Part.Listen, SummonScene.Now);
            Assert.IsTrue(Way("Skip").gameObject.activeInHierarchy);
            yield return Run(30f, () => SummonScene.Now == SummonScene.Part.Call);
            Assert.AreEqual(SummonScene.Part.Call, SummonScene.Now);
            yield return Run(30f, () => SummonScene.Now == SummonScene.Part.Answer);
            Assert.AreEqual(SummonScene.Part.Answer, SummonScene.Now);
            Assert.AreEqual("Assassin", Said("Name").text);
            Assert.AreEqual("Epic", Said("Grade").text);
            Assert.IsFalse(Way("Skip").gameObject.activeInHierarchy);
            yield return Run(3f, () => false);
            Assert.IsTrue(SummonScene.IsVisible, "it waits for an answer");
            Way("Close").onClick.Invoke();
            yield return Run(3f, () => !SummonScene.IsVisible);
            Assert.IsFalse(SummonScene.IsVisible);
            Assert.AreEqual(1f, Time.timeScale);
            yield return null;
            Assert.IsFalse(Object.FindFirstObjectByType<SummonScene>());
        }

        [UnityTest]
        public IEnumerator Skip_GoesStraightToTheAnswer_WhetherSomebodyCameOrNot([Values(null, "HR006")] string who)
        {
            Assert.IsTrue(who == null ? SummonScene.ShowFailure(1) : SummonScene.ShowUnlock(who, 1));
            yield return null;
            Way("Skip").onClick.Invoke();
            Assert.AreEqual(SummonScene.Part.Answer, SummonScene.Now);
            Assert.AreEqual(who, SummonScene.Hero);
            yield return Run(2f, () => false);
            Assert.AreEqual(who == null ? SummonRules.QuietTitle : "Dragon Knight", Said("Name").text);
            Assert.AreEqual(who == null ? SummonRules.RollsLeft(1) : SummonRules.SwapHint, Said("Small").text);
            Way("Close").onClick.Invoke();
            yield return Run(3f, () => !SummonScene.IsVisible);
            Assert.AreEqual(1f, Time.timeScale);
        }

        /// <summary>From a heart that a boss really drops to the hero on the stage, through Zincrae.</summary>
        [UnityTest]
        public IEnumerator Zincrae_TakesTheHeart_AndTheSceneShowsWhatWasDrawn([Values(true, false)] bool comes)
        {
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            unlock.ApplyUnlockedHeroIds(new[] { "HR000" }, "HR000");
            ZincraeFriendshipSystem friend = ZincraeFriendshipSystem.Instance;
            Assert.IsTrue(friend && InventorySystem.Instance);
            int hearts = friend.CurrentHearts;
            bool told = friend.FriendshipMaxCutscenePlayed, full = friend.ZincraeFriendshipFull;
            friend.ApplySavedState(10, true, true);
            ZincraeBossHeartVisitRollBridge.BeginZincraeVisit();
            int before = ZincraeBossHeartInventoryBridge.GetAvailableCount();
            InventorySystem.Instance.AddItem(BossHeartItemRules.HeartT1, 1);
            try
            {
                Assert.AreEqual(before + 1, ZincraeBossHeartInventoryBridge.GetAvailableCount());
                Assert.AreEqual(comes, ZincraeBossHeartGachaFlowBridge.TryRollBossHeartGacha(out _, out bool used, comes ? .01f : .99f));
                Assert.IsTrue(used);
                Assert.AreEqual(before, ZincraeBossHeartInventoryBridge.GetAvailableCount());
                Assert.IsTrue(SummonScene.IsVisible);
                if (comes) Assert.IsTrue(SummonScene.Hero != "HR000" && unlock.IsUnlocked(SummonScene.Hero), "won before the scene begins");
                else Assert.IsNull(SummonScene.Hero);
                yield return null;
                Way("Skip").onClick.Invoke();
                Way("Close").onClick.Invoke();
                yield return Run(3f, () => !SummonScene.IsVisible);
                Assert.AreEqual(1f, Time.timeScale);
            }
            finally
            {
                ZincraeBossHeartVisitRollBridge.ResetForTests();
                friend.ApplySavedState(hearts, full, told);
            }
        }

        // ---- the hall ----------------------------------------------------------------------------------------------------------------------

        private static HeroActiveSwapPanel Hall => HeroActiveSwapPanel.Instance;
        private static Transform Page => Hall.transform.Find("HeroSwapCanvas/Page");
        private static string Told(string path) => Page.Find(path).GetComponent<Text>().text;
        private static Button Act => Page.Find("Act").GetComponent<Button>();
        private static string ActSays => Act.GetComponentInChildren<Text>().text;
        private static void Tap(string id) => Page.Find($"Card_{id}/Frame").GetComponent<Button>().onClick.Invoke();
        private static void Settle() => typeof(HeroActiveSwapPanel).GetMethod("Settle", Inside).Invoke(Hall, null);

        [UnityTest]
        public IEnumerator Card_IsOnlyLookedAt_AndSwapSendsTheHeroOut()
        {
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            unlock.ApplyUnlockedHeroIds(new[] { "HR000", "HR001" }, "HR000");
            Hall.OpenPanel();
            yield return null;
            Assert.AreEqual(1f, Time.timeScale, "the game goes on behind this window, as before");
            Assert.AreEqual("HR000", Hall.Chosen);
            Assert.AreEqual("2 of 7 heroes", Told("Count"));
            Assert.IsFalse(Act.interactable);

            Tap("HR001");
            yield return null;
            Assert.AreEqual("HR000", unlock.ActiveHeroId, "a look is not a swap");
            Assert.AreEqual("Warrior", Told("HeroName"));
            Assert.AreEqual(MusterRules.Label(MusterRules.Act.Swap, 0f), ActSays);
            string before = Told("Hp");
            Act.onClick.Invoke();
            Assert.AreEqual("HR001", unlock.ActiveHeroId);
            Assert.AreEqual(before, Told("Hp"), "the number must not jump while the bar catches up");
            yield return new WaitForSecondsRealtime(.7f);
            Assert.AreEqual(before, Told("Hp"));
            Assert.AreEqual(int.Parse(before), Mathf.RoundToInt(PlayerStats.Instance.MaxHp), "what the hall says is what the bar gets");
            Assert.IsTrue(Page.Find("Card_HR001/Tag").GetComponent<Image>().enabled);
            Assert.IsFalse(Page.Find("Card_HR000/Tag").GetComponent<Image>().enabled);

            Tap("HR000");
            yield return null;
            Assert.IsFalse(Act.interactable, "the next swap has to wait");
            StringAssert.StartsWith("Swap in", ActSays);
        }

        [UnityTest]
        public IEnumerator Stranger_IsAnOutline_AndTheButtonTellsHowToMeetThem()
        {
            HeroUnlockStateSystem.Instance.ApplyUnlockedHeroIds(new[] { "HR000" }, "HR000");
            Hall.OpenPanel();
            Tap("HR006");
            yield return null;
            Assert.IsTrue(Page.Find("Card_HR006/Lock").GetComponent<Image>().enabled);
            Assert.AreSame(HeroPortrait.Shade("HR006"), Page.Find("Opening/Figure/Hero").GetComponent<RawImage>().texture);
            Assert.AreEqual("How to unlock", ActSays);
            Act.onClick.Invoke();
            Assert.AreEqual("HR000", HeroUnlockStateSystem.Instance.ActiveHeroId);
            Assert.AreEqual(HeroPortrait.Zincrae, Hall.Chosen, "she tells how");
            StringAssert.Contains("Boss Heart", Told("Words"));

            HeroUnlockStateSystem.Instance.UnlockHero("HR006");
            yield return null;
            Assert.IsFalse(Page.Find("Card_HR006/Lock").GetComponent<Image>().enabled, "an open window hears of the new hero");
            Tap(HeroPortrait.Zincrae);
            yield return null;
            Assert.AreEqual(MusterRules.Caller, Told("HeroName"));
            Assert.IsFalse(Act.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator Hall_FitsTheScreen_AndItsWordsFitTheirRoom()
        {
            HeroUnlockStateSystem.Instance.ApplyUnlockedHeroIds(new[] { "HR000", "HR003", "HR006" }, "HR000");
            Hall.OpenPanel();
            yield return null;
            yield return null;
            var bad = new List<string>();
            foreach (string id in All.Append(HeroPortrait.Zincrae))
            {
                Tap(id);
                Settle();
                Canvas.ForceUpdateCanvases();
                foreach (Text text in Page.GetComponentsInChildren<Text>())
                {
                    if (!text.enabled) continue;
                    Rect room = text.rectTransform.rect;
                    bool lines = text.name == "Words" && id == HeroPortrait.Zincrae;
                    if (text.preferredHeight > room.height + 8f || !lines && text.preferredWidth > room.width + 1f) bad.Add($"{id} {text.name}: \"{text.text}\" {text.preferredWidth:0} x {text.preferredHeight:0} of {room.width:0} x {room.height:0}");
                }
            }

            Assert.IsEmpty(bad, string.Join("\n", bad));
            var corners = new Vector3[4];
            Rect screen = Page.GetComponentInParent<Canvas>().pixelRect;
            foreach (string part in new[] { ".", "Close", "Card_zincrae" })
            {
                var room = (RectTransform)(part == "." ? Page : Page.Find(part));
                room.GetWorldCorners(corners);
                Assert.GreaterOrEqual(corners[0].x, screen.xMin, part);
                Assert.GreaterOrEqual(corners[0].y, screen.yMin, part);
                Assert.LessOrEqual(corners[2].x, screen.xMax, part);
                Assert.LessOrEqual(corners[2].y, screen.yMax, part);
            }

            Page.Find("Close").GetComponent<Button>().onClick.Invoke();
            Assert.IsFalse(Hall.IsPanelOpen);
        }
    }
}
#endif
