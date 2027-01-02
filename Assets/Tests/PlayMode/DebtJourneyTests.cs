#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.Sea;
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
        [UnityTearDown]
        public IEnumerator LeaveTestWorld()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.name != "Main" && scene.name != PlumTown.Scene) yield break;
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterDebt"));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        private static void TestSupplies(HeroInventorySystem bag,string hero)
        {
            var actor=HouseInteriorActivePlayerResolver.Resolve();
            Assert.IsTrue(actor);
            var plot=new GameObject("NightbellQA").AddComponent<WorldFarmTile>();
            var second=new GameObject("RainQA").AddComponent<WorldFarmTile>();
            try
            {
                var use=typeof(HeroActiveInventoryPanel).Assembly.GetType("FantasyMerchant.UI.NightSupplies")
                    .GetMethod("TryUse",BindingFlags.Static|BindingFlags.NonPublic);
                bool Use(string id)=>(bool)use.Invoke(null,new object[]{hero,id});
                Assert.True(CropCatalog.TryGetBySeedItemId("NightbellSeed",out var crop));
                plot.transform.position=actor.transform.position;
                second.transform.position=actor.transform.position+Vector3.right*2;
                plot.ApplyPlanted("NightbellSeed",crop);
                second.ApplyPlanted("NightbellSeed",crop);
                Assert.True(bag.TryAddItem(hero,"RichLoam",2));
                Assert.True(Use("RichLoam"));
                Assert.False(Use("RichLoam"));
                Assert.AreEqual(1,bag.CountItem(hero,"RichLoam"));
                var savedPlot=plot.BuildSnapshot();
                plot.RestoreFromSnapshot(savedPlot);
                Assert.AreEqual(3,plot.HarvestYieldCount);
                Assert.AreEqual(2,second.HarvestYieldCount);
                Assert.True(bag.TryAddItem(hero,"BottledRain",2));
                Assert.True(Use("BottledRain"));
                Assert.True(plot.BuildSnapshot().wateredForGrowthToday && second.BuildSnapshot().wateredForGrowthToday);
                Assert.False(Use("BottledRain"));
                Assert.AreEqual(1,bag.CountItem(hero,"BottledRain"));
                plot.ApplyHarvested();
                plot.ApplyPlanted("NightbellSeed",crop);
                Assert.AreEqual(2,plot.HarvestYieldCount);
                Assert.True(bag.TryAddItem(hero,"Whetstone",1));
                Assert.True(Use("Whetstone"));
                Assert.AreEqual(6,FantasyMerchant.Hero.FoodBuffRuntimeBridge.PercentOf(FantasyMerchant.Hero.FoodBuffStatKind.ATK));
                Assert.True(bag.TryAddItem(hero,"IronskinDraught",1));
                Assert.True(FantasyMerchant.Hero.HeroFoodHeroBagEatBridge.TryEatFromHeroBag(hero,"IronskinDraught"));
                Assert.AreEqual(10,FantasyMerchant.Hero.FoodBuffRuntimeBridge.PercentOf(FantasyMerchant.Hero.FoodBuffStatKind.DEF));
            }
            finally
            {
                Object.Destroy(plot.gameObject);
                Object.Destroy(second.gameObject);
                FantasyMerchant.Hero.FoodBuffRuntimeBridge.ClearForTests();
            }
        }

        /// <summary>The Merchant walks here, and pays five in a hundred less.</summary>
        private static int Pays(int price) => price-price*5/100;

        private static void Click(string name)
        {
            var b = Object.FindObjectsByType<Button>(FindObjectsSortMode.None).FirstOrDefault(x =>
                x.name == name && (x.GetComponentInParent<DebtJournalPanel>() || x.GetComponentInParent<DebtOpening>() || x.GetComponentInParent<FarlightScene>()));
            Assert.IsTrue(b && b.isActiveAndEnabled && b.IsInteractable(), name);
            b.onClick.Invoke();
        }

        /// <summary>The words on the open page of the journal. The card of an item stays in the background unseen once it was opened, and has a text of the same name.</summary>
        private static GameObject Words
        {
            get
            {
                var panel = Object.FindFirstObjectByType<DebtJournalPanel>();
                var words = panel ? panel.GetComponentsInChildren<Text>().FirstOrDefault(x => x.name == "Words") : null;
                return words ? words.gameObject : null;
            }
        }

        internal static void AssertTintCoverage(Camera camera)
        {
            var mood=Object.FindFirstObjectByType<FantasyMerchant.World.WorldMood>();
            Assert.IsNotNull(mood);
            var veil=mood.transform.Find("Veil").GetComponent<SpriteRenderer>();
            Assert.IsTrue(veil.enabled);
            var bounds=veil.bounds;
            var min=camera.WorldToViewportPoint(bounds.min);
            var max=camera.WorldToViewportPoint(bounds.max);
            Assert.IsTrue(min.x<=0 && min.y<=0 && max.x>=1 && max.y>=1,
                $"Tint misses the camera edges at aspect {camera.aspect}: {min} to {max}");
        }

        internal static void CaptureWorld(string key)
        {
            if(!Application.companyName.StartsWith("MilkyzStudioQA")) return;
            var camera=Camera.main;
            Assert.IsNotNull(camera);
            var oldTarget=camera.targetTexture;
            var oldActive=RenderTexture.active;
            var rt=RenderTexture.GetTemporary(1280,720,24);
            var frame=new Texture2D(1280,720,TextureFormat.RGB24,false);
            try
            {
                camera.targetTexture=rt;
                FantasyMerchant.World.WorldMood.FrameFor(camera);
                AssertTintCoverage(camera);
                camera.Render();
                RenderTexture.active=rt;
                frame.ReadPixels(new Rect(0,0,1280,720),0,0);
                frame.Apply();
                System.IO.File.WriteAllBytes("Logs/Debt"+key+".png",frame.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture=oldTarget;
                FantasyMerchant.World.WorldMood.FrameFor(camera);
                RenderTexture.active=oldActive;
                RenderTexture.ReleaseTemporary(rt);
                Object.Destroy(frame);
            }
        }

        /// <summary>One page as it is read in English, Thai, German, Russian and Japanese.</summary>
        private static IEnumerator Tongues(string name)
        {
            yield return Picture(name);
            if(!Application.companyName.StartsWith("MilkyzStudioQA")) yield break;
            try
            {
                foreach(int tongue in new[]{3,9,7,5})
                {
                    GameLanguage.Speak(tongue);
                    yield return Picture(name+"_"+GameLanguage.All[tongue].Code);
                }
            }
            finally { GameLanguage.Speak(0); }
        }

        internal static IEnumerator Picture(string name,Canvas source=null)
        {
            foreach(var label in Object.FindObjectsByType<Text>(FindObjectsSortMode.None))
                Assert.False(System.Text.RegularExpressions.Regex.IsMatch(label.text??"",@"\b(Q|PQ|PH|R)\d\b"),name+" shows a code: "+label.text);
            if (!Application.companyName.StartsWith("MilkyzStudioQA")) yield break;
            var panel = Object.FindFirstObjectByType<DebtJournalPanel>();
            Canvas canvas = source ? source : MineralRoom.Live ? MineralRoom.Live.GetComponent<Canvas>() : panel ? panel.GetComponent<Canvas>() : Object.FindFirstObjectByType<FarlightScene>().GetComponent<Canvas>();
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
            float oldFade = SleepSequence.FadeDurationScaleForTests;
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
                // Loading puts the hero back once more 45 frames later. Ten days pass faster than that here, so wait for it.
                for (int i=0;i<50;i++) yield return null;
                OnboardingSaveBridge.MarkWelcomeSeen();
                WelcomeModal.Hide();
                OnboardingTitleScreenModal.Hide();
                var book = runtime.Book;
                IEnumerator Arrive(string destination,string marker)
                {
                    float until=Time.realtimeSinceStartup+60f;
                    while(Time.realtimeSinceStartup<until && (SceneManager.GetActiveScene().name!=destination ||
                        SceneCurtain.Covers || !GameObject.Find(marker))) yield return null;
                    Assert.AreEqual(destination,SceneManager.GetActiveScene().name);
                    Assert.IsNotNull(GameObject.Find(marker),marker);
                    runtime=Object.FindFirstObjectByType<DebtOpening>();
                    save=Object.FindFirstObjectByType<SaveSystem>();
                    clock=Object.FindFirstObjectByType<TimeSystem>();
                    inventory=NpcCraftUnifiedPanelInventoryBridge.ResolveMerchantInventory();
                    home=HouseInteriorManager.Instance;
                    door=Object.FindFirstObjectByType<HouseInteraction>();
                    book=runtime.Book;
                }
                if (home.IsInsideHouse) home.ExitHouse();
                Assert.True(home.TryEnterHouseFromDoor(door.transform.position));
                for (int day=1;day<=20;day++)
                {
                    DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(day-1);
                    if (day==16) book.Wagon.Dawn(day,book,WagonLure.None,0,false);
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
                        Click("DailyRumor");
                        Assert.IsNotEmpty(Words.GetComponent<Text>().text);
                        if(day==3) yield return Picture("DailyRumor");
                        Click("Back");
                        Click(day==9?"Mail":"Chest");
                        Assert.True(book.Has(day==3 ? DebtClue.Bell : day==5 ? DebtClue.Letter : DebtClue.Receipt));
                        yield return Picture(day.ToString());
                        if (day==3)
                        {
                            Assert.AreEqual("BellClick",Object.FindFirstObjectByType<DebtJournalPanel>().GetComponent<AudioSource>().clip.name);
                            // The thought about the driver's ear comes once, with the find, and not when the clue is read again.
                            Click("Back");
                            StringAssert.Contains("driver",Words.GetComponent<Text>().text);
                            yield return Picture("DriversEar");
                            Click("Next"); Click("Next");
                            Click("Evidence0"); Click("Back");
                            Assert.IsNull(Words);
                            Assert.IsNotNull(GameObject.Find("Evidence0"));
                        }
                        Click("Close");
                    }
                    if (day == 16)
                    {
                        OnboardingSaveBridge.CompleteTitleSelectionForSession();
                        OnboardingTitleScreenModal.Hide();
                        WelcomeModal.Hide();
                        HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(door.transform.position);
                        clock.SetHourSilently(16);
                        yield return null;
                        var account = Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
                        int prior = account.Gold;
                        Click("JournalButton"); Click("Wagon"); Click("Board");
                        yield return Arrive(PlumTown.Scene,"Silk");
                        Assert.True(FantasyMerchant.Hero.HeroSwapContextRules.IsRiding());
                        Click("Skip");
                        Assert.False(FantasyMerchant.Hero.HeroSwapContextRules.IsRiding());
                        yield return null;
                        Assert.IsNull(GameObject.Find("Silk"));
                        account=Object.FindFirstObjectByType<LedgerSystem>();
                        Assert.AreEqual(prior-100,account.Gold);
                        Assert.AreEqual(17,clock.CurrentHour);
                        Assert.AreEqual(0,book.Visit.Category);
                        Assert.Zero(book.Visit.Left(0),"Six days cannot reset the ten-day stock.");
                        clock.SetHourSilently(23);
                        var night=Object.FindFirstObjectByType<GameClock>();
                        night.SetTime(23,0,night.Day,night.Month,night.Year);
                        yield return Arrive("Main","Skip");
                        SleepSequence.FadeDurationScaleForTests = 0f;
                        Click("Skip");
                        for (int frame=0;frame<240 && SleepSequence.IsRunning;frame++)
                        {
                            foreach (var open in Object.FindObjectsByType<DailySummaryPanel>(FindObjectsSortMode.None)) open.Hide();
                            yield return null;
                        }
                        Assert.False(SleepSequence.IsRunning);
                        Assert.AreEqual(17,runtime.Day);
                        Assert.AreEqual(6,clock.CurrentHour);
                        Assert.False(book.Visit.AtMarket(16));
                    }
                    if (day != 10) continue;
                    home.ExitHouse();
                    HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(door.transform.position);
                    var ids = new[]{"Grass","Tomato","Cucumber","RedBean"};
                    inventory.RestoreInventoryFromSave(System.Array.Empty<InventoryItemSnapshot>());
                    var bag=HeroInventorySystem.Instance;
                    var hero=FarmPlotHeroBagBridge.ResolveActiveHeroId();
                    bag.ApplyBagSnapshot(hero,null);
                    TestSupplies(bag,hero);
                    bag.ApplyBagSnapshot(hero,null);
                    var priorGuest=JsonUtility.ToJson(runtime.Book.Third);
                    JsonUtility.FromJsonOverwrite("{\"witchDay\":10}",runtime.Book.Third);
                    foreach(var id in ids) inventory.AddItem(id,3);
                    clock.SetHourSilently(17);
                    yield return null; yield return null;
                    var witch=GameObject.Find("Isolde");
                    Assert.IsNotNull(witch);
                    HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(witch.transform.position);
                    yield return null;
                    Assert.True(bag.TryAddItem(hero,"sea_inkcap",1));
                    Click("JournalButton"); Click("Guest"); Click("SeaGift");
                    Assert.Zero(bag.CountItem(hero,"sea_inkcap"));
                    Click("Back"); yield return Picture("Isolde");
                    Click("Brew"); Click("Next"); yield return Picture("TodaysFire"); Click("Next"); Click("Crop0"); Click("Crop1"); Click("Crop2"); Click("ChooseBrew"); Click("Potion2");
                    SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                    Click("Mix"); ErrorModalController.Hide();
                    Assert.True(runtime.Book.Third.CanBrew(10));
                    yield return null;
                    Click("Mix"); Click("Close");
                    Assert.False(runtime.Book.Third.CanBrew(10));
                    Assert.AreEqual(1,bag.CountItem(hero,"Moonseed"));
                    JsonUtility.FromJsonOverwrite("{\"witchDay\":0,\"waterDay\":10}",runtime.Book.Third);
                    var pier=new GameObject("LakeFishingBridge");
                    pier.transform.position=witch.transform.position-Vector3.right*14;
                    inventory.AddItem("starfish",1);
                    clock.SetHourSilently(19);
                    yield return null; yield return null;
                    var singer=GameObject.Find("LakeSinger");
                    Assert.IsNotNull(singer);
                    HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(singer.transform.position);
                    yield return null;
                    Assert.Less(Vector2.Distance(HouseInteriorActivePlayerResolver.Resolve().transform.position,singer.transform.position),2.35f);
                    Click("JournalButton"); Click("Guest"); yield return Picture("Nerissa");
                    Click("Shell1"); Click("Reward2"); Click("Give"); Click("Next"); Click("Close");
                    Assert.AreEqual(1,runtime.Book.Third.Tales);
                    Object.Destroy(pier);
                    JsonUtility.FromJsonOverwrite(priorGuest,runtime.Book.Third);
                    inventory.RestoreInventoryFromSave(System.Array.Empty<InventoryItemSnapshot>());
                    HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(door.transform.position);
                    bag.ApplyBagSnapshot(hero,null);
                    foreach (var id in ids)
                    {
                        inventory.AddItem(id,5);
                        Assert.True(bag.TryAddItem(hero,id,10));
                    }
                    clock.SetHourSilently(14);
                    yield return null;
                    Assert.True(runtime.AtWagon,"wagon");
                    var cat=GameObject.Find("Nightpaw");
                    Assert.IsNotNull(cat);
                    Assert.IsNotNull(cat.GetComponent<FantasyMerchant.World.NightpawWagon>());
                    HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(cat.transform.position + new Vector3(-1.35f,-.7f,0));
                    yield return null;
                    if(Application.companyName.StartsWith("MilkyzStudioQA"))
                    {
                        var camera=Camera.main;
                        Assert.IsNotNull(camera);
                        var oldTarget=camera.targetTexture;
                        var oldActive=RenderTexture.active;
                        var rt=RenderTexture.GetTemporary(1280,720,24);
                        camera.targetTexture=rt;
                        camera.Render();
                        RenderTexture.active=rt;
                        var frame=new Texture2D(1280,720,TextureFormat.RGB24,false);
                        frame.ReadPixels(new Rect(0,0,1280,720),0,0);
                        frame.Apply();
                        System.IO.File.WriteAllBytes("Logs/DebtDoor.png",frame.EncodeToPNG());
                        camera.targetTexture=oldTarget;
                        RenderTexture.active=oldActive;
                        RenderTexture.ReleaseTemporary(rt);
                        Object.Destroy(frame);
                    }
                    var choice=typeof(InteractionManager).GetMethod("PickClosest",BindingFlags.Instance|BindingFlags.NonPublic)
                        .Invoke(InteractionManager.Instance,new object[]{HouseInteriorActivePlayerResolver.Resolve().transform.position});
                    Assert.AreSame(runtime,choice.GetType().GetField("owner").GetValue(choice));
                    ((System.Action)choice.GetType().GetField("onInteract").GetValue(choice)).Invoke();
                    Assert.IsTrue(TrophyBook.Current.Has(41), "Meeting Nightpaw precedes inspecting the collar.");
                    var binding=GameObject.Find("NightpawBinding").GetComponent<UnityEngine.UI.Image>();
                    Assert.False(binding.raycastTarget);
                    Assert.AreEqual(FilterMode.Point,binding.sprite.texture.filterMode);
                    Assert.AreEqual(5,binding.transform.parent.GetComponentsInChildren<UnityEngine.UI.Image>()
                        .Count(image=>image.name.StartsWith("Folio") && image.sprite && !image.raycastTarget));
                    Assert.AreSame(FantasyMerchant.World.NightpawWagon.Picture("n_wagon"),
                        GameObject.Find("LanternCoach").GetComponent<UnityEngine.UI.Image>().sprite);
                    yield return Picture("Wagon"); Click("Pack");
                    yield return Picture("Cushion"); Click("Next"); Click("Next");
                    foreach (var id in ids) Click("Max"+id);
                    Click("Check"); Click("Revise"); Click("Check");
                    SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                    Click("Deliver");
                    ErrorModalController.Hide();
                    Assert.False(book.HasPage(1));
                    foreach (var id in ids)
                    {
                        Assert.AreEqual(5,inventory.GetCount(id));
                        Assert.AreEqual(10,bag.CountItem(hero,id));
                    }
                    Click("Check"); Click("Deliver");
                    Assert.True(book.HasPage(1));
                    foreach (var id in ids) { Assert.Zero(inventory.GetCount(id)); Assert.Zero(bag.CountItem(hero,id)); }
                    Click("Collar"); Click("Back"); Click("Question");
                    Click("Pick0"); Click("Pick1"); yield return Picture("Puzzle"); Click("Answer2");
                    Assert.True(book.Solved(1));
                    Assert.AreEqual("NightpawPurr",Object.FindFirstObjectByType<DebtJournalPanel>().GetComponent<AudioSource>().clip.name);
                    Click("Close");
                    yield return null;
                    var ledger = Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
                    ledger.RecordIncome("Journey test",2000);
                    int startGold=ledger.Gold;
                    inventory.AddItem("Tomato",11);
                    Click("JournalButton"); Click("Wagon"); Click("Board");
                    Assert.AreEqual(15,clock.CurrentHour);
                    Assert.AreEqual(startGold,ledger.Gold);
                    Assert.True(book.Visit.AtMarket(10));
                    yield return new WaitForSecondsRealtime(2.7f);
                    yield return Picture("Flight");
                    // The first time the wagon waits above the roofs, at the one window that is lit for nobody in particular.
                    for(float until=Time.realtimeSinceStartup+20f;Time.realtimeSinceStartup<until && !GameObject.Find("Thought");) yield return null;
                    yield return new WaitForSecondsRealtime(1.7f);
                    yield return Picture("LastWindow");
                    Click("StoryNext");
                    StringAssert.Contains("nothing to sell",GameObject.Find("Thought").GetComponent<Text>().text);
                    Click("StoryNext");
                    Assert.IsNull(GameObject.Find("Thought"));
                    yield return Arrive(PlumTown.Scene,"Silk");
                    Assert.IsNull(GameObject.Find("Riverside"));
                    yield return new WaitForSecondsRealtime(2.6f);
                    Assert.True(PlumTown.Live.Eye.Away);
                    CaptureWorld("Arrival");
                    yield return new WaitForSecondsRealtime(1.85f);
                    CaptureWorld("Descent");
                    Assert.AreEqual(15,clock.CurrentHour);
                    yield return Arrive(PlumTown.Scene,"RoadJournal");
                    Assert.False(PlumTown.Live.Eye.Away);
                    CaptureWorld("Market");
                    if(Application.companyName.StartsWith("MilkyzStudioQA"))
                    {
                        var lens=Camera.main.transform;
                        var originalPosition=lens.position;
                        void ViewAt(string label,Vector2 center)
                        {
                            lens.position=new Vector3(center.x,center.y,originalPosition.z);
                            CaptureWorld(label);
                        }
                        try
                        {
                            foreach(var building in PlumMap.Houses)
                                ViewAt("Front_"+building.Art,building.At+Vector2.up*2f);
                            ViewAt("SouthGate",PlumMap.SouthBridge);
                            ViewAt("GrandBridge",PlumMap.GrandBridge);
                            ViewAt("LanternSquare",PlumMap.Square);
                            ViewAt("WestGate",PlumMap.WestGate);
                            ViewAt("Lake",PlumMap.Lake);
                            foreach(var face in PlumMap.Faces)
                                ViewAt("Governor"+System.Array.IndexOf(PlumMap.Faces,face),new Vector2(face,PlumMap.FaceY));
                        }
                        finally
                        {
                            lens.position=originalPosition;
                            FantasyMerchant.World.WorldMood.FrameFor(Camera.main);
                        }
                    }
                    ledger=Object.FindFirstObjectByType<LedgerSystem>();
                    bag=HeroInventorySystem.Instance;
                    var scene=Object.FindFirstObjectByType<FarlightScene>();
                    var town=PlumTown.Live;
                    IEnumerator Use(SeaSpot spot)
                    {
                        Assert.IsNotNull(spot);
                        town.Bring((Vector2)spot.transform.position+Vector2.down*.85f);
                        for(int j=0;j<40 && !spot.Near;j++) yield return null;
                        Assert.True(spot.Near,spot.name+" near "+string.Join(",",Object.FindObjectsByType<SeaSpot>(FindObjectsSortMode.None).Where(s=>s.Near).Select(s=>s.name)));
                        spot.Use();
                    }
                    IEnumerator Gate(int i)
                    {
                        var person=town.Who(PlumFolk.All[i].Id);
                        yield return Use(person.Spot);
                        Assert.IsNotNull(GameObject.Find("Square") ?? GameObject.Find("JUN.FIRST.0"),person.Id);
                    }
                    var weather=Object.FindFirstObjectByType<WeatherSystem>();
                    var seasons=Object.FindFirstObjectByType<SeasonSystem>();
                    Assert.IsNotNull(weather);
                    Assert.IsNotNull(seasons);
                    var savedSky=weather.CurrentWeather;
                    var oldDay=(int)seasons.CurrentSeason*40+seasons.DayInSeason;
                    Assert.True(PlumGround.Open(PlumMap.Landing));
                    Assert.True(PlumGround.Open(PlumMap.SouthBridge));
                    Assert.False(PlumGround.Open(PlumMap.SouthBridge+Vector2.right*6));
                    Assert.NotNull(town.Built.Wagon);
                    Assert.AreEqual(PlumFolk.All.Length,town.Everybody.Count());
                    foreach(var house in PlumMap.Houses)
                    {
                        var entrance=GameObject.Find(house.Art+"Door");
                        if(!entrance) continue;
                        yield return Use(entrance.GetComponent<SeaSpot>());
                        Assert.NotNull(GameObject.Find("Resident"));
                        yield return Picture("Room_"+house.Art);
                        Click("Exit");
                    }
                    seasons.RefreshSeason(41);
                    weather.RestoreSavedWeather(WeatherType.Sunny);
                    Assert.AreEqual(75,book.Visit.Quote(0,1));
                    weather.RestoreSavedWeather(WeatherType.HeavyRain);
                    yield return null;
                    Assert.AreEqual(Mathf.RoundToInt(75*1.02f),book.Visit.Quote(0,1));
                    CaptureWorld("Rain");
                    Assert.AreEqual(.92f,WeatherMovementSpeedRules.ResolveSpeedMultiplier(weather.CurrentWeather,true),.001f);
                    weather.RestoreSavedWeather(WeatherType.Foggy);
                    yield return null;
                    CaptureWorld("Fog");
                    Assert.AreEqual(1f,WeatherMovementSpeedRules.ResolveSpeedMultiplier(weather.CurrentWeather,true),.001f);
                    seasons.RefreshSeason(81);
                    weather.RestoreSavedWeather(WeatherType.Freezing);
                    yield return null;
                    Assert.AreEqual(Mathf.RoundToInt(75*1.15f*1.08f),book.Visit.Quote(0,1));
                    CaptureWorld("Winter");
                    Assert.AreEqual(.9f,WeatherMovementSpeedRules.ResolveSpeedMultiplier(weather.CurrentWeather,true),.001f);
                    seasons.RefreshSeason(oldDay);
                    weather.RestoreSavedWeather(savedSky);
                    yield return Gate(0);
                    yield return Picture("Person0");
                    Click("Sell0"); Click("Cancel");
                    Assert.AreEqual(11,inventory.GetCount("Tomato"));
                    int unit=book.Visit.Quote(0,1);
                    Assert.Greater(unit,0);
                    int soldToday=MerchantExpSaleBridge.SaleGoldToday;
                    for(int n=0;n<10;n++) { Click("Sell0"); Click("ConfirmSale"); }
                    Assert.Zero(book.Visit.Left(0));
                    Assert.AreEqual(1,inventory.GetCount("Tomato"));
                    Assert.AreEqual(startGold+unit*10,ledger.Gold);
                    Assert.AreEqual(soldToday+unit*10,MerchantExpSaleBridge.SaleGoldToday,"Old Bao's gold is a sale like any other");
                    Click("Square");
                    yield return Picture("QuayRoom0");
                    Click("Exit");
                    for(int n=1;n<8;n++)
                    {
                        if(n==6) Assert.True(bag.TryAddItem(hero,"sea_snail",1));
                        yield return Gate(n);
                        if(n==7)
                        {
                            // The first word with Jun is about the other shore. It is said once; the next time he is spoken to he is at his desk.
                            yield return null;
                            Assert.That(Camera.main.transform.position.y,Is.EqualTo(-25.5f).Within(.1f));
                            CaptureWorld("OtherShore");
                            yield return Picture("OtherShoreWords");
                            for(int j=0;j<3;j++) Click("StoryNext");
                            yield return null; yield return null;
                            Assert.That(Camera.main.transform.position.x,Is.EqualTo(FantasyMerchant.Player.PlayerStats.Instance.transform.position.x).Within(6f),"the view is back with the hero");
                        }
                        if(n==6)
                        {
                            SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                            Click("SeaGift"); ErrorModalController.Hide();
                            Assert.AreEqual(1,bag.CountItem(hero,"sea_snail"));
                            Click("SeaGift");
                            Assert.AreEqual(0,bag.CountItem(hero,"sea_snail"));
                            yield return Picture("Snail");
                            Click("StoryNext");
                            Assert.IsNull(GameObject.Find("SeaGift"));
                        }
                        yield return Picture("Person"+n);
                        if(n==4)
                        {
                            var initialVisit=JsonUtility.ToJson(runtime.Book.Visit);
                            JsonUtility.FromJsonOverwrite("{\"affection\":[0,0,0,50,50,0,50,50]}",runtime.Book.Visit);
                            Click("Bond");
                            Assert.True(bag.TryAddItem(hero,"Moonflower",1));
                            Click("Gift"); Click("GiftItem0"); Click("GiveGift");
                            Assert.AreEqual(60,runtime.Book.Visit.Points(4));
                            Assert.Zero(bag.CountItem(hero,"Moonflower"));
                            Click("Heart0"); Click("Back"); Click("Heart1");
                            yield return Picture("LanternI");
                            Assert.True(runtime.Book.Has(DebtClue.Lantern));
                            Click("Back"); Click("Shop");
                            JsonUtility.FromJsonOverwrite(initialVisit,runtime.Book.Visit);
                        }
                        if(n==3) { Click("BuyBait"); Click("Cancel"); Click("BuyBait"); Click("ConfirmBait"); }
                        if(n<=5)
                        {
                            int offer=new[]{0,0,6,9,10,14}[n];
                            Click("Offer"+offer); yield return Picture("Review"+n); Click("Cancel");
                            Click("Offer"+offer); Click("Buy");
                            if(n==1) { Click("Offer3"); Click("Buy"); }
                        }
                        Click("Square");
                        if(n<7) { Assert.NotNull(GameObject.Find("Keeper")); yield return Picture("QuayRoom"+n); Click("Exit"); }
                        Assert.True(book.Visit.Met(n));
                    }
                    yield return Gate(3); Click("Square"); Click("Exit");
                    Assert.AreEqual(2,book.Visit.Points(3));
                    // Exercise the road as an optional detour. Restore the campaign for the day 11+ tests.
                    var dusk=Object.FindFirstObjectByType<TimeSystem>();
                    var priorHour=dusk.CurrentHour;
                    dusk.SetHourSilently(19);
                    var priorFair=JsonUtility.ToJson(book.Fair);
                    JsonUtility.FromJsonOverwrite("{\"gifts\":32}",book.Fair);
                    yield return Use(GameObject.Find("DreamBridge").GetComponent<SeaSpot>());
                    ContinueStory(2);
                    yield return Picture("DreamBridge");
                    ContinueStory(3);
                    JsonUtility.FromJsonOverwrite(priorFair,book.Fair);
                    dusk.SetHourSilently(priorHour);
                    string beforeRoad=JsonUtility.ToJson(book);
                    void ContinueStory(int pages)
                    {
                        for(int j=0;j<pages;j++) Click("StoryNext");
                    }
                    JsonUtility.FromJsonOverwrite("{\"affection\":[0,0,0,0,0,0,0,80]}",book.Visit);
                    yield return Gate(7);
                    Click("SeeContract"); ContinueStory(3);
                    yield return new WaitForSecondsRealtime(.65f);
                    Assert.NotNull(GameObject.Find("JunAtLantern"));
                    Assert.That(Camera.main.transform.position.x,Is.EqualTo(PlumMap.Last.x-.7f).Within(.1f));
                    CaptureWorld("JunAtLantern");
                    ContinueStory(1);
                    Assert.False(book.Road.Seen(PlumBeat.Jun),"first he stands still for a while");
                    Assert.NotNull(GameObject.Find("KeptPlace"));
                    Assert.IsNull(GameObject.Find("StoryNext"));
                    yield return new WaitForSecondsRealtime(2f);
                    yield return Tongues("StandStill");
                    ContinueStory(3);
                    yield return null; yield return null;
                    Assert.True(book.Road.Seen(PlumBeat.Jun));
                    Assert.IsNull(GameObject.Find("KeptPlace"));
                    Assert.IsNull(GameObject.Find("JunAtLantern"));
                    Assert.Less(Camera.main.transform.position.x,30f);
                    JsonUtility.FromJsonOverwrite(beforeRoad,book);
                    Click("Cup");
                    yield return Picture("PlumTea");
                    if(Application.companyName.StartsWith("MilkyzStudioQA"))
                    {
                        GameLanguage.Speak(3);
                        try { yield return Picture("PlumThai"); }
                        finally { GameLanguage.Speak(0); }
                    }
                    ContinueStory(4);
                    Assert.True(book.Road.Seen(PlumBeat.Tea));
                    town.Bring(new Vector2(46.9f,PlumMap.WestGate.y));
                    yield return Arrive(PlumTown.Scene,"StoryNext");
                    ContinueStory(5);
                    Assert.True(book.Road.Exploring);
                    for(int shopIndex=0;shopIndex<7;shopIndex++)
                    {
                        yield return Gate(shopIndex); Click("Square");
                        Click("Observe");
                        ContinueStory(shopIndex==6?4:3);
                        Click("Exit");
                    }
                    Assert.True(book.Road.AllShops);
                    book.RecordPage(3);
                    book.RecordPage(2);
                    yield return Gate(6); Click("Square"); Click("InspectSeal"); ContinueStory(2); Click("Exit");
                    yield return Use(GameObject.Find("LastLamp").GetComponent<SeaSpot>());
                    ContinueStory(4);
                    Click("RoadJournal");
                    Click("PQ1"); Click("Card1"); Click("Card2");
                    yield return Picture("PlumQuestions");
                    Click("Answer2"); Click("CloseRoad");
                    yield return Gate(6); Click("Square"); Click("InspectMap"); ContinueStory(5);
                    Assert.False(book.Road.Seen(PlumBeat.Map),"the cup belongs to the map");
                    Assert.NotNull(GameObject.Find("Steam"));
                    yield return Tongues("KeptCup");
                    ContinueStory(3);
                    Assert.True(book.Road.Seen(PlumBeat.Map));
                    Click("Exit");
                    yield return Gate(0); Click("Square"); Click("InspectDrawer"); ContinueStory(2);
                    yield return new WaitForSecondsRealtime(2f);
                    Assert.NotNull(GameObject.Find("PH4.STEP.0"));
                    ContinueStory(3);
                    Assert.True(book.Road.Evidence(4));
                    Click("Exit");
                    yield return Gate(6); Click("Square"); Click("InspectReceipt"); ContinueStory(5); Click("Exit");
                    Click("RoadJournal");
                    Click("PQ2"); Click("Card5"); Click("Card3"); Click("Answer0");
                    Click("PQ3"); Click("Card2"); Click("Card4"); Click("Answer1"); Click("CloseRoad");
                    yield return Gate(7); Click("FinalReply");
                    yield return Picture("PlumChoice");
                    Click("ReplyA"); ContinueStory(2);
                    Assert.True(book.Road.Complete);
                    Assert.True(HouseDecorationSystem.Instance.TryConsumeFromVirtualInventory("LAST_01",1));
                    book.RecordPage(4);
                    book.RecordPage(5);
                    Assert.True(book.ApplyRoadEnding(RoadEnding.Sign,runtime.Day));
                    yield return Use(GameObject.Find("Records").GetComponent<SeaSpot>());
                    yield return Picture("PlumStudy");
                    Click("Exit");
                    Click("InspectEpilogue"); ContinueStory(3);
                    yield return Picture("PlumSpring");
                    ContinueStory(5);
                    Assert.True(book.Road.Seen(PlumBeat.Epilogue));
                    Click("RoadJournal");
                    yield return Tongues("PlumJournal");
                    Click("CloseRoad");
                    // Only a road that is open every day, and only the blank contract, bring the chair to the far side.
                    foreach(var ending in new[]{RoadEnding.Pay,RoadEnding.Town,RoadEnding.Sign})
                        foreach(int contract in new[]{16,0})
                        {
                            JsonUtility.FromJsonOverwrite("{\"events\":0,\"clues\":"+contract+",\"ending\":"+(int)ending+",\"signedOn\":"+runtime.Day+"}",book.Road);
                            yield return Gate(0); Click("Square"); Click("Exit");
                            Click("InspectEpilogue");
                            int chair=contract!=0 && ending!=RoadEnding.Sign?3:0;
                            for(int leaf=0;leaf<8+chair;leaf++)
                            {
                                string at=ending+" "+contract+" page "+leaf;
                                Assert.AreEqual(leaf>0 && leaf<=chair,GameObject.Find("KeptPlace")!=null,at);
                                Assert.AreEqual(leaf>chair,GameObject.Find("Home")!=null,at);
                                Assert.AreEqual(leaf==chair+3,GameObject.Find("Spring")!=null,at);
                                if(chair>0 && leaf==3 && ending==RoadEnding.Pay) yield return Tongues("FarSide");
                                Click("StoryNext");
                                yield return null;
                            }
                            Assert.True(book.Road.Seen(PlumBeat.Epilogue));
                        }
                    JsonUtility.FromJsonOverwrite(beforeRoad,book);
                    Assert.True(runtime.Save());
                    Assert.AreEqual(1,bag.CountItem(hero,"NolandBaitGold"));
                    yield return Use(GameObject.Find("ToMarket").GetComponent<SeaSpot>());
                    yield return Arrive("Main","Skip");
                    Click("Skip");
                    ledger=Object.FindFirstObjectByType<LedgerSystem>();
                    bag=HeroInventorySystem.Instance;
                    Assert.False(book.Visit.CanBoard(10));
                    Assert.False(book.Visit.AtMarket(10));
                    Assert.AreEqual(16,clock.CurrentHour);
                    Assert.AreEqual(startGold+unit*10-new[]{34,60,400,90,120,320,250}.Sum(Pays),ledger.Gold);
                    Assert.AreEqual(100,book.Visit.Fare);
                    Assert.False(MenuPause.Held);
                    inventory.AddItem("CatchFishRare",1);
                    yield return null; yield return null;
                    Click("JournalButton"); Click("Known Faces");
                    var idsInTown=new[]{"bao","hua","dou","yushan","lian","gu","cha","jun"};
                    for(int i=0;i<idsInTown.Length;i++)
                    {
                        Assert.AreEqual(idsInTown[i],PlumFolk.All[i].Id);
                        var face=PlumArt.Get("hf_"+idsInTown[i]);
                        Assert.IsNotNull(face,idsInTown[i]);
                        Assert.AreSame(face,GameObject.Find("Face"+i).GetComponent<UnityEngine.UI.Image>().sprite,idsInTown[i]);
                    }
                    yield return Picture("Locals"); Click("Orders"); Click("Tide"); Click("Cook0"); Click("Close");
                    Assert.AreEqual(1,bag.CountItem(hero,"SunspiceFish"));
                    Assert.True(runtime.Book.Visit.Stock.TideActive(10));
                    save.LoadGame();
                    Assert.AreEqual(startGold+unit*10-new[]{34,60,400,90,120,320,250}.Sum(Pays),ledger.Gold);
                    Assert.False(runtime.Book.Visit.CanBoard(10));
                    Assert.AreEqual(2,runtime.Book.Visit.Points(3));
                    Assert.True(runtime.Book.Visit.Stock.Learned(0));
                    Assert.AreEqual(1,runtime.Book.Visit.Stock.Tiles);
                    Assert.AreEqual(1,bag.CountItem(hero,"StarMelonSeed"));
                    Assert.Greater(HouseDecorationSystem.Instance.GetVirtualCount("FEST_09"),0);
                    save.LoadGame();
                    book = runtime.Book;
                    Assert.True(book.Solved(1) && book.HasPage(1));
                    for (int i=0;i<4;i++) Assert.True(book.Has((DebtClue)i));
                }
                var main=SceneManager.GetActiveScene();
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/CityIndoor.unity",new LoadSceneParameters(LoadSceneMode.Additive));
                var city=SceneManager.GetSceneByName("CityIndoor");
                SceneManager.SetActiveScene(city);
                for(int frame=0;frame<15;frame++) yield return null;
                var power=FantasyMerchant.Utilities.UtilitiesManager.Instance.Electricity;
                int tier=power.Tier;
                try
                {
                    power.SetTierForTesting(3);
                    DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(20);
                    clock.SetHourSilently(19);
                    OnboardingSaveBridge.CompleteTitleSelectionForSession();
                    OnboardingTitleScreenModal.Hide();
                    WelcomeModal.Hide();
                    yield return null; yield return null;
                    book=runtime.Book;
                    var fair=book.Fair;
                    Assert.AreEqual(21,fair.Date);
                    Assert.Greater(fair.Lineup,0);
                    Click("JournalButton");
                    yield return Picture("NightMarket");
                    int vendor=Enumerable.Range(0,8).First(fair.Here);
                    Click("Shopkeeper"+vendor);
                    yield return Picture("Request");
                    int id=fair.Request(vendor);
                    var request=LanternFair.Requests[id];
                    Click("TakeOrder");
                    Assert.AreEqual(26,fair.Due(vendor));
                    inventory.AddItem(request.item,request.amount);
                    Click("FairBack"); Click("Notes"); Click("Send"+vendor);
                    var wallet=Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
                    Assert.IsTrue(wallet);
                    int before=wallet.Gold;
                    Click("Cancel"); Assert.AreEqual(before,wallet.Gold);
                    int earned=wallet.GetTodaySummary().GoldEarned;
                    int stored=inventory.GetCount(request.item);
                    SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                    Click("Send"+vendor); Click("Fulfil");
                    ErrorModalController.Hide();
                    Assert.AreEqual(before,wallet.Gold);
                    Assert.AreEqual(earned,wallet.GetTodaySummary().GoldEarned);
                    Assert.AreEqual(stored,inventory.GetCount(request.item));
                    fair=runtime.Book.Fair;
                    Assert.Zero(fair.Trust(vendor));
                    Click("Send"+vendor); Click("Fulfil");
                    Assert.AreEqual(before+request.gold,wallet.Gold);
                    Assert.AreEqual(5,fair.Trust(vendor));
                    Click("Close");
                    save.LoadGame();
                    Assert.AreEqual(5,runtime.Book.Fair.Trust(vendor));
                    Assert.AreEqual(before+request.gold,wallet.Gold);
                    OnboardingSaveBridge.CompleteTitleSelectionForSession();
                    OnboardingSaveBridge.MarkWelcomeSeen();
                    OnboardingTitleScreenModal.Hide();
                    WelcomeModal.Hide();
                    power.SetTierForTesting(3);
                    var relation=FantasyMerchant.NPC.NPCRelationshipSystem.Instance;
                    var names=new[]{"niko","namisa","astra","rawin"};
                    foreach(var name in names)
                    {
                        Assert.True(relation.TryGetRelationshipState(name,out var state));
                        state.redHearts=2;
                    }
                    clock.SetHourSilently(19);
                    yield return null; yield return null;
                    Assert.False(MenuPause.GameStandsStill,"UI paused after loading");
                    Assert.True(OnboardingSaveBridge.IsEntryFlowComplete(),"onboarding");
                    Assert.AreEqual("CityIndoor",SceneManager.GetActiveScene().name);
                    int product=Enumerable.Range(0,LanternFair.Stock.Length).First(i=>runtime.Book.Fair.Here(LanternFair.Stock[i].who));
                    var goods=LanternFair.Stock[product];
                    var buyer=HeroInventorySystem.Instance;
                    string buyerId=FarmPlotHeroBagBridge.ResolveActiveHeroId();
                    buyer.ApplyBagSnapshot(buyerId,null);
                    int funds=wallet.Gold;
                    Click("JournalButton"); Click("Shopkeeper"+goods.who); Click("Shop");
                    yield return Picture("Retail");
                    Click("Buy"+product); Click("Cancel");
                    Assert.AreEqual(funds,wallet.Gold);
                    SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                    Click("Buy"+product); Click("BuyNow"); ErrorModalController.Hide();
                    Assert.AreEqual(funds,wallet.Gold);
                    Assert.Zero(buyer.CountItem(buyerId,goods.item));
                    Assert.AreEqual(goods.limit,runtime.Book.Fair.Left(product));
                    yield return null;
                    Click("Buy"+product); Click("BuyNow"); Click("Close");
                    Assert.AreEqual(funds-(goods.fixedPrice?goods.price:Pays(goods.price)),wallet.Gold);
                    save.LoadGame();
                    Assert.AreEqual(goods.limit-1,runtime.Book.Fair.Left(product));
                    Assert.AreEqual(1,buyer.CountItem(buyerId,goods.item));
                    Assert.AreEqual(funds-(goods.fixedPrice?goods.price:Pays(goods.price)),wallet.Gold);
                    OnboardingSaveBridge.CompleteTitleSelectionForSession();
                    OnboardingSaveBridge.MarkWelcomeSeen();
                    OnboardingTitleScreenModal.Hide(); WelcomeModal.Hide();
                    power.SetTierForTesting(3);
                    clock.SetHourSilently(19);
                    yield return null; yield return null;
                    Click("JournalButton");
                    for(int i=0;i<4;i++)
                    {
                        Click("Ledger"); Click("Witnesses"); Click("Witness"+i);
                        if(i==2) Click("AskAstra");
                        if(i==3) { yield return Picture("Witness"); Click("Slip"); yield return Picture("Slip"); }
                        Click("Today");
                    }
                    Click("Clues"); Click("Q2"); Click("Pick3"); Click("Pick4"); Click("Answer3");
                    Assert.True(runtime.Book.Solved(2));
                    Click("Close");
                    int trades=0;
                    for(int d=22;d<=56 && trades<3;d++)
                    {
                        DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(d-1);
                        clock.SetHourSilently(19);
                        yield return null; yield return null;
                        if(!runtime.Book.Fair.Masked) continue;
                        string barterId=new[]{"RareWood","GoldenMushroom","Crystal"}[trades];
                        inventory.AddItem(barterId,4);
                        var hungry=FantasyMerchant.Player.PlayerStats.Instance;
                        int hp=hungry.CurrentHp;
                        if(trades==0) hungry.ApplyRuntimeVitals(1,hungry.CurrentStamina,hungry.MaxHp,hungry.PlainMaxStamina);
                        Click("JournalButton"); Click("Mask");
                        if(trades==0)
                        {
                            SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                            Click("FreeFish"); ErrorModalController.Hide();
                            Assert.False(runtime.Book.Fair.SharedFish);
                            yield return null;
                            Click("FreeFish");
                            Assert.True(runtime.Book.Fair.SharedFish);
                            Assert.IsNull(GameObject.Find("FreeFish"));
                            hungry.ApplyRuntimeVitals(hp,hungry.CurrentStamina,hungry.MaxHp,hungry.PlainMaxStamina);
                        }
                        Click("OfferPart"+trades);
                        if(trades==0) yield return Picture("Scale");
                        Click("Trade");
                        if(trades==2){ yield return Picture("TradeMirror"); Click("ReadNote"); }
                        if(trades==0)
                        {
                            Click("Back");
                            Assert.AreEqual("Masked Merchant",GameObject.Find("Speaker").GetComponent<Text>().text);
                            yield return Picture("WeighingHand");
                            Click("Next"); Click("Next"); Click("Next");
                            Assert.IsNull(Words);
                        }
                        Click("Close");
                        Assert.True(runtime.Book.Has(DebtClue.Note));
                        trades++;
                    }
                    Assert.True(runtime.Book.HasPage(2));
                    yield return null; yield return null;
                    Click("JournalButton"); Click("Ledger"); Click("Reflection2");
                    SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                    Click("Reflect0"); ErrorModalController.Hide();
                    Assert.False(runtime.Book.VisitedMirror(2));
                    yield return null;
                    Click("Reflect0");
                    Assert.True(runtime.Book.HasReply(2,0));
                    yield return Picture("ShopMirror");
                    Click("Close");
                    int next=runtime.Book.Fair.Date;
                    for(int d=next+1;d<=next+12;d++)
                    {
                        DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(d-1);
                        clock.SetHourSilently(19);
                        yield return null; yield return null;
                        if(!runtime.Book.Fair.Masked) continue;
                        inventory.AddItem("Crystal",2);
                        Click("JournalButton"); Click("Mask"); Click("Exchange");
                        yield return Picture("Swaps");
                        Click("Swap0"); Click("SwapNow"); Click("Close");
                        Assert.True(runtime.Book.Fair.Exchanged);
                        break;
                    }
                    Assert.AreEqual(3,buyer.CountItem(buyerId,"StarMelonSeed"));
                    yield return null;
                    Click("JournalButton"); Click("Clues");
                    yield return Tongues("EvidenceTabs");
                    var menu=GameObject.Find("NightpawBinding").transform.parent;
                    Assert.AreNotSame(menu.Find("Today").GetComponent<Button>().image.sprite,menu.Find("Clues").GetComponent<Button>().image.sprite);
                    Assert.AreNotSame(menu.Find("Folio1").GetComponent<UnityEngine.UI.Image>().sprite,menu.Find("Folio5").GetComponent<UnityEngine.UI.Image>().sprite);
                    Click("Q3"); Click("Pick6"); Click("Pick7"); Click("Answer1");
                    Click("Close");
                    save.LoadGame();
                    Assert.True(runtime.Book.Solved(3));
                    OnboardingSaveBridge.CompleteTitleSelectionForSession();
                    OnboardingSaveBridge.MarkWelcomeSeen();
                    OnboardingTitleScreenModal.Hide(); WelcomeModal.Hide();
                    power.SetTierForTesting(3);
                    var giftStore=HouseDecorationSystem.Instance;
                    int prior=giftStore.GetVirtualCount("FAIR_06");
                    int start=runtime.Book.Fair.Date;
                    for(int day=start+1;day<=start+80;day++)
                    {
                        DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(day-1);
                        clock.SetHourSilently(19);
                        yield return null; yield return null;
                        var night=runtime.Book.Fair;
                        if(!night.Here(5)) continue;
                        int job=night.Request(5);
                        Assert.True(night.Take(5,3,job) && night.Complete(5,job));
                        if(night.Trust(5)<60) continue;
                        Assert.True(buyer.TryAddItem(buyerId,"sea_mirror",1));
                        Assert.True(buyer.TryAddItem(buyerId,"sea_manta",1));
                        Click("JournalButton");
                        yield return new WaitForSecondsRealtime(.67f);
                        Assert.True(runtime.Book.SawReflection);
                        Assert.AreEqual(1,buyer.CountItem(buyerId,"sea_mirror"));
                        yield return Picture("Mirrorfish");
                        Click("Shopkeeper5"); Click("SeaGift");
                        Assert.AreEqual(1,buyer.CountItem(buyerId,"sea_manta"));
                        Click("Back"); Click("Shop");
                        int oldCount=giftStore.GetVirtualCount("FAIR_09");
                        Click("Buy8"); Click("BuyNow");
                        Assert.AreEqual(oldCount+1,giftStore.GetVirtualCount("FAIR_09"));
                        SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                        Click("Back"); ErrorModalController.Hide();
                        Assert.False(runtime.Book.Fair.Received(5));
                        Assert.AreEqual(prior,giftStore.GetVirtualCount("FAIR_06"));
                        yield return null;
                        Click("FairBack"); Click("Listen"); yield return Picture("Gift");
                        Click("Continue"); Click("Close");
                        Assert.True(runtime.Book.Fair.Received(5));
                        save.LoadGame();
                        Assert.AreEqual(oldCount+1,giftStore.GetVirtualCount("FAIR_09"));
                        Assert.True(runtime.Book.Fair.Received(5));
                        OnboardingSaveBridge.CompleteTitleSelectionForSession();
                        OnboardingSaveBridge.MarkWelcomeSeen();
                        OnboardingTitleScreenModal.Hide(); WelcomeModal.Hide();
                        yield return null; yield return null;
                        Click("JournalButton"); Click("Known Faces"); Click("Memories"); Click("Replay5");
                        Click("Listen"); Click("Continue"); Click("Close");
                        break;
                    }
                    Assert.AreEqual(prior+1,giftStore.GetVirtualCount("FAIR_06"));
                    power.SetTierForTesting(3);
                    int reportsStart=runtime.Book.Fair.Date;
                    for(int day=reportsStart+1;day<=reportsStart+12;day++)
                    {
                        DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(day-1);
                        clock.SetHourSilently(19);
                        yield return null; yield return null;
                        if(!runtime.Book.Fair.Here(7)) continue;
                        int purse=wallet.Gold;
                        var talk=Object.FindFirstObjectByType<FantasyMerchant.NPC.TalkInteraction>(FindObjectsInactive.Include);
                        Assert.IsTrue(talk);
                        typeof(FantasyMerchant.NPC.TalkInteraction).GetMethod("ShowRegularDialogueFor",BindingFlags.Instance|BindingFlags.NonPublic)
                            .Invoke(talk,new object[]{"marisa","Marisa"});
                        var dialogue=DialoguePanel.Instance;
                        Assert.True(dialogue.IsOpen);
                        var body=typeof(DialoguePanel).GetField("bodyText",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(dialogue);
                        string words=(string)body.GetType().GetProperty("text").GetValue(body);
                        StringAssert.Contains(runtime.Book.Fair.SecondTrader(),words);
                        dialogue.Close();
                        yield return null;
                        Click("JournalButton"); Click("Shopkeeper7"); Click("Shop");
                        Click("Almanac"); Click("ConfirmNews");
                        yield return Picture("Almanac");
                        Click("Back"); Click("Rumor"); Click("ConfirmNews");
                        Click("Back"); Click("Trail"); Click("Back"); Click("Close");
                        Assert.AreEqual(purse-160,wallet.Gold);
                        save.LoadGame();
                        Assert.AreEqual(day,runtime.Book.Fair.ReportDate(true));
                        Assert.Greater(runtime.Book.Fair.GuestDay,day);
                        Assert.AreEqual(purse-160,wallet.Gold);
                        break;
                    }
                    Assert.Greater(runtime.Book.Fair.ReportDate(true),reportsStart);
                    power.SetTierForTesting(3);
                    OnboardingSaveBridge.CompleteTitleSelectionForSession();
                    OnboardingSaveBridge.MarkWelcomeSeen();
                    OnboardingTitleScreenModal.Hide(); WelcomeModal.Hide();
                    yield return null; yield return null;
                    Click("JournalButton"); Click("Known Faces"); Click("News"); Click("Sky"); Click("Back"); Click("Visit"); Click("Close");
                    int mothStart=runtime.Book.Fair.Date;
                    for(int day=mothStart+1;day<=mothStart+12;day++)
                    {
                        DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(day-1);
                        clock.SetHourSilently(19);
                        yield return null; yield return null;
                        var stall=runtime.Book.Fair;
                        if(!stall.Here(6)) continue;
                        int purse=wallet.Gold;
                        var bundle=stall.Parcel;
                        int owned=buyer.CountItem(buyerId,bundle.item);
                        inventory.AddItem("InscriptionShard",1);
                        Click("JournalButton"); Click("Shopkeeper6"); Click("Shop");
                        yield return Picture("Moth");
                        int soldBefore=MerchantExpSaleBridge.SaleGoldToday;
                        Click("SellShard"); Click("BuyNow");
                        Assert.AreEqual(purse+360,wallet.Gold);
                        Assert.AreEqual(soldBefore+360,MerchantExpSaleBridge.SaleGoldToday);
                        Click("Parcel"); Click("Cancel");
                        Assert.AreEqual(2,stall.ParcelsLeft);
                        SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                        Click("Parcel"); Click("TakeParcel"); ErrorModalController.Hide();
                        Assert.AreEqual(purse+360,wallet.Gold);
                        Assert.AreEqual(owned,buyer.CountItem(buyerId,bundle.item));
                        Assert.AreEqual(2,runtime.Book.Fair.ParcelsLeft);
                        yield return null;
                        Click("Parcel"); Click("TakeParcel"); Click("Close");
                        save.LoadGame();
                        Assert.AreEqual(purse+160,wallet.Gold);
                        Assert.AreEqual(owned+bundle.amount,buyer.CountItem(buyerId,bundle.item));
                        break;
                    }
                    Assert.AreEqual(1,runtime.Book.Fair.ParcelsLeft);
                    OnboardingSaveBridge.CompleteTitleSelectionForSession();
                    OnboardingSaveBridge.MarkWelcomeSeen();
                    OnboardingTitleScreenModal.Hide(); WelcomeModal.Hide();
                    power.SetTierForTesting(3);
                    clock.SetHourSilently(19);
                    yield return null; yield return null;
                    JsonUtility.FromJsonOverwrite("{\"affection\":[0,0,0,50,50,0,50,50]}",runtime.Book.Visit);
                    JsonUtility.FromJsonOverwrite("{\"affinity\":6}",runtime.Book.Third);
                    Click("JournalButton"); Click("Ledger"); Click("PageThree"); Click("Unseal");
                    yield return Picture("Postmark");
                    Click("Next"); Click("Next");
                    Click("Clues"); Click("Q4"); Click("Pick8"); Click("Pick9"); Click("Answer4");
                    Click("Back"); Click("Q5"); Click("Pick2"); Click("Pick5"); Click("Answer2"); Click("Close");
                    Assert.True(runtime.Book.Solved(5));
                    int maskStart=runtime.Book.Fair.Date;
                    for(int d=maskStart+1;d<=maskStart+30;d++)
                    {
                        DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(d-1);
                        clock.SetHourSilently(19);
                        yield return null; yield return null;
                        if(!runtime.Book.Fair.Masked) continue;
                        Click("JournalButton"); Click("Mask");
                        yield return new WaitForSecondsRealtime(2.5f);
                        Click("Tap");
                        yield return new WaitForSecondsRealtime(1.6f);
                        yield return Picture("Taps");
                        yield return new WaitForSecondsRealtime(7.2f);
                        Assert.True(runtime.Book.Third.Tapped);
                        Click("Q5"); Click("Replay"); Click("Skip"); Click("Close");
                        save.LoadGame();
                        break;
                    }
                    Assert.True(runtime.Book.Third.Tapped);
                }
                finally { power.SetTierForTesting(tier); SceneManager.SetActiveScene(main); }
                yield return SceneManager.UnloadSceneAsync(city);
                OnboardingSaveBridge.CompleteTitleSelectionForSession();
                OnboardingSaveBridge.MarkWelcomeSeen();
                OnboardingTitleScreenModal.Hide(); WelcomeModal.Hide();
                if(home.IsInsideHouse)home.ExitHouse();
                HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(door.transform.position);
                int sealedDay=runtime.Day;
                var lich=FantasyMerchant.Combat.Dungeon.DungeonFloorBosses.For(7);
                var arena=SceneManager.CreateScene("Dungeon");
                var dungeon=FantasyMerchant.Combat.Dungeon.DungeonSystem.Instance;
                bool temporary=!dungeon;
                if(temporary)dungeon=new GameObject("ArchiveQA").AddComponent<FantasyMerchant.Combat.Dungeon.DungeonSystem>();
                var floorField=dungeon.GetType().GetField("currentFloor",BindingFlags.Instance|BindingFlags.NonPublic);
                int originalFloor=dungeon.CurrentFloor;
                try
                {
                    SceneManager.SetActiveScene(arena);
                    floorField.SetValue(dungeon,7);
                    var enemyObject=Object.Instantiate(Resources.Load<GameObject>("Prefabs/Enemies/BasicEnemy"));
                    var foe=enemyObject.GetComponent<SimpleEnemy>();
                    foe.BecomeFloorBoss(lich);
                    foe.TakeDamage(Mathf.CeilToInt(lich.Hp)+1);
                    Assert.True(runtime.Book.Has(DebtClue.Signature));
                    Assert.False(runtime.Book.HasPage(4));
                }
                finally
                {
                    SceneManager.SetActiveScene(main);
                    floorField.SetValue(dungeon,originalFloor);
                    if(temporary)Object.Destroy(dungeon.gameObject);
                }
                yield return SceneManager.UnloadSceneAsync(arena);
                DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(sealedDay);
                clock.SetHourSilently(20);
                yield return null;yield return null;
                Assert.True(runtime.Book.Fourth.Coming(runtime.Day));
                Assert.IsNotNull(GameObject.Find("RibbonBat"));
                Click("JournalButton");Click("Count");yield return Picture("Valerian");
                SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                Click("Invite");ErrorModalController.Hide();
                Assert.False(runtime.Book.HasPage(4));
                yield return null;
                Click("Invite");Assert.True(runtime.Book.HasPage(4));
                Click("Back");Click("Business");Click("Deal3");Click("Agree");
                yield return Picture("Lesson");Click("Close");
                Assert.AreEqual(1,runtime.Book.Fourth.Lessons);
                yield return null;yield return null;
                runtime.Book.Collect(DebtClue.Clerk,runtime.Day);
                Click("JournalButton");Click("Ledger");Click("PageFour");
                Click("File");Click("Read");yield return Picture("FirstSignature");Click("Back");
                Click("Clues");
                Assert.AreEqual(runtime.Book.Road.AllShops || runtime.Book.Road.Settled,GameObject.Find("PlumQuestions")!=null);
                yield return Picture("TwelveClues");
                Click("Evidence11");Click("Read");Click("Back");
                Assert.NotNull(GameObject.Find("Evidence11"));
                string archiveRoad=JsonUtility.ToJson(runtime.Book.Road);
                JsonUtility.FromJsonOverwrite("{\"shops\":127}",runtime.Book.Road);
                Click("Today");Click("Clues");
                yield return Tongues("BothClues");
                Click("PlumQuestions");Click("CloseRoad");
                Click("Evidence11");Click("Back");
                JsonUtility.FromJsonOverwrite(archiveRoad,runtime.Book.Road);
                Click("Ledger");Click("PageFour");
                Click("Q6");Click("Pick10");Click("Pick11");Click("Answer3");
                Assert.True(runtime.Book.Solved(6));Assert.False(runtime.Book.Fourth.Called);
                Click("Name");Click("Call");yield return new WaitForSecondsRealtime(1.5f);
                yield return Picture("Reply");Click("Close");
                Assert.True(home.TryEnterHouseFromDoor(door.transform.position));
                yield return null;yield return null;
                Assert.True(GameObject.Find("GuestTeaTrace"));
                CaptureWorld("Visitor");
                Click("JournalButton");
                Assert.True(GameObject.Find("LostMinute"));
                Click("Ledger");yield return Tongues("LedgerMirrors");Click("PageFour");yield return Tongues("EmptySeal");Click("Glass");
                Click("Mirror2");yield return Picture("Mirror");Click("Close");
                yield return null; yield return null;
                JsonUtility.FromJsonOverwrite("{\"tiles\":6}",runtime.Book.Visit.Stock);
                inventory.AddItem("AurethianTile",6);
                var oldPurse=runtime.Book.Visit.Purse;
                int remaining=runtime.Book.Visit.Left(0);
                Click("JournalButton"); Click("Orders"); Click("TileMap");
                SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                Click("Assemble"); ErrorModalController.Hide();
                Assert.False(runtime.Book.Visit.Stock.Assembled);
                Assert.AreEqual(remaining,runtime.Book.Visit.Left(0));
                yield return null;
                Click("Assemble");
                Assert.True(runtime.Book.Visit.Stock.Assembled);
                Assert.AreEqual(remaining+2,runtime.Book.Visit.Left(0));
                Assert.AreEqual(oldPurse,runtime.Book.Visit.Purse);
                yield return Picture("AurethiaMap"); Click("Close");
                home.ExitHouse();
                save.LoadGame();
                Assert.True(runtime.Book.Fourth.Called);
                Assert.True(runtime.Book.Visit.Stock.Assembled);
                OnboardingSaveBridge.CompleteTitleSelectionForSession();
                OnboardingSaveBridge.MarkWelcomeSeen();
                OnboardingTitleScreenModal.Hide(); WelcomeModal.Hide();
                HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(door.transform.position);
                int cellarDay=runtime.Day+1;
                DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(cellarDay-1);
                runtime.Book.Fourth.Dawn(cellarDay,false,true,99);
                inventory.AddItem("Grape",10);
                clock.SetHourSilently(21);
                yield return null; yield return null;
                Click("JournalButton");Click("Count");Click("Invite");Click("Business");Click("Deal1");Click("Agree");Click("Close");
                Assert.AreEqual(cellarDay+12,runtime.Book.Fourth.Due);
                DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(cellarDay+11);
                clock.SetHourSilently(8);
                yield return null; yield return null;
                Click("JournalButton");Click("Count");Click("Delivery");
                SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                Click("Take");ErrorModalController.Hide();
                Assert.AreEqual(2,runtime.Book.Fourth.Bottles);
                yield return null;
                Click("Take");Click("Close");
                Assert.Zero(runtime.Book.Fourth.Bottles);
                Assert.AreEqual(2,FarmPlotHeroBagBridge.CountItem("CrimsonJuice")+inventory.GetCount("CrimsonJuice"));

                Assert.True(HeroInventorySystem.Instance.TryAddItem(FarmPlotHeroBagBridge.ResolveActiveHeroId(),"Moonflower",1));
                Assert.True(FinalAccount.Pages(runtime.Book));
                clock.SetHourSilently(17);
                yield return null;
                if(home.IsInsideHouse)home.ExitHouse();
                if(runtime.Danger)Object.FindFirstObjectByType<FantasyMerchant.Combat.BossRaid.BossRaidManager>().AbortRaidStateForPersistence();
                Assert.False(runtime.Inside,"indoors");
                Assert.False(runtime.Danger,"raid");
                Assert.AreEqual(17,runtime.Hour);
                Click("JournalButton");Click("Ledger");Click("PageFive");Click("Ink");Click("MixInk");Click("Close");
                Assert.True(runtime.Book.Final.Ink);
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/LakeZone.unity",new LoadSceneParameters(LoadSceneMode.Additive));
                var shore=SceneManager.GetSceneByName(LakeNavContext.LakeSceneName);
                Assert.True(shore.isLoaded);
                var endSave=save.CaptureCurrentState();
                try
                {
                    for(int path=1;path<=3;path++)
                    {
                        if(path>1)
                        {
                            save.ApplySaveFile(endSave);
                            OnboardingSaveBridge.CompleteTitleSelectionForSession();
                            OnboardingSaveBridge.MarkWelcomeSeen();
                            OnboardingTitleScreenModal.Hide(); WelcomeModal.Hide();
                        }
                        yield return null;
                        power.SetTierForTesting(3);
                        clock.SetHourSilently(22);
                        var cash=Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
                        Assert.IsNotNull(cash,"Scene ledger at the lake");
                        if(cash.Gold<30000)cash.RecordIncome("Test",30000-cash.Gold);
                        else if(cash.Gold>30000)cash.RecordExpense("Test",cash.Gold-30000);
                        var citizens=FantasyMerchant.NPC.NPCRelationshipSystem.Instance;
                        foreach(var id in new[]{"niko","namisa","astra","rawin"})
                        {
                            Assert.True(citizens.TryGetRelationshipState(id,out var person));
                            person.redHearts=8;
                        }
                        citizens.TryGetRelationshipState("niko",out var nikoEnd);
                        JsonUtility.FromJsonOverwrite("{\"scored\":"+runtime.Day+",\"streak\":5}",runtime.Book.Final);
                        SceneManager.SetActiveScene(shore);
                        DebtJournalPanel.Open(runtime.Book,null,runtime);
                        Click("Ledger");
                        yield return Tongues("LedgerLake"); Click("Reflection1"); Click("Reflect2");
                        Assert.True(runtime.Book.HasReply(1,2));
                        if(path==1) yield return Picture("LakeMirror");
                        Click("Back"); Click("Back");
                        Click("PageFive");Click("Lake");
                        int told=0;
                        for(;told<20&&!GameObject.Find("Path1");told++)Click("Next");
                        if(path==1) Assert.AreEqual(13,told,"five answers and the rainy day");
                        Click("Path"+path);
                        yield return Picture("EndTerms"+path);
                        SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                        Click("Commit");ErrorModalController.Hide();
                        Assert.False(runtime.Book.Final.Closed);
                        Assert.False(runtime.Book.Road.Settled);
                        Assert.AreEqual(30000,cash.Gold);
                        Assert.AreEqual(8,nikoEnd.redHearts);
                        yield return null;
                        Click("Commit");
                        Assert.AreEqual((Settlement)path,runtime.Book.Final.Result);
                        Assert.AreEqual((RoadEnding)path,runtime.Book.Road.Ending);
                        Assert.AreEqual(path==2?9:8,nikoEnd.redHearts);
                        StringAssert.Contains("\"npcId\":\"niko\",\"redHearts\":"+(path==2?9:8),PlayerPrefs.GetString("FantasyMerchant.NPCRelationshipSave.v1"),"the hearts of ending "+path+" are not in its save");
                        yield return Picture("End"+path);
                        SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                        Click("Next"); ErrorModalController.Hide();
                        Assert.AreEqual(1,runtime.Book.Final.EndingFrame);
                        yield return null;
                        Click("Next");
                        Assert.AreEqual(2,runtime.Book.Final.EndingFrame);
                        var sentence=Words.GetComponent<Text>().text;
                        Click("Close");
                        yield return null;
                        save.LoadGame();
                        Assert.AreEqual(2,runtime.Book.Final.EndingFrame);
                        DebtJournalPanel.Open(runtime.Book,null,runtime);
                        Assert.AreEqual(sentence,Words.GetComponent<Text>().text);
                        Assert.False(GameObject.Find("Commit"));
                        Assert.AreEqual(30000+FinalAccount.Delta((Settlement)path),Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include).Gold);
                        for(int k=0;k<14&&GameObject.Find("Next");k++)Click("Next");
                        if(GameObject.Find("In")) Click("In");
                        for(int k=0;k<5&&GameObject.Find("Next");k++)Click("Next");
                        Assert.IsNotNull(GameObject.Find("Replay"));
                        Assert.Zero(runtime.Book.Final.EndingFrame);
                        var journal=Object.FindFirstObjectByType<DebtJournalPanel>();
                        typeof(DebtJournalPanel).GetMethod("MorningScene",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(journal,null);
                        Click("Next"); Click("Next"); Click("WetSlip");
                        if(path==3) yield return Picture("SoakedReceipt");
                        Click("Next"); Click("Next");
                        Assert.IsNotNull(GameObject.Find("Crown").GetComponent<UnityEngine.UI.Image>().sprite);
                        if(path==3) yield return Picture("SealReceipt");
                        Click("Next");
                        Click("Close");
                        SceneManager.SetActiveScene(main);
                        save.LoadGame();
                        Assert.AreEqual((Settlement)path,runtime.Book.Final.Result);
                        Assert.AreEqual((RoadEnding)path,runtime.Book.Road.Ending);
                        Assert.AreEqual(30000+FinalAccount.Delta((Settlement)path),Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include).Gold);
                    }
                }
                finally
                {
                    SceneManager.SetActiveScene(main);
                    power.SetTierForTesting(tier);
                    SceneManager.UnloadSceneAsync(shore);
                }
                if(Application.companyName.StartsWith("MilkyzStudioQA"))
                {
                    OnboardingSaveBridge.CompleteTitleSelectionForSession();
                    OnboardingSaveBridge.MarkWelcomeSeen();
                    OnboardingTitleScreenModal.Hide(); WelcomeModal.Hide();
                    yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/CityIndoor.unity",new LoadSceneParameters(LoadSceneMode.Additive));
                    var square=SceneManager.GetSceneByName("CityIndoor");
                    SceneManager.SetActiveScene(square);
                    var heartSystem=FantasyMerchant.NPC.NPCRelationshipSystem.Instance;
                    var marriage=FantasyMerchant.NPC.MarriageSystem.Instance;
                    var beforeHearts=new Dictionary<string,string>();
                    try
                    {
                        DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(runtime.Book.Final.SignedOn);
                        clock.SetHourSilently(12);
                        JsonUtility.FromJsonOverwrite("{\"affection\":[0,0,0,100,100,0,100,100]}",runtime.Book.Visit);
                        for(int i=0;i<10;i++)yield return null;
                        foreach(int visitor in new[]{4,7,3})
                        {
                            string code=FantasyMerchant.NPC.PlumCourt.Id(visitor);
                            Assert.True(heartSystem.TryGetRelationshipState(code,out var partner));
                            beforeHearts[code]=JsonUtility.ToJson(partner);
                            partner.married=false;
                            partner.pinkHearts=0;
                            partner.talkedToday=false;
                            Assert.IsNotNull(GameObject.Find("Plaza_"+visitor));
                            Click("JournalButton");Click("Plaza");Click("Meet"+visitor);Click("Speak");
                            Assert.True(partner.talkedToday);
                            Assert.False(marriage.CanProposeTo(code));
                            partner.pinkHearts=10;
                            Assert.True(HeroInventorySystem.Instance.TryAddItem(FarmPlotHeroBagBridge.ResolveActiveHeroId(),"WeddingRing",1));
                            Click("Close");yield return null;
                            Click("JournalButton");Click("Plaza");Click("Meet"+visitor);Click("Proposal");
                            var expectedPortrait=TaleArt.Get("who_plum"+visitor);
                            Assert.True(expectedPortrait);
                            Assert.AreSame(expectedPortrait,GameObject.Find("Partner").GetComponent<UnityEngine.UI.Image>().sprite);
                            yield return Picture("Vow"+visitor);
                            SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                            bool hadVow = TrophyBook.Current.Has(39);
                            Click("Vow");ErrorModalController.Hide();
                            Assert.AreEqual(hadVow, TrophyBook.Current.Has(39));
                            Assert.False(partner.married);
                            Assert.True(MarriageWeddingRingInventoryBridge.HasWeddingRing("WeddingRing"));
                            yield return null;
                            Click("Vow");Click("Close");
                            Assert.IsTrue(TrophyBook.Current.Has(37) && TrophyBook.Current.Has(38) && TrophyBook.Current.Has(39));
                            Assert.AreEqual(code,marriage.GetMarriedNpcId());
                            var bridge=Object.FindFirstObjectByType<FantasyMerchant.NPC.NPCRelationshipSaveBridge>();
                            Assert.IsNotNull(bridge);
                            partner.married=false;
                            typeof(FantasyMerchant.NPC.NPCRelationshipSaveBridge).GetMethod("TryLoad",
                                BindingFlags.NonPublic|BindingFlags.Instance).Invoke(bridge,null);
                            Assert.AreEqual(code,marriage.GetMarriedNpcId(),"spouse after relationship reload");
                            Assert.AreEqual(visitor==3?.05f:0f,FantasyMerchant.NPC.PlumCourt.Tide(0));
                            Assert.AreEqual(.15f,FantasyMerchant.NPC.PlumCourt.Tide(.15f));
                            Assert.False(marriage.CanProposeTo(code));
                            partner.married=false;
                            yield return null;
                        }
                        power.SetTierForTesting(3);
                        JsonUtility.FromJsonOverwrite("{\"result\":1}",runtime.Book.Final);
                        DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(runtime.Book.Final.SignedOn+9);
                        clock.SetHourSilently(19);
                        yield return null; yield return null;
                        var scaleWallet=Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
                        int initialGold=scaleWallet.Gold;
                        var scaleBag=NpcCraftUnifiedPanelInventoryBridge.ResolveMerchantInventory();
                        scaleBag.AddItem("Crystal",12);
                        Click("JournalButton"); Click("Honest");
                        yield return Picture("Scales");
                        SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
                        Click("Weigh"); ErrorModalController.Hide();
                        Assert.AreEqual(10,runtime.Book.Final.ScaleLeft(runtime.Day));
                        Assert.AreEqual(initialGold,scaleWallet.Gold);
                        yield return null;
                        Click("Weigh");
                        Assert.AreEqual(9,runtime.Book.Final.ScaleLeft(runtime.Day));
                        Assert.AreEqual(initialGold+Mathf.RoundToInt(ItemDatabase.GetSuggestedSellPrice("Crystal")*1.2f),scaleWallet.Gold);
                        Click("Close");
                        power.SetTierForTesting(tier);
                    }
                    finally
                    {
                        foreach(var pair in beforeHearts)
                            if(heartSystem.TryGetRelationshipState(pair.Key,out var state))JsonUtility.FromJsonOverwrite(pair.Value,state);
                        var keeper=Object.FindFirstObjectByType<FantasyMerchant.NPC.NPCRelationshipSaveBridge>();
                        if(keeper)keeper.SendMessage("Save");
                        SceneManager.SetActiveScene(main);
                        SceneManager.UnloadSceneAsync(square);
                    }
                }
            }
            finally
            {
                SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(false);
                SleepSequence.FadeDurationScaleForTests=oldFade;
                var market = Object.FindFirstObjectByType<FarlightScene>();
                if (market) Object.Destroy(market.gameObject);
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
