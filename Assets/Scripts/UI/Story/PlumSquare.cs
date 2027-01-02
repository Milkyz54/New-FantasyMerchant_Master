using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using FantasyMerchant.NPC;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtOpening
    {
        private readonly SpriteRenderer[] visitors=new SpriteRenderer[3];
        internal static readonly int[] Courting={4,7,3};
        internal bool AtSquare=>InTown&&!Danger&&PlumCourt.Square(Book,Day,Hour);
        internal bool CanWrite=>Book.Final.Result==Settlement.Sign&&Day>Book.Final.SignedOn&&
            !Book.Final.Open(Day)&&!Danger&&!Book.Visit.AtMarket(Day);

        private void PlazaGuests(DebtJournal journal)
        {
            bool here=InTown&&!Danger&&PlumCourt.Square(journal,Day,Hour);
            for(int i=0;i<visitors.Length;i++)
            {
                var v=visitors[i];
                if(!here){if(v)v.enabled=false;continue;}
                if(!v)
                {
                    v=visitors[i]=new GameObject("Plaza_"+Courting[i]).AddComponent<SpriteRenderer>();
                    v.transform.SetParent(transform);
                    v.sprite=FarlightScene.Portrait(Courting[i]);
                    v.sortingOrder=WorldArt.Standing;
                    v.spriteSortPoint=SpriteSortPoint.Pivot;
                    if(v.sprite)v.transform.localScale=Vector3.one*(1.65f/v.sprite.bounds.size.y);
                }
                v.enabled=true;
                float phase=Time.time*.49f+i;
                v.flipX=Mathf.Cos(phase)<0;
                var pos=new Vector3(CityIndoorCommercialZoneLayoutRules.ShopColumnX(i+1)+Mathf.Sin(phase)*1.4f,
                    CityIndoorCommercialZoneLayoutRules.ShopFrontY(0)-2.4f+.038f*Mathf.Abs(Mathf.Sin(Time.time*6+i)),0);
                v.transform.position=pos;
            }
        }
    }

    public sealed partial class DebtJournalPanel
    {
        private void PlazaPage()
        {
            Clear();
            Line(0,world.CanWrite?"Send a parcel":"Amberlake   10:00 – 18:00");
            for(int i=0;i<3;i++)
            {
                int n=DebtOpening.Courting[i];
                int x=16+i*428;
                At(Icon(page,"Guest"+n,FarlightScene.Portrait(n)),x+135,102,137,174);
                ActionAt("Meet"+n,FarlightScene.People[n]+"   ♥ "+book.Visit.Points(n)+"/100",x,296,403,()=>Meet(n),Skin.Plum);
            }
            SealBack(Aftercare);
            LineRoad();
        }
        private void LineRoad()=>At(Label(page,"Road",GameLanguage.Say("Day")+" "+Account.RoadDay(
            Mathf.Max(world.Day+(world.Hour>=18?1:0),Account.SignedOn+1)),30,Ink),588,402,605,78);
        private bool CourtReady(int n,out NPCRelationshipState state)
        {
            state=null;
            var rel=NPCRelationshipSystem.Instance;
            if(!rel||!PlumCourt.Eligible(book,n,world.Day)||!MarriageSystem.Instance||
                !string.IsNullOrEmpty(MarriageSystem.Instance.GetMarriedNpcId())||
                !rel.TryGetRelationshipState(PlumCourt.Id(n),out state))return false;
            state.redHearts=10;
            return !world.Danger;
        }
        private void Meet(int n)
        {
            Clear();
            bool ready=CourtReady(n,out var state);
            string id=PlumCourt.Id(n);
            At(Icon(page,"Guest",FarlightScene.Portrait(n)),87,35,222,303);
            At(Label(page,"Name",FarlightScene.People[n],42,InkGold),402,0,807,85);
            At(Label(page,"Hearts",PlumCourt.Spouse(n)?GameLanguage.Say("Married"):
                GameLanguage.Say("Friendship")+"   "+book.Visit.Points(n)+" / 100",33,Ink),402,80,807,84);
            if(ready)
            {
                At(Label(page,"Love","♥   "+state.pinkHearts+" / 10     + "+state.giftsTowardNextHeart+" / 10",35,new Color(.69f,.16f,.32f)),402,157,800,75);
                ActionAt("Speak","Talk",400,268,377,()=>
                {
                    if(world.AtSquare&&CourtReady(n,out _)&&NPCRelationshipSystem.Instance.RegisterDailyTalk(id))Meet(n);
                }).interactable=world.AtSquare&&!state.talkedToday&&state.pinkHearts<10;
                ActionAt("PresentPlum",world.CanWrite?"Send a parcel":"Gift",793,268,460,()=>CourtGift(n,0),Skin.Gold)
                    .interactable=(world.AtSquare||world.CanWrite)&&!state.giftGivenToday&&state.pinkHearts<10;
                ActionAt("Proposal",GameLanguage.Say("Propose")+"   •   "+GameLanguage.Say("Wedding Ring"),407,400,852,()=>AskPlum(n),Skin.Plum)
                    .interactable=world.AtSquare&&MarriageSystem.Instance.CanProposeTo(id);
            }
            SealBack(PlazaPage);
        }
        private void CourtGift(int n,int start)
        {
            Clear();
            var keys=PlumBonds.Items(n);
            if(keys.Length==0)Line(1,"0 / 1");
            for(int i=start;i<keys.Length&&i<start+8;i++)
            {
                string key=keys[i];
                ActionAt("GivePlum"+i,ItemDatabase.GetItemDisplayName(key)+" ×1",i%2*650,(i-start)/2*96,626,()=>
                {
                    SceneArt(FarlightScene.Portrait(n),FarlightScene.People[n],ItemDatabase.GetItemDisplayName(key)+" ×1");
                    SealBack(()=>Meet(n));
                    ActionAt("SendPlum","Confirm",624,401,630,()=>
                    {
                        if(!CourtReady(n,out var person)||person.giftGivenToday||person.pinkHearts>=10||
                            !(world.AtSquare||world.CanWrite))return;
                        var trade=new ThirdTrade();
                        if(trade.Commit(world,book,()=>trade.Bag.Remove(key,1)))
                        {
                            NPCRelationshipSystem.Instance.RegisterGiftGiven(PlumCourt.Id(n),key);
                            Meet(n);
                        }
                    });
                });
            }
            SealBack(()=>Meet(n));
            if(keys.Length>8)ActionAt("More","...",803,401,438,()=>CourtGift(n,start+8>=keys.Length?0:start+8));
        }
        private void VowScene(int n,string line)
        {
            SceneArt("lastVow"+n,FarlightScene.People[n],line);
            Someone("Partner","plum"+n,770,true);
            // The traveller as everybody knows them; a hero who has come instead stands there in their own clothes.
            string hero=FarmPlotHeroBagBridge.ResolveActiveHeroId();
            var merchant=hero=="HR000"?null:WorldArt.Get("hero_"+hero+"-0");
            if(merchant)Actor("Companion",merchant,530,150,6); else Someone("Companion","merchant",530,false);
        }
        private void AskPlum(int n)
        {
            VowScene(n,GameLanguage.Say("Wedding Ring")+" ×1");
            SealBack(()=>Meet(n));
            ActionAt("Vow","Confirm",589,401,661,()=>
            {
                if(!world.AtSquare||!CourtReady(n,out var person)||ErrorModalController.IsVisible)return;
                bool heroBag=FarmPlotHeroBagBridge.CountItem(MarriageSystem.WeddingRingItemId)>0;
                if(!MarriageSystem.Instance.TryPropose(PlumCourt.Id(n)))return;
                if(!world.Save())
                {
                    person.married=false;
                    MarriageWeddingRingInventoryBridge.RefundWeddingRing(MarriageSystem.WeddingRingItemId,heroBag);
                    NPCRelationshipSaveBridge.FlushRelationships();
                    return;
                }
                SoundHost.Noise(n==4?"plum_eaves":"debt_water");
                VowScene(n,"Married");
                TrophyBook.Proposed(PlumCourt.Id(n));
                TrophyBook.Did(38);
                ContinueEnd(Aftercare);
            },Skin.Gold);
        }
    }
}
