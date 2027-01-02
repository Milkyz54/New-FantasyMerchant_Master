#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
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
    /// <summary>The achievements page in the game: it opens from the bag, stops the game, follows the levels and gives the game back.</summary>
    public sealed class AchievementsPagePlayModeTests
    {
        private string hero;
        private int farming, fishing, fighting, trade;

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
            hero = HeroUnlockStateSystem.Instance.ActiveHeroId;
            farming = SkillProgressionSystem.Instance.GetFarmingTotalExp(hero);
            fishing = SkillProgressionSystem.Instance.GetFishingTotalExp(hero);
            fighting = HeroProgressionSystem.Instance.GetTotalExp(hero);
            trade = MerchantProgressionSystem.Instance.GetTotalExp();
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            HeroInventoryPanelOpenBridge.CloseAll();
            Set(farming, fishing, fighting, trade);
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheHonours"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private void Set(int farm, int fish, int fight, int shop)
        {
            SkillProgressionSystem.Instance.SetFarmingTotalExp(hero, farm);
            SkillProgressionSystem.Instance.SetFishingTotalExp(hero, fish);
            HeroProgressionSystem.Instance.SetTotalExp(hero, fight);
            MerchantProgressionSystem.Instance.SetTotalExp(shop);
        }

        private static Transform Page => HeroDetailPanel.Instance.transform.Find("HeroDetailCanvas/Page");
        [UnityTest]
        public IEnumerator RealSaleShowsOnceAndTabsKeepTimeStopped()
        {
            var record = TrophyBook.Current;
            bool first = !record.Has(1);
            MerchantExpSaleBridge.OnSaleGoldEarned(1);
            Assert.IsTrue(record.Has(1));
            var toast = Object.FindFirstObjectByType<TrophyToast>();
            int notices = toast.Waiting;
            MerchantExpSaleBridge.OnSaleGoldEarned(1);
            Assert.AreEqual(notices, toast.Waiting);
            if (first) Assert.IsTrue(notices > 0 || toast.IsUp);
            HeroDetailPanel.Instance.Open();
            Page.Find("ToTrophies").GetComponent<Button>().onClick.Invoke();
            yield return null;
            var hall = Object.FindFirstObjectByType<TrophyPage>();
            Assert.IsTrue(hall.IsOpen);
            Assert.AreEqual(0, Time.timeScale);
            hall.Canvas.transform.Find("Page/ToProgress").GetComponent<Button>().onClick.Invoke();
            yield return null;
            Assert.IsFalse(hall.IsOpen);
            Assert.IsTrue(HeroDetailPanel.Instance.IsPanelOpen);
            HeroDetailPanel.Instance.Close();
        }

        private static string Said(string path) => Page.Find(path).GetComponent<Text>().text;

        // The bag is written with TextMesh Pro, which the tests do not refer to.
        private static string Written(Graphic words) => (string)words.GetType().GetProperty("text").GetValue(words);

        private static IEnumerator Rest()
        {
            yield return null;
            typeof(HeroDetailPanel).GetMethod("Settle", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(HeroDetailPanel.Instance, null);
        }

        [UnityTest]
        public IEnumerator BagButton_OpensIt_TheGameStandsStill_AndClosingGivesItBack()
        {
            HeroInventoryPanelOpenBridge.ToggleHeroBagPanel();
            yield return null;
            Button button = HeroActiveInventoryPanel.Instance.GetComponentsInChildren<Button>(true).Single(b => b.name == "DetailsBtn");
            Assert.AreEqual(HeroDetailPanel.Title, Written(button.transform.Find("Label").GetComponent<Graphic>()));
            button.onClick.Invoke();
            yield return null;
            Assert.IsTrue(HeroDetailPanel.Instance.IsPanelOpen);
            Assert.AreEqual(0f, Time.timeScale);
            Assert.AreEqual(HeroDetailPanel.Title, Said("Title"));
            PropertyInfo hears = typeof(HeroActiveInventoryPanel).GetProperty("HearsEscape", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsFalse((bool)hears.GetValue(HeroActiveInventoryPanel.Instance), "Escape belongs to the page on top");

            Page.Find("Close").GetComponent<Button>().onClick.Invoke();
            Assert.IsFalse(HeroDetailPanel.Instance.IsPanelOpen);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsTrue(HeroActiveInventoryPanel.Instance.IsPanelOpen, "the bag it was opened from stays");
            Assert.IsTrue((bool)hears.GetValue(HeroActiveInventoryPanel.Instance), "and hears Escape again");

            button.onClick.Invoke();
            yield return null;
            HeroInventoryPanelOpenBridge.CloseAll();                                              // what I does while the page is open
            Assert.IsFalse(HeroDetailPanel.Instance.IsPanelOpen);
            Assert.IsFalse(HeroActiveInventoryPanel.Instance.IsPanelOpen);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(MenuPause.Held);
        }

        [UnityTest]
        public IEnumerator Levels_Medals_AndRewards_FollowTheHero_EvenWhileItIsOpen()
        {
            Set(3700, 0, 0, 0);
            HeroDetailPanel.Instance.Open();
            yield return Rest();
            Assert.AreEqual("Lv. 10 / 20", Said("Shelf_FarmingSkill/Level"));
            Assert.AreEqual("medal-2", Page.Find("Medal_FarmingSkill/Setting").GetComponent<Image>().sprite.name);
            Assert.AreEqual("badge-on", Page.Find("Shelf_FarmingSkill/Badge_10/Setting").GetComponent<Image>().sprite.name);
            Assert.AreEqual("badge-off", Page.Find("Shelf_FarmingSkill/Badge_15/Setting").GetComponent<Image>().sprite.name);
            Assert.AreEqual("medal-0", Page.Find("Medal_FishingSkill/Setting").GetComponent<Image>().sprite.name);
            StringAssert.StartsWith("Next, Lv.15", Said("Shelf_FarmingSkill/Note"));

            SkillProgressionSystem.Instance.AddFishingExp(hero, 25000);
            yield return Rest();
            Assert.AreEqual("Lv. 20 / 20", Said("Shelf_FishingSkill/Level"));
            Assert.AreEqual("MAX", Said("Shelf_FishingSkill/Percent"));
            Assert.AreEqual("medal-4", Page.Find("Medal_FishingSkill/Setting").GetComponent<Image>().sprite.name);
            Assert.AreEqual(1f, Page.Find("Shelf_FishingSkill/Flow").GetComponent<Image>().fillAmount);
            Assert.AreEqual("6 of 16 rewards", Said("Count"));
        }

        [UnityTest]
        public IEnumerator PointingAtAReward_TellsWhatItIs()
        {
            Set(0, 0, 0, 0);
            HeroDetailPanel.Instance.Open();
            yield return Rest();
            GameObject badge = Page.Find("Shelf_FarmingSkill/Badge_20/Setting").gameObject;
            ExecuteEvents.Execute(badge, new PointerEventData(EventSystem.current), ExecuteEvents.pointerEnterHandler);
            Assert.AreEqual("Lv.20: Golden Harvest, every harvest x2", Said("Shelf_FarmingSkill/Note"));
            ExecuteEvents.Execute(badge, new PointerEventData(EventSystem.current), ExecuteEvents.pointerExitHandler);
            StringAssert.StartsWith("Next, Lv.5", Said("Shelf_FarmingSkill/Note"));
        }

        [UnityTest]
        public IEnumerator Words_NeverRunOverTheirRoom()
        {
            var bad = new List<string>();
            foreach ((int farm, int fish, int fight, int shop) in new[] { (0, 0, 0, 0), (22000, 24900, 36400, 2790), (99999, 99999, 99999, 99999) })
            {
                Set(farm, fish, fight, shop);
                HeroDetailPanel.Instance.Open();
                yield return Rest();
                Look(bad);
                foreach (HonourPointer reward in Page.GetComponentsInChildren<HonourPointer>())
                {
                    reward.OnPointerEnter(null);
                    Look(bad);
                    reward.OnPointerExit(null);
                }

                HeroDetailPanel.Instance.Close();
            }

            Assert.IsEmpty(bad.Distinct().ToArray(), string.Join("\n", bad.Distinct()));
        }

        /// <summary>The window of a test run is 4:3, narrower than the page was drawn for: the whole page has to be on it, the way out too.</summary>
        [UnityTest]
        public IEnumerator Page_IsWhollyOnTheScreen()
        {
            HeroDetailPanel.Instance.Open();
            yield return Rest();
            yield return null;
            var corners = new Vector3[4];
            Rect screen = Page.GetComponentInParent<Canvas>().pixelRect;
            foreach (string part in new[] { ".", "Close" })
            {
                var room = (RectTransform)(part == "." ? Page : Page.Find(part));
                room.GetWorldCorners(corners);
                Assert.GreaterOrEqual(corners[0].x, screen.xMin, part);
                Assert.GreaterOrEqual(corners[0].y, screen.yMin, part);
                Assert.LessOrEqual(corners[2].x, screen.xMax, part);
                Assert.LessOrEqual(corners[2].y, screen.yMax, part);
            }
        }

        private static void Look(List<string> bad)
        {
            Canvas.ForceUpdateCanvases();
            foreach (Text text in Page.GetComponentsInChildren<Text>())
            {
                Rect room = text.rectTransform.rect;
                bool lines = text.name is "Note" or "HeroExp";
                if (text.preferredHeight > room.height + (lines ? 5f : 8f) || !lines && text.preferredWidth > room.width + 1f)
                    bad.Add($"{text.name}: \"{text.text}\" needs {text.preferredWidth:0} x {text.preferredHeight:0} of {room.width:0} x {room.height:0}");
            }
        }
    }
}
#endif
