#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The board that says a boss is coming (owner, 2026-12-25: prettier than the plain lines it replaces).</summary>
    public sealed class RaidBoardPlayModeTests
    {
        [UnityTearDown]
        public IEnumerator Leave()
        {
            Time.timeScale = 1f;
            GameObject board = GameObject.Find(BossRaidCommerceAlertPanel.PanelName);
            if (board) Object.Destroy(board);
            yield return null;
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator TheBoard_NamesTheBoss_CountsWithTheGame_AndGoesByItself()
        {
            BossRaidCommerceAlertPanel.Warn("BS001", 2f);
            yield return null;
            Assert.IsTrue(BossRaidCommerceAlertPanel.IsVisible);
            StringAssert.Contains("BOSS RAID INCOMING", BossRaidCommerceAlertPanel.Words);
            StringAssert.Contains("Goblin King", BossRaidCommerceAlertPanel.Words);
            StringAssert.Contains("Thief of Crowns", BossRaidCommerceAlertPanel.Words);
            StringAssert.Contains("Commerce Zone", BossRaidCommerceAlertPanel.Words);
            StringAssert.DoesNotContain("BS001", BossRaidCommerceAlertPanel.Words);
            Assert.AreEqual(2, BossRaidCommerceAlertPanel.SecondsLeft);

            Time.timeScale = 0f; // a paused game does not count
            yield return new WaitForSecondsRealtime(1.2f);
            Assert.AreEqual(2, BossRaidCommerceAlertPanel.SecondsLeft);
            Time.timeScale = 1f;
            yield return new WaitForSeconds(1.3f);
            Assert.AreEqual(1, BossRaidCommerceAlertPanel.SecondsLeft);
            yield return new WaitForSeconds(1.4f);
            Assert.IsFalse(BossRaidCommerceAlertPanel.IsVisible, "The board stayed");
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator TheBoard_TurnsFromTheWarningToTheNews_AndItsButtonClosesIt()
        {
            foreach (string id in new[] { "BS001", "BS002", "BS003", "BS004", "BS005" })
            {
                BossRaidCommerceAlertPanel.Warn(id, 10f);
                yield return null;
                RawImage boss = Object.FindObjectsByType<RawImage>(FindObjectsSortMode.None).Single(r => r.name == "Boss" && r.GetComponentInParent<BossRaidCommerceAlertPanel>());
                Assert.IsTrue(boss.enabled && boss.texture, id + " has no picture");
                BossRaidCommerceAlertPanel.Arrive(id);
                yield return null;
                StringAssert.Contains("THE RAID HAS BEGUN", BossRaidCommerceAlertPanel.Words);
                Assert.AreEqual(0, BossRaidCommerceAlertPanel.SecondsLeft);
            }

            BossRaidCommerceAlertPanel.CallOff();
            StringAssert.Contains("ONLY SCOUTS", BossRaidCommerceAlertPanel.Words);
            Button ok = Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Single(b => b.name == "OkButton" && b.GetComponentInParent<BossRaidCommerceAlertPanel>());
            ok.onClick.Invoke();
            yield return new WaitForSecondsRealtime(.6f);
            Assert.IsFalse(BossRaidCommerceAlertPanel.IsVisible);

            // It stops nothing: the world and its keys go on under it.
            bool blocked = OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys; // the title screen may be open in an empty test scene
            BossRaidCommerceAlertPanel.Warn("BS003", 5f);
            yield return null;
            Assert.AreEqual(blocked, OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsTrue(GameObject.Find(BossRaidCommerceAlertPanel.PanelName).GetComponentsInChildren<Graphic>(true).Where(g => g.raycastTarget).All(g => g.GetComponentInParent<Button>()), "The board catches clicks beside its button");
        }

        /// <summary>The raid itself puts it up: once, with the boss's name instead of the name of its row, and takes it down when it is called off.</summary>
        [UnityTest]
        [Timeout(120000)]
        public IEnumerator ARealRaid_PutsUpOneBoard_WithoutCodeNames([Values("Main", "CityIndoor")] string scene)
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + scene + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
            for (int i = 0; i < 8; i++) yield return null;
            Time.timeScale = 1f;
            var raid = Object.FindFirstObjectByType<BossRaidManager>(FindObjectsInactive.Include);
            if (!raid) Assert.Ignore("No raid manager in " + scene);
            raid.ForceStartRaid();
            yield return new WaitForSecondsRealtime(1.2f);
            Assert.IsTrue(BossRaidCommerceAlertPanel.IsVisible);
            StringAssert.Contains("Goblin King", BossRaidCommerceAlertPanel.Words);
            StringAssert.Contains("BOSS RAID INCOMING", BossRaidCommerceAlertPanel.Words);
            StringAssert.Contains(scene == "Main" ? "Go there" : "Stand ready", BossRaidCommerceAlertPanel.Words);
            foreach (Graphic text in Object.FindObjectsByType<Graphic>(FindObjectsSortMode.None))
            {
                if (text.GetType().GetProperty("text")?.GetValue(text) is not string words) continue; // a Text or a TextMeshPro label
                StringAssert.DoesNotContain("wave_", words, text.name);
                StringAssert.DoesNotContain("MARKET_HALL", words, text.name);
                StringAssert.DoesNotContain("Raid incoming in", words, "The old line is up as well");
            }

            raid.AbortRaidStateForPersistence();
            yield return new WaitForSecondsRealtime(.6f);
            Assert.IsFalse(BossRaidCommerceAlertPanel.IsVisible, "The board stayed after the raid was called off");
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheRaid" + scene));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        /// <summary>No line runs out of the board or into the seconds.</summary>
        [UnityTest]
        [Timeout(60000)]
        public IEnumerator EveryLine_FitsItsPlace()
        {
            foreach (string id in new[] { "BS001", "BS002", "BS003", "BS004", "BS005" })
                for (int word = 0; word < 3; word++)
                {
                    if (word == 0) BossRaidCommerceAlertPanel.Warn(id, 10f);
                    else if (word == 1) BossRaidCommerceAlertPanel.Arrive(id);
                    else BossRaidCommerceAlertPanel.CallOff();
                    yield return null;
                    Canvas.ForceUpdateCanvases();
                    foreach (Text line in GameObject.Find(BossRaidCommerceAlertPanel.PanelName).GetComponentsInChildren<Text>())
                    {
                        int written = line.text.Split('\n').Length;
                        Assert.LessOrEqual(line.cachedTextGenerator.lineCount, Mathf.Max(1, written), $"{id}: \"{line.text}\" breaks over the edge");
                    }
                }
        }
    }
}
#endif
