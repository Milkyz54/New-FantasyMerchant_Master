#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Story;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    public sealed class DebtOpeningPlayModeTests
    {
        [UnityTearDown]
        public IEnumerator LeaveTestWorld()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.name != "Main") yield break;
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterDebt"));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator ReopenClueAndReleasePause()
        {
            var book = DebtJournal.Start(1);
            book.Collect(DebtClue.Bell, 3);
            var panel = DebtJournalPanel.Open(book, DebtClue.Bell);
            Assert.IsNotNull(panel);
            try
            {
                yield return null;
                Assert.True(MenuPause.Held);
                Assert.IsNull(DebtJournalPanel.Open(book));
                var page = panel.transform.Find("Shade/Paper/Page");
                Assert.AreEqual("[A dull click.]", page.Find("Line0").GetComponent<UnityEngine.UI.Text>().text);
                page.Find("Back").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                yield return null;
                Assert.False(page.Find("Evidence1").GetComponent<UnityEngine.UI.Button>().interactable);
                page.Find("Evidence0").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                yield return null;
                Assert.IsNotNull(page.Find("Line2"));
                foreach (var locale in GameLanguage.All)
                {
                    if (locale.Code == "en") continue;
                    var table = LanguageBook.Read(locale.Code);
                    Assert.AreNotEqual("Small Bell", table.Say("Small Bell"));
                }
            }
            finally { panel.Close(); }
            Assert.False(MenuPause.Held);
        }

        [UnityTest]
        public IEnumerator RealStockAndCalendar()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            for (int i = 0; i < 30; i++) yield return null;
            var inventory = NpcCraftUnifiedPanelInventoryBridge.ResolveMerchantInventory();
            var cycle = DailyCycleSystem.Instance;
            Assert.IsNotNull(inventory);
            Assert.IsNotNull(cycle);
            var prior = inventory.CaptureInventoryForSave();
            int oldTicks = cycle.TotalDaysElapsed;
            // DeathPenalty tests clear the static pointer while the persistent scene ledger survives.
            var ledger = Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            Assert.IsTrue(ledger);
            int gold = ledger.Gold;
            try
            {
                var book = DebtJournal.Start(1);
                for (int i = 0; i < 10; i++)
                {
                    cycle.ApplyLoadedTotalDaysElapsed(i);
                    int day = cycle.TotalDaysElapsed + 1;
                    Assert.AreEqual(i == 9, book.Wagon.Dawn(day, book, WagonLure.None, 99, false));
                }
                var list = new Dictionary<string, int> { ["Tomato"] = 20, ["Grass"] = 20, ["Cucumber"] = 10, ["RedBean"] = 10 };
                inventory.RestoreInventoryFromSave(System.Array.Empty<FantasyMerchant.Core.InventoryItemSnapshot>());
                foreach (var row in list) inventory.AddItem(row.Key, row.Value);
                bool Give(bool save) => HollowCoinDelivery.Confirm(book, inventory, list, cycle.TotalDaysElapsed + 1,
                    14, false, () => save && book.HasPage(1));
                Assert.False(Give(false));
                Assert.False(book.HasPage(1));
                foreach (var row in list) Assert.AreEqual(row.Value, inventory.GetCount(row.Key));
                inventory.RemoveItem("RedBean", 1);
                Assert.False(Give(true));
                Assert.AreEqual(20, inventory.GetCount("Tomato"));
                inventory.AddItem("RedBean", 1);
                Assert.True(Give(true));
                foreach (var row in list) Assert.Zero(inventory.GetCount(row.Key));
                foreach (var row in list) inventory.AddItem(row.Key, row.Value);
                Assert.False(Give(true));
                Assert.AreEqual(20, inventory.GetCount("Tomato"));
                Assert.AreEqual(gold, ledger.Gold);
            }
            finally
            {
                cycle.ApplyLoadedTotalDaysElapsed(oldTicks);
                inventory.RestoreInventoryFromSave(prior);
            }
        }
    }
}
#endif
