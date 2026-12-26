#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The light and the tune of a new level in the game itself: when they come, for whom, and that nothing of them stays (owner, 2026-12-26).</summary>
    public sealed class LevelUpShowPlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private const string Merchant = "HR000";

        private readonly List<string> heard = new();
        private readonly List<GameObject> made = new();
        private string stored;
        private int trade;
        private (string who, int hero, int farm, int fish) had;
        private float normal;

        private static GameObject Light => GameObject.Find(LevelUpShow.LightName);
        private static GameObject Hero => PlayerStats.Instance.gameObject;
        private static WorldArtSkin Figure => WorldArtSkin.Of(Hero);
        private static float Age => (float)typeof(LevelUpShow).GetField("age", Any).GetValue(Object.FindFirstObjectByType<LevelUpShow>());
        private static SpriteRenderer Part(string name) => Light.transform.Find(name).GetComponent<SpriteRenderer>();
        private string Log => string.Join(" ", heard);
        private int Times(string id) => heard.Count(one => one == id);

        private static IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++) yield return null;
        }

        private static IEnumerator Until(System.Func<bool> what, int frames = 300)
        {
            for (int i = 0; i < frames && !what(); i++) yield return null;
        }

        private static IEnumerator Go(string scene)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode($"Assets/Scenes/{scene}.unity", new LoadSceneParameters(LoadSceneMode.Single));
        }

        [UnitySetUp]
        public IEnumerator Open()
        {
            LogAssert.ignoreFailingMessages = true;
            normal = Time.captureDeltaTime;
            ForgetMessages();                               // an earlier test may have left some that come one after the other
            BossVictoryPanel.Hide();                        // it lies over everything until somebody presses Continue
            DailySummaryPanelVisibilityBridge.SetOpen(false);
            stored = PlayerPrefs.HasKey(MerchantProgressionSaveBridge.PlayerPrefsKey) ? PlayerPrefs.GetString(MerchantProgressionSaveBridge.PlayerPrefsKey) : null;
            yield return Go("Main");
            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingTitleScreenModal.Hide();
            yield return Frames(30);
            foreach (PixelUiDrag window in PixelUiDrag.Open.ToArray()) if (SoundHands_IsSeen(window)) TestContext.Progress.WriteLine("open from the start: " + window.name);
            had = (HeroUnlockStateSystem.Instance.ActiveHeroId, HeroProgressionSystem.Instance.GetTotalExp(Merchant), SkillProgressionSystem.Instance.GetFarmingTotalExp(Merchant), SkillProgressionSystem.Instance.GetFishingTotalExp(Merchant));
            trade = MerchantProgressionSystem.Instance.GetTotalExp();
            HeroUnlockStateSystem.Instance.ApplyUnlockedHeroIds(HeroUnlockStateSystem.Instance.CaptureUnlockedHeroIds().Append(Merchant).Distinct(), Merchant);
            Level(LevelKind.Hero, 1);
            Level(LevelKind.Farming, 1);
            Level(LevelKind.Fishing, 1);
            Level(LevelKind.Merchant, 1);
            SoundHost.EndPiece(0f);
            Time.captureDeltaTime = 1f / 60f;
            yield return Until(() => !LevelUpShow.On && LevelUpShow.Waiting == 0);
            yield return new WaitForSecondsRealtime(.8f);   // whoever has just arrived is given a moment
            ForgetMessages();
            heard.Clear();
            SoundHost.Sounded += heard.Add;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            SoundHost.Sounded -= heard.Add;
            ItemDetailPanelOpenBridge.Close();
            Time.captureDeltaTime = normal;
            foreach (GameObject one in made) if (one) Object.Destroy(one);
            made.Clear();
            HeroProgressionSystem.Instance.SetTotalExp(Merchant, had.hero);
            SkillProgressionSystem.Instance.SetFarmingTotalExp(Merchant, had.farm);
            SkillProgressionSystem.Instance.SetFishingTotalExp(Merchant, had.fish);
            MerchantProgressionSystem.Instance.SetTotalExp(trade);
            if (stored == null) PlayerPrefs.DeleteKey(MerchantProgressionSaveBridge.PlayerPrefsKey);
            else PlayerPrefs.SetString(MerchantProgressionSaveBridge.PlayerPrefsKey, stored);
            PlayerPrefs.Save();
            if (!string.IsNullOrEmpty(had.who)) HeroUnlockStateSystem.Instance.SetActiveHero(had.who);
            var show = Object.FindFirstObjectByType<LevelUpShow>();
            ((IDictionary)typeof(LevelUpShow).GetField("news", Any).GetValue(show)).Clear();
            typeof(LevelUpShow).GetMethod("Leave", Any).Invoke(show, null);
            SoundHost.EndPiece(0f);
            OnboardingSaveBridge.ResetForTests();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheLight"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static void ForgetMessages()
        {
            ((IList)typeof(ToastQueueManager).GetField("s_pending", Any).GetValue(null)).Clear();
            typeof(ToastQueueManager).GetMethod("CancelCurrentDisplay", Any).Invoke(null, new object[] { false });
        }

        private static bool SoundHands_IsSeen(PixelUiDrag window) => (bool)typeof(SoundHost).Assembly.GetType("FantasyMerchant.Sounds.SoundHands").GetMethod("IsSeen", Any).Invoke(null, new object[] { window });

        /// <summary>Experience for just this level, as the game's own systems take it.</summary>
        private static void Level(LevelKind kind, int level)
        {
            int[] steps = kind switch
            {
                LevelKind.Hero => HeroProgressionDataCatalog.HeroProgression.levelThresholds,
                LevelKind.Merchant => null,
                LevelKind.Fishing => SkillProgressionRules.GetLevelThresholds(SkillTrack.Fishing),
                _ => SkillProgressionRules.GetLevelThresholds(SkillTrack.Farming),
            };
            int exp = 0;
            if (kind == LevelKind.Merchant) exp = MerchantProgressionRules.GetMinTotalExpForLevel(level);
            else while (Of(kind, exp) < level) exp = steps.Where(s => s > exp).DefaultIfEmpty(exp + 1).Min();
            if (kind == LevelKind.Hero) HeroProgressionSystem.Instance.SetTotalExp(Merchant, exp);
            if (kind == LevelKind.Merchant) MerchantProgressionSystem.Instance.SetTotalExp(exp);
            if (kind == LevelKind.Farming) SkillProgressionSystem.Instance.SetFarmingTotalExp(Merchant, exp);
            if (kind == LevelKind.Fishing) SkillProgressionSystem.Instance.SetFishingTotalExp(Merchant, exp);
        }

        private static int Of(LevelKind kind, int exp) => kind == LevelKind.Hero ? HeroProgressionRules.GetLevelFromTotalExp(exp) : SkillProgressionRules.GetLevel(kind == LevelKind.Fishing ? SkillTrack.Fishing : SkillTrack.Farming, exp);

        // ---- how it goes ----------------------------------------------------------------------------------------------------------------------------
        [UnityTest]
        public IEnumerator ANewLevel_ShinesRoundTheHero_IsHeardOnce_AndLeavesNothing()
        {
            Level(LevelKind.Hero, 2);
            yield return Frames(3);
            Assert.IsTrue(LevelUpShow.On, "There is no light.");
            Assert.AreEqual(Merchant, LevelUpShow.Dye);
            Assert.AreEqual("LEVEL UP!\nLV. 2", LevelUpShow.Lines);
            Assert.IsTrue(Part("Seal").enabled);
            Assert.IsFalse(Part("Star").enabled, "The star comes with the chord.");

            yield return Until(() => Age > LevelUpRules.GreatBeat + .6f);
            Assert.IsTrue(Part("Star").enabled && Part("Tube").enabled);
            Assert.IsTrue(Figure.TryGetComponent<WorldArms>(out var arms) && arms.Busy, "Nobody raises their arms.");
            Assert.That(Light.transform.Find("Words").GetComponentsInChildren<SpriteRenderer>().Count(letter => letter.enabled), Is.EqualTo("LEVELUP!LV.2".Length));

            Hero.transform.position += new Vector3(1.5f, 0f);
            yield return Frames(3);
            Assert.Less(((Vector2)Light.transform.position - (Vector2)Figure.Picture.transform.position).magnitude, .02f, "The light stays behind.");

            yield return Until(() => !LevelUpShow.On);
            yield return Frames(2);
            Assert.IsNull(Light, "Something of it stays.");
            Assert.AreEqual(1, Times("levelup"), Log);
            Assert.AreEqual(1, Times("shine"), Log);
            Assert.AreEqual(0, Times("note"), "The message needs no tone of its own: " + Log);
        }

        [UnityTest]
        public IEnumerator TradeAndSkills_ShineInTheirOwnWay()
        {
            foreach ((LevelKind kind, int level, string dye, string lines, string tune, string noise, string star) in new[]
            {
                (LevelKind.Merchant, 3, Merchant, "LEVEL UP!\nMERCHANT LV. 3", "levelup", "coins_in", "lv_purse"),
                (LevelKind.Farming, 4, "farm", "FARMING LV. 4", "skillup", "twinkle", null),
                (LevelKind.Fishing, 20, "fish", "FISHING LV. 20 MAX", "skillup", "twinkle", null),
            })
            {
                heard.Clear();
                Level(kind, level);
                yield return Until(() => LevelUpShow.On);
                Assert.AreEqual(dye, LevelUpShow.Dye);
                Assert.AreEqual(lines, LevelUpShow.Lines);
                yield return Until(() => Age > .7f);
                Assert.AreEqual(1, Times(tune), Log);
                Assert.AreEqual(1, Times(noise), Log);
                Assert.AreEqual(star != null, (bool)Light.transform.Find("Star"));
                if (star != null) Assert.That(Part("Star").sprite, Is.EqualTo(WorldArt.Get(star)));
                yield return Until(() => !LevelUpShow.On);
            }
        }

        [UnityTest]
        public IEnumerator WhatGoesUpTogether_SharesOneLight()
        {
            Level(LevelKind.Fishing, 2);
            Level(LevelKind.Hero, 2);
            Level(LevelKind.Hero, 3);                       // a boss gives for itself and for the floor
            Level(LevelKind.Merchant, 2);
            yield return Until(() => LevelUpShow.On);
            Assert.AreEqual("LEVEL UP!\nLV. 3\nMERCHANT LV. 2\nFISHING LV. 2", LevelUpShow.Lines);
            Assert.AreEqual(0, LevelUpShow.Waiting);
            yield return Until(() => !LevelUpShow.On);
            yield return Frames(60);
            Assert.IsFalse(LevelUpShow.On);
            Assert.AreEqual(1, Times("levelup"), Log);
            Assert.AreEqual(0, Times("skillup"), Log);
        }

        [UnityTest]
        public IEnumerator TheWords_AreSeenWhole_BesideTheMessage_OnEveryScreen()
        {
            Camera eye = Camera.main;
            float usual = eye.orthographicSize;
            try
            {
                foreach ((float size, float aspect) in new[] { (8f, 1.78f), (5f, 1.78f), (5f, 1.91f), (5f, 2.2f), (5f, 3f), (8f, 3f) })
                {
                    string where = $"half height {size}, aspect {aspect}: ";
                    Level(LevelKind.Hero, 1);
                    Level(LevelKind.Hero, 2);
                    yield return Until(() => LevelUpShow.On);
                    while (Age < LevelUpRules.GreatBeat + 1.2f)
                    {
                        (eye.orthographicSize, eye.aspect) = (size, aspect);   // after the camera has gone where it wants
                        yield return null;
                    }
                    Vector2 middle = eye.transform.position, half = new(size * aspect, size);
                    float message = middle.y + size - 2f * half.x * LevelUpRules.MessageEnds;
                    foreach (SpriteRenderer letter in Light.transform.Find("Words").GetComponentsInChildren<SpriteRenderer>())
                    {
                        Bounds one = letter.bounds;
                        Assert.IsTrue(letter.enabled, where + letter.name);
                        Assert.LessOrEqual(one.max.y, message + .02f, where + letter.name + " lies under the message.");
                        Assert.GreaterOrEqual(one.min.y, middle.y - size, where + letter.name + " is cut off below.");
                        Assert.That(Mathf.Abs(one.center.x - middle.x) + one.extents.x, Is.LessThan(half.x), where + letter.name + " is cut off at the side.");
                        Assert.IsFalse(one.Intersects(Part("Star").bounds), where + letter.name + " covers the star.");
                    }
                    yield return Until(() => !LevelUpShow.On);
                }
            }
            finally
            {
                eye.ResetAspect();
                eye.orthographicSize = usual;
            }
        }

        [UnityTest]
        public IEnumerator TheMessage_IsWhereTheWordsThinkItIs()
        {
            Level(LevelKind.Hero, 2);
            yield return Until(() => LevelUpShow.On);
            yield return Until(() => ToastQueueManager.IsDisplaying);
            yield return null;
            var box = Object.FindFirstObjectByType<ToastQueueDisplayBridge>().transform.Find("ToastQueueCanvas/Panel") as RectTransform;
            var corners = new Vector3[4];
            box.GetWorldCorners(corners);
            Assert.AreEqual(Screen.height - LevelUpRules.MessageEnds * Screen.width, corners[0].y, 1f);
            Assert.AreEqual((.5f - LevelUpRules.MessageHalf) * Screen.width, corners[0].x, 1f);
        }

        // ---- when it comes --------------------------------------------------------------------------------------------------------------------------
        [UnityTest]
        public IEnumerator BehindAWindow_ItWaitsUntilTheHeroCanBeSeen()
        {
            ItemDetailPanelOpenBridge.Show("Hoe", 1);
            yield return Frames(30);
            Level(LevelKind.Merchant, 2);
            yield return Frames(60);
            Assert.IsFalse(LevelUpShow.On, "It shines behind the window.");
            Assert.AreEqual(1, LevelUpShow.Waiting);
            Assert.AreEqual(0, Times("levelup"), Log);
            Assert.AreEqual(1, Times("note"), "The message comes without a tone: " + Log);
            ItemDetailPanelOpenBridge.Close();
            yield return Until(() => LevelUpShow.On, 60);
            Assert.IsTrue(LevelUpShow.On, "It has been forgotten.");
            Assert.AreEqual(1, Times("levelup"), Log);
        }

        [UnityTest]
        public IEnumerator AfterTheEscMenu_ItComesAsBefore()
        {
            PauseMenuSetup.Open();
            yield return Frames(30);
            Level(LevelKind.Merchant, 2);
            yield return Frames(30);
            Assert.IsFalse(LevelUpShow.On, "It shines behind the menu.");
            GameObject.Find(nameof(PauseMenuSetup)).GetComponentsInChildren<UnityEngine.UI.Button>().Single(b => b.name == "ResumeButton").onClick.Invoke();
            yield return Until(() => LevelUpShow.On, 60);
            Assert.IsTrue(LevelUpShow.On, "Whoever has once looked into the menu sees no light any more.");
        }

        [UnityTest]
        public IEnumerator AMessageThatHadToWaitForOthers_HasNoToneAfterTheLight()
        {
            string told = null;
            void See(ToastQueueEntry entry) => told = entry.Message;
            ToastQueueManager.OnShowRequested += See;
            try
            {
                ToastQueueManager.Enqueue(ToastQueuePriority.P2_Medium, "Something else", durationOverrideSeconds: 2f);
                yield return new WaitForSecondsRealtime(.3f);
                Assert.AreEqual(1, Times("note"), "Another message has a tone: " + Log);
                Level(LevelKind.Hero, 2);
                yield return Until(() => LevelUpShow.On);
                Assert.IsTrue(LevelUpShow.On, "There is no light.");
                Assert.AreEqual("Something else", told, "The message of the level waits for the other one.");
                for (float end = Time.realtimeSinceStartup + 10f; told == "Something else" && Time.realtimeSinceStartup < end;) yield return null;
                StringAssert.Contains("Lv.2", told);
                yield return new WaitForSecondsRealtime(.6f);
            }
            finally
            {
                ToastQueueManager.OnShowRequested -= See;
            }
            Assert.AreEqual(1, Times("levelup"), Log);
            Assert.AreEqual(1, Times("note"), "The level is told a second time: " + Log);
        }

        [UnityTest]
        public IEnumerator DuringTheNight_ItWaitsForTheMorning()
        {
            DailySummaryPanelVisibilityBridge.SetOpen(true);
            Level(LevelKind.Merchant, 2);
            yield return Frames(90);
            Assert.IsFalse(LevelUpShow.On);
            DailySummaryPanelVisibilityBridge.SetOpen(false);
            yield return Until(() => LevelUpShow.On, 900);
            Assert.IsTrue(LevelUpShow.On, "It has been slept away.");
        }

        [UnityTest]
        public IEnumerator WhoeverLeavesBeforeTheChord_SeesItOnTheOtherSide_AndNobodySeesItTwice()
        {
            Level(LevelKind.Hero, 2);
            yield return Until(() => LevelUpShow.On);
            yield return Go("LakeZone");
            Assert.IsFalse(LevelUpShow.On, "It came along through the gate.");
            Assert.AreEqual(1, LevelUpShow.Waiting);
            yield return Until(() => LevelUpShow.On, 900);
            Assert.IsTrue(LevelUpShow.On, "It was lost on the way.");
            yield return Until(() => Age > LevelUpRules.GreatBeat + .1f);
            yield return Go("Main");
            Assert.AreEqual(0, LevelUpShow.Waiting);
            yield return Frames(90);
            Assert.IsFalse(LevelUpShow.On, "It is shown twice.");
        }

        [UnityTest]
        public IEnumerator WhatComesOutOfASave_IsNoNews()
        {
            PlayerPrefs.SetString(MerchantProgressionSaveBridge.PlayerPrefsKey, "{\"totalExp\":" + MerchantProgressionRules.GetMinTotalExpForLevel(5) + "}");
            Assert.IsTrue(MerchantProgressionSaveBridge.TryApplySaved());
            Assert.AreEqual(5, MerchantProgressionSystem.Instance.GetLevel());
            Assert.AreEqual(0, LevelUpShow.Waiting);
            yield return Frames(10);
            Assert.IsFalse(LevelUpShow.On);
            MerchantProgressionSystem.Instance.SetTotalExp(MerchantProgressionRules.GetMinTotalExpForLevel(6));
            yield return Frames(3);
            Assert.IsTrue(LevelUpShow.On, "The next one is news again.");
        }

        [UnityTest]
        public IEnumerator NearAFoe_TheArmsStayFree()
        {
            var foe = Object.Instantiate(Resources.Load<GameObject>("Prefabs/Enemies/BasicEnemy"), Hero.transform.position + Vector3.right * 4f, Quaternion.identity);
            made.Add(foe);
            foe.GetComponent<SimpleEnemy>().ApplySpawnTableMonsterType("MS002");
            foe.GetComponent<SimpleEnemy>().enabled = false;
            if (foe.TryGetComponent(out EnemyChaseAI legs)) legs.enabled = false;
            Level(LevelKind.Hero, 2);
            yield return Until(() => LevelUpShow.On);
            yield return Until(() => Age > LevelUpRules.GreatBeat + .2f);
            Assert.IsTrue(Part("Star").enabled, "The star goes up all the same.");
            Assert.IsFalse(Figure.TryGetComponent<WorldArms>(out var arms) && arms.Busy, "Whoever holds up a star cannot strike.");
        }
    }
}
#endif
