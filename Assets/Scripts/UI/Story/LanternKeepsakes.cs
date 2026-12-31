using System;
using FantasyMerchant.House;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private int activeSeller=-1;
        private static readonly string[] GiftNames={
            "Wayfarer Planter","Miner’s Lamp","Copper Stewpot","Net Lantern","Corked Vials","Little Drowned Town",
            "Lost Things Cabinet","Sealed News Pouch","Lantern String","Stall Miniature","Moon Gate"
        };
        private static readonly string[] Stories={
            "I plant one in every town. One day someone will say, ‘Those grow wild here.’",
            "I knocked to hear how thick the door was. Something knocked to hear how thick I was.",
            "He’d pick the onions out. I still cut them big enough for him to find.",
            "I put the ring back. The fish knew the way home better than I did.",
            "I wrote ‘never again’ on the cork. I wish I’d written why.",
            "I built the roofs first. In the dream I’m always looking down.",
            "No one asks for these. That’s how I know the cabinet works.",
            "I bought one name so no one else could."
        };
        private static string GiftKey(int who)=> "FAIR_0"+(who+1);

        private bool SaveFurniture(string key,Func<bool> change,int delta)
        {
            var home=FindFirstObjectByType<HouseDecorationSystem>(FindObjectsInactive.Include);
            if(!home || !home.TryGetDefinition(key,out _) || home.GetVirtualCount(key)==int.MaxValue) return false;
            bool added=false,saved=false;
            try
            {
                saved=ChangeNight(()=>
                {
                    if(!change()) return false;
                    added=true;
                    home.AddToVirtualInventory(key,1);
                    return true;
                },delta);
                return saved;
            }
            finally { if(added && !saved) home.TryConsumeFromVirtualInventory(key,1); }
        }

        private void LeaveCounter(int who,Action next)
        {
            activeSeller=-1;
            if(who>=0 && MarketOpen && !Fair.Received(who) && Fair.Stars(who)>=3 &&
                SaveFurniture(GiftKey(who),()=>Fair.Claim(who),0))
            {
                Keepsake(who,next);
                return;
            }
            next();
        }

        private void MemoryButton()
        {
            for(int i=0;i<8;i++) if(Fair.Received(i))
            {
                ActionAt("Memories","Night Market",860,0,420,Memories,Skin.Plum);
                return;
            }
        }

        private void Memories()
        {
            Clear();
            for(int i=0;i<8;i++)
            {
                int who=i,x=i%2*650,y=i/2*101;
                if(!Fair.Received(i)) continue;
                At(Icon(page,"Token"+i,WorldArt.Get("furn_"+GiftKey(i))),x+20,y,90,88);
                ActionAt("Replay"+i,LanternFair.Names[i],x+130,y,480,()=>Keepsake(who,Memories),Skin.Wood);
            }
            ActionAt("Back","Back",440,414,416,()=>ShowTab(4),Skin.Blue);
        }

        private void Keepsake(int who,Action next)
        {
            Clear();
            Counter("Seller","stall"+who);
            var gift=Icon(page,"Gift",WorldArt.Get("furn_"+GiftKey(who)));
            if(gift.sprite) At(gift,512-gift.sprite.rect.width*2.5f,170,gift.sprite.rect.width*5f,gift.sprite.rect.height*5f);
            At(Label(page,"Name",LanternFair.Names[who],44,Ink),618,14,650,72);
            At(Label(page,"Keepsake",GiftNames[who],31,InkGold),618,90,650,64);
            ActionAt("Listen","...",616,391,650,()=>
            {
                page.Find("Listen").gameObject.SetActive(false);
                At(Label(page,"Story",Stories[who],32,Ink),618,151,645,226);
                SoundHost.Noise("keepsake_"+who,.72f);
                ActionAt("Continue","Back",616,391,650,next,Skin.Blue);
            },Skin.Gold);
        }
    }
}
