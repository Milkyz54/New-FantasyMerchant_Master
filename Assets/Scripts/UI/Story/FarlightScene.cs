using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.House;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.Utilities;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class FarlightScene : MonoBehaviour
    {
        private static readonly Sprite[] locals = new Sprite[8];
        private DebtOpening world;
        private DebtJournal book;
        private TimeSystem clock;
        private LedgerSystem cash;
        private RectTransform stage, coach, overlay;
        private RectTransform[] petals;
        private static Sprite rider=>WorldArt.Get(costume);
        private bool held, returning, flying, moving;
        private float elapsed, watch, travel;
        private FarlightVisit Visit => book.Visit;
        private static FarlightScene current;
        /// <summary>Nightpaw's wagon is on its way, there or back.</summary>
        internal static bool Riding=>current && (current.flying || !current.town);

        internal static void Board(DebtOpening origin, DebtJournalPanel journal)
        {
            if(current || !origin || !origin.Book.HasPage(1) ||
                !origin.Book.Visit.CanBoard(origin.Day)) return;
            bool road=origin.Book.Road.Open(origin.Day) && origin.AtSign && !origin.InTown && origin.Hour<22;
            if(!origin.AtWagon && !road) return;
            var ledger = FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            var source = FindFirstObjectByType<TimeSystem>();
            var visit = origin.Book.Visit;
            int fare = road?0:visit.Fare;
            if(!ledger || !source || fare>0 && ledger.Gold<fare || origin.Danger) return;
            int tier = UtilitiesManager.Instance ? UtilitiesManager.Instance.Electricity?.Tier ?? 0 : 0;
            if(!origin.Save()) return;
            if(fare>0 && !ledger.TryRecordExpense("Nightpaw",fare)) return;
            visit.Board(origin.Day,tier);
            journal.Close();
            source.AdvanceHour();
            if(origin.Danger) { visit.Back(); origin.Save(); return; }
            origin.Save();
            StartVisit(origin,!road);
        }

        internal static void Resume(DebtOpening origin)
        {
            if(!current && origin.Book.Visit.AtMarket(origin.Day))
            {
                if(origin.Danger) { origin.Book.Visit.Back(); return; }
                StartVisit(origin,false);
            }
        }

        private static void StartVisit(DebtOpening origin,bool fly)
        {
            var canvas = Overlay(null,"FarlightMarket",30500);
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.matchWidthOrHeight = Screen.width < Screen.height * 1.778f ? 0f : 1f;
            current=canvas.gameObject.AddComponent<FarlightScene>();
            current.town=FantasyMerchant.Plumhollow.PlumTown.Live;
            current.world=origin;
            current.book=origin.Book;
            current.clock=FindFirstObjectByType<TimeSystem>();
            current.cash=FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            MenuPause.Hold();
            current.held=true;
            current.Build();
            if(current.town) current.BeginTown();
            else if(fly) current.Launch(false);
            else current.Land();
        }

        private RectTransform Layer(string id,Sprite picture,int w,int h)
        {
            var image=Icon(stage,id,picture);
            image.preserveAspect=false;
            return At(image,0,0,w,h);
        }

        private void Build()
        {
            weather=FindFirstObjectByType<FantasyMerchant.Environment.WeatherSystem>();
            seasons=FindFirstObjectByType<FantasyMerchant.Environment.SeasonSystem>();
            Stretch(Box(transform,"Night",new Color(.09f,.06f,.14f)).rectTransform);
            stage=Node(transform,"Stage");
            stage.anchorMin=stage.anchorMax=stage.pivot=new Vector2(.5f,.5f);
            stage.sizeDelta=new Vector2(1920,1080);
            stage.gameObject.AddComponent<RectMask2D>();
            Scenery();
        }

        private void Launch(bool home)
        {
            ClearView();
            returning=home;
            flying=true;
            elapsed=0;
            coach.gameObject.SetActive(true);
            SoundHost.Noise("shop_bell",.55f,.86f);
            ResetPage();
            Silk("Banner",960,150);
            Stitch("Destination",home ? "Amberlake" : "Plumhollow",68,Cream,0,120);
            PressAt("Skip","Skip",1650,925,200,78,FinishFlight,Skin.Plum);
            DrawFlight();
        }

        private void DrawFlight()
        {
            if(town) { Arrival(elapsed); return; }
            Voyage(elapsed);
        }

        private void Update()
        {
            if(crossing || town && !held) return;
            if(!world || world.Book!=book || world.Danger || SleepSequence.IsRunning)
            {
                if(world && world.Book==book) Visit.Back();
                CloseScene();
                return;
            }
            if(ErrorModalController.IsVisible || !Application.isFocused && !Application.isBatchMode) return;
            float dt=Time.unscaledDeltaTime;
            travel+=dt;
            WaterSound(dt);
            for(int i=0;i<petals.Length;i++)
                petals[i].anchoredPosition=new Vector2(Mathf.Repeat(i*347+travel*(flying?400*ReduceMotion.Passing:27)+35*Mathf.Sin(travel+i),1920),
                    -Mathf.Repeat(i*183+travel*(22+i%4*7),1080));
            if(flying)
            {
                float before=elapsed;
                elapsed+=dt;
                if(LastWindow(before,dt))
                {
                    DrawFlight();
                    if(Input.GetKeyDown(KeyCode.Escape)) FinishFlight();
                    return;
                }
                if(!town && before<1.1f && elapsed>=1.1f) SoundHost.Noise("warp",.58f,.78f);
                if(!town && before<2.1f && elapsed>=2.1f) SoundHost.Noise("paw_mrrp",.5f,.8f);
                if(!town && before<5.4f && elapsed>=5.4f) SoundHost.Noise("step_wood",.6f);
                if(town && before<Flyover*.89f && elapsed>=Flyover*.89f) SoundHost.Noise("step_wood",.6f);
                DrawFlight();
                if(elapsed>=(town?Flyover:7f) || Input.GetKeyDown(KeyCode.Escape)) FinishFlight();
                return;
            }
            if(!moving) return;
            if(Input.GetKeyDown(KeyCode.Escape)) { if(room>=0) LeaveShop(); else Launch(true); return; }
            Walk(dt);
            if(!moving) return;
            watch+=dt;
            if(watch>=GameClock.SyncedSecondsPerHour)
            {
                watch-=GameClock.SyncedSecondsPerHour;
                clock.AdvanceHour();
                if(timeLabel) timeLabel.text=clock.CurrentHour+":00";
            }
            if(clock.CurrentHour>=23) { if(town) Outside(); else Launch(true); }
        }

        private void FinishFlight()
        {
            if(!flying) return;
            if(!returning) { Land(); return; }
            flying=false;
            Visit.Back();
            bool midnight=clock.CurrentHour>=23;
            if(!midnight) clock.AdvanceHour();
            CloseScene();
            if(midnight)
            {
                var door=FindFirstObjectByType<Map.HouseInteraction>();
                if(door && HouseInteriorManager.Instance) HouseInteriorManager.Instance.TryEnterHouseFromDoor(door.transform.position);
                SleepSequence.Begin(world.Day-1);
            }
            else world.Save();
        }

        private void Land()
        {
            TrophyBook.Did(43);
            if(!town)
            {
                if(headingBack || clock.CurrentHour>=23) { headingBack=false; Launch(true); }
                else Riverside();
                return;
            }
            flying=false;
            Hud(true);
            town.Built.Wagon.gameObject.SetActive(true);
            town.Eye.Snap();
            coach.gameObject.SetActive(false);
            SoundHost.Noise("plum_gong",.54f);
            Outside();
        }

        private void CloseScene()
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        private void OnDisable()
        {
            if(current==this) current=null;
            Hud(true);
            if(town && flying && town.Built.Wagon) town.Built.Wagon.gameObject.SetActive(true);
            if(!held) return;
            held=false;
            MenuPause.Release();
        }
    }
}
