#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Combat;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.NPC;
using FantasyMerchant.Player;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// What is done in the game is heard, and in the right moment (owner, 2026-12-26): blows, roars, words in windows, buttons, gold, work and the
    /// scenes that are played over the game.
    /// </summary>
    public sealed class SoundDeedsPlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        private readonly List<string> heard = new();
        private readonly List<GameObject> made = new();
        private static bool went;

        [UnitySetUp]
        public IEnumerator Listen()
        {
            LogAssert.ignoreFailingMessages = true;
            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            heard.Clear();
            SoundHost.Sounded += heard.Add;
            went = false;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            SoundHost.Sounded -= heard.Add;
            Time.timeScale = 1f;
            if (DeathPenaltyHandler.IsDeathFlowActive) DeathPenaltyHandler.ResetFlowForTests(); // whoever has fallen gets up again
            BossVictoryPanel.Hide();                        // it lies over everything until somebody presses Continue
            DailySummaryPanelVisibilityBridge.SetOpen(false);
            foreach (GameObject one in made) if (one) Object.DestroyImmediate(one);
            made.Clear();
            foreach (MonoBehaviour scene in new MonoBehaviour[] { Object.FindFirstObjectByType<BossIntroScene>(), Object.FindFirstObjectByType<WeddingScene>(), Object.FindFirstObjectByType<SummonScene>() })
                if (scene) Object.DestroyImmediate(scene.gameObject);
            SoundHost.EndPiece(0f);
            OnboardingSaveBridge.ResetForTests();
            if (!went) yield break;                         // the scene the tests are run from must stay
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheNoise" + Time.frameCount));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static IEnumerator Go(string scene)
        {
            went = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode($"Assets/Scenes/{scene}.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingTitleScreenModal.Hide();
            for (int i = 0; i < 12; i++) yield return null;
        }

        private static IEnumerator Until(System.Func<bool> what, float seconds)
        {
            for (float end = Time.realtimeSinceStartup + seconds; !what() && Time.realtimeSinceStartup < end;) yield return null;
        }

        private string Log => string.Join(" ", heard);

        private void InOrder(params string[] ids)
        {
            int last = -1;
            foreach (string id in ids)
            {
                int at = heard.FindIndex(last + 1, one => one == id);
                Assert.GreaterOrEqual(at, 0, $"{id} is not heard, or too early: {Log}");
                last = at;
            }
        }

        // ---- fights --------------------------------------------------------------------------------------------------------------------------------
        private static PlayerStats Hero => PlayerStats.Instance;

        private SimpleEnemy Foe(string id, DungeonFloorBoss boss)
        {
            foreach (SimpleEnemy one in Object.FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None)) one.gameObject.SetActive(false);
            GameObject go = Object.Instantiate(Resources.Load<GameObject>("Prefabs/Enemies/BasicEnemy"), Hero.transform.position + Vector3.right * .9f, Quaternion.identity);
            made.Add(go);
            var enemy = go.GetComponent<SimpleEnemy>();
            if (boss != null)
            {
                enemy.BecomeFloorBoss(boss);
                BossMeeting.Await(go, boss.Id, boss.Name);              // as MonsterSpawner does it
            }
            else
            {
                enemy.ApplySpawnTableMonsterType(id);
                WorldArtDresser.Dress(go.GetComponent<SpriteRenderer>());
            }
            if (go.TryGetComponent(out EnemyChaseAI legs)) legs.enabled = false;
            Physics2D.SyncTransforms();
            return enemy;
        }

        private static void Blow()
        {
            var control = Hero.GetComponent<PlayerController>();
            typeof(PlayerController).GetField("nextSwing", Any).SetValue(control, 0f);
            typeof(PlayerController).GetMethod("TryAttack", Any).Invoke(control, null);
        }

        private static void Hp(SimpleEnemy foe, float hp)
        {
            typeof(SimpleEnemy).GetField("arriving", Any).SetValue(foe, 0f);
            typeof(SimpleEnemy).GetField("currentHp", Any).SetValue(foe, hp);
        }

        [UnityTest]
        public IEnumerator ABlow_IsHeardWithTheWeapon_ThenWhereItLands_ThenTheMonsterCries()
        {
            yield return Go("Dungeon");
            SimpleEnemy foe = Foe("MS002", null);
            yield return new WaitForFixedUpdate();
            foe.enabled = false;
            Hp(foe, 100000f);
            heard.Clear();
            Blow();
            Assert.Less(foe.RemainingHp, 100000f, "the blow has missed");
            Assert.IsFalse(heard.Contains("ouch_MS002"), "it cries before the weapon has moved");
            yield return Until(() => heard.Contains("ouch_MS002"), 3f);
            InOrder("swing_HR000", "hit_HR000", "ouch_MS002");
            Assert.IsFalse(heard.Contains("hurt"), "that was the hero's own voice");

            Hp(foe, .5f);
            heard.Clear();
            Blow();
            yield return Until(() => heard.Contains("puff"), 3f);
            InOrder("swing_HR000", "hit_HR000", "gone_MS002");
            Assert.IsTrue(heard.Contains("puff"), Log);
        }

        [UnityTest]
        public IEnumerator AfterASlowFrame_TheBlowIsHeardFirst_AndThenTheCry()
        {
            yield return null;
            heard.Clear();
            SoundDeeds.Beaten("mob_MS002", Vector2.zero);               // told in this order by the pictures
            SoundDeeds.Blow("HR000", false, Vector2.zero, Vector2.right, true, .05f, .1f);
            System.Threading.Thread.Sleep(400);                         // the machine is busy with something else, and all of it is late
            yield return Until(() => heard.Contains("puff"), 2f);
            InOrder("swing_HR000", "hit_HR000", "gone_MS002", "puff");
        }

        [UnityTest]
        public IEnumerator ABoss_ComesWithMusic_Roars_IsFoughtToItsTune_AndFalls()
        {
            yield return Go("Dungeon");
            SimpleEnemy foe = Foe(null, DungeonFloorBosses.For(1));
            yield return Until(() => heard.Contains("opening"), 6f);
            Assert.IsTrue(BossIntroScene.IsVisible, "the boss was not shown");
            InOrder("roar_SLIME_KING", "opening");                      // the first roar was when it came out of the ground
            heard.Clear();
            yield return Until(() => heard.Contains("roar_SLIME_KING"), 4f);
            Assert.That(BossIntroScene.Age, Is.InRange(BossIntroRules.RoarAt, BossIntroRules.RoarAt + .35f), "it roars before it opens its mouth, or long after");
            Assert.IsNull(SoundHost.Tune, "the floor's tune goes on under the opening");
            yield return Until(() => !BossIntroScene.IsVisible, 8f);
            Assert.IsFalse(BossIntroScene.IsVisible);
            yield return Until(() => SoundHost.Tune == "boss", 3f);
            Assert.AreEqual("boss", SoundHost.Tune);

            yield return new WaitForSeconds(.3f);
            Hp(foe, .5f);
            heard.Clear();
            Blow();
            yield return Until(() => heard.Contains("victory"), 5f);
            InOrder("hit_HR000", "ouch_boss", "victory");
            Assert.IsTrue(heard.Contains("roar_SLIME_KING"), "its last roar is missing: " + Log);
            yield return Until(() => SoundHost.Tune == "dungeon_1", 4f);
            Assert.AreEqual("dungeon_1", SoundHost.Tune, "the fight is over");
        }

        [UnityTest]
        public IEnumerator TheHero_IsHurt_AndFalls()
        {
            yield return Go("Main");
            heard.Clear();
            Hero.TakeDamage(1);
            yield return Until(() => heard.Contains("hurt"), 2f);
            Assert.IsTrue(heard.Contains("hurt"), Log);
            Assert.IsFalse(heard.Contains("faint"), Log);
            Hero.TakeDamage(1000000);
            yield return Until(() => heard.Contains("faint"), 3f);
            Assert.AreEqual(1, heard.Count(id => id == "faint"), Log);
        }

        // ---- words in windows ----------------------------------------------------------------------------------------------------------------------
        [UnityTest]
        public IEnumerator WordsInAWindow_ComeLetterByLetter_LikeOnAnOldHandheld()
        {
            const string line = "Good morning! The bread is still warm, and somebody has left you a letter.";
            yield return Go("Main");
            Assert.IsTrue(DialoguePanel.Instance, "nobody can speak here");
            heard.Clear();
            DialoguePanel.Instance.ShowDialogue("Puri", line);
            var spoken = DialoguePanel.Instance.GetComponentInChildren<SpokenWords>();
            Assert.IsTrue(spoken, "the words are there at once and without a sound");
            Component label = spoken.GetComponent("TextMeshProUGUI");
            object Its(string what) => label.GetType().GetProperty(what)!.GetValue(label);
            Assert.AreEqual(line, Its("text"), "whoever reads the window finds half a sentence");
            yield return Until(() => spoken.Letters > 10, 3f);
            Assert.That(spoken.Letters, Is.InRange(11, line.Length - 10));
            Assert.AreEqual(spoken.Letters, Its("maxVisibleCharacters"));
            int before = heard.Count(id => id == "blip");
            Assert.Greater(before, 2, Log);
            yield return Until(() => !spoken.Speaks, 5f);
            Assert.IsFalse(spoken.Speaks, "it never ends");
            Assert.GreaterOrEqual((int)Its("maxVisibleCharacters"), line.Length);
            Assert.Greater(heard.Count(id => id == "blip"), before);

            DialoguePanel.Instance.ShowDialogue("Puri", line);
            yield return null;
            DialoguePanel.Instance.Close();
            Assert.IsFalse(spoken.Speaks, "a window that is shut goes on speaking");
        }

        [UnityTest]
        public IEnumerator TheMoneyLender_SpeaksDeepDown_InEveryWindowOfHis()
        {
            yield return Go("Main");
            void Debt()                                                         // it only opens for somebody who owes; here nobody does
            {
                object panel = typeof(LoanSharkApeDebtRepayPanel).GetMethod("EnsureInstance", Any).Invoke(null, null);
                typeof(LoanSharkApeDebtRepayPanel).GetMethod("Present", Any).Invoke(panel, new object[] { 9405 });
            }

            foreach (var (name, show, hide) in new (string, System.Action, System.Action)[]
            {
                ("an offer", () => LoanSharkApeBorrowOfferPanel.Show(10000), LoanSharkApeBorrowOfferPanel.HidePanel),
                ("the debt", Debt, LoanSharkApeDebtRepayPanel.HidePanel),
                ("not today", () => LoanSharkApeBorrowTomorrowPanel.Show(.5f), null),
                ("he laughs", () => LoanSharkApeBorrowLaughPanel.Show(.5f), null),
            })
            {
                heard.Clear();
                show();
                yield return Until(() => heard.Count(id => id == "blip") > 2, 3f);
                SpokenWords spoken = Object.FindObjectsByType<SpokenWords>(FindObjectsSortMode.None).FirstOrDefault(one => one.Speaks);
                Assert.IsTrue(spoken, $"{name}: nothing is said, {Log}");
                Assert.AreEqual(SpokenWords.Tone(SpokenWords.Ape), typeof(SpokenWords).GetField("voice", Any).GetValue(spoken), name);
                hide?.Invoke();
                yield return Until(() => !spoken.isActiveAndEnabled, 2f);
                Assert.IsFalse(spoken.isActiveAndEnabled, $"{name}: the window stays");
            }
        }

        [Test]
        public void ThePlainKindOfText_IsHiddenLetterByLetterToo([Values(1, 2)] int rows)
        {
            var go = new GameObject("Words", typeof(RectTransform), typeof(CanvasRenderer));
            made.Add(go);
            var text = go.AddComponent<Text>();
            text.text = "one two three";                                    // eleven letters are drawn, the spaces are not
            SpokenWords.Say(text, "Kappa");
            var spoken = go.GetComponent<SpokenWords>();
            for (int shown = 0; shown <= text.text.Length; shown += 4)
            {
                typeof(SpokenWords).GetField("shown", Any).SetValue(spoken, shown);
                using var mesh = new VertexHelper();
                for (int i = 0; i < 11 * rows; i++) mesh.AddUIVertexQuad(Enumerable.Repeat(new UIVertex { color = Color.white }, 4).ToArray());
                spoken.ModifyMesh(mesh);
                int letters = text.text.Take(shown).Count(c => c != ' '), seen = 0;
                UIVertex v = default;
                for (int i = 0; i < mesh.currentVertCount; i++)
                {
                    mesh.PopulateUIVertex(ref v, i);
                    if (v.color.a > 0) seen++;
                }
                Assert.AreEqual(letters * 4 * rows, seen, $"{shown} of {text.text.Length}");
            }
        }

        // ---- hands and windows -----------------------------------------------------------------------------------------------------------------------
        [UnityTest]
        public IEnumerator AButton_AndAWindow_AreHeard()
        {
            yield return Go("Main");
            yield return new WaitForSecondsRealtime(.3f);
            var over = new GameObject("Over", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            made.Add(over);
            var canvas = over.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32760;
            Image frame = PixelUi.Frame(over.transform, "Page", PixelUi.Skin.Window);
            frame.rectTransform.anchorMin = frame.rectTransform.anchorMax = new Vector2(.5f, .5f);
            frame.rectTransform.sizeDelta = new Vector2(300f, 200f);
            PixelUiDrag.Hang(frame);
            Button button = PixelUi.Press(frame.transform, "Go", "Go", PixelUi.Skin.Wood);
            ((RectTransform)button.transform).sizeDelta = new Vector2(160f, 60f);
            yield return Until(() => heard.Contains("window_open"), 2f);
            Assert.AreEqual(1, heard.Count(id => id == "window_open"), Log);

            object hands = typeof(SoundHost).GetField("hands", Any).GetValue(Object.FindFirstObjectByType<SoundHost>());
            MethodInfo under = hands.GetType().GetMethod("Under", Any);
            yield return null;
            Assert.IsTrue(EventSystem.current);
            Vector2 middle = RectTransformUtility.WorldToScreenPoint(null, button.GetComponent<RectTransform>().TransformPoint(button.GetComponent<RectTransform>().rect.center));
            Assert.AreEqual("press", under.Invoke(hands, new object[] { middle }), Pile(middle));
            button.interactable = false;
            Assert.AreEqual("deny", under.Invoke(hands, new object[] { middle }), Pile(middle));

            frame.gameObject.SetActive(false);
            yield return Until(() => heard.Contains("window_close"), 2f);
            Assert.AreEqual(1, heard.Count(id => id == "window_close"), Log);
        }

        // What lies at this spot of the screen, the uppermost first.
        private static string Pile(Vector2 at)
        {
            var under = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = at }, under);
            return $"{at} of {Screen.width}x{Screen.height}: " + string.Join(" < ", under.Select(one =>
                $"{one.gameObject.name} in {one.gameObject.transform.root.name}/{one.gameObject.GetComponentInParent<Canvas>()?.rootCanvas.name} {one.sortingOrder}"));
        }

        /// <summary>Whoever only walks into a place hears nothing but the door, the place and what lives there.</summary>
        [UnityTest]
        [Timeout(240000)]
        public IEnumerator ArrivingSomewhere_MakesNoNoiseOfItsOwn()
        {
            string[] never = { "window_open", "window_close", "press", "deny", "coins_in", "coins_out", "sold", "set_down", "hammer", "alarm", "swap", "anvil", "gate" };
            foreach (var (scene, way) in new[] { ("Main", null), ("CityIndoor", "warp"), ("ShopInterior_Seed", "shop_bell"), ("CityIndoor", "door"), ("ForestZone", "warp"), ("Dungeon", "warp") })
            {
                heard.Clear();
                yield return Go(scene);
                yield return new WaitForSecondsRealtime(1.8f);
                if (way != null) Assert.AreEqual(1, heard.Count(id => id == way), $"{scene}: {Log}");
                foreach (string id in never) Assert.IsFalse(heard.Contains(id), $"{scene}: {Log}");
            }
        }

        // ---- gold, bed, work, water ------------------------------------------------------------------------------------------------------------------
        [UnityTest]
        public IEnumerator Gold_IsHeard()
        {
            yield return Go("Main");
            var ledger = Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include); // some tests before this one clear Instance
            var tell = (System.Action<int>)typeof(LedgerSystem).GetField(nameof(LedgerSystem.OnBalanceChanged), Any).GetValue(null);
            int now = ledger.GetBalance();
            tell(now);                                                          // the tests before this one had a purse of their own
            yield return new WaitForSecondsRealtime(1.7f);
            heard.Clear();
            tell(now);                                                          // only told, nothing is paid
            tell(now + 20);
            tell(now + 5000);
            tell(now + 4990);
            Assert.AreEqual("coins_in sold coins_out", Log);
            tell(now);

            OnboardingSaveBridge.ResetForTests();
            OnboardingTitleScreenModal.Show();                                  // where a save is put back: that is no trade
            Assert.IsTrue(OnboardingTitleScreenModal.IsVisible);
            yield return null;
            yield return null;
            heard.Clear();
            tell(now + 5000);
            OnboardingTitleScreenModal.Hide();
            tell(now);
            yield return null;
            Assert.IsFalse(heard.Any(id => id is "sold" or "coins_in" or "coins_out"), Log);
        }

        [UnityTest]
        public IEnumerator ANewPartOfTheGame_IsCelebrated()
        {
            yield return Go("Main");
            heard.Clear();
            PhaseUnlockPopup.Show(Core.GamePhase.Phase2);
            Assert.IsTrue(PhaseUnlockPopup.IsVisible);
            yield return Until(() => heard.Contains("levelup"), 1f);
            PhaseUnlockPopup.Hide();
            Assert.AreEqual(1, heard.Count(id => id == "levelup"), Log);
        }

        [UnityTest]
        public IEnumerator TheHero_IsHeardWalking_FootByFoot()
        {
            yield return Go("Main");
            Transform hero = PlayerStats.Instance.transform;
            WorldArtSkin skin = WorldArtSkin.Of(hero.gameObject);
            hero.position = new Vector3(6.5f, .4f, hero.position.z);            // on the road past the house
            yield return new WaitForSeconds(.3f);
            var feet = new List<(string Ground, int Picture)>();
            void Listen(string id) { if (id.StartsWith("step_")) feet.Add((id, skin.Frame)); }
            SoundHost.Sounded += Listen;
            float usual = Time.captureDeltaTime;
            try
            {
                Time.captureDeltaTime = 1f / 120f;                              // every picture of the walk is seen, whatever else the machine has to do
                for (float end = Time.time + 2f; Time.time < end;)
                {
                    hero.position += Vector3.left * (4f * Time.deltaTime);
                    yield return null;
                }
                Time.captureDeltaTime = usual;
                int steps = feet.Count;
                Assert.That(steps, Is.InRange(6, 11), "a walk has a little more than two rounds in a second");
                Assert.IsTrue(feet.All(foot => foot.Ground == SoundSteps.Stone), string.Join(" ", feet));
                Assert.IsTrue(feet.All(foot => foot.Picture is SoundSteps.NearFoot or SoundSteps.FarFoot), string.Join(" ", feet));
                for (int i = 1; i < steps; i++) Assert.AreNotEqual(feet[i - 1].Picture, feet[i].Picture, "one foot after the other");
                yield return new WaitForSeconds(.6f);
                Assert.AreEqual(steps, feet.Count, "whoever stands is quiet");
                for (int i = 0; i < 6; i++)
                {
                    hero.position += Vector3.right * (i % 2 == 0 ? 6f : -6f);   // as through a gate
                    yield return null;
                    System.Threading.Thread.Sleep(120);                         // while the new place is still being put up
                    yield return null;
                }
                Assert.AreEqual(steps, feet.Count, "whoever comes through a gate has not walked");
            }
            finally
            {
                Time.captureDeltaTime = usual;
                SoundHost.Sounded -= Listen;
            }
        }

        /// <summary>A foot is down for a twentieth of a second. With eight pictures in a second most of them are never seen, and still every step is heard.</summary>
        [UnityTest]
        public IEnumerator OnASlowMachine_NoStepIsLost()
        {
            yield return Go("Main");
            Transform hero = PlayerStats.Instance.transform;
            hero.position = new Vector3(6.5f, .4f, hero.position.z);
            yield return new WaitForSeconds(.3f);
            heard.Clear();
            for (float end = Time.time + 2f; Time.time < end;)
            {
                hero.position += Vector3.left * (4f * Time.deltaTime);
                yield return null;
                System.Threading.Thread.Sleep(110);
            }
            Assert.That(heard.Count(id => id == SoundSteps.Stone), Is.InRange(7, 11), Log);
        }

        [UnityTest]
        public IEnumerator TheNight_AndTheMorning_HaveAPieceOfTheirOwn()
        {
            yield return Go("Main");
            heard.Clear();
            DailySummaryPanelVisibilityBridge.SetOpen(true);
            yield return Until(() => heard.Contains("goodnight"), 2f);
            Assert.AreEqual("goodnight", SoundHost.PieceNow);
            DailySummaryPanelVisibilityBridge.SetOpen(false);
            yield return Until(() => heard.Contains("morning"), 4f);
            InOrder("goodnight", "rooster", "morning");
        }

        [UnityTest]
        public IEnumerator Work_IsHeardWhenTheToolArrives()
        {
            yield return Go("Main");
            yield return new WaitForSecondsRealtime(.3f);
            Vector2 at = (Vector2)Hero.transform.position + Vector2.right * .8f;
            foreach (var (tool, id) in new[] { ("Axe", "chop"), ("Shovel", "mine"), ("Hoe", "hoe"), ("Sickle", "sickle") })
            {
                heard.Clear();
                float begins = HeroWork.With(tool, at);
                Assert.Greater(begins, 0f, tool);
                Assert.IsFalse(heard.Contains(id), "it is heard before the arm has moved");
                yield return Until(() => heard.Contains(id), 3f);
                Assert.IsTrue(heard.Contains(id), $"{tool}: {Log}");
                yield return new WaitForSeconds(.9f);
            }
        }

        [UnityTest]
        public IEnumerator Fishing_IsHeardFromTheThrowToTheCatch()
        {
            yield return Go("LakeZone");
            yield return new WaitForSecondsRealtime(.3f);
            Vector2 water = (Vector2)Hero.transform.position + new Vector2(2.4f, -.2f);
            heard.Clear();
            Assert.IsTrue(WorldAngling.Cast(Hero.gameObject, "FishingRod", water), "nobody is seen fishing");
            yield return Until(() => heard.Contains("plop"), 3f);
            WorldAngling.Bite();
            yield return Until(() => heard.Count(id => id == "reel") > 1, 3f);
            WorldAngling.Haul("Salmon", true);
            yield return Until(() => heard.Contains("found"), 4f);
            InOrder("cast", "plop", "bite", "reel", "splash", "found");
            Assert.IsFalse(heard.Contains("lost"), Log);

            Assert.IsTrue(WorldAngling.Cast(Hero.gameObject, "FishingRod", water));
            yield return Until(() => heard.Count(id => id == "plop") > 1, 3f);
            heard.Clear();
            WorldAngling.Bite();
            yield return new WaitForSeconds(.2f);
            WorldAngling.Lose();
            yield return Until(() => heard.Contains("splash"), 3f);
            InOrder("bite", "lost", "splash");
            WorldAngling.Stop();
        }

        // ---- scenes that are played over the game ------------------------------------------------------------------------------------------------------
        [UnityTest]
        public IEnumerator TheWedding_HasItsTune_AndBellsForTheKiss()
        {
            yield return Go("Main");
            heard.Clear();
            Assert.IsTrue(WeddingScene.Show("puri"));
            yield return Until(() => SoundHost.Tune == "wedding", 2f);
            Assert.AreEqual("wedding", SoundHost.Tune);
            var scene = Object.FindFirstObjectByType<WeddingScene>();
            MethodInfo step = typeof(WeddingScene).GetMethod("Step", Any);
            for (int i = 0; i < 2000 && WeddingScene.IsVisible && !heard.Contains("applause"); i++)
            {
                step.Invoke(scene, new object[] { .05f });
                yield return null;
                if (WeddingScene.ShotIndex < WeddingRules.Kiss) Assert.IsFalse(heard.Contains("wedding_bells"), "the bells ring before the kiss");
            }
            InOrder("wedding_bells", "applause");
            scene.Skip();
            yield return Until(() => !WeddingScene.IsVisible, 6f);
            yield return Until(() => SoundHost.Tune != "wedding", 2f);
            Assert.AreNotEqual("wedding", SoundHost.Tune);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheSummoning_HasAPieceForEveryPart([Values(null, "HR005")] string who)
        {
            yield return Go("Main");
            heard.Clear();
            Assert.IsTrue(who == null ? SummonScene.ShowFailure(1) : SummonScene.ShowUnlock(who, 1));
            yield return Until(() => SummonScene.Now == SummonScene.Part.Answer, 20f);
            yield return Until(() => heard.Contains(who == null ? "summon_quiet" : "summon_come"), 2f);
            Assert.That(heard.Count(id => id == "heart"), Is.InRange(3, 6), "the heart in her hands does not beat: " + Log);
            if (who == null) InOrder("heart", "summon_call", "summon_quiet");
            else InOrder("heart", "summon_call", "summon_eyes", "summon_come");
            Assert.IsNull(SoundHost.Tune, "the tune of the place goes on under it");
        }
    }
}
#endif
