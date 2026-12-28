#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.House;
using FantasyMerchant.Map;
using FantasyMerchant.Story;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    public sealed class DebtJourneyTests
    {
        private static void Click(string name)
        {
            var b = Object.FindObjectsByType<Button>(FindObjectsSortMode.None).FirstOrDefault(x =>
                x.name == name && (x.GetComponentInParent<DebtJournalPanel>() || x.GetComponentInParent<DebtOpening>()));
            Assert.IsTrue(b && b.isActiveAndEnabled && b.IsInteractable(), name);
            b.onClick.Invoke();
        }

        private static IEnumerator Picture(string name)
        {
            if (!Application.companyName.StartsWith("MilkyzStudioQA")) yield break;
            var panel = Object.FindFirstObjectByType<DebtJournalPanel>();
            Canvas canvas = panel.GetComponent<Canvas>();
            var eye = new GameObject("JournalCamera").AddComponent<Camera>();
            eye.clearFlags = CameraClearFlags.SolidColor;
            eye.backgroundColor = new Color(.23f,.17f,.25f);
            var screen = new RenderTexture(1280,720,24);
            eye.targetTexture = screen;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = eye;
            canvas.planeDistance = 2;
            for (int i=0;i<4;i++) yield return null;
            Canvas.ForceUpdateCanvases();
            eye.Render();
            var old = RenderTexture.active;
            RenderTexture.active = screen;
            var seen = new Texture2D(1280,720,TextureFormat.RGB24,false);
            seen.ReadPixels(new Rect(0,0,1280,720),0,0);
            seen.Apply();
            System.IO.File.WriteAllBytes("Logs/Debt"+name+".png",seen.EncodeToPNG());
            RenderTexture.active = old;
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            eye.targetTexture = null;
            Object.Destroy(eye.gameObject);
            Object.Destroy(screen);
            Object.Destroy(seen);
        }

        [UnityTest]
        public IEnumerator DaysOneThroughTwenty()
        {
            const string key = "FantasyMerchant.SaveFile";
            var keys = (List<string>)typeof(OnboardingEntrySaveSlotBridge).GetMethod("ProfileKeys",
                BindingFlags.NonPublic | BindingFlags.Static).Invoke(null,null);
            keys.AddRange(new[]{key,key+".OldSlot",key+".ActiveSlot",key+".Unreadable","FantasyMerchant.PendingNewProfile.v1"});
            var previous = keys.Select(k=>PlayerPrefs.HasKey(k)?PlayerPrefs.GetString(k):null).ToArray();
            GameSaveFile original = null;
            SaveSystem save = null;
            try
            {
                OnboardingSaveBridge.ResetForTests();
                OnboardingSaveBridge.MarkEntryTitleSeen();
                OnboardingSaveBridge.MarkEntryHeroCreated();
                OnboardingSaveBridge.MarkEntryCharacterCreated();
                OnboardingSaveBridge.MarkEntryStoryTold();
                OnboardingSaveBridge.MarkWelcomeSeen();
                OnboardingSaveBridge.CompleteTitleSelectionForSession();
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                    new LoadSceneParameters(LoadSceneMode.Single));
                OnboardingTitleScreenModal.Hide();
                for (int i=0;i<40;i++) yield return null;
                save = Object.FindFirstObjectByType<SaveSystem>();
                original = save.CaptureCurrentState();
                var runtime = Object.FindFirstObjectByType<DebtOpening>();
                Assert.IsTrue(runtime,"auto-install");
                var clock = Object.FindFirstObjectByType<TimeSystem>();
                var inventory = NpcCraftUnifiedPanelInventoryBridge.ResolveMerchantInventory();
                var home = HouseInteriorManager.Instance;
                var door = Object.FindFirstObjectByType<HouseInteraction>();
                Assert.IsTrue(door && home && clock && inventory, "Main references");
                save.ApplySaveFile(new GameSaveFile { currentDay=1, gold=1000 });
                OnboardingSaveBridge.CompleteTitleSelectionForSession();
                OnboardingSaveBridge.MarkWelcomeSeen();
                WelcomeModal.Hide();
                OnboardingTitleScreenModal.Hide();
                var book = runtime.Book;
                if (home.IsInsideHouse) home.ExitHouse();
                Assert.True(home.TryEnterHouseFromDoor(door.transform.position));
                for (int day=1;day<=20;day++)
                {
                    DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(day-1);
                    clock.SetHourSilently(8);
                    yield return null;
                    if (day == 3 || day == 5 || day == 9)
                    {
                        Assert.IsTrue(OnboardingSaveBridge.IsEntryFlowComplete(), "entry");
                        Assert.IsFalse(OnboardingSaveBridge.IsTitleSelectionPending, "pending");
                        Assert.IsFalse(OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys, "modal " + MenuPause.Held + " curtain " + SceneCurtain.Covers + " welcome " + WelcomeModal.IsVisible);
                        Assert.IsFalse(MenuPause.GameStandsStill,"paused");
                        Assert.IsFalse(StudioLogoScene.IsVisible,"logo");
                        Click("JournalButton");
                        Click(day==9?"Mail":"Chest");
                        Assert.True(book.Has(day==3 ? DebtClue.Bell : day==5 ? DebtClue.Letter : DebtClue.Receipt));
                        yield return Picture(day.ToString());
                        if (day==3) Assert.AreEqual("BellClick",Object.FindFirstObjectByType<DebtJournalPanel>().GetComponent<AudioSource>().clip.name);
                        Click("Close");
                    }
                    if (day != 10) continue;
                    home.ExitHouse();
                    HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(door.transform.position);
                    var ids = new[]{"Grass","Tomato","Cucumber","RedBean"};
                    inventory.RestoreInventoryFromSave(System.Array.Empty<InventoryItemSnapshot>());
                    foreach (var id in ids) inventory.AddItem(id,15);
                    clock.SetHourSilently(14);
                    yield return null;
                    Assert.True(runtime.AtWagon,"wagon");
                    Click("JournalButton"); Click("Wagon"); yield return Picture("Wagon"); Click("Pack");
                    foreach (var id in ids) Click("Max"+id);
                    Click("Check"); Click("Revise"); Click("Check"); Click("Deliver");
                    Assert.True(book.HasPage(1));
                    foreach (var id in ids) Assert.Zero(inventory.GetCount(id));
                    Click("Collar"); Click("Back"); Click("Question");
                    Click("Pick0"); Click("Pick1"); yield return Picture("Puzzle"); Click("Answer2");
                    Assert.True(book.Solved(1));
                    Assert.AreEqual("NightpawPurr",Object.FindFirstObjectByType<DebtJournalPanel>().GetComponent<AudioSource>().clip.name);
                    Click("Close");
                    save.LoadGame();
                    book = runtime.Book;
                    Assert.True(book.Solved(1) && book.HasPage(1));
                    for (int i=0;i<4;i++) Assert.True(book.Has((DebtClue)i));
                }
            }
            finally
            {
                Object.FindFirstObjectByType<DebtJournalPanel>()?.Close();
                if (HouseInteriorManager.Instance && HouseInteriorManager.Instance.IsInsideHouse) HouseInteriorManager.Instance.ExitHouse();
                if (save && original!=null) save.ApplySaveFile(original);
                for(int i=0;i<keys.Count;i++)
                    if(previous[i]==null) PlayerPrefs.DeleteKey(keys[i]); else PlayerPrefs.SetString(keys[i],previous[i]);
                PlayerPrefs.Save();
            }
        }
    }
}
#endif
