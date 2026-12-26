#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.House;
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
    /// <summary>Robin's shop and the way out both answer to E. One press does one of the two, the one the words beside the hero name (owner, 2026-12-26).</summary>
    public sealed class ConstructionShopKeyPlayModeTests
    {
        private const string Room = "ShopInterior_Construction";
        private ConstructionShopNpc robin;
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
            foreach (ShopNpcWander stroll in Object.FindObjectsByType<ShopNpcWander>(FindObjectsSortMode.None)) stroll.enabled = false;
            robin = Object.FindFirstObjectByType<ConstructionShopNpc>();
            door = Object.FindFirstObjectByType<ShopInteriorExitPortal>();
            robin.transform.position = Vector3.up * 8f;                 // the test says where Robin stands
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            OnboardingSaveBridge.ResetForTests();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterRobinsShop"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static Vector3 Hero => PlayerStats.Instance.transform.position;

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator RobinStands(float above)
        {
            robin.transform.position = Hero + Vector3.up * above;
            yield return Frames(3);
        }

        // As near to the way out as the wall lets the hero come.
        private IEnumerator HeroStandsOnTheMat()
        {
            Vector2 where = (Vector2)door.transform.position + Vector2.up * .7f;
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

        // The last line beside the hero, which says what the key does; or nothing.
        private static string Hint()
        {
            Text words = Object.FindFirstObjectByType<InteractionHintUI>().GetComponentInChildren<Text>();
            return words ? words.text.Split('\n').Last() : string.Empty;
        }

        private static string Says(string deed) => InteractionHintUiRules.FormatHintLine("E", deed, InputKeyLabelBridge.ResolveDeviceFromJoysticks());

        private static bool StillInside => SceneManager.GetActiveScene().name == Room && !SceneCurtain.Covers;

        [UnityTest]
        public IEnumerator OnTheDoorMat_OnePressOfE_DoesOneThing_AndTheHintNamesIt()
        {
            yield return HeroStandsOnTheMat();
            yield return RobinStands(6f);
            Assert.AreSame(door, WhoAnswers(), "the hero does not stand on the mat");
            Assert.AreEqual(Says("Leave shop"), Hint());

            // Robin strolls up to the door. At every step the words beside the hero are what the key does.
            bool open = false, leave = false;
            for (float far = 3.2f; far > 1.45f; far -= .05f)
            {
                yield return RobinStands(far);
                bool shop = WhoAnswers() == robin;
                Assert.AreEqual(Says(shop ? "Open shop" : "Leave shop"), Hint(), $"Robin is {far:0.00} away");
                open |= shop;
                leave |= !shop;
            }
            Assert.IsTrue(open && leave, "nothing changed on the way");

            for (int press = 1; press <= 3; press++)
            {
                PressE();
                yield return Frames(4);
                Assert.IsTrue(robin.IsShopOpen, $"press {press} did not leave the shop's window open");
                Assert.IsTrue(StillInside, $"press {press} also led out of the shop");
            }

            yield return RobinStands(6f);
            Assert.IsFalse(robin.IsShopOpen, "the hero has gone and the window stayed");
            Assert.AreSame(door, WhoAnswers(), "the way out does not answer any more");
            Assert.AreEqual(Says("Leave shop"), Hint());
        }

        [UnityTest]
        public IEnumerator TheX_TakesTheCardsAlong_ThatWereOpenedInTheShop()
        {
            static bool Open(Component card) => card && card.GetComponent<Canvas>().enabled;
            yield return HeroStandsOnTheMat();
            yield return RobinStands(1.6f);
            foreach (bool furniture in new[] { false, true })
            {
                PressE();
                yield return Frames(4);
                if (furniture) FurnitureDetailPanelOpenBridge.Show("SOFA_01");
                else ItemDetailPanelOpenBridge.Show("Tomato");
                Assert.IsTrue(furniture ? Open(FurnitureDetailPanel.Instance) : Open(ItemDetailPanel.Instance), "no card");
                robin.GetComponentsInChildren<Button>().First(b => b.GetComponentsInChildren<Component>().Any(c => c.GetType().GetProperty("text")?.GetValue(c) as string == "X")).onClick.Invoke();
                yield return Frames(2);
                Assert.IsFalse(robin.IsShopOpen, "X did not close the shop");
                Assert.IsFalse(Open(ItemDetailPanel.Instance) || Open(FurnitureDetailPanel.Instance), "the shop is closed and the card stayed");
            }
        }

        [UnityTest]
        public IEnumerator WhenRobinIsGone_TheKeyLeadsOut()
        {
            yield return HeroStandsOnTheMat();
            yield return RobinStands(1.6f);
            Assert.AreSame(robin, WhoAnswers());
            robin.gameObject.SetActive(false);
            Assert.AreSame(door, WhoAnswers());
            robin.gameObject.SetActive(true);
            yield return Frames(3);
            Assert.AreSame(robin, WhoAnswers(), "back again, and the key does nothing");
        }
    }
}
#endif
