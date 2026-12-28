#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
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
    public sealed class DebtSavePlayModeTests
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
        public IEnumerator DeliveryAndRecovery()
        {
            const string key = "FantasyMerchant.SaveFile";
            const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Static;
            var slots = typeof(OnboardingEntrySaveSlotBridge);
            var keys = (List<string>)slots.GetMethod("ProfileKeys", flags).Invoke(null, null);
            keys.AddRange(new[] { key, key + ".OldSlot", key + ".ActiveSlot", key + ".Unreadable",
                "FantasyMerchant.PendingNewProfile.v1" });
            var prior = keys.Select(k => PlayerPrefs.HasKey(k) ? PlayerPrefs.GetString(k) : null).ToArray();
            SaveSystem save = null;
            GameSaveFile before = null;
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                    new LoadSceneParameters(LoadSceneMode.Single));
                for (int i = 0; i < 30; i++) yield return null;
                save = Object.FindFirstObjectByType<SaveSystem>();
                before = save.CaptureCurrentState();
                OnboardingEntrySaveSlotBridge.PrepareNewGame(save);
                var book = DebtSaveBridge.Current(save);
                var inventory = InventorySystem.Instance;
                var shipment = new Dictionary<string, int>
                    { ["Grass"] = 20, ["Tomato"] = 20, ["Cucumber"] = 10, ["RedBean"] = 10 };
                inventory.RestoreInventoryFromSave(System.Array.Empty<InventoryItemSnapshot>());
                foreach (var row in shipment) inventory.AddItem(row.Key, row.Value * 2);
                DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(9);
                Assert.True(book.Collect(DebtClue.Bell, 3));
                Assert.True(book.Wagon.Dawn(10, book, WagonLure.None, 99, false));
                Assert.True(SaveSystemErrorNotifyBridge.TrySaveGame(save));
                var baseline = PlayerPrefs.GetString(key);
                bool Deliver() => HollowCoinDelivery.Confirm(DebtSaveBridge.Current(save), inventory,
                    shipment, 10, 15, false, () => SaveSystemErrorNotifyBridge.TrySaveGame(save));
                SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                Assert.False(Deliver());
                ErrorModalController.Hide();
                Assert.AreEqual(baseline, PlayerPrefs.GetString(key));
                Assert.False(book.HasPage(1));
                foreach (var row in shipment) Assert.AreEqual(row.Value * 2, inventory.GetCount(row.Key));
                Assert.True(Deliver());
                OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
                Assert.True(SaveSystemSavePayloadParseRules.TryParseStoredSave(out var payload));
                Assert.True(payload.forgottenDebt.journal.HasPage(1));
                Assert.True(book.Collect(DebtClue.Collar, 10));
                Assert.True(SaveSystemErrorNotifyBridge.TryLoadGame(save));
                Assert.False(DebtSaveBridge.Current(save).Has(DebtClue.Collar));
                Assert.False(Deliver());

                PlayerPrefs.SetString(key, "{");
                slots.GetMethod("RestoreActiveSlotIntoMainBeforeBootstrap", flags).Invoke(null, null);
                Assert.True(SaveSystemErrorNotifyBridge.TryLoadGame(save));
                var recovered = DebtSaveBridge.Current(save);
                Assert.True(recovered.Has(DebtClue.Bell));
                Assert.True(recovered.HasPage(1));
                Assert.True(recovered.Wagon.Arrives(10));
                Assert.False(Deliver());
                foreach (var row in shipment) Assert.AreEqual(row.Value, inventory.GetCount(row.Key));

                OnboardingEntrySaveSlotBridge.PrepareNewGame(save);
                var fresh = DebtSaveBridge.Current(save);
                Assert.False(fresh.Has(DebtClue.Bell));
                Assert.False(fresh.HasPage(1));
                Assert.False(fresh.Wagon.Arrives(10));
                Assert.AreEqual(9, fresh.ReceiptDay);
                OnboardingEntrySaveSlotBridge.PreparePlayOld(save);
                Assert.True(DebtSaveBridge.Current(save).HasPage(1));
                Assert.False(Deliver());
                foreach (var row in shipment) Assert.AreEqual(row.Value, inventory.GetCount(row.Key));
            }
            finally
            {
                SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(false);
                ErrorModalController.Hide();
                if (save && before != null) save.ApplySaveFile(before);
                for (int i = 0; i < keys.Count; i++)
                    if (prior[i] == null) PlayerPrefs.DeleteKey(keys[i]);
                    else PlayerPrefs.SetString(keys[i], prior[i]);
                PlayerPrefs.Save();
            }
        }
    }
}
#endif
