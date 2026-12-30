using System.Collections.Generic;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.House;
using FantasyMerchant.Map;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtOpening : MonoBehaviour
    {
        private SaveSystem save;
        private TimeSystem clock;
        private DailyCycleSystem cycle;
        private HouseInteraction door;
        private BossRaidManager raid;
        private Button badge;
        private Text shortcut;
        private DebtJournal last;
        private int rolled, rang;
        private GameObject wagon;
        private float checkKeys;
        public int Day => cycle.TotalDaysElapsed + 1;
        public int Hour => clock.CurrentHour;
        public DebtJournal Book => DebtSaveBridge.Current(save);
        internal bool InTown => NightMarketSceneScopeRules.IsNightMarketGameplayScene(SceneManager.GetActiveScene().name);
        internal int Power => Utilities.UtilitiesManager.Instance ? Utilities.UtilitiesManager.Instance.Electricity?.Tier ?? 0 : 0;
        internal bool Riot => City.CityScoreManager.Instance && City.CityScoreManager.Instance.BlocksProduction();
        internal bool FairOpen => LanternFair.Open(Hour,Power,Riot);
        public bool Inside => HouseInteriorManager.Instance && HouseInteriorManager.Instance.IsInsideHouse;
        public bool Danger => raid && (raid.State == BossRaidManager.RaidState.Warning || raid.State == BossRaidManager.RaidState.Active);
        public bool AtSign
        {
            get
            {
                var hero = HouseInteriorActivePlayerResolver.Resolve();
                return door && hero && !Inside && Vector2.Distance(hero.transform.position, door.transform.position) <= 5f;
            }
        }

        public bool AtWagon
        {
            get
            {
                return AtSign && Book.Wagon.AtDoor(Day, Hour, Danger);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded -= Enter;
            SceneManager.sceneLoaded += Enter;
            Enter(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private static void Enter(Scene scene, LoadSceneMode mode)
        {
            if ((scene.name != "LakeZone" && scene.name != CityNavContext.MainSceneName && !NightMarketSceneScopeRules.IsNightMarketGameplayScene(scene.name)) || FindFirstObjectByType<DebtOpening>()) return;
            var root = new GameObject("ForgottenDebt");
            SceneManager.MoveGameObjectToScene(root, scene);
            root.AddComponent<DebtOpening>();
        }

        private void Start()
        {
            var hud = Overlay(transform, "JournalHUD", 30489);
            badge = Press(hud.transform, "JournalButton", "O", Skin.Plum, 31);
            var rt = (RectTransform)badge.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.one;
            rt.anchoredPosition = new Vector2(-220, -356);
            rt.sizeDelta = new Vector2(66, 60);
            badge.navigation = new Navigation { mode = Navigation.Mode.None };
            badge.onClick.AddListener(Open);
            shortcut = badge.GetComponentInChildren<Text>();
            badge.gameObject.SetActive(false);
        }

        private bool Ready => save && clock && cycle && (SceneManager.GetActiveScene() == gameObject.scene || InTown) &&
            OnboardingSaveBridge.IsEntryFlowComplete() && !OnboardingSaveBridge.IsTitleSelectionPending &&
            !OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys && !MenuPause.GameStandsStill &&
            !ErrorModalController.IsVisible && !StudioLogoScene.IsVisible && !City.BuildingPlacementMode.IsActive;

        private void Update()
        {
            if (!save) save = FindFirstObjectByType<SaveSystem>();
            if (!clock) clock = FindFirstObjectByType<TimeSystem>();
            if (!cycle) cycle = DailyCycleSystem.Instance;
            bool ready = Ready;
            if (badge.gameObject.activeSelf != ready) badge.gameObject.SetActive(ready);
            if (!ready) return;
            if (Time.unscaledTime >= checkKeys)
            {
                checkKeys = Time.unscaledTime + .5f;
                if (!door) door = FindFirstObjectByType<HouseInteraction>();
                if (!raid) raid = FindFirstObjectByType<BossRaidManager>();
            }
            var j = Book;
            HouseTrace(j);
            MintFalls.Listen();
            FinalMorning(j);
            PlazaGuests(j);
            j.Fair.Morning(Day,Power,Riot,j.HasPage(1));
            if(!InTown && !j.Visit.AtMarket(Day)) ThirdMorning(j);
            j.Fair.MaskSchedule(j.Final);
            CountHours(j);
            if (InTown)
            {
                shortcut.text=ShortcutKeys.Label("O")+(FairOpen?"!":"");
                if(ShortcutKeys.Down(KeyCode.O)) Open();
                return;
            }
            if (j.Visit.AtMarket(Day))
            {
                FarlightScene.Resume(this);
                if (FantasyMerchant.Plumhollow.PlumTown.Live && ShortcutKeys.Down(KeyCode.O)) Open();
                return;
            }
            if (last != j) { last = j; rolled = rang = 0; }
            if (rolled != Day)
            {
                rolled = Day;
                j.Wagon.ObserveMorning(Day, j);
            }
            if (Hour >= 17 && Danger && j.Wagon.Arrives(Day)) j.Wagon.RaidAtClosing(Day);
            GuestHours(j);
            bool here = j.Wagon.AtDoor(Day, Hour, Danger);
            if (here && rang != Day)
            {
                rang = Day;
                SoundHost.Noise("shop_bell", .7f, .83f);
            }
            if (door && here && !wagon)
            {
                wagon = new GameObject("Nightpaw");
                wagon.transform.SetParent(transform);
                wagon.transform.position = door.transform.position + new Vector3(2.1f, .15f, 0);
                var image = wagon.AddComponent<SpriteRenderer>();
                image.sprite = DebtPictures.Get(4);
                image.sortingOrder = FantasyMerchant.World.WorldArt.Standing;
                image.spriteSortPoint = SpriteSortPoint.Pivot;
            }
            if (wagon && wagon.activeSelf != (here && !Inside)) wagon.SetActive(here && !Inside);
            var manager=InteractionManager.Instance;
            if (manager && wagon && wagon.activeSelf && !registered)
            {
                manager.RegisterCandidate(this,wagon.transform,NearCat,GreetCat,55,"E","Nightpaw");
                registered=manager;
            }
            else if (registered && (!wagon || !wagon.activeSelf)) UnregisterCat();
            bool news = Day >= 3 && !j.Has(DebtClue.Bell) || Day >= 5 && !j.Has(DebtClue.Letter) ||
                Day >= j.ReceiptDay && !j.Has(DebtClue.Receipt) || here;
            string key = ShortcutKeys.Label("O");
            shortcut.text = news ? key + "!" : key;
            if (ShortcutKeys.Down(KeyCode.O)) Open();
        }

        private InteractionManager registered;
        private bool NearCat()
        {
            if (!Ready || !wagon || !wagon.activeSelf || !AtWagon) return false;
            var hero=HouseInteriorActivePlayerResolver.Resolve();
            return hero && Vector2.Distance(hero.transform.position,wagon.transform.position)<1.65f;
        }

        private void GreetCat()
        {
            if (NearCat()) DebtJournalPanel.Open(Book,null,this)?.Wagon();
        }

        private void OnDisable() { ClearTrace(); ReleaseShade(); UnregisterCat(); HideGuest(); HideCount(); }

        private void UnregisterCat()
        {
            if (registered) registered.UnregisterCandidate(this);
            registered=null;
        }

        private void Open()
        {
            if (!Ready) return;
            var panel=DebtJournalPanel.Open(Book, null, this);
            if(InTown && FairOpen && panel) panel.FairPage();
        }

        public bool Save()
        {
            if (!save || save != FindFirstObjectByType<SaveSystem>()) return false;
            SaveLedgerWireBridge.EnsureSaveSystemWired(save);
            GameSaveHeroEquipmentWireBridge.CaptureBeforeMainSave();
            PlayerPositionQuitPersistBridge.CaptureForSaveQuit();
            GameClockSaveBridge.CaptureAndSave();
            Utilities.UtilityPlacedBuildingSaveBridge.CaptureAndSave();
            if (!SaveSystemErrorNotifyBridge.TrySaveGame(save)) return false;
            OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
            return true;
        }

        public bool Take(DebtClue clue)
        {
            if (clue == DebtClue.Collar ? !AtWagon : clue == DebtClue.Receipt ? Day < Book.ReceiptDay :
                !Inside || (clue != DebtClue.Bell && clue != DebtClue.Letter)) return false;
            var before = JsonUtility.ToJson(Book);
            if (!Book.Collect(clue, Day)) return false;
            if (Save()) return true;
            JsonUtility.FromJsonOverwrite(before, Book);
            return false;
        }

        public static string Fish(WagonLure fish) => fish switch
        {
            WagonLure.Common => "CatchFishCommon",
            WagonLure.Rare => "CatchFishRare",
            WagonLure.Dragon => "CatchFishLegendary",
            _ => null
        };

        public bool Offer(WagonLure fish)
        {
            if (!AtSign || Danger || !Book.Wagon.CanOffer(Day, Book)) return false;
            using var items = new WagonStock();
            string id = Fish(fish);
            if (id == null || !items.Remove(id, 1)) return false;
            string prior = JsonUtility.ToJson(Book);
            bool saved = false;
            try { saved = Book.Wagon.Offer(Day, Book, fish) && Save(); return items.Commit(saved); }
            finally
            {
                if (!saved)
                {
                    JsonUtility.FromJsonOverwrite(prior, Book);
                }
            }
        }

        public bool Deliver(Dictionary<string, int> rows)
        {
            if (!AtWagon || Book.HasPage(1) || !NightpawVisit.Accepts(rows,WagonStock.Count)) return false;
            using var stock = new WagonStock();
            foreach (var row in rows)
                if (!stock.Remove(row.Key,row.Value)) return false;
            return stock.Commit(Book.CommitCoin(Save));
        }
    }
}
