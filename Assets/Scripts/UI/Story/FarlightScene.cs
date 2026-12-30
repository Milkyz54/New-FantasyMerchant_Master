using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.House;
using FantasyMerchant.Plumhollow;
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
        private static Sprite sky, valley, roofs;
        private static readonly Sprite[] locals = new Sprite[8];
        private DebtOpening world;
        private DebtJournal book;
        private TimeSystem clock;
        private LedgerSystem cash;
        private RectTransform stage, city, hills, coach, overlay;
        private RectTransform[] petals;
        private Sprite rider;
        private bool held, returning, flying, moving;
        private float elapsed, watch, travel;
        private FarlightVisit Visit => book.Visit;
        private static FarlightScene current;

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
            if(!current && !PlumTown.Live && origin.Book.Visit.AtMarket(origin.Day))
            {
                if(origin.Danger) { homeward=false; origin.Book.Visit.Back(); return; }
                StartVisit(origin,false);
            }
        }

        private static void StartVisit(DebtOpening origin,bool fly)
        {
            var canvas = Overlay(null,"FarlightMarket",30500);
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.matchWidthOrHeight = Screen.width < Screen.height * 1.778f ? 0f : 1f;
            current=canvas.gameObject.AddComponent<FarlightScene>();
            current.world=origin;
            current.book=origin.Book;
            current.clock=FindFirstObjectByType<TimeSystem>();
            current.cash=FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            MenuPause.Hold();
            current.held=true;
            current.Build();
            bool back=homeward;
            homeward=false;
            if(PlumTown.Live) return;
            if(fly) current.Launch(false);
            else if(back) current.Launch(true);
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
            if(!sky) sky=new PlumPainter(480,270).Sky();
            if(!roofs) roofs=new PlumPainter(960,144).Town();
            if(!valley) valley=new PlumPainter(480,270).Valley();
            Layer("Dusk",sky,1920,1080);
            city=Layer("Amberlake",roofs,3840,576);
            hills=Layer("Plumhollow",valley,1920,1080);
            hills.gameObject.SetActive(!NewTown); // a first painting of the town that looks like another place
            coach=Node(stage,"Wagon");
            At(coach,0,0,576,352);
            var hero=HouseInteriorActivePlayerResolver.Resolve();
            costume=WorldArtCatalog.Hero(hero ? hero.PlayerHeroId : null);
            rider=WorldArt.Get(costume);
            At(Icon(coach,"Rider",rider),325,-102,173,194);
            At(Icon(coach,"Nightpaw",DebtPictures.Get(4)),0,0,576,352);
            petals=new RectTransform[36];
            for(int i=0;i<petals.Length;i++)
                petals[i]=At(Box(stage,"Petal",i%2==0?new Color(1,.65f,.62f):Cream),0,0,6+i%4*2,5);
        }

        private void Launch(bool home)
        {
            if(PlumTown.Live) { GoHome(); return; }
            ClearView();
            returning=home;
            flying=true;
            elapsed=0;
            coach.gameObject.SetActive(true);
            SoundHost.Noise("shop_bell",.55f,.86f);
            ResetPage();
            At(Label(overlay,"Destination",home ? "Amberlake" : "Plumhollow",58,Cream,TextAnchor.MiddleCenter),
                440,36,1040,92);
            PressAt("Skip","Skip",1650,925,200,78,FinishFlight,Skin.Plum);
            DrawFlight();
        }

        private void DrawFlight()
        {
            if(!returning && elapsed>=7f) { Arrival(elapsed-7f); return; }
            float t=Mathf.Clamp01(elapsed/7f);
            float p=returning?1-t:t;
            float ease=Mathf.SmoothStep(0,1,p);
            city.anchoredPosition=new Vector2(-1900+ease*1810,-510-590*Mathf.SmoothStep(0,1,Mathf.Min(1,p*2.4f)));
            hills.anchoredPosition=new Vector2(-1920*Mathf.SmoothStep(0,1,Mathf.Clamp01((1-p)*2.6f)),0);
            float x=1650-1780*ease;
            float y=-490+249*Mathf.Sin(Mathf.PI*p)+13*Mathf.Sin(4.3f*elapsed);
            coach.anchoredPosition=new Vector2(x+(returning?576:0),y);
            coach.localScale=new Vector3(returning?-1:1,1,1);
            coach.localEulerAngles=new Vector3(0,0,(returning?1:-1)*7*Mathf.Cos(t*Mathf.PI));
        }

        private void Update()
        {
            if(crossing) return;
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
                petals[i].anchoredPosition=new Vector2(Mathf.Repeat(i*347+travel*(flying?400:27)+35*Mathf.Sin(travel+i),1920),
                    -Mathf.Repeat(i*183+travel*(22+i%4*7),1080));
            if(flying)
            {
                float before=elapsed;
                elapsed+=dt;
                if(before<1.1f && elapsed>=1.1f) SoundHost.Noise("warp",.58f,.78f);
                if(before<5.4f && elapsed>=5.4f) SoundHost.Noise("step_wood",.6f);
                DrawFlight();
                if(elapsed>=(returning?7f:7f+Flyover) || Input.GetKeyDown(KeyCode.Escape)) FinishFlight();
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
            if(clock.CurrentHour>=23) Launch(true);
        }

        private void FinishFlight()
        {
            if(!flying) return;
            flying=false;
            if(!returning) { Land(); return; }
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
            flying=false;
            if(panorama) { panorama.gameObject.SetActive(false); Destroy(panorama.gameObject); }
            coach.gameObject.SetActive(false);
            city.anchoredPosition=new Vector2(0,-1100);
            hills.anchoredPosition=Vector2.zero;
            SoundHost.Noise("plum_gong",.54f);
            if(!IntoTown()) Square();
        }

        private void CloseScene()
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        private void OnDisable()
        {
            if(current==this) current=null;
            if(!held) return;
            held=false;
            MenuPause.Release();
        }
    }
}
