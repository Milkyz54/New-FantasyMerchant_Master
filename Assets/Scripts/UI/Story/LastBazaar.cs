using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.NPC;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private FinalAccount Account=>book.Final;
        private static readonly string[] EndTitles={"","Pay in full","Tell the town","Sign again"};
        private static readonly string[] Terms={"","Gold lamps. One more stall every night. Two brews per visit.",
            "Everyone gains a heart. Every 120 days shops give 10% off. Two brews per visit.",
            "12 × 2,000 G every ten days. Total 24,000 G. One road day in ten. No dawn for Valerian."};
        private string[] Supporters()
        {
            var rel=NPCRelationshipSystem.Instance;
            return Neighbours.Where(id=>rel&&rel.GetRedHearts(id)>=8)
                .Concat(FarlightVisit.Friends.Where(i=>book.Visit.Points(i)>=80).Select(i=>"plum"+i)).Take(4).ToArray();
        }
        private bool Appointment()=>world.LakeHour && Account.Ready(book,world.Day,world.Power,world.ApeBalance);
        private void FinalPage()
        {
            if(Account.Closed){ReadClosingScene();return;}
            Clear();
            int debt=world.ApeBalance;
            Line(0,"The Final Account");
            Line(1,GameLanguage.Say("City score")+" ≥ 80   "+Account.Streak+" / 5     •     "+GameLanguage.Say("Electricity")+" "+world.Power+" / 2");
            Line(2,"Ape   "+(debt<0?"?":debt+" G")+"     •     "+GameLanguage.Say("Contract Ink")+"   "+(Account.Ink?1:0)+" / 1");
            bool pages=FinalAccount.Pages(book);
            Line(3,!pages?"Ledger 1–4":!Account.Ink?"Farm • 17:00–20:00 • Moonflower ×1":"Lake • 22:00");
            SealBack(()=>ShowTab(1));
            if(!Account.Ink)
                ActionAt("Ink","Isolde",515,402,769,InkReview,Skin.Plum).interactable=pages && world.InkHour && WagonStock.Count("Moonflower")>=1;
            else ActionAt("Lake","The Last Bazaar",515,402,769,()=>Rendezvous(0),Skin.Gold).interactable=Appointment();
        }
        private void InkReview()
        {
            SceneArt("lastInk","Isolde","Hold the flower by the stem. I need the whole shadow.");
            SealBack(FinalPage);
            ActionAt("MixInk",GameLanguage.Say("Confirm")+"   •   "+GameLanguage.Say("Moonflower")+" ×1",520,401,762,()=>
            {
                var trade=new ThirdTrade();
                if(!world.InkHour || !trade.Commit(world,book,()=>Account.Mix(book)&&trade.Bag.Remove("Moonflower",1)))return;
                SoundHost.Noise("debt_pot");FinalPage();
            });
        }
        private static readonly string[] LakeLines={
            "Your grandfather asked me for light. He never asked who would pay for it.",
            "He wrote ‘my heir’. That was before I had a name.","Yes.","And when he came back?",
            "He paid for time. He thought you might grow up to refuse."};
        private void Rendezvous(int step)
        {
            if(!Appointment()){FinalPage();return;}
            if(step==LakeLines.Length){RainyDay(book.Fourth.Called?"Corin":"???");return;}
            if(step==0)SoundHost.Noise("debt_water");
            SceneArt("lastLake"+Math.Min(step,3),step%2==1?"...":book.Fourth.Called?"Corin":"???",LakeLines[step]);
            SealBack(FinalPage);
            ActionAt("Next","...",648,402,628,()=>Rendezvous(step+1));
        }
        private void Paths()
        {
            Clear();
            var wallet=world.ClosingWallet;
            int gold=wallet?wallet.Gold:0;
            int friends=Supporters().Length;
            Line(0,gold+" G     •     ♥ 8    "+friends+" / 4");
            for(int i=1;i<=3;i++)
            {
                var path=(Settlement)i;
                int delta=FinalAccount.Delta(path);
                int y=i*98;
                ActionAt("Path"+i,EndTitles[i],12,y,613,()=>ReviewPath(path),Skin.Wood);
                At(Label(page,"Cost"+i,(delta>0?"+":"")+delta+" G    →    "+(gold+(long)delta)+" G",31,Ink),648,y,618,84);
            }
            ActionAt("Leave","Not tonight",337,402,624,()=>
            {
                SceneArt("lastLake0","...","I need a night when nobody is asking me for anything.");
                ContinueEnd(()=>
                {
                    SceneArt("lastLake0","The Accountant","I can keep the page.");
                    ActionAt("Return","Close",426,400,442,Close,Skin.Blue);
                });
            },Skin.Blue);
        }
        private void ReviewPath(Settlement path)
        {
            int i=(int)path;
            var wallet=world.ClosingWallet;
            var names=Supporters();
            long balance=(wallet?wallet.Gold:0)+(long)FinalAccount.Delta(path);
            SceneArt("lastEnd"+i,EndTitles[i],Terms[i]);
            if(i==3)At(Label(page,"Debtor",string.IsNullOrWhiteSpace(OnboardingCharacterCreateSaveBridge.DisplayName)?"Merchant":OnboardingCharacterCreateSaveBridge.DisplayName,38,Ink,TextAnchor.MiddleCenter),430,-72,440,71);
            if(i==2)
                for(int n=0;n<names.Length;n++)
                {
                    Someone("Friend"+n,names[n],n<2?-150+n*200:1250+(n-2)*200,n>=2);
                }
            string label=balance<0?(-balance)+" G":i==2&&names.Length<4?"♥ 8   "+names.Length+" / 4":
                GameLanguage.Say("Confirm")+"   "+(i==3?"+":"")+FinalAccount.Delta(path)+" G   →   "+balance+" G";
            SealBack(Paths);
            ActionAt("Commit",label,362,402,921,()=>CloseAccount(path),Skin.Gold).interactable=wallet && balance>=0 &&
                balance<=1000000000 && (i!=2||names.Length==4) && Appointment();
        }
        private void CloseAccount(Settlement path)
        {
            if(!Appointment()||ErrorModalController.IsVisible)return;
            var wallet=world.ClosingWallet;
            var rel=NPCRelationshipSystem.Instance;
            if(!wallet || path==Settlement.Town&&!rel)return;
            var old=JsonUtility.ToJson(book);
            var hearts=new List<(NPCRelationshipState state,int before)>();
            bool saved=false;
            try
            {
                if(!Account.Decide(book,world.Day,world.Power,world.ApeBalance,wallet.Gold,path,Supporters())||!SettleRoad(path))return;
                if(path==Settlement.Town)
                    foreach(string id in Neighbours)
                    {
                        if(!rel.TryGetRelationshipState(id,out var state)||state==null)continue;
                        hearts.Add((state,state.redHearts));
                        state.redHearts=Math.Min(10,state.redHearts+1);
                    }
                saved=wallet.TrySaveTrade(FinalAccount.Delta(path),world.Save);
            }
            finally
            {
                if(!saved)
                {
                    foreach(var item in hearts)item.state.redHearts=item.before;
                    JsonUtility.FromJsonOverwrite(old,book);
                }
            }
            if(!saved)return;
            SoundHost.Noise(path==Settlement.Sign?"last_pen":path==Settlement.Town?"last_town":"seal_stamp");
            Ending(0);
        }

        private void HonestScales()
        {
            int today=world.Day;
            string item=Account.ScaleItem(today);
            if (item==null || !MarketOpen) { FairPage(); return; }
            int price=Mathf.RoundToInt(ItemDatabase.GetSuggestedSellPrice(item)*1.2f);
            Clear();
            Counter("Scales","scales");
            At(Label(page,"Speaker","Honest Scales",40,InkGold),426,14,850,78);
            At(Icon(page,"Item",WorldArt.Get("i_"+item)),426,113,132,132);
            At(Label(page,"Words",ItemDatabase.GetItemDisplayName(item)+" ×1   →   "+price+
                " G\n"+Account.ScaleLeft(today)+" / 10",36,Ink),593,100,680,160);
            ActionAt("Back","Back",-14,415,332,FairPage,Skin.Blue);
            ActionAt("Weigh","Sell",483,402,722,()=>
            {
                using var bag=new WagonStock();
                if(world.Day==today && bag.Commit(ChangeNight(()=>price>0 && Account.Weigh(today,item) &&
                    bag.Remove(item,1),price))) HonestScales();
            }).interactable=price>0 && Account.ScaleLeft(today)>0 && WagonStock.Count(item)>0;
        }
    }
}
