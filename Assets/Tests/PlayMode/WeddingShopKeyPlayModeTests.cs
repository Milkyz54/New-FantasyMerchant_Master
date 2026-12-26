#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.NPC;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The wedding shop opens with E like the other shops and is called "Wedding Shop" (owner, 2026-12-26). E also leads out of the room.</summary>
    public sealed class WeddingShopKeyPlayModeTests
    {
        private const string Room = "ShopInterior_Wedding";
        private WeddingShopNpc keeper;
        private ShopInteriorExitPortal door;

        [UnitySetUp]
        public IEnumerator Enter()
        {
            LogAssert.ignoreFailingMessages = true;
            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode($"Assets/Scenes/{Room}.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingTitleScreenModal.Hide();
            for (int i = 0; i < 40; i++) yield return null;
            keeper = Object.FindFirstObjectByType<WeddingShopNpc>();
            door = Object.FindFirstObjectByType<ShopInteriorExitPortal>();
            keeper.GetComponent<ShopNpcWander>().enabled = false;       // the test says where the keeper stands,
            keeper.transform.position = Vector3.up * 8f;                // and until then not where the hero is set down: nobody stands in somebody else
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            OnboardingSaveBridge.ResetForTests();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheWeddingShop"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static Vector3 Hero => PlayerStats.Instance.transform.position;

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator KeeperStands(float above)
        {
            keeper.transform.position = Hero + Vector3.up * above;
            yield return Frames(3);
        }

        // As near to the way out as the wall lets the hero come.
        private IEnumerator HeroStandsOnTheMat() => HeroStands((Vector2)door.transform.position + Vector2.up * .7f);

        private static IEnumerator HeroStands(Vector2 where)
        {
            ZoneSceneTeleport.ApplyToPlayer(PlayerStats.Instance.gameObject, where);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            yield return Frames(3);
            Assert.Less(Vector2.Distance(Hero, where), .3f, "the hero cannot stand there");
        }

        // What the E key would act on, chosen by the manager itself.
        private static object Answer() => typeof(InteractionManager).GetMethod("PickClosest", BindingFlags.Instance | BindingFlags.NonPublic)
            .Invoke(InteractionManager.Instance, new object[] { Hero });

        private static MonoBehaviour WhoAnswers() => Answer() is { } c ? (MonoBehaviour)c.GetType().GetField("owner").GetValue(c) : null;

        private static void PressE() => ((Action)Answer().GetType().GetField("onInteract").GetValue(Answer()))();

        // The words beside the hero as they stand on the screen, or nothing.
        private static string Hint()
        {
            Text words = Object.FindFirstObjectByType<InteractionHintUI>().GetComponentInChildren<Text>();
            return words ? words.text : string.Empty;
        }

        private static string Says(string deed) => InteractionHintUiRules.FormatHintLine("E", deed, InputKeyLabelBridge.ResolveDeviceFromJoysticks());

        private static bool StillInside => SceneManager.GetActiveScene().name == Room && !SceneCurtain.Covers;

        [UnityTest]
        public IEnumerator TheWeddingShop_OpensWithE_AndIsCalledSo()
        {
            yield return HeroStands(new Vector2(1f, -.5f));
            yield return KeeperStands(1.2f);
            Assert.AreEqual(Says("Open shop"), Hint());
            Assert.AreSame(keeper, WhoAnswers());
            Assert.IsFalse(InteractionHintRegistry.Offers("F"), "the old key is still offered");
            PressE();
            yield return Frames(2);
            Assert.IsTrue(keeper.IsShopOpen, "the shop did not open");
            string[] words = keeper.GetComponentsInChildren<Text>(true).Select(t => t.text).ToArray();
            Assert.Contains("Wedding Shop", words);
            Assert.IsEmpty(words.Where(w => w.Contains("NPC") || w.Contains("F to") || w.Contains("Press F")), string.Join(" | ", words));
            Assert.AreEqual(string.Empty, Hint(), "a hint lies over the open window");
            yield return KeeperStands(4f);
            Assert.IsFalse(keeper.IsShopOpen, "the hero has gone and the window stayed");
        }

        [UnityTest]
        public IEnumerator TheLineWithTheGold_LiesFreeAboveTheFirstRow()
        {
            yield return HeroStands(new Vector2(1f, -.5f));
            yield return KeeperStands(1.2f);
            PressE();
            yield return Frames(4);
            Text words = keeper.GetComponentsInChildren<Text>().Single(t => t.text.StartsWith("Your gold"));
            Transform panel = words.transform.parent;
            Rect gold = On(words.transform);
            gold = new Rect(gold.x, gold.center.y - words.preferredHeight * words.transform.lossyScale.y / 2f, gold.width, words.preferredHeight * words.transform.lossyScale.y);
            RectTransform[] rows = panel.Cast<RectTransform>().Where(r => r.name.StartsWith("Row_")).ToArray();
            Assert.AreEqual(4, rows.Length);
            foreach (RectTransform row in rows) Assert.IsFalse(On(row).Overlaps(gold), row.name + " lies on the line with the gold");
            Assert.That(rows.Min(r => On(r).yMin), Is.GreaterThan(On(panel).yMin), "the last row stands out of the window");
        }

        private static Rect On(Transform c)
        {
            var corners = new Vector3[4];
            ((RectTransform)c).GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        [UnityTest]
        public IEnumerator OnTheDoorMat_OnePressOfE_DoesOneThing_AndTheHintNamesIt()
        {
            yield return HeroStandsOnTheMat();
            yield return KeeperStands(6f);
            Assert.AreSame(door, WhoAnswers(), "the hero does not stand on the mat");
            Assert.AreEqual(Says("Leave shop"), Hint());

            // The keeper strolls up to the door. At every step the words beside the hero are what the key does.
            bool open = false, leave = false;
            for (float far = 3.2f; far > 1.45f; far -= .05f)
            {
                yield return KeeperStands(far);
                bool shop = WhoAnswers() == keeper;
                Assert.AreEqual(Says(shop ? "Open shop" : "Leave shop"), Hint(), $"the keeper is {far:0.00} away");
                open |= shop;
                leave |= !shop;
            }
            Assert.IsTrue(open && leave, "nothing changed on the way");

            for (int press = 1; press <= 3; press++)
            {
                PressE();
                yield return Frames(4);
                Assert.IsTrue(keeper.IsShopOpen, $"press {press} did not leave the shop's window open");
                Assert.IsTrue(StillInside, $"press {press} also led out of the shop");
                Assert.AreEqual(string.Empty, Hint(), "a hint lies over the open window");
            }

            yield return KeeperStands(6f);
            Assert.IsFalse(keeper.IsShopOpen);
            Assert.AreSame(door, WhoAnswers(), "the way out does not answer any more");
            Assert.AreEqual(Says("Leave shop"), Hint());
        }

        [UnityTest]
        public IEnumerator AKeeperWhoIsGone_LetsGoOfTheKey()
        {
            yield return HeroStandsOnTheMat();
            yield return KeeperStands(1.6f);
            Assert.AreSame(keeper, WhoAnswers());
            keeper.gameObject.SetActive(false);
            Assert.AreSame(door, WhoAnswers());
            keeper.gameObject.SetActive(true);
            yield return Frames(3);
            Assert.AreSame(keeper, WhoAnswers(), "back again, and the key does nothing");
        }
    }
}
#endif
