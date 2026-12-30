using System;
using System.Collections;
using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed class MineralRoom : MonoBehaviour
    {
        private static readonly Dictionary<string,Sprite> Plates=new();
        public static MineralRoom Live { get; private set; }
        private TimeSystem clock;
        private int day;
        private SaveSystem owner;
        private DebtJournal book;
        private PlayerController walker;
        private bool couldWalk;
        private Text report, hour;
        private RectTransform stage;
        private readonly Button[] ore=new Button[41];
        private readonly Text[] counts=new Text[41];
        private int refreshed=-1;
        private bool Closed => !owner || book!=DebtSaveBridge.Current(owner) || !clock || SleepSequence.IsRunning || SeaNow.Danger ||
            day!=SeaSaveBridge.Day || !book.Mint.Open(day,clock.CurrentHour);

        internal static Sprite Plate(string key)
        {
            if(Plates.TryGetValue(key,out var sprite) && sprite) return sprite;
            var t=Resources.Load<Texture2D>("PixelArt/"+key);
            return Plates[key]=Sprite.Create(t,new Rect(0,0,t.width,t.height),Vector2.one*.5f,32,0,SpriteMeshType.FullRect);
        }

        internal static void Visit(TimeSystem time)
        {
            if(Live || !time || !SeaSaveBridge.Owner) return;
            var canvas=Overlay(null,"MintRoom",24100);
            Live=canvas.gameObject.AddComponent<MineralRoom>();
            Live.clock=time;
            Live.owner=SeaSaveBridge.Owner;
            Live.day=SeaSaveBridge.Day;
            Live.book=DebtSaveBridge.Current(Live.owner);
            Live.Build(canvas);
        }

        private void Build(Canvas canvas)
        {
            walker=PlayerStats.Instance.GetComponent<PlayerController>();
            if(walker) { couldWalk=walker.CanMove; walker.CanMove=false; }
            canvas.GetComponent<CanvasScaler>().matchWidthOrHeight=Screen.width<Screen.height*1.778f?0:1;
            Stretch(Box(transform,"Night",new Color(.07f,.05f,.14f)).rectTransform);
            stage=Node(transform,"Mint");
            stage.anchorMin=stage.anchorMax=stage.pivot=new Vector2(.5f,.5f);
            stage.sizeDelta=new Vector2(1920,1080);
            At(Icon(stage,"Falls",Plate("MintHall")),0,0,1920,1080);
            At(Label(stage,"MintTitle","The Old Mint",45,Cream,TextAnchor.MiddleCenter),628,2,664,72);
            hour=Label(stage,"Hour","",39,Cream);
            At(hour,63,16,477,80);
            var exit=Press(stage,"LeaveMint","Back",Skin.Blue,32);
            At(exit,1630,20,232,73);
            exit.onClick.AddListener(Exit);
            var drawer=Press(stage,"Wages","WAGES",Skin.Wood,29);
            At(drawer,131,279,251,74);
            drawer.onClick.AddListener(()=>report.text=GameLanguage.Say("A drawer marked WAGES. Inside, a row of little paper names."));
            At(Frame(stage,"Note",Skin.Night),139,963,1640,102);
            report=Label(stage,"Report","",32,Cream,TextAnchor.MiddleCenter);
            At(report,167,963,1584,102);
            for(int n=0;n<=40;n++)
            {
                int i=n;
                float x=i==40?870:112+i%8*213+(i/8%2)*48+((i*37)%53-26);
                float y=i==40?260:430+i/8*105+((i*19)%45-22);
                int shape=i==40 ? 7 : (i*13+i/8*3)%7;
                var icon=Icon(stage,"Seam"+i,Plate(shape==0?"MintOre":"MintOre"+shape));
                icon.raycastTarget=true;
                At(icon,x,y,156,96);
                var button=icon.gameObject.AddComponent<Button>();
                button.targetGraphic=icon;
                button.onClick.AddListener(()=>Strike(i));
                ore[i]=button;
                counts[i]=Label(stage,"Hits"+i,"",26,Cream,TextAnchor.MiddleCenter);
                At(counts[i],x+115,y+43,59,47);
                counts[i].raycastTarget=false;
            }
            Refresh();
            if(!book.Mint.HeardPress) StartCoroutine(PressShadow());
        }

        private IEnumerator PressShadow()
        {
            var head=At(Box(stage,"Stamp",new Color(.12f,.08f,.18f,.78f)),888,227,139,32);
            SoundHost.Noise("mine",.8f,.62f);
            for(float t=0;t<1;t+=Time.deltaTime)
            {
                head.anchoredPosition=new Vector2(888,-227+44*Mathf.Sin(t*Mathf.PI));
                yield return null;
            }
            Destroy(head.gameObject);
            var dust=new RectTransform[24];
            for(int i=0;i<dust.Length;i++)
                dust[i]=At(Box(stage,"Dust",Cream),954,256,7,5);
            for(float t=0;t<1;t+=Time.deltaTime)
            {
                for(int i=0;i<dust.Length;i++)
                {
                    float a=i*Mathf.PI/12;
                    dust[i].anchoredPosition=new Vector2(954+Mathf.Cos(a)*(24+59*t),-256+Mathf.Sin(a)*(9+20*t)-22*t*t);
                    dust[i].localScale=Vector3.one*(1-t);
                }
                yield return null;
            }
            foreach(var grain in dust) Destroy(grain.gameObject);
            SoundHost.Noise("paper");
            if(string.IsNullOrEmpty(report.text)) report.text=GameLanguage.Say("They stamped the hole first.");
            if(!Closed && !ErrorModalController.IsVisible)
            {
                book.Mint.Listen();
                // No ore or wear for the memory. Its flag travels with the next normal save.
            }
        }

        private void Refresh()
        {
            refreshed=clock.CurrentHour;
            hour.text=refreshed+":00    "+book.Mint.Cleared+" / 200";
            for(int i=0;i<ore.Length;i++)
            {
                int left=book.Mint.Left(i,refreshed);
                ore[i].interactable=left>0;
                counts[i].text=left>0?left.ToString():"";
            }
        }

        private void Strike(int i)
        {
            if(Closed || !isActiveAndEnabled || ErrorModalController.IsVisible || MenuPause.GameStandsStill) return;
            var check=FarmToolSystem.ResolveEquippedGatherOutcome("Shovel");
            if(check!=FarmGatherOutcome.Success)
            {
                report.text=GameLanguage.Say(check==FarmGatherOutcome.ToolBroken?"Shovel is broken — repair it":"Equip a Shovel first (right-click it in bag)");
                return;
            }
            string tool=FarmToolSystem.ResolveEquippedToolId();
            var mint=book.Mint;
            int left=mint.Left(i,clock.CurrentHour);
            if(left<1) return;
            int wear=EquipmentDurabilityStore.GetCurrent(tool);
            string before=JsonUtility.ToJson(mint);
            string fair=JsonUtility.ToJson(book.Fair);
            bool saved=false;
            using var bag=new WagonStock();
            try
            {
                if(!mint.Hit(i,day,clock.CurrentHour)) return;
                string result=ItemDatabase.GetItemDisplayName(tool)+"   "+(wear-1);
                if(left==1)
                {
                    int seed=unchecked(SeaSaveBridge.Of(owner).seed+day*65537+mint.Cleared*7919);
                    var (id,count)=i==40?("Crystal",5):OldMint.Ore(new System.Random(seed).Next(100));
                    if(id!="Aurethian Coin")
                        for(int j=0;j<count;j++)
                            if(!bag.Give(id)){report.text=GameLanguage.Say("Bag full!");return;}
                    if((id=="Aurethian Coin" || i==40) && !book.Fair.MintCoin()) return;
                    result=(id=="Aurethian Coin"?GameLanguage.Say(id):ItemDatabase.GetItemDisplayName(id))+" ×"+count;
                    if(i==40) result+="   +   "+GameLanguage.Say("Aurethian Coin");
                }
                FarmToolDurabilityWearBridge.ApplyWear(tool,FarmGatherRules.DefaultDurabilityCost);
                SaveLedgerWireBridge.EnsureSaveSystemWired(owner);
                GameSaveHeroEquipmentWireBridge.CaptureBeforeMainSave();
                PlayerPositionQuitPersistBridge.CaptureForSaveQuit();
                GameClockSaveBridge.CaptureAndSave();
                if(!bag.Commit(SaveSystemErrorNotifyBridge.TrySaveGame(owner))) return;
                saved=true;
                OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
                report.text=result;
                SoundHost.Noise(left==1?"pickup":"mine");
                Refresh();
            }
            finally
            {
                if(!saved)
                {
                    JsonUtility.FromJsonOverwrite(before,mint);
                    JsonUtility.FromJsonOverwrite(fair,book.Fair);
                    EquipmentDurabilityStore.SetCurrent(tool,wear);
                }
            }
        }

        private void Update()
        {
            if(Closed || Input.GetKeyDown(KeyCode.Escape)) { Exit(); return; }
            if(clock.CurrentHour!=refreshed) Refresh();
        }
        private void Exit() { gameObject.SetActive(false); Destroy(gameObject); }
        private void OnDisable()
        {
            if(walker) walker.CanMove=couldWalk;
            if(Live==this) Live=null;
        }
    }
}
