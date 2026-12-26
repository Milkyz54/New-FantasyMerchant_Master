#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Map;
using FantasyMerchant.NPC;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>A window that belongs to somebody or something closes when the hero walks away from it (owner, 2026-12-25).</summary>
    public sealed class WindowReachPlayModeTests
    {
        private const string Neighbour = "puri";
        private const BindingFlags Own = BindingFlags.Instance | BindingFlags.NonPublic;

        [UnitySetUp]
        public IEnumerator Open()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkCoachMarkStepCompleted(1);     // the shops are open on the first day while step 2 is running
            OnboardingTitleScreenModal.Hide();
            for (int i = 0; i < 40; i++) yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            OnboardingSaveBridge.ResetForTests();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheWindows"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static GameObject Hero => PlayerStats.Instance.gameObject;

        private static IEnumerator GoTo(Vector2 where)
        {
            ZoneSceneTeleport.ApplyToPlayer(Hero, where);
            for (int i = 0; i < 4; i++) yield return null;
        }

        [UnityTest]
        public IEnumerator AWindow_StaysNear_ClosesFar_AndOneOpenedWithAKeyIsLeftAlone()
        {
            Vector2 at = Hero.transform.position;
            var thing = new GameObject("Bench");
            thing.transform.position = at + Vector2.right;
            GameObject window = new("Window"), bag = new("Bag");
            WindowReach.Keep(thing.transform, window);
            yield return GoTo(at + Vector2.left);
            Assert.IsTrue(window.activeSelf, "It closed while the hero was still near.");
            yield return GoTo(at + Vector2.left * 4f);
            Assert.IsFalse(window.activeSelf, "It stayed open.");
            Assert.IsTrue(bag.activeSelf);

            window.SetActive(true);
            yield return GoTo(at + Vector2.left * 5f);
            Assert.IsTrue(window.activeSelf, "Opened in another way, it is not watched any more.");

            yield return GoTo(at);
            WindowReach.Keep(thing.transform, window);
            Object.Destroy(thing);
            yield return null;
            yield return null;
            Assert.IsFalse(window.activeSelf, "Whom it belonged to is gone.");
            Object.Destroy(window);
            Object.Destroy(bag);
        }

        [UnityTest]
        public IEnumerator TheShop_ClosesWhenTheHeroWalksAway()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/ShopInterior_Seed.unity", new LoadSceneParameters(LoadSceneMode.Single));
            for (int i = 0; i < 60; i++) yield return null;
            NpcShopMerchantNpc merchant = Object.FindObjectsByType<NpcShopMerchantNpc>(FindObjectsSortMode.None).First();
            yield return GoTo((Vector2)merchant.transform.position + Vector2.down);
            typeof(NpcShopMerchantNpc).GetField("_playerInRange", Own).SetValue(merchant, true);
            typeof(NpcShopMerchantNpc).GetMethod("Interact", Own).Invoke(merchant, null);
            yield return null;
            Assert.IsTrue(NpcShopPanel.Instance.gameObject.activeInHierarchy, "The shop did not open.");
            yield return GoTo((Vector2)merchant.transform.position + Vector2.down * 1.5f);
            Assert.IsTrue(NpcShopPanel.Instance.gameObject.activeInHierarchy, "It closed right in front of the merchant.");
            yield return GoTo((Vector2)merchant.transform.position + Vector2.down * 9f);
            Assert.IsFalse(NpcShopPanel.Instance && NpcShopPanel.Instance.gameObject.activeInHierarchy, "It stayed open.");
        }

        [UnityTest]
        public IEnumerator ATalk_EndsWhenTheHeroWalksAway()
        {
            var npc = new GameObject("Neighbour").transform;
            npc.position = Hero.transform.position + Vector3.right;
            npc.gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
            npc.gameObject.AddComponent<GiftInteraction>().Configure(Neighbour);
            var talk = Object.FindFirstObjectByType<TalkInteraction>();
            typeof(TalkInteraction).GetMethod("ResolveNpcs", Own).Invoke(talk, null);
            yield return GoTo((Vector2)npc.position + Vector2.down);
            // The real Puri may be out for a walk somewhere else at this hour, and every half second the game looks up who is who again.
            ((Dictionary<string, Transform>)typeof(TalkInteraction).GetField("npcTransformCache", Own).GetValue(talk))[Neighbour] = npc;
            typeof(TalkInteraction).GetMethod("TryTalkTo", Own).Invoke(talk, new object[] { Neighbour });
            yield return null;
            Assert.IsTrue(DialoguePanel.Instance.IsOpen, "Nobody spoke.");
            for (int i = 0; i < 10; i++) yield return null;
            Assert.IsTrue(DialoguePanel.Instance.IsOpen, "The talk ended while the hero stood there.");
            yield return GoTo((Vector2)npc.position + Vector2.down * 9f);
            Assert.IsFalse(DialoguePanel.Instance.IsOpen, "The talk went on without the hero.");
        }
    }
}
#endif
